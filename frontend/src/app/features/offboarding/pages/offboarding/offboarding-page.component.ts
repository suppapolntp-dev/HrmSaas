import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin } from 'rxjs';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { DataTableComponent } from '../../../../shared/ui/data-table/data-table.component';
import { DataTableColumn } from '../../../../shared/ui/data-table/data-table.models';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { SlideDrawerComponent } from '../../../../shared/ui/slide-drawer/slide-drawer.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import {
  StatusIndicatorComponent,
  StatusTone,
} from '../../../../shared/ui/status-indicator/status-indicator.component';
import { formatCurrencyAmount, formatThaiDate } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { OffboardingService } from '../../data-access/offboarding.service';
import {
  OffboardingCaseDto,
  OffboardingEmployeeOptionDto,
  RetirementPolicyDto,
  RetirementScheduleDto,
} from '../../models/offboarding.models';

type OffboardingTab = 'cases' | 'retirement-schedules' | 'retirement-policies';

@Component({
  selector: 'app-offboarding-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    StateContainerComponent,
    DataTableComponent,
    StatusIndicatorComponent,
    SlideDrawerComponent,
    FormFieldComponent,
    SelectDropdownComponent,
  ],
  templateUrl: './offboarding-page.component.html',
  styleUrl: './offboarding-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OffboardingPageComponent implements OnInit {
  private readonly offboardingService = inject(OffboardingService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<OffboardingTab>('cases');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly searchQuery = signal('');
  readonly statusFilter = signal('ALL');
  readonly selectedCaseId = signal<string | null>(null);
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackMessage = signal<string | null>(null);

  readonly cases = signal<OffboardingCaseDto[]>([]);
  readonly retirementPolicies = signal<RetirementPolicyDto[]>([]);
  readonly retirementSchedules = signal<RetirementScheduleDto[]>([]);
  readonly employeeOptions = signal<OffboardingEmployeeOptionDto[]>([]);

  readonly selectedCase = signal<OffboardingCaseDto | null>(null);
  readonly isCaseDrawerOpen = signal(false);
  readonly isPolicyDrawerOpen = signal(false);
  readonly isScheduleDrawerOpen = signal(false);
  readonly isClearanceDrawerOpen = signal(false);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly casesPage = signal(1);
  readonly schedulesPage = signal(1);
  readonly policiesPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('offboarding.manage'));

  readonly employeeDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.employeeOptions().map((e) => ({
      value: e.id,
      label: `${e.employeeCode} — ${e.fullName}`,
    })),
  );

  readonly policyDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.retirementPolicies().map((p) => ({
      value: p.id,
      label: `${p.code} — ${p.name}`,
    })),
  );

  readonly offboardingTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'RESIGNATION', label: 'ลาออก (Resignation)' },
    { value: 'RETIREMENT', label: 'เกษียณอายุ (Retirement)' },
    { value: 'TERMINATION', label: 'เลิกจ้าง (Termination)' },
    { value: 'CONTRACT_END', label: 'สิ้นสุดสัญญา (Contract End)' },
  ];

  readonly activeCasesCount = computed(
    () => this.cases().filter((c) => c.status !== 'COMPLETED' && c.status !== 'CANCELLED').length,
  );
  readonly pendingClearanceCount = computed(() => {
    let total = 0;
    for (const c of this.cases()) {
      total += Math.max(0, c.totalClearanceItems - c.clearedItemsCount);
    }
    return total;
  });
  readonly upcomingRetirementsCount = computed(
    () => this.retirementSchedules().filter((s) => s.status !== 'RETIRED').length,
  );
  readonly activePoliciesCount = computed(
    () => this.retirementPolicies().filter((p) => p.isActive).length,
  );

  readonly filteredCases = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.cases().filter((c) => {
      if (st !== 'ALL' && c.status !== st) return false;
      if (!q) return true;
      return (
        c.caseNumber.toLowerCase().includes(q) ||
        c.employeeName.toLowerCase().includes(q) ||
        c.employeeCode.toLowerCase().includes(q) ||
        c.departmentName.toLowerCase().includes(q)
      );
    });
  });

  readonly activeCase = computed<OffboardingCaseDto | null>(() => {
    const list = this.filteredCases();
    if (list.length === 0) return null;
    const id = this.selectedCaseId();
    return list.find((c) => c.id === id) ?? list[0];
  });

  readonly filteredSchedules = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.retirementSchedules().filter((s) => {
      if (st !== 'ALL' && s.status !== st) return false;
      if (!q) return true;
      return (
        s.employeeName.toLowerCase().includes(q) ||
        s.employeeCode.toLowerCase().includes(q) ||
        s.policyName.toLowerCase().includes(q)
      );
    });
  });

  readonly filteredPolicies = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.retirementPolicies();
    return this.retirementPolicies().filter(
      (p) => p.code.toLowerCase().includes(q) || p.name.toLowerCase().includes(q),
    );
  });

  readonly isEmptyCurrentTab = computed(() => {
    const tab = this.activeTab();
    if (tab === 'cases') {
      return this.cases().length === 0;
    }
    if (tab === 'retirement-schedules') {
      return this.retirementSchedules().length === 0;
    }
    return this.retirementPolicies().length === 0;
  });

  readonly caseColumns: DataTableColumn[] = [
    { key: 'caseNumber', label: 'เลขที่เคส', isMono: true },
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'offboardingType', label: 'ประเภท' },
    { key: 'lastWorkingDate', label: 'วันทำงานสุดท้าย' },
    { key: 'clearedItemsCount', label: 'Clearance', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly scheduleColumns: DataTableColumn[] = [
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'policyName', label: 'นโยบายเกษียณ' },
    { key: 'scheduledRetirementDate', label: 'วันเกษียณ' },
    { key: 'estimatedSeveranceAmount', label: 'ค่าชดเชยประมาณการ', align: 'right', isNumeric: true },
    { key: 'pvdBalanceSnapshot', label: 'กองทุน PVD', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly policyColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัส', isMono: true },
    { key: 'name', label: 'ชื่อนโยบาย' },
    { key: 'retirementAgeYears', label: 'อายุเกษียณ (ปี)', align: 'right', isNumeric: true },
    { key: 'noticeLeadDays', label: 'แจ้งล่วงหน้า (วัน)', align: 'right', isNumeric: true },
    { key: 'pvdSettlementRule', label: 'เงื่อนไข PVD' },
  ];

  readonly caseForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    offboardingType: ['RESIGNATION', [Validators.required]],
    noticeDate: ['', [Validators.required]],
    lastWorkingDate: ['', [Validators.required]],
    effectiveDate: ['', [Validators.required]],
    reason: ['', [Validators.required, Validators.maxLength(500)]],
    exitInterviewNotes: [''],
  });

  readonly policyForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    name: ['', [Validators.required, Validators.maxLength(160)]],
    retirementAgeYears: [60, [Validators.required, Validators.min(45), Validators.max(75)]],
    noticeLeadDays: [180, [Validators.required, Validators.min(0)]],
    severanceEligible: [true],
    pvdSettlementRule: ['จ่ายเงินกองทุน PVD 100% + ค่าชดเชยตามกฎหมาย', [Validators.required]],
    isActive: [true],
  });

  readonly scheduleForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    retirementPolicyId: ['', [Validators.required]],
    scheduledRetirementDate: ['', [Validators.required]],
    pvdBalanceSnapshot: [0, [Validators.min(0)]],
    successorEmployeeId: [''],
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      cases: this.offboardingService.getCases(),
      policies: this.offboardingService.getRetirementPolicies(true),
      schedules: this.offboardingService.getRetirementSchedules(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.cases.set(res.cases);
          this.retirementPolicies.set(res.policies);
          this.retirementSchedules.set(res.schedules);
          const currentSelected = this.selectedCase();
          if (currentSelected) {
            const refreshed = res.cases.find((c) => c.id === currentSelected.id) ?? null;
            this.selectedCase.set(refreshed);
          }
          this.isLoading.set(false);
        },
        error: (err) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลการพ้นสภาพและเกษียณอายุได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  private ensureEmployeeOptionsLoaded(): void {
    if (this.employeeOptions().length > 0) {
      return;
    }
    this.offboardingService
      .getEmployeeOptions()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (list) => this.employeeOptions.set(list),
        error: () => {},
      });
  }

  openCaseDrawer(): void {
    this.ensureEmployeeOptionsLoaded();
    this.formError.set(null);
    const today = new Date().toISOString().slice(0, 10);
    this.caseForm.reset({
      employeeId: '',
      offboardingType: 'RESIGNATION',
      noticeDate: today,
      lastWorkingDate: today,
      effectiveDate: today,
      reason: '',
      exitInterviewNotes: '',
    });
    this.isCaseDrawerOpen.set(true);
  }

  openPolicyDrawer(): void {
    this.formError.set(null);
    this.policyForm.reset({
      code: '',
      name: '',
      retirementAgeYears: 60,
      noticeLeadDays: 180,
      severanceEligible: true,
      pvdSettlementRule: 'จ่ายเงินกองทุน PVD 100% + ค่าชดเชยตามกฎหมาย',
      isActive: true,
    });
    this.isPolicyDrawerOpen.set(true);
  }

  openScheduleDrawer(): void {
    this.ensureEmployeeOptionsLoaded();
    this.formError.set(null);
    const defaultPolicyId = this.retirementPolicies()[0]?.id ?? '';
    this.scheduleForm.reset({
      employeeId: '',
      retirementPolicyId: defaultPolicyId,
      scheduledRetirementDate: '',
      pvdBalanceSnapshot: 0,
      successorEmployeeId: '',
    });
    this.isScheduleDrawerOpen.set(true);
  }

  openClearanceDrawer(offCase: OffboardingCaseDto): void {
    this.selectedCase.set(offCase);
    this.formError.set(null);
    this.isClearanceDrawerOpen.set(true);
  }

  submitCase(): void {
    if (this.caseForm.invalid || this.isSubmitting()) {
      this.caseForm.markAllAsTouched();
      return;
    }

    const raw = this.caseForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.offboardingService
      .createCase({
        employeeId: raw.employeeId,
        offboardingType: raw.offboardingType,
        noticeDate: raw.noticeDate,
        lastWorkingDate: raw.lastWorkingDate,
        effectiveDate: raw.effectiveDate,
        reason: raw.reason.trim(),
        exitInterviewNotes: raw.exitInterviewNotes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSubmitting.set(false);
          this.isCaseDrawerOpen.set(false);
          this.feedbackMessage.set(`เปิดเคสพ้นสภาพ ${created.caseNumber} พร้อมสร้างรายการ Clearance แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถเปิดเคสพ้นสภาพได้'));
        },
      });
  }

  submitPolicy(): void {
    if (this.policyForm.invalid || this.isSubmitting()) {
      this.policyForm.markAllAsTouched();
      return;
    }

    const raw = this.policyForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.offboardingService
      .createRetirementPolicy({
        code: raw.code.trim(),
        name: raw.name.trim(),
        retirementAgeYears: Number(raw.retirementAgeYears),
        noticeLeadDays: Number(raw.noticeLeadDays),
        severanceEligible: raw.severanceEligible,
        pvdSettlementRule: raw.pvdSettlementRule.trim(),
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSubmitting.set(false);
          this.isPolicyDrawerOpen.set(false);
          this.feedbackMessage.set(`บันทึกนโยบายเกษียณ ${created.code} แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถสร้างนโยบายเกษียณได้'));
        },
      });
  }

  submitSchedule(): void {
    if (this.scheduleForm.invalid || this.isSubmitting()) {
      this.scheduleForm.markAllAsTouched();
      return;
    }

    const raw = this.scheduleForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.offboardingService
      .createRetirementSchedule({
        employeeId: raw.employeeId,
        retirementPolicyId: raw.retirementPolicyId,
        scheduledRetirementDate: raw.scheduledRetirementDate,
        pvdBalanceSnapshot: raw.pvdBalanceSnapshot === null || String(raw.pvdBalanceSnapshot).trim() === '' ? null : Number(raw.pvdBalanceSnapshot),
        successorEmployeeId: raw.successorEmployeeId || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isScheduleDrawerOpen.set(false);
          this.feedbackMessage.set('สร้างแผนเกษียณอายุและคำนวณค่าชดเชยประมาณการแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถสร้างแผนเกษียณอายุได้'));
        },
      });
  }

  updateClearance(itemId: string, action: string): void {
    this.formError.set(null);
    this.offboardingService
      .updateClearanceItem(itemId, action)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set('อัปเดตรายการ Clearance แล้ว');
          this.loadData();
        },
        error: (err) => {
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดต Clearance ได้'));
        },
      });
  }

  advanceCase(offCase: OffboardingCaseDto, action: string): void {
    this.formError.set(null);
    this.offboardingService
      .updateCaseStatus(offCase.id, action)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`อัปเดตสถานะเคส ${offCase.caseNumber} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตสถานะเคสได้'));
        },
      });
  }

  advanceSchedule(schedule: RetirementScheduleDto, action: string): void {
    this.offboardingService
      .updateRetirementSchedule(schedule.id, action)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`อัปเดตสถานะแผนเกษียณของ ${schedule.employeeName} แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.feedbackMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตแผนเกษียณได้'));
        },
      });
  }

  selectTab(tab: OffboardingTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.statusFilter.set('ALL');
  }

  selectCase(item: OffboardingCaseDto): void {
    this.selectedCaseId.set(item.id);
    this.selectedCase.set(item);
  }

  getOffboardingTypeLabel(type: string): string {
    return this.offboardingTypeOptions.find((o) => o.value === type)?.label ?? type;
  }

  getClearanceProgressPercent(c: OffboardingCaseDto): number {
    if (c.totalClearanceItems <= 0) return 0;
    return Math.round((c.clearedItemsCount / c.totalClearanceItems) * 100);
  }

  getCaseStepIndex(status: string): number {
    if (status === 'COMPLETED') return 3;
    if (status === 'CLEARANCE_IN_PROGRESS' || status === 'READY_FOR_SETTLEMENT') return 2;
    return 1;
  }

  formatDate(value: string | null): string {
    return value ? formatThaiDate(value) : '-';
  }

  formatCurrency(value: unknown): string {
    return formatCurrencyAmount(Number(value ?? 0));
  }

  getCaseStatusTone(status: string): StatusTone {
    switch (status) {
      case 'COMPLETED':
      case 'RETIRED':
      case 'CLEARED':
      case 'WAIVED':
        return 'success';
      case 'CLEARANCE_IN_PROGRESS':
      case 'READY_FOR_SETTLEMENT':
      case 'IN_TRANSITION':
      case 'NOTIFIED':
        return 'info';
      case 'CANCELLED':
      case 'ISSUE_REPORTED':
        return 'danger';
      default:
        return 'warning';
    }
  }

  getCaseStatusLabel(status: string): string {
    switch (status) {
      case 'INITIATED':
        return 'เริ่มดำเนินการ';
      case 'CLEARANCE_IN_PROGRESS':
        return 'กำลังตรวจรับคืน (Clearance)';
      case 'READY_FOR_SETTLEMENT':
        return 'รอคำนวณยอดปิดบัญชี';
      case 'COMPLETED':
        return 'เสร็จสิ้น';
      case 'CANCELLED':
        return 'ยกเลิก';
      case 'PENDING':
        return 'รอดำเนินการ';
      case 'CLEARED':
        return 'ตรวจรับแล้ว';
      case 'WAIVED':
        return 'ยกเว้น';
      case 'ISSUE_REPORTED':
        return 'พบปัญหา';
      case 'UPCOMING':
        return 'เตรียมเกษียณ';
      case 'NOTIFIED':
        return 'แจ้งเตือนแล้ว';
      case 'IN_TRANSITION':
        return 'กำลังถ่ายโอนงาน';
      case 'RETIRED':
        return 'เกษียณแล้ว';
      default:
        return status;
    }
  }
}
