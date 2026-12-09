import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  signal,
  untracked,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { ApiToggleService } from '../../../../core/http/api-toggle.service';
import { extractProblemDetails } from '../../../../shared/utils/http-error.helper';
import { ConfirmDialogComponent } from '../../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { PortalDashboardService } from '../../data-access/portal-dashboard.service';
import {
  ApprovalRequestDto,
  CheckInOutRequest,
  EmployeeCareDashboardDto,
  HrOverviewDto,
  MyDashboardSummaryDto,
  MyLeaveBalanceDto,
  MyTodayAttendanceDto,
  MyUpcomingRosterDto,
  PayrollReadinessDto,
  TeamPulseDto,
  formatDateOnlyThai,
  mapRequestTypeLabel,
} from '../../models/portal-dashboard.models';
import { AttendanceCheckinCardComponent } from '../../ui/attendance-checkin-card/attendance-checkin-card.component';
import { HrEmployeeCareBoardComponent } from '../../ui/hr-employee-care-board/hr-employee-care-board.component';
import { PayslipCardComponent } from '../../ui/payslip-card/payslip-card.component';
import { LeaveBalanceGridComponent, DashboardMiniKpiCard } from '../../ui/leave-balance-grid/leave-balance-grid.component';
import { MyRecentRequestsPanelComponent } from '../../ui/my-recent-requests-panel/my-recent-requests-panel.component';
import { PendingApprovalsPanelComponent } from '../../ui/pending-approvals-panel/pending-approvals-panel.component';
import { UpcomingRosterTableComponent } from '../../ui/upcoming-roster-table/upcoming-roster-table.component';
import { WorkforceIntelligenceBoardComponent } from '../../ui/workforce-intelligence-board/workforce-intelligence-board.component';

