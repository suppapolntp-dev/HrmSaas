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
import { catchError, forkJoin, of } from 'rxjs';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { EXTENDED_LOOKUP_PAGE_SIZE } from '../../../../shared/utils/pagination.helper';
import { ProblemDetails } from '../../../../shared/models/api-response.model';
import { DataTableComponent } from '../../../../shared/ui/data-table/data-table.component';
import { DataTableAction, DataTableColumn } from '../../../../shared/ui/data-table/data-table.models';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { SlideDrawerComponent } from '../../../../shared/ui/slide-drawer/slide-drawer.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import { applyProblemDetailsErrors } from '../../../../shared/utils/form-error.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { EmployeesService } from '../../../employees/data-access/employees.service';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { OrganizationService } from '../../../organization/data-access/organization.service';
import { DepartmentDto } from '../../../organization/models/organization.models';
import { PortalCalendarService } from '../../../portal/data-access/portal-calendar.service';
import { CompanyCalendarEventDto } from '../../../portal/models/portal-calendar.models';
import { formatTimeOnly } from '../../../portal/models/portal-dashboard.models';
import { AttendanceAdminService } from '../../data-access/attendance-admin.service';
import { RosterItemDto, ShiftDefinitionDto } from '../../models/attendance.models';
import {
  DailyMemberInspection,
  DailyShiftTimelineComponent,
} from '../../ui/daily-shift-timeline/daily-shift-timeline.component';
import { DepartmentShiftTimelineComponent } from '../../ui/department-shift-timeline/department-shift-timeline.component';

