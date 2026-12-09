import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { ProblemDetails } from '../../../../shared/models/api-response.model';
import { DataTableComponent } from '../../../../shared/ui/data-table/data-table.component';
import {
  DataTableAction,
  DataTableColumn,
  DataTableSortEvent,
  RowAccentTone,
} from '../../../../shared/ui/data-table/data-table.models';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { ModalDialogComponent } from '../../../../shared/ui/modal-dialog/modal-dialog.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import {
  StatusIndicatorComponent,
  StatusTone,
} from '../../../../shared/ui/status-indicator/status-indicator.component';
import { applyProblemDetailsErrors } from '../../../../shared/utils/form-error.helper';
import { SortDirection } from '../../../../shared/utils/pagination.helper';
import { PortalAttendanceService } from '../../data-access/portal-attendance.service';
import { PortalDashboardService } from '../../data-access/portal-dashboard.service';
import {
  AttendanceDailySummaryDto,
  MyDashboardRequestItemDto,
  MyTodayAttendanceDto,
  MyUpcomingRosterDto,
  formatDateOnlyThai,
  formatMinutesToDuration,
  formatTimeOnly,
  formatUtcDateTime,
  formatUtcTime,
  mapApprovalStatusLabel,
  mapAttendanceStatusLabel,
  mapAttendanceStatusTone,
  mapDayTypeLabel,
  mapDayTypeTone,
  parseApprovalPayloadSummary,
} from '../../models/portal-dashboard.models';
import {
  AttendanceBreakdownCardComponent,
  AttendanceBreakdownStats,
} from '../../ui/attendance-breakdown-card/attendance-breakdown-card.component';

