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
import { AccessibleBranchDto } from '../../../../core/auth/auth.models';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { ProblemDetails } from '../../../../shared/models/api-response.model';
import { DataTableComponent } from '../../../../shared/ui/data-table/data-table.component';
import { DataTableColumn, DataTableSortEvent } from '../../../../shared/ui/data-table/data-table.models';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { ConfirmDialogComponent } from '../../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import { applyProblemDetailsErrors } from '../../../../shared/utils/form-error.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { SortDirection } from '../../../../shared/utils/pagination.helper';
import { PortalCalendarService } from '../../data-access/portal-calendar.service';
import { CalendarEventModalComponent, CalendarModalRange } from '../../ui/calendar-event-modal/calendar-event-modal.component';
import { CalendarInsightsPanelComponent } from '../../ui/calendar-insights-panel/calendar-insights-panel.component';
import {
  CALENDAR_EVENT_TYPE_OPTIONS,
  CompanyCalendarEventDto,
  CreateCalendarEventRequest,
  UpdateCalendarEventRequest,
  formatCalendarDateRange,
  mapCalendarEventTypeLabel,
  mapCalendarEventTypeTone,
} from '../../models/portal-calendar.models';

export type CalendarViewMode = 'DAY' | 'WEEK' | 'MONTH' | 'LIST';

export interface CalendarDayCell {
  isoDate: string;
  dayNumber: number;
  isCurrentMonth: boolean;
  isToday: boolean;
  events: CompanyCalendarEventDto[];
}

const THAI_MONTHS: readonly string[] = [
  'มกราคม',
  'กุมภาพันธ์',
  'มีนาคม',
  'เมษายน',
  'พฤษภาคม',
  'มิถุนายน',
  'กรกฎาคม',
  'สิงหาคม',
  'กันยายน',
  'ตุลาคม',
  'พฤศจิกายน',
  'ธันวาคม',
];