@Component({
  selector: 'app-shift-patterns-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    DataTableComponent,
    StateContainerComponent,
    StatusIndicatorComponent,
    SlideDrawerComponent,
    FormFieldComponent,
    SelectDropdownComponent,
    DepartmentShiftTimelineComponent,
    DailyShiftTimelineComponent,
  ],
  templateUrl: './shift-patterns-page.component.html',
  styleUrl: './shift-patterns-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ShiftPatternsPageComponent implements OnInit {
  private readonly attendanceAdminService = inject(AttendanceAdminService);
  private readonly organizationService = inject(OrganizationService);
  private readonly employeesService = inject(EmployeesService);
  private readonly portalCalendarService = inject(PortalCalendarService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly canManageRosters = computed(() => this.authSessionStore.hasPermission('attendance.roster.manage'));

  readonly viewMode = signal<'DAILY' | 'TIMELINE' | 'TABLE'>('DAILY');
  readonly selectedDailyDate = signal<string>(this.todayIso());
  readonly inspectingMembers = signal<DailyMemberInspection | null>(null);
  readonly timelineStartDate = signal<string>(this.getCurrentMondayIso());
  readonly timelineDaysCount = 14;

  readonly shifts = signal<ShiftDefinitionDto[]>([]);
  readonly departments = signal<DepartmentDto[]>([]);
  readonly employees = signal<EmployeeListItemDto[]>([]);
  readonly rosters = signal<RosterItemDto[]>([]);
  readonly calendarEvents = signal<CompanyCalendarEventDto[]>([]);
  readonly isLoading = signal(false);

  readonly shiftTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'NORMAL', label: 'NORMAL (กะปกติ)' },
    { value: 'OVERNIGHT', label: 'OVERNIGHT (กะข้ามคืน)' },
    { value: 'FLEXIBLE', label: 'FLEXIBLE (กะยืดหยุ่น)' },
  ];

  readonly dayTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'WORKDAY', label: 'วันทำงาน (WORKDAY)' },
    { value: 'OFFDAY', label: 'วันหยุดประจำสัปดาห์ (OFFDAY)' },
    { value: 'HOLIDAY', label: 'วันหยุดนักขัตฤกษ์ (HOLIDAY)' },
  ];

  readonly assigningDepartmentCount = computed(() => {
    const dept = this.assigningDepartment();
    if (!dept) return 0;
    return this.employees().filter((e) => e.departmentId === dept.id).length;
  });

  readonly shiftOptions = computed<SelectDropdownOption[]>(() =>
    this.shifts().map((s) => ({
      value: s.id,
      label: `${s.code} · ${s.name} (${this.formatWindow(s.startTime, s.endTime)})`,
    })),
  );
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly isAssignDrawerOpen = signal(false);
  readonly assigningDepartment = signal<DepartmentDto | null>(null);
  readonly assignForm = this.formBuilder.nonNullable.group({
    shiftDefinitionId: ['', [Validators.required]],
    dayType: ['WORKDAY', [Validators.required]],
    startDate: [this.getCurrentMondayIso(), [Validators.required]],
    endDate: [this.addDaysIso(this.getCurrentMondayIso(), 4), [Validators.required]],
  });

  readonly searchQuery = signal('');
  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);

  readonly isDrawerOpen = signal(false);
  readonly editingShift = signal<ShiftDefinitionDto | null>(null);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly shiftForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(50)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    shiftType: ['NORMAL', [Validators.required]],
    startTime: ['09:00', [Validators.required]],
    endTime: ['18:00', [Validators.required]],
    isOvernight: [false],
    gracePeriodMinutes: [10, [Validators.required, Validators.min(0)]],
    lateAfterMinutes: [15, [Validators.required, Validators.min(0)]],
    standardWorkMinutes: [480, [Validators.required, Validators.min(60)]],
    breakStart: ['12:00'],
    breakEnd: ['13:00'],
    breakDurationMinutes: [60],
    breakIsPaid: [false],
  });

  readonly columns: readonly DataTableColumn[] = [
    { key: 'code', label: 'รหัสกะ', isMono: true },
    { key: 'name', label: 'ชื่อกะงาน' },
    { key: 'shiftType', label: 'ประเภทกะ' },
    { key: 'startTime', label: 'เวลาเข้า-ออก', isMono: true },
    { key: 'gracePeriodMinutes', label: 'ผ่อนผันสาย (น.)', align: 'right', isNumeric: true },
    { key: 'standardWorkMinutes', label: 'เวลามาตรฐาน (น.)', align: 'right', isNumeric: true },
    { key: 'isOvernight', label: 'กะข้ามคืน' },
  ];

  readonly tableActions: readonly DataTableAction<ShiftDefinitionDto>[] = [
    { key: 'edit', label: 'แก้ไขกะงาน', onClick: (row) => this.openDrawer(row) },
  ];

  readonly filteredShifts = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (q.length === 0) {
      return this.shifts();
    }
    return this.shifts().filter(
      (s) => s.code.toLowerCase().includes(q) || s.name.toLowerCase().includes(q),
    );
  });

  ngOnInit(): void {
    this.loadShifts();
  }

  selectViewMode(mode: 'DAILY' | 'TIMELINE' | 'TABLE'): void {
    this.viewMode.set(mode);
    if (mode !== 'TABLE') {
      this.loadShifts();
    }
  }

  loadShifts(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const start =
      this.viewMode() === 'DAILY'
        ? this.addDaysIso(this.selectedDailyDate(), -3)
        : this.timelineStartDate();
    const end =
      this.viewMode() === 'DAILY'
        ? this.addDaysIso(this.selectedDailyDate(), 3)
        : this.addDaysIso(start, this.timelineDaysCount - 1);

    const rosters$ = this.canManageRosters()
      ? this.attendanceAdminService.getRosters(start, end)
      : of([] as RosterItemDto[]);

    forkJoin({
      shifts: this.attendanceAdminService.getShifts(),
      departments: this.organizationService.getDepartments(),
      employees: this.employeesService.getEmployees({ page: 1, pageSize: EXTENDED_LOOKUP_PAGE_SIZE }),
      rosters: rosters$,
      calendarEvents: this.portalCalendarService
        .getEvents()
        .pipe(catchError(() => of([] as CompanyCalendarEventDto[]))),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.shifts.set(res.shifts);
          this.departments.set(res.departments);
          this.employees.set(res.employees.items);
          this.rosters.set(res.rosters);
          this.calendarEvents.set(res.calendarEvents);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.shifts.set([]);
          this.departments.set([]);
          this.employees.set([]);
          this.rosters.set([]);
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถโหลดรูปแบบกะงานได้'));
          this.isLoading.set(false);
        },
      });
  }

  shiftTimelineWindow(daysDelta: number): void {
    this.timelineStartDate.set(this.addDaysIso(this.timelineStartDate(), daysDelta));
    this.loadShifts();
  }

  resetTimelineToToday(): void {
    this.timelineStartDate.set(this.getCurrentMondayIso());
    this.loadShifts();
  }

  onDailyDateChange(newDate: string): void {
    if (!newDate) return;
    this.selectedDailyDate.set(newDate);
    this.loadShifts();
  }

  openMemberInspection(info: DailyMemberInspection): void {
    this.inspectingMembers.set(info);
  }

  openAssignDepartmentDrawer(dept: DepartmentDto): void {
    if (!this.canManageRosters()) {
      this.formError.set('บัญชีนี้ยังไม่มีสิทธิ์ attendance.roster.manage สำหรับจัดตารางกะ');
      return;
    }
    this.assigningDepartment.set(dept);
    this.formError.set(null);
    const firstShiftId = this.shifts()[0]?.id ?? '';
    this.assignForm.reset({
      shiftDefinitionId: firstShiftId,
      startDate: this.timelineStartDate(),
      endDate: this.addDaysIso(this.timelineStartDate(), 4),
    });
    this.isAssignDrawerOpen.set(true);
  }

  submitAssignDepartment(): void {
    const dept = this.assigningDepartment();
    if (!dept || this.assignForm.invalid) {
      this.assignForm.markAllAsTouched();
      return;
    }

    const deptEmployees = this.employees()
      .filter((e) => e.departmentId === dept.id)
      .map((e) => e.id);
    if (deptEmployees.length === 0) {
      this.formError.set('ยังไม่มีพนักงานในแผนกนี้');
      return;
    }

    const raw = this.assignForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.attendanceAdminService
      .bulkAssignRoster({
        employeeIds: deptEmployees,
        startDate: raw.startDate,
        endDate: raw.endDate,
        shiftDefinitionId: raw.shiftDefinitionId,
        dayType: raw.dayType,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.isSubmitting.set(false);
          this.isAssignDrawerOpen.set(false);
          this.feedbackSuccess.set(`จัดตารางกะแผนก ${dept.name} สำเร็จ (${res.assignedCount} รายการ)`);
          this.loadShifts();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถจัดตารางกะให้แผนกได้'));
        },
      });
  }

  openDrawer(shift: ShiftDefinitionDto | null): void {
    this.editingShift.set(shift);
    this.formError.set(null);
    if (shift) {
      this.shiftForm.controls.code.disable();
      const firstBreak = shift.breakRules[0];
      this.shiftForm.reset({
        code: shift.code,
        name: shift.name,
        shiftType: shift.shiftType,
        startTime: formatTimeOnly(shift.startTime),
        endTime: formatTimeOnly(shift.endTime),
        isOvernight: shift.isOvernight,
        gracePeriodMinutes: shift.gracePeriodMinutes,
        lateAfterMinutes: shift.lateAfterMinutes,
        standardWorkMinutes: shift.standardWorkMinutes,
        breakStart: firstBreak ? formatTimeOnly(firstBreak.breakStart) : '',
        breakEnd: firstBreak ? formatTimeOnly(firstBreak.breakEnd) : '',
        breakDurationMinutes: firstBreak ? firstBreak.durationMinutes : 0,
        breakIsPaid: firstBreak ? firstBreak.isPaid : false,
      });
    } else {
      this.shiftForm.controls.code.enable();
      this.shiftForm.reset({
        code: '',
        name: '',
        shiftType: 'NORMAL',
        startTime: '09:00',
        endTime: '18:00',
        isOvernight: false,
        gracePeriodMinutes: 10,
        lateAfterMinutes: 15,
        standardWorkMinutes: 480,
        breakStart: '12:00',
        breakEnd: '13:00',
        breakDurationMinutes: 60,
        breakIsPaid: false,
      });
    }
    this.isDrawerOpen.set(true);
  }

  submitShift(): void {
    if (this.shiftForm.invalid) {
      this.shiftForm.markAllAsTouched();
      return;
    }

    const raw = this.shiftForm.getRawValue();
    const editing = this.editingShift();
    const extraBreaks = editing ? editing.breakRules.slice(1).map((b) => ({
      breakStart: b.breakStart,
      breakEnd: b.breakEnd,
      durationMinutes: b.durationMinutes,
      isPaid: b.isPaid,
    })) : [];
    const breakRules =
      raw.breakStart && raw.breakEnd && Number(raw.breakDurationMinutes) > 0
        ? [
            {
              breakStart: this.toTimeOnly(raw.breakStart),
              breakEnd: this.toTimeOnly(raw.breakEnd),
              durationMinutes: Number(raw.breakDurationMinutes),
              isPaid: raw.breakIsPaid,
            },
            ...extraBreaks,
          ]
        : extraBreaks;

    this.isSubmitting.set(true);
    this.formError.set(null);

    const req$ = editing
      ? this.attendanceAdminService.updateShift(editing.id, {
          name: raw.name.trim(),
          shiftType: raw.shiftType,
          startTime: this.toTimeOnly(raw.startTime),
          endTime: this.toTimeOnly(raw.endTime),
          isOvernight: raw.isOvernight,
          gracePeriodMinutes: Number(raw.gracePeriodMinutes),
          lateAfterMinutes: Number(raw.lateAfterMinutes),
          standardWorkMinutes: Number(raw.standardWorkMinutes),
          breakRules,
        })
      : this.attendanceAdminService.createShift({
          code: raw.code.trim().toUpperCase(),
          name: raw.name.trim(),
          shiftType: raw.shiftType,
          startTime: this.toTimeOnly(raw.startTime),
          endTime: this.toTimeOnly(raw.endTime),
          isOvernight: raw.isOvernight,
          gracePeriodMinutes: Number(raw.gracePeriodMinutes),
          lateAfterMinutes: Number(raw.lateAfterMinutes),
          standardWorkMinutes: Number(raw.standardWorkMinutes),
          breakRules,
        });

    req$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.isDrawerOpen.set(false);
        this.feedbackSuccess.set(editing ? 'อัปเดตกะงานเรียบร้อยแล้ว' : 'สร้างกะงานใหม่เรียบร้อยแล้ว');
        this.loadShifts();
      },
      error: (err: unknown) => {
        this.isSubmitting.set(false);
        if (err instanceof HttpErrorResponse && err.error && typeof err.error === 'object') {
          const unmapped = applyProblemDetailsErrors(err.error as ProblemDetails, this.shiftForm);
          if (unmapped.length > 0) {
            this.formError.set(unmapped[0]);
            return;
          }
        }
        this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกกะงานได้'));
      },
    });
  }

  formatWindow(start: string, end: string): string {
    return `${formatTimeOnly(start)} - ${formatTimeOnly(end)}`;
  }

  private toTimeOnly(val: string): string {
    return val.length === 5 ? `${val}:00` : val;
  }

  private todayIso(): string {
    return this.toIsoDate(new Date());
  }

  private getCurrentMondayIso(): string {
    const now = new Date();
    const day = now.getDay();
    const diff = day === 0 ? -6 : 1 - day;
    const monday = new Date(now);
    monday.setDate(now.getDate() + diff);
    return this.toIsoDate(monday);
  }

  private addDaysIso(iso: string, days: number): string {
    const [y, m, d] = iso.split('-').map((n) => Number(n));
    const date = new Date(y, (m || 1) - 1, d || 1);
    date.setDate(date.getDate() + days);
    return this.toIsoDate(date);
  }

  private toIsoDate(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