@Component({
  selector: 'app-attendance-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    DataTableComponent,
    StateContainerComponent,
    StatusIndicatorComponent,
    ModalDialogComponent,
    FormFieldComponent,
    SelectDropdownComponent,
    AttendanceBreakdownCardComponent,
  ],
  templateUrl: './attendance-page.component.html',
  styleUrl: './attendance-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AttendancePageComponent implements OnInit {
  private readonly portalAttendanceService = inject(PortalAttendanceService);
  private readonly portalDashboardService = inject(PortalDashboardService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly records = signal<AttendanceDailySummaryDto[]>([]);
  readonly todayAttendance = signal<MyTodayAttendanceDto | null>(null);
  readonly upcomingRosters = signal<MyUpcomingRosterDto[]>([]);
  readonly recentTimeRequests = signal<MyDashboardRequestItemDto[]>([]);

  readonly isLoading = signal(false);
  readonly isPunching = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly punchErrorMessage = signal<string | null>(null);
  readonly punchSuccessMessage = signal<string | null>(null);

  readonly startDate = signal<string>(this.buildDefaultStartDate());
  readonly endDate = signal<string>(this.buildTodayDate());
  readonly statusFilter = signal<string>('');
  readonly searchQuery = signal<string>('');

  readonly sortBy = signal<string | null>('workDate');
  readonly sortDirection = signal<SortDirection | null>('desc');
  readonly page = signal<number>(1);
  readonly pageSize = signal<number>(this.appConfig.defaultPageSize);
  readonly activeWorkspaceTab = signal<'LOGS' | 'ROSTER' | 'REQUESTS'>('LOGS');
  readonly logsViewMode = signal<'CARDS' | 'TABLE'>('TABLE');

  protected setWorkspaceTab(tab: 'LOGS' | 'ROSTER' | 'REQUESTS'): void {
    this.activeWorkspaceTab.set(tab);
  }

  readonly isDrawerOpen = signal(false);
  readonly selectedRecord = signal<AttendanceDailySummaryDto | null>(null);
  readonly isSubmittingAdjustment = signal(false);
  readonly adjustmentError = signal<string | null>(null);
  readonly adjustmentSuccess = signal<string | null>(null);

  readonly adjustmentForm = this.formBuilder.nonNullable.group({
    workDate: ['', [Validators.required]],
    requestedInTime: ['09:00', [Validators.required]],
    requestedOutTime: ['18:00', [Validators.required]],
    reason: ['', [Validators.required, Validators.minLength(5), Validators.maxLength(500)]],
  });

  readonly columns: readonly DataTableColumn[] = [
    { key: 'workDate', label: 'วันที่ทำงาน', sortable: true, isMono: true },
    { key: 'shiftName', label: 'กะงาน', sortable: true },
    { key: 'actualInUtc', label: 'เวลาเข้า', sortable: true, isMono: true, isNumeric: true },
    { key: 'actualOutUtc', label: 'เวลาออก', sortable: true, isMono: true, isNumeric: true },
    { key: 'workedMinutes', label: 'ชั่วโมงทำงาน', align: 'right', isNumeric: true, sortable: true },
    { key: 'lateMinutes', label: 'สาย / ออกก่อน', align: 'right', isNumeric: true, sortable: true },
    { key: 'attendanceStatus', label: 'สถานะ', sortable: true },
  ];

  readonly tableActions: readonly DataTableAction<AttendanceDailySummaryDto>[] = [
    {
      key: 'adjust',
      label: 'ขอแก้ไขเวลา',
      isVisible: (row) => !row.isLockedByPayroll,
      onClick: (row) => this.openAdjustmentDrawer(row),
    },
  ];

  readonly currentUserName = computed<string>(() => {
    const user = this.authSessionStore.user();
    if (!user || !user.fullName || user.fullName.trim().length === 0) {
      return 'พนักงาน';
    }
    return user.fullName;
  });

  readonly currentUserInitials = computed(() => {
    const name = this.currentUserName().trim();
    const parts = name.split(/\s+/);
    if (parts.length >= 2) {
      return `${parts[0].charAt(0)}${parts[1].charAt(0)}`.toUpperCase();
    }
    return name.slice(0, 2).toUpperCase();
  });

  readonly activeBranchName = computed(() => {
    const companyId = this.authSessionStore.activeCompanyId();
    const branchId = this.authSessionStore.activeBranchId();
    const companies = this.authSessionStore.companies();
    for (const company of companies) {
      if (company.companyId !== companyId) {
        continue;
      }
      for (const branch of company.branches) {
        if (branch.branchId === branchId) {
          return branch.name;
        }
      }
      return company.legalName;
    }
    return '';
  });

  readonly filteredRecords = computed(() => {
    const query = this.searchQuery().trim().toLowerCase();
    const allRecords = this.records();

    if (query.length === 0) {
      return allRecords;
    }

    const matched: AttendanceDailySummaryDto[] = [];
    for (const item of allRecords) {
      const shiftLabel = (item.shiftName ?? '').toLowerCase();
      const statusLabel = mapAttendanceStatusLabel(item.attendanceStatus).toLowerCase();
      const dateText = formatDateOnlyThai(item.workDate).toLowerCase();

      if (
        item.workDate.toLowerCase().includes(query) ||
        dateText.includes(query) ||
        shiftLabel.includes(query) ||
        statusLabel.includes(query)
      ) {
        matched.push(item);
      }
    }
    return matched;
  });

  readonly sortedRecords = computed(() => {
    const list = [...this.filteredRecords()];
    const activeSortBy = this.sortBy();
    const activeDirection = this.sortDirection();

    if (!activeSortBy || !activeDirection) {
      return list;
    }

    const factor = activeDirection === 'asc' ? 1 : -1;
    list.sort((a, b) => {
      switch (activeSortBy) {
        case 'workDate':
          return a.workDate.localeCompare(b.workDate) * factor;
        case 'shiftName':
          return (a.shiftName ?? '').localeCompare(b.shiftName ?? '') * factor;
        case 'actualInUtc':
          return (a.actualInUtc ?? '').localeCompare(b.actualInUtc ?? '') * factor;
        case 'actualOutUtc':
          return (a.actualOutUtc ?? '').localeCompare(b.actualOutUtc ?? '') * factor;
        case 'workedMinutes':
          return (a.workedMinutes - b.workedMinutes) * factor;
        case 'lateMinutes':
          return (a.lateMinutes + a.earlyOutMinutes - (b.lateMinutes + b.earlyOutMinutes)) * factor;
        case 'attendanceStatus':
          return a.attendanceStatus.localeCompare(b.attendanceStatus) * factor;
        default:
          return 0;
      }
    });

    return list;
  });

  readonly pagedRecords = computed(() => {
    const all = this.sortedRecords();
    const currentPage = this.page();
    const size = Math.max(1, this.pageSize());
    const startIndex = (currentPage - 1) * size;
    return all.slice(startIndex, startIndex + size);
  });

  readonly activeTrendPointIndex = signal<number | null>(null);

  readonly trendChartVm = computed(() => {
    const items = [...this.filteredRecords()]
      .sort((a, b) => a.workDate.localeCompare(b.workDate))
      .slice(-14);

    if (items.length === 0) {
      return {
        points: [] as { x: number; y: number; dateLabel: string; hoursLabel: string; lateMinutes: number }[],
        smoothLinePath: '',
        smoothAreaPath: '',
        avgHoursLabel: '0.0',
        maxHoursLabel: '0',
        midHoursLabel: '0',
        totalDays: 0,
      };
    }

    const width = 640;
    const height = 156;
    const padLeft = 36;
    const padRight = 18;
    const padTop = 18;
    const padBottom = 22;
    const usableW = width - padLeft - padRight;
    const usableH = height - padTop - padBottom;

    let maxHours = 8;
    let totalMinutes = 0;
    for (const item of items) {
      totalMinutes += item.workedMinutes;
      const hrs = item.workedMinutes / 60;
      if (hrs > maxHours) {
        maxHours = Math.ceil(hrs);
      }
    }

    const points = items.map((item, idx) => {
      const hrs = item.workedMinutes / 60;
      const x = items.length === 1 ? padLeft + usableW / 2 : padLeft + (idx / (items.length - 1)) * usableW;
      const y = padTop + usableH - (hrs / maxHours) * usableH;
      const dateParts = item.workDate.split('-');
      const dateLabel = dateParts.length === 3 ? `${dateParts[2]}/${dateParts[1]}` : item.workDate;
      return {
        x: Math.round(x * 10) / 10,
        y: Math.round(y * 10) / 10,
        dateLabel,
        hoursLabel: hrs.toFixed(1),
        lateMinutes: item.lateMinutes,
      };
    });

    // Smooth cubic Bezier spline (Koala UI style)
    let smoothLinePath = '';
    if (points.length === 1) {
      smoothLinePath = `M ${points[0].x},${points[0].y}`;
    } else {
      smoothLinePath = `M ${points[0].x},${points[0].y}`;
      for (let i = 0; i < points.length - 1; i++) {
        const p0 = points[i];
        const p1 = points[i + 1];
        const ctrlX = Math.round(((p0.x + p1.x) / 2) * 10) / 10;
        smoothLinePath += ` C ${ctrlX},${p0.y} ${ctrlX},${p1.y} ${p1.x},${p1.y}`;
      }
    }

    const baselineY = padTop + usableH;
    const smoothAreaPath =
      points.length > 1
        ? `${smoothLinePath} L ${points[points.length - 1].x},${baselineY} L ${points[0].x},${baselineY} Z`
        : '';

    return {
      points,
      smoothLinePath,
      smoothAreaPath,
      avgHoursLabel: (totalMinutes / items.length / 60).toFixed(1),
      maxHoursLabel: maxHours.toFixed(0),
      midHoursLabel: (maxHours / 2).toFixed(0),
      totalDays: items.length,
    };
  });

  readonly summaryStats = computed(() => {
    const items = this.records();
    let totalDays = 0;
    let presentCount = 0;
    let lateCount = 0;
    let earlyOutCount = 0;
    let exceptionCount = 0;
    let onLeaveCount = 0;
    let totalWorkedMinutes = 0;
    let totalLateMinutes = 0;
    let totalOtMinutes = 0;

    for (const item of items) {
      totalDays++;
      totalWorkedMinutes += item.workedMinutes;
      totalLateMinutes += item.lateMinutes;
      totalOtMinutes += item.otMinutes;

      const status = item.attendanceStatus.toUpperCase();
      if (status === 'PRESENT') {
        presentCount++;
      } else if (status === 'LATE') {
        lateCount++;
      } else if (status === 'EARLY_OUT') {
        earlyOutCount++;
      } else if (status === 'MISSING_PUNCH' || status === 'ABSENT') {
        exceptionCount++;
      } else if (status === 'ON_LEAVE') {
        onLeaveCount++;
      }
    }

    let punctualRate = 0;
    if (totalDays > 0) {
      punctualRate = Math.round((presentCount / totalDays) * 100);
    }

    return {
      totalDays,
      presentCount,
      lateCount,
      earlyOutCount,
      lateOrEarlyCount: lateCount + earlyOutCount,
      exceptionCount,
      onLeaveCount,
      punctualRate,
      totalLateMinutes,
      totalWorkedText: formatMinutesToDuration(totalWorkedMinutes),
      totalOtText: formatMinutesToDuration(totalOtMinutes),
    };
  });

  readonly breakdownStats = computed<AttendanceBreakdownStats>(() => {
    const s = this.summaryStats();
    return {
      totalDays: s.totalDays,
      presentCount: s.presentCount,
      lateCount: s.lateCount,
      earlyOutCount: s.earlyOutCount,
      exceptionCount: s.exceptionCount,
      onLeaveCount: s.onLeaveCount,
      punctualRate: s.punctualRate,
      lateOrEarlyCount: s.lateOrEarlyCount,
      totalLateMinutes: s.totalLateMinutes,
      totalWorkedText: s.totalWorkedText,
      totalOtText: s.totalOtText,
    };
  });

  readonly periodLabel = computed(() => {
    return `${formatDateOnlyThai(this.startDate())} - ${formatDateOnlyThai(this.endDate())}`;
  });

  readonly canCheckInToday = computed(() => {
    const today = this.todayAttendance();
    if (!today || today.isLockedByPayroll) {
      return false;
    }
    return today.actualInUtc === null;
  });

  readonly canCheckOutToday = computed(() => {
    const today = this.todayAttendance();
    if (!today || today.isLockedByPayroll) {
      return false;
    }
    return today.actualInUtc !== null && today.actualOutUtc === null;
  });

  readonly rowAccentFn = (row: AttendanceDailySummaryDto): RowAccentTone => {
    if (row.attendanceStatus === 'MISSING_PUNCH' || row.attendanceStatus === 'ABSENT') {
      return 'danger';
    }
    if (row.attendanceStatus === 'LATE' || row.attendanceStatus === 'EARLY_OUT') {
      return 'warning';
    }
    return null;
  };

  ngOnInit(): void {
    this.loadAll();
  }

  loadAll(): void {
    this.loadHistory();
    this.loadTodayAttendance();
    this.loadUpcomingRosters();
    this.loadRecentTimeRequests();
  }

  loadHistory(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.portalAttendanceService
      .getAttendanceHistory(this.startDate(), this.endDate(), this.statusFilter())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.records.set(data);
          this.page.set(1);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.records.set([]);
          this.errorMessage.set(this.extractErrorMessage(err, 'ไม่สามารถโหลดประวัติการลงเวลาได้'));
          this.isLoading.set(false);
        },
      });
  }

  loadTodayAttendance(): void {
    this.portalDashboardService
      .getMyTodayAttendance()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.todayAttendance.set(data);
        },
        error: () => {
          this.todayAttendance.set(null);
        },
      });
  }

  loadUpcomingRosters(): void {
    this.portalDashboardService
      .getMyUpcomingRosters(7)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.upcomingRosters.set(data);
        },
        error: () => {
          this.upcomingRosters.set([]);
        },
      });
  }

  loadRecentTimeRequests(): void {
    this.portalDashboardService
      .getMySummary()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (summary) => {
          const filtered: MyDashboardRequestItemDto[] = [];
          for (const item of summary.recentRequests) {
            if (item.requestType.toUpperCase() === 'TIME_ADJUSTMENT') {
              filtered.push(item);
            }
          }
          this.recentTimeRequests.set(filtered.slice(0, 5));
        },
        error: () => {
          this.recentTimeRequests.set([]);
        },
      });
  }

  handleCheckIn(): void {
    this.isPunching.set(true);
    this.punchErrorMessage.set(null);
    this.punchSuccessMessage.set(null);

    this.portalDashboardService
      .checkIn({ latitude: null, longitude: null, source: 'WEB' })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isPunching.set(false);
          this.punchSuccessMessage.set('ลงเวลาเข้างานวันนี้เรียบร้อยแล้ว');
          this.loadAll();
        },
        error: (err: unknown) => {
          this.isPunching.set(false);
          this.punchErrorMessage.set(this.extractErrorMessage(err, 'ไม่สามารถลงเวลาเข้างานได้'));
        },
      });
  }

  handleCheckOut(): void {
    this.isPunching.set(true);
    this.punchErrorMessage.set(null);
    this.punchSuccessMessage.set(null);

    this.portalDashboardService
      .checkOut({ latitude: null, longitude: null, source: 'WEB' })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isPunching.set(false);
          this.punchSuccessMessage.set('ลงเวลาออกงานวันนี้เรียบร้อยแล้ว');
          this.loadAll();
        },
        error: (err: unknown) => {
          this.isPunching.set(false);
          this.punchErrorMessage.set(this.extractErrorMessage(err, 'ไม่สามารถลงเวลาออกงานได้'));
        },
      });
  }

  onStartDateChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.startDate.set(input.value);
    this.loadHistory();
  }

  onEndDateChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.endDate.set(input.value);
    this.loadHistory();
  }

  onStatusFilterChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    this.statusFilter.set(select.value);
    this.loadHistory();
  }

  resetFilters(): void {
    this.startDate.set(this.buildDefaultStartDate());
    this.endDate.set(this.buildTodayDate());
    this.statusFilter.set('');
    this.searchQuery.set('');
    this.loadHistory();
  }

  onSearchChange(query: string): void {
    this.searchQuery.set(query);
    this.page.set(1);
  }

  onSortChange(event: DataTableSortEvent): void {
    this.sortBy.set(event.sortBy);
    this.sortDirection.set(event.sortDirection);
    this.page.set(1);
  }

  onPageChange(nextPage: number): void {
    this.page.set(nextPage);
  }

  onPageSizeChange(nextSize: number): void {
    this.pageSize.set(nextSize);
    this.page.set(1);
  }

  openAdjustmentDrawer(record: AttendanceDailySummaryDto | null): void {
    this.selectedRecord.set(record);
    this.adjustmentError.set(null);

    const workDateValue = record ? record.workDate : this.buildTodayDate();
    const inTime =
      record && record.actualInUtc ? this.extractLocalTimeInput(record.actualInUtc) : '09:00';
    const outTime =
      record && record.actualOutUtc ? this.extractLocalTimeInput(record.actualOutUtc) : '18:00';

    this.adjustmentForm.reset({
      workDate: workDateValue,
      requestedInTime: inTime,
      requestedOutTime: outTime,
      reason: '',
    });
    this.isDrawerOpen.set(true);
  }

  closeDrawer(): void {
    this.isDrawerOpen.set(false);
    this.selectedRecord.set(null);
    this.adjustmentError.set(null);
  }

  submitTimeAdjustment(): void {
    if (this.adjustmentForm.invalid) {
      this.adjustmentForm.markAllAsTouched();
      return;
    }

    const raw = this.adjustmentForm.getRawValue();
    const requestedInIso = this.combineBangkokDateTimeToIso(raw.workDate, raw.requestedInTime);
    const requestedOutIso = this.combineBangkokDateTimeToIso(raw.workDate, raw.requestedOutTime);

    this.isSubmittingAdjustment.set(true);
    this.adjustmentError.set(null);
    this.adjustmentSuccess.set(null);

    this.portalAttendanceService
      .requestTimeAdjustment({
        workDate: raw.workDate,
        requestedInUtc: requestedInIso,
        requestedOutUtc: requestedOutIso,
        reason: raw.reason.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmittingAdjustment.set(false);
          this.isDrawerOpen.set(false);
          this.adjustmentSuccess.set(
            `ส่งคำขอแก้ไขเวลาวันที่ ${formatDateOnlyThai(raw.workDate)} เข้าสู่สายอนุมัติแล้ว`,
          );
          this.loadRecentTimeRequests();
        },
        error: (err: unknown) => {
          this.isSubmittingAdjustment.set(false);
          if (err instanceof HttpErrorResponse && err.error && typeof err.error === 'object') {
            const unmapped = applyProblemDetailsErrors(
              err.error as ProblemDetails,
              this.adjustmentForm,
            );
            if (unmapped.length > 0) {
              this.adjustmentError.set(unmapped[0]);
              return;
            }
          }
          this.adjustmentError.set(this.extractErrorMessage(err, 'ไม่สามารถส่งคำขอแก้ไขเวลาได้'));
        },
      });
  }

  formatDate(dateText: string): string {
    return formatDateOnlyThai(dateText);
  }

  formatTime(isoText: string | null): string {
    return formatUtcTime(isoText);
  }

  formatShiftTime(timeText: string | null): string {
    return formatTimeOnly(timeText);
  }

  formatDateTime(isoText: string | null): string {
    return formatUtcDateTime(isoText);
  }

  formatDuration(minutes: number): string {
    return formatMinutesToDuration(minutes);
  }

  getStatusLabel(status: string): string {
    return mapAttendanceStatusLabel(status);
  }

  getStatusTone(status: string): StatusTone {
    return mapAttendanceStatusTone(status);
  }

  getDayTypeLabel(dayType: string): string {
    return mapDayTypeLabel(dayType);
  }

  getDayTypeTone(dayType: string): StatusTone {
    return mapDayTypeTone(dayType);
  }

  getRequestStatusLabel(status: string): string {
    return mapApprovalStatusLabel(status);
  }

  getRequestStatusTone(status: string): StatusTone {
    switch (status.toUpperCase()) {
      case 'APPROVED':
        return 'success';
      case 'REJECTED':
        return 'danger';
      case 'PENDING':
        return 'warning';
      default:
        return 'neutral';
    }
  }

  formatRequestSummary(payloadSummary: string): string {
    return parseApprovalPayloadSummary(payloadSummary);
  }

  private buildTodayDate(): string {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  private buildDefaultStartDate(): string {
    const now = new Date();
    now.setDate(now.getDate() - 29);
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  private extractLocalTimeInput(isoText: string): string {
    const formatted = formatUtcTime(isoText);
    if (formatted === '-' || formatted === '—' || formatted.length < 5) {
      return '09:00';
    }
    return formatted.slice(0, 5);
  }

  private combineBangkokDateTimeToIso(workDate: string, timeText: string): string {
    const normalizedTime = timeText.length === 5 ? `${timeText}:00` : timeText;
    return new Date(`${workDate}T${normalizedTime}+07:00`).toISOString();
  }

  private extractErrorMessage(err: unknown, fallback: string): string {
    if (err instanceof HttpErrorResponse) {
      const body = err.error as Partial<ProblemDetails> | null;
      if (body?.detail && body.detail.trim().length > 0) {
        return body.detail;
      }
      if (body?.title && body.title.trim().length > 0) {
        return body.title;
      }
    }
    return fallback;
  }
}