@Component({
  selector: 'app-portal-dashboard-page',
  standalone: true,
  imports: [
    FormsModule,
    RouterLink,
    StateContainerComponent,
    ConfirmDialogComponent,
    FormFieldComponent,
    AttendanceCheckinCardComponent,
    LeaveBalanceGridComponent,
    UpcomingRosterTableComponent,
    PendingApprovalsPanelComponent,
    PayslipCardComponent,
    MyRecentRequestsPanelComponent,
    WorkforceIntelligenceBoardComponent,
    HrEmployeeCareBoardComponent,
  ],
  templateUrl: './portal-dashboard-page.component.html',
  styleUrl: './portal-dashboard-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PortalDashboardPageComponent {
  private readonly destroyRef = inject(DestroyRef);
  private readonly dashboardService = inject(PortalDashboardService);
  protected readonly authSessionStore = inject(AuthSessionStore);
  private readonly apiToggleService = inject(ApiToggleService);

  // Clock state
  readonly currentTimeText = signal<string>(this.buildClockText());

  // Section 1: Today attendance & check-in/out
  readonly isAttendanceLoading = signal<boolean>(false);
  readonly attendance = signal<MyTodayAttendanceDto | null>(null);
  readonly attendanceError = signal<string | null>(null);
  readonly isSubmittingPunch = signal<boolean>(false);
  readonly punchError = signal<string | null>(null);
  readonly isCheckOutDialogOpen = signal<boolean>(false);
  readonly checkOutPassword = signal<string>('');
  readonly checkOutDialogError = signal<string | null>(null);

  // Section 2: Leave balances
  readonly isLeaveLoading = signal<boolean>(false);
  readonly leaveBalances = signal<MyLeaveBalanceDto[]>([]);
  readonly leaveError = signal<string | null>(null);

  // Section 3: Upcoming 7-day shift roster
  readonly isRosterLoading = signal<boolean>(false);
  readonly upcomingRosters = signal<MyUpcomingRosterDto[]>([]);
  readonly rosterError = signal<string | null>(null);

  // Section 4: Pending approvals (Manager / Approver)
  readonly isApprovalsLoading = signal<boolean>(false);
  readonly pendingApprovals = signal<ApprovalRequestDto[]>([]);
  readonly approvalsError = signal<string | null>(null);
  readonly submittingApprovalId = signal<string | null>(null);
  readonly approvalActionError = signal<string | null>(null);

  readonly errorMessage = computed<string | null>(
    () => this.attendanceError() ?? this.leaveError() ?? this.rosterError(),
  );

  // Active dashboard layer tab
  readonly activeTab = signal<'MY_WORKSPACE' | 'TEAM_ORG' | 'EMPLOYEE_CARE'>('MY_WORKSPACE');

  // Header quick-actions kebab menu
  readonly isQuickMenuOpen = signal<boolean>(false);

  // Section 5: My summary (recent requests + latest payslip + missing punch alert)
  readonly isMySummaryLoading = signal<boolean>(false);
  readonly mySummary = signal<MyDashboardSummaryDto | null>(null);
  readonly mySummaryError = signal<string | null>(null);

  // Section 6: Team pulse (MSS / Operation)
  readonly isTeamPulseLoading = signal<boolean>(false);
  readonly teamPulse = signal<TeamPulseDto | null>(null);
  readonly teamPulseError = signal<string | null>(null);

  // Section 7: HR overview
  readonly isHrOverviewLoading = signal<boolean>(false);
  readonly hrOverview = signal<HrOverviewDto | null>(null);
  readonly hrOverviewError = signal<string | null>(null);

  // Section 8: Payroll readiness
  readonly isPayrollReadinessLoading = signal<boolean>(false);
  readonly payrollReadiness = signal<PayrollReadinessDto | null>(null);
  readonly payrollReadinessError = signal<string | null>(null);

  // Section 9: Employee care (HR individual care)
  readonly isEmployeeCareLoading = signal<boolean>(false);
  readonly employeeCare = signal<EmployeeCareDashboardDto | null>(null);
  readonly employeeCareError = signal<string | null>(null);
  readonly selectedCareEmployeeId = signal<string | null>(null);

  // Approval confirmation dialog state
  readonly dialogTarget = signal<ApprovalRequestDto | null>(null);
  readonly dialogAction = signal<'APPROVE' | 'REJECT'>('APPROVE');
  readonly dialogComment = signal<string>('');

  protected readonly canReadAttendance = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('portal.attendance.read');
  });

  protected readonly canReadLeaves = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('portal.leave.read');
  });

  protected readonly canReadOvertime = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('portal.overtime.read');
  });

  protected readonly canReadPayslips = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('portal.payslip.read');
  });

  protected readonly canApproveWorkflows = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('workflow.approve');
  });

  protected readonly canReadTeamPulse = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('attendance.log.read');
  });

  protected readonly canReadHrOverview = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('employee.read');
  });

  protected readonly canReadPayrollReadiness = computed(() => {
    this.authSessionStore.permissions();
    return (
      this.authSessionStore.hasPermission('payroll.period.manage') ||
      this.authSessionStore.hasPermission('payroll.calculate')
    );
  });

  protected readonly canViewHrDashboardTab = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('dashboard.hr_overview.read');
  });

  protected readonly canReadEmployeeCare = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('dashboard.hr_overview.read');
  });

  protected readonly hasTeamOrOrgView = computed(
    () =>
      this.canViewHrDashboardTab() &&
      (this.canReadTeamPulse() ||
        this.canReadHrOverview() ||
        this.canReadPayrollReadiness() ||
        this.canReadEmployeeCare()),
  );

  protected readonly isTeamOrgLoading = computed(
    () =>
      (this.canReadTeamPulse() && this.isTeamPulseLoading()) ||
      (this.canReadHrOverview() && this.isHrOverviewLoading()) ||
      (this.canReadPayrollReadiness() && this.isPayrollReadinessLoading()),
  );

  protected readonly teamOrgError = computed(
    () => this.teamPulseError() ?? this.hrOverviewError() ?? this.payrollReadinessError(),
  );

  protected readonly isTeamOrgEmpty = computed(
    () => this.teamPulse() === null && this.hrOverview() === null && this.payrollReadiness() === null,
  );

  protected readonly employeeDisplayName = computed(() => {
    const user = this.authSessionStore.user();
    if (!user) {
      return 'พนักงาน';
    }
    if (user.fullName && user.fullName.trim().length > 0) {
      return user.fullName;
    }
    return user.email;
  });

  protected readonly employeeInitials = computed(() => {
    const name = this.employeeDisplayName().trim();
    if (name.length === 0) {
      return 'EM';
    }
    const parts = name.split(/\s+/);
    if (parts.length >= 2) {
      return `${parts[0].charAt(0)}${parts[1].charAt(0)}`.toUpperCase();
    }
    return name.slice(0, 2).toUpperCase();
  });

  protected readonly totalRemainingLeaveDaysText = computed(() => {
    if (this.leaveError() !== null) {
      return '—';
    }
    const balances = this.leaveBalances();
    if (balances.length === 0) {
      return '0';
    }
    let total = 0;
    for (const item of balances) {
      total += item.remainingDays;
    }
    if (Number.isInteger(total)) {
      return `${total}`;
    }
    return total.toFixed(1);
  });

  protected readonly todayCheckInKpiText = computed(() => {
    if (this.attendanceError() !== null) {
      return '—';
    }
    const today = this.attendance();
    if (!today) {
      return 'รอข้อมูล';
    }
    if (today.actualInUtc) {
      const date = new Date(today.actualInUtc);
      const timeStr = new Intl.DateTimeFormat('th-TH', {
        hour: '2-digit',
        minute: '2-digit',
        hour12: false,
      }).format(date);
      if (today.actualOutUtc) {
        return `ออกงานแล้ว (${timeStr})`;
      }
      return `เข้างาน ${timeStr}`;
    }
    return 'ยังไม่ลงเวลา';
  });

  protected readonly pendingRequestsKpiText = computed(() => {
    if (this.canApproveWorkflows()) {
      if (this.approvalsError() !== null) {
        return '—';
      }
      return `${this.pendingApprovals().length}`;
    }
    if (this.mySummaryError() !== null) {
      return '—';
    }
    const summary = this.mySummary();
    if (!summary) {
      return '0';
    }
    let pendingCount = 0;
    for (const req of summary.recentRequests) {
      if (req.status === 'PENDING') {
        pendingCount++;
      }
    }
    return `${pendingCount}`;
  });

  protected readonly latestPayslipKpiText = computed(() => {
    if (this.mySummaryError() !== null) {
      return '—';
    }
    const payslip = this.mySummary()?.latestPayslip;
    if (!payslip) {
      return 'ยังไม่มีงวด';
    }
    return payslip.periodCode;
  });

  protected readonly todayShiftSubtitle = computed(() => {
    if (this.attendanceError() !== null) {
      return 'โหลดข้อมูลไม่สำเร็จ';
    }
    const today = this.attendance();
    if (!today) {
      return 'กำลังตรวจสอบกะงาน';
    }
    if (today.shiftName && today.shiftName.trim().length > 0) {
      return today.shiftName;
    }
    return today.branchName || 'กะปกติ';
  });

  protected readonly leaveTypesCountText = computed(() => {
    if (this.leaveError() !== null) {
      return 'โหลดข้อมูลไม่สำเร็จ';
    }
    const count = this.leaveBalances().length;
    return `จาก ${count} ประเภท`;
  });

  protected readonly latestPayslipSubtitle = computed(() => {
    if (this.mySummaryError() !== null) {
      return 'โหลดข้อมูลไม่สำเร็จ';
    }
    const payslip = this.mySummary()?.latestPayslip;
    if (!payslip) {
      return 'รอปิดงวดบัญชี';
    }
    return payslip.isLocked ? 'ปิดงวดแล้ว' : 'รอตรวจสอบ';
  });

  protected readonly pendingRequestsSubtitle = computed(() => {
    if (this.canApproveWorkflows()) {
      if (this.approvalsError() !== null) {
        return 'โหลดข้อมูลไม่สำเร็จ';
      }
      return this.pendingApprovals().length > 0 ? 'รอพิจารณา' : 'อนุมัติครบแล้ว';
    }
    if (this.mySummaryError() !== null) {
      return 'โหลดข้อมูลไม่สำเร็จ';
    }
    return 'คำขอของคุณ';
  });

  protected readonly rosterMiniDays = computed(() => {
    if (this.rosterError() !== null) {
      return [];
    }
    const list = this.upcomingRosters();
    const result: { dayLabel: string; isWorkday: boolean }[] = [];
    const limit = Math.min(list.length, 7);
    for (let i = 0; i < limit; i++) {
      const item = list[i];
      const date = new Date(item.workDate);
      const dayLabel = Number.isNaN(date.getTime())
        ? `${i + 1}`
        : new Intl.DateTimeFormat('th-TH', { weekday: 'narrow' }).format(date);
      result.push({
        dayLabel,
        isWorkday: item.dayType === 'WORKDAY',
      });
    }
    return result;
  });

  protected readonly leaveMiniBars = computed(() => {
    if (this.leaveError() !== null) {
      return [];
    }
    const list = this.leaveBalances();
    const result: { name: string; percent: number }[] = [];
    const limit = Math.min(list.length, 6);
    for (let i = 0; i < limit; i++) {
      const item = list[i];
      const total = item.carriedOverDays + item.entitledDays;
      let percent = 0;
      if (total > 0) {
        percent = Math.round((item.remainingDays / total) * 100);
      }
      if (percent < 12 && item.remainingDays > 0) {
        percent = 12;
      }
      if (percent > 100) {
        percent = 100;
      }
      result.push({
        name: item.leaveTypeName,
        percent,
      });
    }
    return result;
  });

  protected readonly pendingDotSlots = computed(() => {
    const slots: boolean[] = [];
    const rawCount = Number(this.pendingRequestsKpiText());
    const count = Number.isNaN(rawCount) ? 0 : Math.min(rawCount, 5);
    for (let i = 0; i < 5; i++) {
      slots.push(i < count);
    }
    return slots;
  });

  protected readonly activeBranchName = computed(() => {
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

  protected readonly dialogTitle = computed(() => {
    if (this.dialogAction() === 'APPROVE') {
      return 'ยืนยันการอนุมัติคำขอ';
    }
    return 'ยืนยันการไม่อนุมัติคำขอ';
  });

  protected readonly dialogMessage = computed(() => {
    const target = this.dialogTarget();
    if (!target) {
      return '';
    }
    const typeLabel = mapRequestTypeLabel(target.requestType);
    if (this.dialogAction() === 'APPROVE') {
      return `ต้องการอนุมัติ${typeLabel}ของ ${target.requesterFullName} (${target.requesterEmployeeCode}) ใช่หรือไม่?`;
    }
    return `ต้องการปฏิเสธ${typeLabel}ของ ${target.requesterFullName} (${target.requesterEmployeeCode}) ใช่หรือไม่?`;
  });

  protected readonly dailyKpiCards = computed<DashboardMiniKpiCard[]>(() => {
    const cards: DashboardMiniKpiCard[] = [];

    if (this.canReadAttendance()) {
      cards.push({
        id: 'attendance',
        title: 'การลงเวลาวันนี้',
        period: 'วันนี้ ›',
        value: this.todayCheckInKpiText(),
        subtitle: this.todayShiftSubtitle(),
        route: '/portal/attendance',
        iconType: 'ATTENDANCE',
      });
    }

    if (this.canReadLeaves()) {
      cards.push({
        id: 'leave',
        title: 'วันลาคงเหลือรวม',
        period: 'ปีนี้ ›',
        value: `${this.totalRemainingLeaveDaysText()} วัน`,
        subtitle: this.leaveTypesCountText(),
        route: '/portal/leaves',
        iconType: 'LEAVE',
      });
    }

    if (this.canReadPayslips()) {
      cards.push({
        id: 'payslip',
        title: 'สลิปเงินเดือนล่าสุด',
        period: 'งวดล่าสุด ›',
        value: this.latestPayslipKpiText(),
        subtitle: this.latestPayslipSubtitle(),
        route: '/portal/payslips',
        iconType: 'PAYSLIP',
      });
    }

    cards.push({
      id: 'approval',
      title: this.canApproveWorkflows() ? 'คำขอรออนุมัติ' : 'คำขอที่รอดำเนินการ',
      period: 'ล่าสุด ›',
      value: `${this.pendingRequestsKpiText()} รายการ`,
      subtitle: this.pendingRequestsSubtitle(),
      route: this.canApproveWorkflows() ? '/workflows/inbox' : '/portal/leaves',
      iconType: 'APPROVAL',
    });

    return cards;
  });

  constructor() {
    const clockInterval = setInterval(() => {
      this.currentTimeText.set(this.buildClockText());
    }, 1000);

    this.destroyRef.onDestroy(() => {
      clearInterval(clockInterval);
    });

    effect(() => {
      this.authSessionStore.activeCompanyId();
      this.authSessionStore.activeBranchId();
      this.apiToggleService.isApiEnabled();

      untracked(() => {
        this.loadAllSections();
      });
    });
  }

  protected setActiveTab(tab: 'MY_WORKSPACE' | 'TEAM_ORG' | 'EMPLOYEE_CARE'): void {
    this.activeTab.set(tab);
    if (tab === 'EMPLOYEE_CARE' && this.canReadEmployeeCare()) {
      this.loadEmployeeCare();
    }
  }

  protected toggleQuickMenu(): void {
    this.isQuickMenuOpen.update((open) => !open);
  }

  protected closeQuickMenu(): void {
    this.isQuickMenuOpen.set(false);
  }

  protected onQuickRefresh(): void {
    this.closeQuickMenu();
    this.loadAllSections();
  }

  protected onSelectCareEmployee(employeeId: string): void {
    this.selectedCareEmployeeId.set(employeeId);
    this.loadEmployeeCare(employeeId);
  }

  protected reloadTeamOrgSections(): void {
    if (this.canReadTeamPulse()) {
      this.loadTeamPulse();
    }
    if (this.canReadHrOverview()) {
      this.loadHrOverview();
    }
    if (this.canReadPayrollReadiness()) {
      this.loadPayrollReadiness();
    }

    if (this.activeTab() === 'EMPLOYEE_CARE' && this.canReadEmployeeCare()) {
      this.loadEmployeeCare();
    }
  }

  protected formatThaiDate(dateText: string): string {
    return formatDateOnlyThai(dateText);
  }

  protected loadAllSections(): void {
    this.punchError.set(null);
    this.approvalActionError.set(null);

    if (this.canReadAttendance()) {
      this.loadTodayAttendance();
      this.loadUpcomingRosters();
    }

    if (this.canReadLeaves()) {
      this.loadLeaveBalances();
    }

    if (this.canApproveWorkflows()) {
      this.loadPendingApprovals();
    }

    this.loadMySummary();

    if (this.canReadTeamPulse()) {
      this.loadTeamPulse();
    }

    if (this.canReadHrOverview()) {
      this.loadHrOverview();
    }

    if (this.canReadPayrollReadiness()) {
      this.loadPayrollReadiness();
    }

    if (this.activeTab() === 'EMPLOYEE_CARE' && this.canReadEmployeeCare()) {
      this.loadEmployeeCare();
    }
  }

  protected loadTodayAttendance(): void {
    this.isAttendanceLoading.set(true);
    this.attendanceError.set(null);
    this.attendance.set(null);

    this.dashboardService
      .getMyTodayAttendance()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.isAttendanceLoading.set(false);
          this.attendance.set(data);
        },
        error: (err: unknown) => {
          this.isAttendanceLoading.set(false);
          this.attendance.set(null);
          this.attendanceError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadLeaveBalances(): void {
    this.isLeaveLoading.set(true);
    this.leaveError.set(null);
    this.leaveBalances.set([]);

    this.dashboardService
      .getMyLeaveBalances()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => {
          this.isLeaveLoading.set(false);
          this.leaveBalances.set(items);
        },
        error: (err: unknown) => {
          this.isLeaveLoading.set(false);
          this.leaveBalances.set([]);
          this.leaveError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadUpcomingRosters(): void {
    this.isRosterLoading.set(true);
    this.rosterError.set(null);
    this.upcomingRosters.set([]);

    this.dashboardService
      .getMyUpcomingRosters(7)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => {
          this.isRosterLoading.set(false);
          this.upcomingRosters.set(items);
        },
        error: (err: unknown) => {
          this.isRosterLoading.set(false);
          this.upcomingRosters.set([]);
          this.rosterError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadPendingApprovals(): void {
    this.isApprovalsLoading.set(true);
    this.approvalsError.set(null);
    this.pendingApprovals.set([]);

    this.dashboardService
      .getPendingApprovals()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => {
          this.isApprovalsLoading.set(false);
          this.pendingApprovals.set(items);
        },
        error: (err: unknown) => {
          this.isApprovalsLoading.set(false);
          this.pendingApprovals.set([]);
          this.approvalsError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadMySummary(): void {
    this.isMySummaryLoading.set(true);
    this.mySummaryError.set(null);
    this.mySummary.set(null);

    this.dashboardService
      .getMySummary()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.isMySummaryLoading.set(false);
          this.mySummary.set(data);
        },
        error: (err: unknown) => {
          this.isMySummaryLoading.set(false);
          this.mySummary.set(null);
          this.mySummaryError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadTeamPulse(): void {
    this.isTeamPulseLoading.set(true);
    this.teamPulseError.set(null);
    this.teamPulse.set(null);

    this.dashboardService
      .getTeamPulse()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.isTeamPulseLoading.set(false);
          this.teamPulse.set(data);
        },
        error: (err: unknown) => {
          this.isTeamPulseLoading.set(false);
          this.teamPulse.set(null);
          this.teamPulseError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadHrOverview(): void {
    this.isHrOverviewLoading.set(true);
    this.hrOverviewError.set(null);
    this.hrOverview.set(null);

    this.dashboardService
      .getHrOverview()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.isHrOverviewLoading.set(false);
          this.hrOverview.set(data);
        },
        error: (err: unknown) => {
          this.isHrOverviewLoading.set(false);
          this.hrOverview.set(null);
          this.hrOverviewError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadPayrollReadiness(): void {
    this.isPayrollReadinessLoading.set(true);
    this.payrollReadinessError.set(null);
    this.payrollReadiness.set(null);

    this.dashboardService
      .getPayrollReadiness()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.isPayrollReadinessLoading.set(false);
          this.payrollReadiness.set(data);
        },
        error: (err: unknown) => {
          this.isPayrollReadinessLoading.set(false);
          this.payrollReadiness.set(null);
          this.payrollReadinessError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected loadEmployeeCare(employeeId: string | null = this.selectedCareEmployeeId()): void {
    this.isEmployeeCareLoading.set(true);
    this.employeeCareError.set(null);
    this.employeeCare.set(null);

    this.dashboardService
      .getEmployeeCare(employeeId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.isEmployeeCareLoading.set(false);
          this.employeeCare.set(data);
          if (data.selectedEmployee) {
            this.selectedCareEmployeeId.set(data.selectedEmployee.id);
          }
        },
        error: (err: unknown) => {
          this.isEmployeeCareLoading.set(false);
          this.employeeCare.set(null);
          this.employeeCareError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected async onCheckIn(): Promise<void> {
    if (this.isSubmittingPunch()) {
      return;
    }

    this.isSubmittingPunch.set(true);
    this.punchError.set(null);
    const payload = await this.resolvePunchRequest();

    this.dashboardService
      .checkIn(payload)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmittingPunch.set(false);
          this.loadTodayAttendance();
        },
        error: (err: unknown) => {
          this.isSubmittingPunch.set(false);
          this.punchError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected onCheckOut(): void {
    if (this.isSubmittingPunch()) {
      return;
    }

    this.checkOutPassword.set('');
    this.checkOutDialogError.set(null);
    this.isCheckOutDialogOpen.set(true);
  }

  protected onCancelCheckOutDialog(): void {
    if (this.isSubmittingPunch()) {
      return;
    }
    this.isCheckOutDialogOpen.set(false);
    this.checkOutPassword.set('');
    this.checkOutDialogError.set(null);
  }

  protected async onConfirmCheckOut(): Promise<void> {
    if (this.isSubmittingPunch()) {
      return;
    }

    const password = this.checkOutPassword().trim();
    if (password.length === 0) {
      this.checkOutDialogError.set('กรุณากรอกรหัสผ่านเพื่อยืนยันการลงเวลาออกงาน');
      return;
    }

    this.isSubmittingPunch.set(true);
    this.punchError.set(null);
    this.checkOutDialogError.set(null);

    const basePayload = await this.resolvePunchRequest();
    const payload = {
      ...basePayload,
      password,
    };

    this.dashboardService
      .checkOut(payload)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmittingPunch.set(false);
          this.isCheckOutDialogOpen.set(false);
          this.checkOutPassword.set('');
          this.loadTodayAttendance();
        },
        error: (err: unknown) => {
          this.isSubmittingPunch.set(false);
          this.checkOutDialogError.set(this.formatProblemMessage(err));
        },
      });
  }

  protected onOpenApproveDialog(item: ApprovalRequestDto): void {
    this.dialogTarget.set(item);
    this.dialogAction.set('APPROVE');
    this.dialogComment.set('');
    this.approvalActionError.set(null);
  }

  protected onOpenRejectDialog(item: ApprovalRequestDto): void {
    this.dialogTarget.set(item);
    this.dialogAction.set('REJECT');
    this.dialogComment.set('');
    this.approvalActionError.set(null);
  }

  protected onCloseDialog(): void {
    this.dialogTarget.set(null);
    this.dialogComment.set('');
    this.approvalActionError.set(null);
  }

  protected onConfirmApprovalDecision(): void {
    const target = this.dialogTarget();
    if (!target || this.submittingApprovalId() !== null) {
      return;
    }

    const action = this.dialogAction();
    const trimmedComment = this.dialogComment().trim();
    const commentValue = trimmedComment.length > 0 ? trimmedComment : null;

    this.submittingApprovalId.set(target.id);
    this.approvalActionError.set(null);

    this.dashboardService
      .decideApproval(target.id, { action, comment: commentValue })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.submittingApprovalId.set(null);
          this.dialogTarget.set(null);
          this.dialogComment.set('');
          this.loadPendingApprovals();
        },
        error: (err: unknown) => {
          this.submittingApprovalId.set(null);
          this.approvalActionError.set(this.formatProblemMessage(err));
        },
      });
  }

  private formatProblemMessage(err: unknown): string {
    const problem = extractProblemDetails(err);
    if (problem.detail && problem.detail.trim().length > 0 && problem.detail !== problem.title) {
      return `${problem.title}: ${problem.detail}`;
    }
    return problem.title;
  }

  private resolvePunchRequest(): Promise<CheckInOutRequest> {
    if (typeof navigator === 'undefined' || !navigator.geolocation) {
      return Promise.resolve({ latitude: null, longitude: null, source: 'WEB' });
    }

    return new Promise((resolve) => {
      navigator.geolocation.getCurrentPosition(
        (position) => {
          resolve({
            latitude: Number(position.coords.latitude.toFixed(6)),
            longitude: Number(position.coords.longitude.toFixed(6)),
            source: 'WEB',
          });
        },
        () => {
          resolve({ latitude: null, longitude: null, source: 'WEB' });
        },
        { timeout: 1500, maximumAge: 60000 },
      );
    });
  }

  private buildClockText(): string {
    return new Intl.DateTimeFormat('th-TH', {
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hour12: false,
    }).format(new Date());
  }
}