@Component({
  selector: 'app-calendar-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    DataTableComponent,
    StateContainerComponent,
    StatusIndicatorComponent,
    FormFieldComponent,
    SelectDropdownComponent,
    CalendarInsightsPanelComponent,
    CalendarEventModalComponent,
    ConfirmDialogComponent,
  ],
  templateUrl: './calendar-page.component.html',
  styleUrl: './calendar-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CalendarPageComponent implements OnInit {
  private readonly calendarService = inject(PortalCalendarService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly today = new Date();
  readonly currentYear = this.today.getFullYear();
  readonly currentMonth = this.today.getMonth() + 1;
  readonly todayIso = toIsoDate(this.today);

  readonly canManageCalendar = computed(() =>
    this.authSessionStore.hasPermission('org.calendar.manage'),
  );

  readonly activeCompanyBranches = computed<readonly AccessibleBranchDto[]>(() => {
    const companyId = this.authSessionStore.activeCompanyId();
    const companies = this.authSessionStore.companies();
    for (const company of companies) {
      if (company.companyId === companyId) {
        return company.branches;
      }
    }
    return [];
  });

  readonly eventTypeDropdownOptions: readonly SelectDropdownOption[] = CALENDAR_EVENT_TYPE_OPTIONS.map((o) => ({
    value: o.value,
    label: o.label,
  }));

  readonly branchDropdownOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ทุกสาขา (ทั้งบริษัท)' },
    ...this.activeCompanyBranches().map((b) => ({ value: b.branchId, label: b.name })),
  ]);

  readonly viewMode = signal<CalendarViewMode>('MONTH');
  readonly selectedYear = signal<number>(this.currentYear);
  readonly selectedMonth = signal<number>(this.currentMonth);
  readonly selectedBranchId = signal<string>('');
  readonly selectedEventType = signal<string>('');
  readonly selectedFilterMonth = signal<string>('');
  readonly searchQuery = signal<string>('');
  readonly filterTime = signal<string>('');

  readonly isFilterModalOpen = signal<boolean>(false);
  readonly draftFilterType = signal<string>('');
  readonly draftFilterBranch = signal<string>('');
  readonly draftFilterMonth = signal<string>('');

  readonly filterTypeOptions: readonly SelectDropdownOption[] = [
    { value: '', label: 'ทุกประเภท' },
    ...CALENDAR_EVENT_TYPE_OPTIONS.map((o) => ({ value: o.value, label: o.label })),
  ];

  readonly filterMonthOptions: readonly SelectDropdownOption[] = [
    { value: '', label: 'ทุกเดือน (ทั้งปี)' },
    ...THAI_MONTHS.map((label, index) => ({ value: String(index + 1), label })),
  ];

  readonly activeFilterCount = computed(() => {
    let count = 0;
    if (this.selectedEventType().length > 0) count += 1;
    if (this.selectedBranchId().length > 0) count += 1;
    if (this.selectedFilterMonth().length > 0) count += 1;
    return count;
  });

  readonly events = signal<CompanyCalendarEventDto[]>([]);
  readonly isLoading = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly sortBy = signal<string | null>('eventDate');
  readonly sortDirection = signal<SortDirection | null>('asc');
  readonly page = signal<number>(1);
  readonly pageSize = signal<number>(this.appConfig.defaultPageSize);

  readonly selectedDayIso = signal<string>(this.todayIso);

  readonly isDrawerOpen = signal<boolean>(false);
  readonly editingEvent = signal<CompanyCalendarEventDto | null>(null);
  readonly isSubmitting = signal<boolean>(false);
  readonly formError = signal<string | null>(null);
  readonly confirmDeleteId = signal<string | null>(null);

  readonly eventTypeOptions = CALENDAR_EVENT_TYPE_OPTIONS;
  readonly thaiWeekdays: readonly string[] = ['อา', 'จ', 'อ', 'พ', 'พฤ', 'ศ', 'ส'];
  readonly yearOptions: readonly number[] = [
    this.currentYear - 1,
    this.currentYear,
    this.currentYear + 1,
  ];
  readonly monthOptions = THAI_MONTHS.map((label, index) => ({
    value: index + 1,
    label,
  }));

  readonly columns: readonly DataTableColumn[] = [
    { key: 'eventDate', label: 'วันที่', sortable: true, isMono: true },
    { key: 'title', label: 'รายการ', sortable: true },
    { key: 'eventType', label: 'ประเภท', sortable: true },
    { key: 'branchName', label: 'สาขา' },
    { key: 'isWorkingDay', label: 'สถานะวันทำงาน' },
  ];

  readonly eventForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(30)]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    eventDate: [this.todayIso, [Validators.required]],
    endDate: [this.todayIso, [Validators.required]],
    eventType: ['PUBLIC_HOLIDAY', [Validators.required]],
    branchId: [''],
    isWorkingDay: [false],
    description: ['', [Validators.maxLength(500)]],
  });

  readonly filteredEvents = computed(() => {
    const query = this.searchQuery().trim().toLowerCase();
    const all = this.events();
    if (query.length === 0) {
      return all;
    }

    const matched: CompanyCalendarEventDto[] = [];
    for (const ev of all) {
      const titleMatch = ev.title.toLowerCase().includes(query);
      const codeMatch = ev.code.toLowerCase().includes(query);
      const typeMatch = mapCalendarEventTypeLabel(ev.eventType).toLowerCase().includes(query);
      const branchMatch = (ev.branchName ?? 'ทุกสาขา').toLowerCase().includes(query);
      if (titleMatch || codeMatch || typeMatch || branchMatch) {
        matched.push(ev);
      }
    }
    return matched;
  });

  readonly sortedEvents = computed(() => {
    const list = [...this.filteredEvents()];
    const key = this.sortBy();
    const dir = this.sortDirection();
    if (!key || !dir) {
      return list;
    }

    list.sort((a, b) => {
      let valA = '';
      let valB = '';
      if (key === 'eventDate') {
        valA = a.eventDate;
        valB = b.eventDate;
      } else if (key === 'title') {
        valA = a.title;
        valB = b.title;
      } else if (key === 'eventType') {
        valA = a.eventType;
        valB = b.eventType;
      }
      const cmp = valA.localeCompare(valB, 'th');
      return dir === 'asc' ? cmp : -cmp;
    });
    return list;
  });

  readonly pagedEvents = computed(() => {
    const start = (this.page() - 1) * this.pageSize();
    return this.sortedEvents().slice(start, start + this.pageSize());
  });

  readonly holidayCount = computed(() => {
    let count = 0;
    for (const ev of this.events()) {
      if (!ev.isWorkingDay) {
        count += 1;
      }
    }
    return count;
  });

  readonly selectedMonthLabel = computed(() => {
    const monthIndex = this.selectedMonth() - 1;
    const monthName = THAI_MONTHS[monthIndex] ?? '';
    return `${monthName} ${this.selectedYear() + 543}`;
  });

  readonly calendarCells = computed<CalendarDayCell[]>(() => {
    const year = this.selectedYear();
    const month = this.selectedMonth();
    const firstOfMonth = new Date(year, month - 1, 1);
    const startWeekday = firstOfMonth.getDay();
    const gridStart = new Date(year, month - 1, 1 - startWeekday);
    const allEvents = this.filteredEvents();

    const cells: CalendarDayCell[] = [];
    for (let i = 0; i < 42; i++) {
      const cellDate = new Date(
        gridStart.getFullYear(),
        gridStart.getMonth(),
        gridStart.getDate() + i,
      );
      const isoDate = toIsoDate(cellDate);
      const dayEvents: CompanyCalendarEventDto[] = [];
      for (const ev of allEvents) {
        if (isoDate >= ev.eventDate && isoDate <= ev.endDate) {
          dayEvents.push(ev);
        }
      }

      cells.push({
        isoDate,
        dayNumber: cellDate.getDate(),
        isCurrentMonth: cellDate.getMonth() + 1 === month,
        isToday: isoDate === this.todayIso,
        events: dayEvents,
      });
    }
    return cells;
  });

  readonly selectedDayEvents = computed(() => {
    const targetIso = this.selectedDayIso();
    const matched: CompanyCalendarEventDto[] = [];
    for (const ev of this.filteredEvents()) {
      if (targetIso >= ev.eventDate && targetIso <= ev.endDate) {
        matched.push(ev);
      }
    }
    return matched;
  });

  readonly selectedDayStatusLabel = computed(() => {
    const events = this.selectedDayEvents();
    for (const ev of events) {
      if (!ev.isWorkingDay) {
        return 'วันหยุดราชการ / วันหยุดพิเศษ';
      }
    }
    const parsed = new Date(`${this.selectedDayIso()}T00:00:00`);
    const dayOfWeek = parsed.getDay();
    if (dayOfWeek === 0 || dayOfWeek === 6) {
      return 'วันหยุดประจำสัปดาห์';
    }
    return 'วันทำงานปกติ';
  });

  readonly monthDaySummary = computed(() => {
    const year = this.selectedYear();
    const month = this.selectedMonth();
    const daysInMonth = new Date(year, month, 0).getDate();
    const monthEvents = this.filteredEvents();

    let workingDays = 0;
    let publicHolidays = 0;
    let companyEventDays = 0;
    let weeklyOffDays = 0;

    for (let day = 1; day <= daysInMonth; day++) {
      const dateObj = new Date(year, month - 1, day);
      const iso = toIsoDate(dateObj);
      const dayOfWeek = dateObj.getDay();
      const isWeekend = dayOfWeek === 0 || dayOfWeek === 6;

      let hasHoliday = false;
      let hasCompanyEvent = false;
      for (const ev of monthEvents) {
        if (iso >= ev.eventDate && iso <= ev.endDate) {
          if (!ev.isWorkingDay) {
            hasHoliday = true;
          } else {
            hasCompanyEvent = true;
          }
        }
      }

      if (hasHoliday) {
        publicHolidays += 1;
      } else if (hasCompanyEvent) {
        companyEventDays += 1;
      } else if (isWeekend) {
        weeklyOffDays += 1;
      } else {
        workingDays += 1;
      }
    }

    return {
      totalDays: daysInMonth,
      workingDays,
      publicHolidays,
      companyEventDays,
      weeklyOffDays,
    };
  });

  readonly monthSummaryDonutGradient = computed(() => {
    const s = this.monthDaySummary();
    if (s.totalDays <= 0) {
      return 'conic-gradient(var(--surface-subtle) 0deg 360deg)';
    }

    const slices = [
      { count: s.workingDays, color: 'var(--action-primary-bg)' },
      { count: s.publicHolidays, color: 'var(--status-danger-fg)' },
      { count: s.companyEventDays, color: 'var(--status-info-fg)' },
      { count: s.weeklyOffDays, color: 'var(--status-neutral-fg)' },
    ];

    const parts: string[] = [];
    let currentDeg = 0;
    for (let i = 0; i < slices.length; i++) {
      const item = slices[i];
      if (item.count <= 0) {
        continue;
      }
      const deg = (item.count / s.totalDays) * 360;
      const endDeg = i === slices.length - 1 ? 360 : currentDeg + deg;
      parts.push(`${item.color} ${currentDeg.toFixed(2)}deg ${endDeg.toFixed(2)}deg`);
      currentDeg = endDeg;
    }

    if (parts.length === 0) {
      return 'conic-gradient(var(--surface-subtle) 0deg 360deg)';
    }
    return `conic-gradient(${parts.join(', ')})`;
  });

  readonly upcomingNotifications = computed(() => {
    const all = [...this.events()];
    const upcoming: CompanyCalendarEventDto[] = [];
    for (const ev of all) {
      if (ev.endDate >= this.todayIso) {
        upcoming.push(ev);
      }
    }
    const source = upcoming.length > 0 ? upcoming : all;
    source.sort((a, b) => a.eventDate.localeCompare(b.eventDate));
    return source.slice(0, 5);
  });

  readonly isListEmpty = computed(() => {
    if (this.viewMode() !== 'LIST') {
      return false;
    }
    return this.filteredEvents().length === 0;
  });

  readonly weekCells = computed<CalendarDayCell[]>(() => {
    const base = new Date(`${this.selectedDayIso()}T00:00:00`);
    const weekday = base.getDay();
    const start = new Date(base.getFullYear(), base.getMonth(), base.getDate() - weekday);
    const allEvents = this.filteredEvents();
    const cells: CalendarDayCell[] = [];

    for (let i = 0; i < 7; i++) {
      const d = new Date(start.getFullYear(), start.getMonth(), start.getDate() + i);
      const isoDate = toIsoDate(d);
      const dayEvents: CompanyCalendarEventDto[] = [];
      for (const ev of allEvents) {
        if (isoDate >= ev.eventDate && isoDate <= ev.endDate) {
          dayEvents.push(ev);
        }
      }
      cells.push({
        isoDate,
        dayNumber: d.getDate(),
        isCurrentMonth: d.getMonth() + 1 === this.selectedMonth(),
        isToday: isoDate === this.todayIso,
        events: dayEvents,
      });
    }
    return cells;
  });

  readonly yearMonthSummaries = computed(() => {
    const year = this.selectedYear();
    const allEvents = this.filteredEvents();
    const result: Array<{ month: number; label: string; eventCount: number; holidayCount: number }> = [];

    for (let m = 1; m <= 12; m++) {
      const mStr = String(m).padStart(2, '0');
      const monthPrefix = `${year}-${mStr}`;
      let eventCount = 0;
      let holidayCount = 0;

      for (const ev of allEvents) {
        if (ev.eventDate.startsWith(monthPrefix) || ev.endDate.startsWith(monthPrefix)) {
          eventCount += 1;
          if (!ev.isWorkingDay) {
            holidayCount += 1;
          }
        }
      }

      result.push({
        month: m,
        label: THAI_MONTHS[m - 1] ?? '',
        eventCount,
        holidayCount,
      });
    }
    return result;
  });

  ngOnInit(): void {
    this.loadEvents();
  }

  loadEvents(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const branchId = this.selectedBranchId();
    const eventType = this.selectedEventType();
    const listMonth = this.selectedFilterMonth().length > 0 ? Number(this.selectedFilterMonth()) : null;
    const monthFilter = this.viewMode() === 'MONTH' ? this.selectedMonth() : listMonth;

    this.calendarService
      .getEvents({
        year: this.selectedYear(),
        month: monthFilter,
        branchId: branchId.length > 0 ? branchId : null,
        eventType: eventType.length > 0 ? eventType : null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (rows) => {
          this.events.set(rows);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.events.set([]);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลปฏิทินบริษัทได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  setViewMode(mode: CalendarViewMode): void {
    if (this.viewMode() === mode) {
      return;
    }
    this.viewMode.set(mode);
    this.page.set(1);
    this.loadEvents();
  }

  previousMonth(): void {
    const month = this.selectedMonth();
    if (month === 1) {
      this.selectedYear.set(this.selectedYear() - 1);
      this.selectedMonth.set(12);
    } else {
      this.selectedMonth.set(month - 1);
    }
    this.loadEvents();
  }

  nextMonth(): void {
    const month = this.selectedMonth();
    if (month === 12) {
      this.selectedYear.set(this.selectedYear() + 1);
      this.selectedMonth.set(1);
    } else {
      this.selectedMonth.set(month + 1);
    }
    this.loadEvents();
  }

  goToToday(): void {
    this.selectedYear.set(this.currentYear);
    this.selectedMonth.set(this.currentMonth);
    this.selectedDayIso.set(this.todayIso);
    this.loadEvents();
  }

  onYearChange(event: Event): void {
    const value = Number((event.target as HTMLSelectElement).value);
    if (!Number.isNaN(value)) {
      this.selectedYear.set(value);
      this.page.set(1);
      this.loadEvents();
    }
  }

  onMonthChange(event: Event): void {
    const value = Number((event.target as HTMLSelectElement).value);
    if (!Number.isNaN(value) && value >= 1 && value <= 12) {
      this.selectedMonth.set(value);
      this.loadEvents();
    }
  }

  onBranchChange(event: Event): void {
    this.selectedBranchId.set((event.target as HTMLSelectElement).value);
    this.page.set(1);
    this.loadEvents();
  }

  openFilterModal(): void {
    this.draftFilterType.set(this.selectedEventType());
    this.draftFilterBranch.set(this.selectedBranchId());
    this.draftFilterMonth.set(this.selectedFilterMonth());
    this.isFilterModalOpen.set(true);
  }

  applyFilters(): void {
    this.selectedEventType.set(this.draftFilterType());
    this.selectedBranchId.set(this.draftFilterBranch());
    this.selectedFilterMonth.set(this.draftFilterMonth());
    this.isFilterModalOpen.set(false);
    this.page.set(1);
    this.loadEvents();
  }

  resetFilters(): void {
    this.selectedEventType.set('');
    this.selectedBranchId.set('');
    this.selectedFilterMonth.set('');
    this.draftFilterType.set('');
    this.draftFilterBranch.set('');
    this.draftFilterMonth.set('');
    this.isFilterModalOpen.set(false);
    this.page.set(1);
    this.loadEvents();
  }

  onEventTypeChange(event: Event): void {
    this.selectedEventType.set((event.target as HTMLSelectElement).value);
    this.page.set(1);
    this.loadEvents();
  }

  onSearchInput(event: Event): void {
    this.searchQuery.set((event.target as HTMLInputElement).value);
    this.page.set(1);
  }

  onSortChange(event: DataTableSortEvent): void {
    this.sortBy.set(event.sortBy);
    this.sortDirection.set(event.sortDirection);
  }

  selectDay(isoDate: string): void {
    this.selectedDayIso.set(isoDate);
  }

  onDayCellClick(cell: CalendarDayCell): void {
    this.selectedDayIso.set(cell.isoDate);
    if (!this.canManageCalendar()) {
      return;
    }
    if (cell.events.length > 0) {
      this.openEditDrawer(cell.events[0]);
      return;
    }
    this.openCreateDrawer(cell.isoDate);
  }

  onFilterDateChange(event: Event): void {
    const val = (event.target as HTMLInputElement).value;
    if (!val) {
      return;
    }
    const parts = val.split('-');
    if (parts.length === 3) {
      const y = Number(parts[0]);
      const m = Number(parts[1]);
      if (!Number.isNaN(y) && !Number.isNaN(m)) {
        const yearChanged = y !== this.selectedYear();
        this.selectedYear.set(y);
        this.selectedMonth.set(m);
        this.selectedDayIso.set(val);
        if (yearChanged) {
          this.loadEvents();
        }
      }
    }
  }

  onFilterTimeChange(event: Event): void {
    this.filterTime.set((event.target as HTMLInputElement).value);
  }

  onModalDatePicked(isoDate: string): void {
    this.selectedDayIso.set(isoDate);
    this.eventForm.controls.eventDate.setValue(isoDate);
    if (this.eventForm.controls.endDate.value < isoDate) {
      this.eventForm.controls.endDate.setValue(isoDate);
    }
  }

  onModalRangePicked(range: CalendarModalRange): void {
    this.selectedDayIso.set(range.startDate);
    this.eventForm.controls.eventDate.setValue(range.startDate);
    this.eventForm.controls.endDate.setValue(range.endDate);
  }

  openCreateDrawer(defaultDate?: string): void {
    if (!this.canManageCalendar()) {
      return;
    }
    const targetDate = defaultDate ?? this.selectedDayIso();
    this.editingEvent.set(null);
    this.formError.set(null);
    this.confirmDeleteId.set(null);
    this.eventForm.reset({
      code: '',
      title: '',
      eventDate: targetDate,
      endDate: targetDate,
      eventType: 'PUBLIC_HOLIDAY',
      branchId: '',
      isWorkingDay: false,
      description: '',
    });
    this.eventForm.controls.code.enable();
    this.isDrawerOpen.set(true);
  }

  openEditDrawer(ev: CompanyCalendarEventDto): void {
    if (!this.canManageCalendar()) {
      return;
    }
    this.editingEvent.set(ev);
    this.formError.set(null);
    this.confirmDeleteId.set(null);
    this.eventForm.reset({
      code: ev.code,
      title: ev.title,
      eventDate: ev.eventDate,
      endDate: ev.endDate,
      eventType: ev.eventType,
      branchId: ev.branchId ?? '',
      isWorkingDay: ev.isWorkingDay,
      description: ev.description ?? '',
    });
    this.eventForm.controls.code.disable();
    this.isDrawerOpen.set(true);
  }

  closeDrawer(): void {
    this.isDrawerOpen.set(false);
    this.editingEvent.set(null);
    this.formError.set(null);
    this.confirmDeleteId.set(null);
  }

  submitEvent(): void {
    if (this.eventForm.invalid) {
      this.eventForm.markAllAsTouched();
      return;
    }

    const raw = this.eventForm.getRawValue();
    if (raw.eventDate > raw.endDate) {
      this.formError.set('วันที่เริ่มต้นต้องไม่มากกว่าวันที่สิ้นสุด');
      return;
    }

    this.isSubmitting.set(true);
    this.formError.set(null);

    const editing = this.editingEvent();
    const branchId = raw.branchId.trim().length > 0 ? raw.branchId : null;
    const description = raw.description.trim().length > 0 ? raw.description.trim() : null;

    if (editing) {
      const request: UpdateCalendarEventRequest = {
        branchId,
        title: raw.title.trim(),
        eventDate: raw.eventDate,
        endDate: raw.endDate,
        eventType: raw.eventType,
        isWorkingDay: raw.isWorkingDay,
        description,
      };
      this.calendarService
        .updateEvent(editing.id, request)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            this.isSubmitting.set(false);
            this.closeDrawer();
            this.feedbackSuccess.set('อัปเดตรายการปฏิทินเรียบร้อยแล้ว');
            this.loadEvents();
          },
          error: (err: unknown) => {
            this.handleFormError(err, 'ไม่สามารถอัปเดตรายการปฏิทินได้');
          },
        });
      return;
    }

    const createRequest: CreateCalendarEventRequest = {
      branchId,
      code: raw.code.trim().toUpperCase(),
      title: raw.title.trim(),
      eventDate: raw.eventDate,
      endDate: raw.endDate,
      eventType: raw.eventType,
      isWorkingDay: raw.isWorkingDay,
      description,
    };

    this.calendarService
      .createEvent(createRequest)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.closeDrawer();
          this.feedbackSuccess.set('เพิ่มรายการปฏิทินบริษัทเรียบร้อยแล้ว');
          this.loadEvents();
        },
        error: (err: unknown) => {
          this.handleFormError(err, 'ไม่สามารถเพิ่มรายการปฏิทินได้');
        },
      });
  }

  requestDelete(id: string): void {
    this.confirmDeleteId.set(id);
  }

  cancelDelete(): void {
    this.confirmDeleteId.set(null);
  }

  confirmDelete(id: string): void {
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.calendarService
      .deleteEvent(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.closeDrawer();
          this.feedbackSuccess.set('ลบรายการปฏิทินเรียบร้อยแล้ว');
          this.loadEvents();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.formError.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถลบรายการปฏิทินได้'),
          );
        },
      });
  }

  formatDateRange(startIso: string, endIso: string): string {
    return formatCalendarDateRange(startIso, endIso);
  }

  getTypeLabel(eventType: string): string {
    return mapCalendarEventTypeLabel(eventType);
  }

  getTypeTone(eventType: string) {
    return mapCalendarEventTypeTone(eventType);
  }

  private handleFormError(err: unknown, fallback: string): void {
    this.isSubmitting.set(false);
    if (err instanceof HttpErrorResponse && err.error) {
      applyProblemDetailsErrors(err.error as ProblemDetails, this.eventForm);
    }
    this.formError.set(extractProblemDetailsMessage(err, fallback));
  }
}

function toIsoDate(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}
