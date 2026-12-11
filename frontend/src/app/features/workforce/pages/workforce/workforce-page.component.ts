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
import { WorkforceService } from '../../data-access/workforce.service';
import {
  HeadcountBudgetDto,
  InternalJobApplicationDto,
  KeyPositionDto,
  SuccessionCandidateDto,
  TalentNineBoxAssessmentDto,
  WorkforceDepartmentOptionDto,
  WorkforceEmployeeOptionDto,
  WorkforceJobPostingOptionDto,
  WorkforcePositionOptionDto,
} from '../../models/workforce.models';

type WorkforceTab = 'headcount' | 'succession' | 'nine-box' | 'mobility';

export interface NineBoxCellDefinition {
  potentialTier: 'HIGH' | 'MODERATE' | 'LOW';
  performanceTier: 'LOW' | 'MODERATE' | 'HIGH';
  title: string;
  subtitle: string;
  tone: StatusTone;
}

@Component({
  selector: 'app-workforce-page',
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
  templateUrl: './workforce-page.component.html',
  styleUrl: './workforce-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkforcePageComponent implements OnInit {
  private readonly workforceService = inject(WorkforceService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<WorkforceTab>('headcount');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly searchQuery = signal('');
  readonly statusFilter = signal('ALL');
  readonly selectedKeyPositionId = signal<string | null>(null);
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackMessage = signal<string | null>(null);

  readonly budgets = signal<HeadcountBudgetDto[]>([]);
  readonly keyPositions = signal<KeyPositionDto[]>([]);
  readonly successionCandidates = signal<SuccessionCandidateDto[]>([]);
  readonly nineBoxAssessments = signal<TalentNineBoxAssessmentDto[]>([]);
  readonly internalApplications = signal<InternalJobApplicationDto[]>([]);

  readonly departments = signal<WorkforceDepartmentOptionDto[]>([]);
  readonly positions = signal<WorkforcePositionOptionDto[]>([]);
  readonly employees = signal<WorkforceEmployeeOptionDto[]>([]);
  readonly jobPostings = signal<WorkforceJobPostingOptionDto[]>([]);

  readonly isBudgetDrawerOpen = signal(false);
  readonly isKeyPositionDrawerOpen = signal(false);
  readonly isCandidateDrawerOpen = signal(false);
  readonly isNineBoxDrawerOpen = signal(false);
  readonly isApplicationDrawerOpen = signal(false);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly budgetsPage = signal(1);
  readonly keyPositionsPage = signal(1);
  readonly nineBoxPage = signal(1);
  readonly applicationsPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('workforce.manage'));

  readonly departmentDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.departments().map((d) => ({
      value: d.id,
      label: `${d.code} — ${d.name}`,
    })),
  );

  readonly positionDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.positions().map((p) => ({
      value: p.id,
      label: `${p.code} — ${p.title}`,
    })),
  );

  readonly employeeDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.employees().map((e) => ({
      value: e.id,
      label: `${e.employeeCode} — ${e.fullName}`,
    })),
  );

  readonly keyPositionDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.keyPositions().map((k) => ({
      value: k.id,
      label: `${k.code} — ${k.positionTitle}`,
    })),
  );

  readonly jobPostingDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.jobPostings().map((j) => ({
      value: j.id,
      label: `${j.code} — ${j.title} (${j.departmentName})`,
    })),
  );

  readonly criticalityOptions: readonly SelectDropdownOption[] = [
    { value: 'CRITICAL', label: 'วิกฤต (Critical)' },
    { value: 'HIGH', label: 'สูง (High)' },
    { value: 'MEDIUM', label: 'ปานกลาง (Medium)' },
  ];

  readonly vacancyRiskOptions: readonly SelectDropdownOption[] = [
    { value: 'HIGH', label: 'ความเสี่ยงสูง (High)' },
    { value: 'MEDIUM', label: 'ความเสี่ยงปานกลาง (Medium)' },
    { value: 'LOW', label: 'ความเสี่ยงต่ำ (Low)' },
  ];

  readonly readinessOptions: readonly SelectDropdownOption[] = [
    { value: 'READY_NOW', label: 'พร้อมทันที (Ready Now)' },
    { value: 'ONE_TO_TWO_YEARS', label: 'ภายใน 1–2 ปี' },
    { value: 'THREE_PLUS_YEARS', label: 'มากกว่า 3 ปี' },
  ];

  readonly tierOptions: readonly SelectDropdownOption[] = [
    { value: 'HIGH', label: 'สูง (High)' },
    { value: 'MODERATE', label: 'ปานกลาง (Moderate)' },
    { value: 'LOW', label: 'ต่ำ (Low)' },
  ];

  // Row order: Potential HIGH -> MODERATE -> LOW; Column order: Performance LOW -> MODERATE -> HIGH
  readonly nineBoxCells: readonly NineBoxCellDefinition[] = [
    { potentialTier: 'HIGH', performanceTier: 'LOW', title: 'Enigma / Rough Diamond', subtitle: 'ศักยภาพสูง · ผลงานต่ำ', tone: 'warning' },
    { potentialTier: 'HIGH', performanceTier: 'MODERATE', title: 'High Potential', subtitle: 'ศักยภาพสูง · ผลงานกลาง', tone: 'info' },
    { potentialTier: 'HIGH', performanceTier: 'HIGH', title: 'Star', subtitle: 'ศักยภาพสูง · ผลงานสูง', tone: 'success' },
    { potentialTier: 'MODERATE', performanceTier: 'LOW', title: 'Inconsistent Player', subtitle: 'ศักยภาพกลาง · ผลงานต่ำ', tone: 'warning' },
    { potentialTier: 'MODERATE', performanceTier: 'MODERATE', title: 'Core Player', subtitle: 'ศักยภาพกลาง · ผลงานกลาง', tone: 'info' },
    { potentialTier: 'MODERATE', performanceTier: 'HIGH', title: 'High Performer', subtitle: 'ศักยภาพกลาง · ผลงานสูง', tone: 'success' },
    { potentialTier: 'LOW', performanceTier: 'LOW', title: 'Underperformer', subtitle: 'ศักยภาพต่ำ · ผลงานต่ำ', tone: 'danger' },
    { potentialTier: 'LOW', performanceTier: 'MODERATE', title: 'Effective Performer', subtitle: 'ศักยภาพต่ำ · ผลงานกลาง', tone: 'neutral' },
    { potentialTier: 'LOW', performanceTier: 'HIGH', title: 'Trusted Professional', subtitle: 'ศักยภาพต่ำ · ผลงานสูง', tone: 'info' },
  ];

  readonly totalPlannedHeadcount = computed(() => {
    let total = 0;
    for (const b of this.budgets()) {
      total += b.plannedHeadcount;
    }
    return total;
  });

  readonly totalOpenHeadcount = computed(() => {
    let total = 0;
    for (const b of this.budgets()) {
      total += b.openHeadcount;
    }
    return total;
  });

  readonly readyNowCount = computed(
    () => this.successionCandidates().filter((c) => c.readinessLevel === 'READY_NOW').length,
  );

  readonly starTalentCount = computed(
    () =>
      this.nineBoxAssessments().filter(
        (a) => a.performanceTier === 'HIGH' && a.potentialTier === 'HIGH',
      ).length,
  );

  readonly activeApplicationsCount = computed(
    () =>
      this.internalApplications().filter(
        (a) => a.status !== 'REJECTED' && a.status !== 'WITHDRAWN',
      ).length,
  );

  readonly filteredBudgets = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.budgets().filter((b) => {
      if (st !== 'ALL' && b.status !== st) return false;
      if (!q) return true;
      return (
        b.departmentName.toLowerCase().includes(q) ||
        (b.positionTitle ?? '').toLowerCase().includes(q)
      );
    });
  });

  readonly filteredKeyPositions = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.keyPositions().filter((k) => {
      if (st !== 'ALL' && k.vacancyRisk !== st) return false;
      if (!q) return true;
      return (
        k.code.toLowerCase().includes(q) ||
        k.positionTitle.toLowerCase().includes(q) ||
        k.departmentName.toLowerCase().includes(q) ||
        (k.incumbentEmployeeName ?? '').toLowerCase().includes(q)
      );
    });
  });

  readonly activeKeyPosition = computed<KeyPositionDto | null>(() => {
    const list = this.filteredKeyPositions();
    if (list.length === 0) return null;
    const id = this.selectedKeyPositionId();
    return list.find((k) => k.id === id) ?? list[0];
  });

  readonly filteredApplications = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.internalApplications().filter((a) => {
      if (st !== 'ALL' && a.status !== st) return false;
      if (!q) return true;
      return (
        a.jobPostingCode.toLowerCase().includes(q) ||
        a.jobPostingTitle.toLowerCase().includes(q) ||
        a.applicantEmployeeName.toLowerCase().includes(q) ||
        a.departmentName.toLowerCase().includes(q)
      );
    });
  });

  readonly isEmptyCurrentTab = computed(() => {
    const tab = this.activeTab();
    if (tab === 'headcount') {
      return this.budgets().length === 0;
    }
    if (tab === 'succession') {
      return this.keyPositions().length === 0 && this.successionCandidates().length === 0;
    }
    if (tab === 'nine-box') {
      return this.nineBoxAssessments().length === 0;
    }
    return this.internalApplications().length === 0;
  });

  readonly budgetColumns: DataTableColumn[] = [
    { key: 'fiscalYear', label: 'ปีงบประมาณ', isNumeric: true },
    { key: 'departmentName', label: 'แผนก' },
    { key: 'plannedHeadcount', label: 'เป้าหมาย', align: 'right', isNumeric: true },
    { key: 'filledHeadcount', label: 'บรรจุแล้ว', align: 'right', isNumeric: true },
    { key: 'annualPayrollBudget', label: 'งบประมาณ', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly keyPositionColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสตำแหน่ง', isMono: true },
    { key: 'positionTitle', label: 'ตำแหน่งสำคัญ' },
    { key: 'departmentName', label: 'แผนก' },
    { key: 'incumbentEmployeeName', label: 'ผู้ดำรงตำแหน่งปัจจุบัน' },
    { key: 'candidateCount', label: 'ผู้สืบทอด', align: 'right', isNumeric: true },
    { key: 'vacancyRisk', label: 'ความเสี่ยง' },
  ];

  readonly nineBoxColumns: DataTableColumn[] = [
    { key: 'cycleCode', label: 'รอบประเมิน', isMono: true },
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'departmentName', label: 'แผนก' },
    { key: 'performanceScore', label: 'ผลงาน', align: 'right', isNumeric: true },
    { key: 'potentialScore', label: 'ศักยภาพ', align: 'right', isNumeric: true },
    { key: 'boxLabel', label: 'กลุ่ม 9-Box' },
  ];

  readonly applicationColumns: DataTableColumn[] = [
    { key: 'jobPostingCode', label: 'รหัสประกาศ', isMono: true },
    { key: 'jobPostingTitle', label: 'ตำแหน่งที่สมัคร' },
    { key: 'applicantEmployeeName', label: 'ผู้สมัครภายใน' },
    { key: 'appliedAt', label: 'วันที่สมัคร' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly budgetForm = this.formBuilder.group({
    fiscalYear: [2026, [Validators.required, Validators.min(2020), Validators.max(2100)]],
    currency: ['THB', [Validators.required, Validators.maxLength(8)]],
    departmentId: ['', Validators.required],
    positionId: [''],
    plannedHeadcount: [5, [Validators.required, Validators.min(1)]],
    filledHeadcount: [0, [Validators.required, Validators.min(0)]],
    annualPayrollBudget: [3000000, [Validators.required, Validators.min(0)]],
    notes: [''],
  });

  readonly keyPositionForm = this.formBuilder.group({
    code: ['', Validators.required],
    positionId: ['', Validators.required],
    departmentId: ['', Validators.required],
    incumbentEmployeeId: [''],
    criticalityLevel: ['CRITICAL', Validators.required],
    vacancyRisk: ['MEDIUM', Validators.required],
    isActive: [true],
  });

  readonly candidateForm = this.formBuilder.group({
    keyPositionId: ['', Validators.required],
    candidateEmployeeId: ['', Validators.required],
    readinessLevel: ['READY_NOW', Validators.required],
    rankingOrder: [1, [Validators.required, Validators.min(1)]],
    developmentNotes: [''],
  });

  readonly nineBoxForm = this.formBuilder.group({
    cycleCode: ['2026-H2', Validators.required],
    employeeId: ['', Validators.required],
    performanceScore: [4.2, [Validators.required, Validators.min(1), Validators.max(5)]],
    potentialScore: [4.5, [Validators.required, Validators.min(1), Validators.max(5)]],
    performanceTier: ['HIGH', Validators.required],
    potentialTier: ['HIGH', Validators.required],
    assessedByEmployeeId: [''],
    boxLabel: [''],
    notes: [''],
  });

  readonly applicationForm = this.formBuilder.group({
    jobPostingId: ['', Validators.required],
    applicantEmployeeId: ['', Validators.required],
    coverNote: [''],
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      options: this.workforceService.getOptions(),
      budgets: this.workforceService.getHeadcountBudgets(),
      keyPositions: this.workforceService.getKeyPositions(),
      candidates: this.workforceService.getSuccessionCandidates(),
      nineBox: this.workforceService.getNineBoxAssessments(),
      applications: this.workforceService.getInternalJobApplications(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.departments.set(res.options.departments);
          this.positions.set(res.options.positions);
          this.employees.set(res.options.employees);
          this.jobPostings.set(res.options.jobPostings);
          this.budgets.set(res.budgets);
          this.keyPositions.set(res.keyPositions);
          this.successionCandidates.set(res.candidates);
          this.nineBoxAssessments.set(res.nineBox);
          this.internalApplications.set(res.applications);
          this.isLoading.set(false);
        },
        error: (err) => {
          this.budgets.set([]);
          this.keyPositions.set([]);
          this.successionCandidates.set([]);
          this.nineBoxAssessments.set([]);
          this.internalApplications.set([]);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลวางแผนกำลังคนได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  getNineBoxCellItems(
    potentialTier: string,
    performanceTier: string,
  ): TalentNineBoxAssessmentDto[] {
    return this.nineBoxAssessments().filter(
      (item) => item.potentialTier === potentialTier && item.performanceTier === performanceTier,
    );
  }

  getCandidatesForKeyPosition(keyPositionId: string): SuccessionCandidateDto[] {
    return this.successionCandidates().filter((c) => c.keyPositionId === keyPositionId);
  }

  openBudgetDrawer(): void {
    this.formError.set(null);
    this.budgetForm.reset({
      fiscalYear: 2026,
      departmentId: this.departments()[0]?.id ?? '',
      positionId: '',
      plannedHeadcount: 5,
      filledHeadcount: 0,
      annualPayrollBudget: 3000000,
      notes: '',
    });
    this.isBudgetDrawerOpen.set(true);
  }

  submitBudget(): void {
    if (this.budgetForm.invalid) {
      this.budgetForm.markAllAsTouched();
      return;
    }
    const raw = this.budgetForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.workforceService
      .createHeadcountBudget({
        fiscalYear: Number(raw.fiscalYear),
        departmentId: raw.departmentId!,
        positionId: raw.positionId || null,
        plannedHeadcount: Number(raw.plannedHeadcount),
        filledHeadcount: Number(raw.filledHeadcount),
        annualPayrollBudget: Number(raw.annualPayrollBudget),
        currency: raw.currency?.trim() || 'THB',
        notes: raw.notes || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isBudgetDrawerOpen.set(false);
          this.feedbackMessage.set('บันทึกแผนอัตรากำลังคนเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'บันทึกแผนอัตรากำลังคนไม่สำเร็จ'));
        },
      });
  }

  approveBudget(budget: HeadcountBudgetDto): void {
    this.workforceService
      .approveHeadcountBudget(budget.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`อนุมัติแผนอัตรากำลังคน ${budget.departmentName} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอนุมัติแผนอัตรากำลังคนได้'));
        },
      });
  }

  openKeyPositionDrawer(): void {
    this.formError.set(null);
    this.keyPositionForm.reset({
      code: '',
      positionId: this.positions()[0]?.id ?? '',
      departmentId: this.departments()[0]?.id ?? '',
      incumbentEmployeeId: '',
      criticalityLevel: 'CRITICAL',
      vacancyRisk: 'MEDIUM',
    });
    this.isKeyPositionDrawerOpen.set(true);
  }

  submitKeyPosition(): void {
    if (this.keyPositionForm.invalid) {
      this.keyPositionForm.markAllAsTouched();
      return;
    }
    const raw = this.keyPositionForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.workforceService
      .createKeyPosition({
        code: raw.code!,
        positionId: raw.positionId!,
        departmentId: raw.departmentId!,
        incumbentEmployeeId: raw.incumbentEmployeeId || null,
        criticalityLevel: raw.criticalityLevel!,
        vacancyRisk: raw.vacancyRisk!,
        isActive: raw.isActive ?? true,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isKeyPositionDrawerOpen.set(false);
          this.feedbackMessage.set('เพิ่มตำแหน่งสำคัญเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'เพิ่มตำแหน่งสำคัญไม่สำเร็จ'));
        },
      });
  }

  openCandidateDrawer(keyPositionId?: string): void {
    this.formError.set(null);
    this.candidateForm.reset({
      keyPositionId: keyPositionId ?? this.keyPositions()[0]?.id ?? '',
      candidateEmployeeId: this.employees()[0]?.id ?? '',
      readinessLevel: 'READY_NOW',
      rankingOrder: 1,
      developmentNotes: '',
    });
    this.isCandidateDrawerOpen.set(true);
  }

  submitCandidate(): void {
    if (this.candidateForm.invalid) {
      this.candidateForm.markAllAsTouched();
      return;
    }
    const raw = this.candidateForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.workforceService
      .createSuccessionCandidate({
        keyPositionId: raw.keyPositionId!,
        candidateEmployeeId: raw.candidateEmployeeId!,
        readinessLevel: raw.readinessLevel!,
        rankingOrder: Number(raw.rankingOrder),
        developmentNotes: raw.developmentNotes || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isCandidateDrawerOpen.set(false);
          this.feedbackMessage.set('เสนอชื่อผู้สืบทอดตำแหน่งเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'เสนอชื่อผู้สืบทอดไม่สำเร็จ'));
        },
      });
  }

  openNineBoxDrawer(): void {
    this.formError.set(null);
    this.nineBoxForm.reset({
      cycleCode: '2026-H2',
      employeeId: this.employees()[0]?.id ?? '',
      performanceScore: 4.2,
      potentialScore: 4.5,
      performanceTier: 'HIGH',
      potentialTier: 'HIGH',
      assessedByEmployeeId: '',
      boxLabel: '',
      notes: '',
    });
    this.isNineBoxDrawerOpen.set(true);
  }

  submitNineBox(): void {
    if (this.nineBoxForm.invalid) {
      this.nineBoxForm.markAllAsTouched();
      return;
    }
    const raw = this.nineBoxForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.workforceService
      .createNineBoxAssessment({
        cycleCode: raw.cycleCode!,
        employeeId: raw.employeeId!,
        performanceScore: Number(raw.performanceScore),
        potentialScore: Number(raw.potentialScore),
        performanceTier: raw.performanceTier!,
        potentialTier: raw.potentialTier!,
        boxLabel: raw.boxLabel?.trim() || null,
        assessedByEmployeeId: raw.assessedByEmployeeId || null,
        notes: raw.notes || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isNineBoxDrawerOpen.set(false);
          this.feedbackMessage.set('บันทึกผลประเมิน 9-Box เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'บันทึกผลประเมิน 9-Box ไม่สำเร็จ'));
        },
      });
  }

  openApplicationDrawer(): void {
    this.formError.set(null);
    this.applicationForm.reset({
      jobPostingId: this.jobPostings()[0]?.id ?? '',
      applicantEmployeeId: this.employees()[0]?.id ?? '',
      coverNote: '',
    });
    this.isApplicationDrawerOpen.set(true);
  }

  submitApplication(): void {
    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }
    const raw = this.applicationForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.workforceService
      .createInternalJobApplication({
        jobPostingId: raw.jobPostingId!,
        applicantEmployeeId: raw.applicantEmployeeId!,
        coverNote: raw.coverNote || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isApplicationDrawerOpen.set(false);
          this.feedbackMessage.set('ส่งใบสมัครย้ายสายงานภายในเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ส่งใบสมัครภายในไม่สำเร็จ'));
        },
      });
  }

  updateApplicationStatus(app: InternalJobApplicationDto, status: string): void {
    this.workforceService
      .updateInternalJobApplicationStatus(app.id, status)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`อัปเดตสถานะใบสมัครของ ${app.applicantEmployeeName} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตสถานะใบสมัครได้'));
        },
      });
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'APPROVED':
        return 'อนุมัติแล้ว';
      case 'DRAFT':
        return 'ฉบับร่าง';
      case 'LOCKED':
        return 'ปิดงบ';
      case 'READY_NOW':
        return 'พร้อมทันที';
      case 'ONE_TO_TWO_YEARS':
        return '1–2 ปี';
      case 'THREE_PLUS_YEARS':
        return '3+ ปี';
      case 'CRITICAL':
        return 'วิกฤต';
      case 'HIGH':
        return 'สูง';
      case 'MEDIUM':
        return 'ปานกลาง';
      case 'LOW':
        return 'ต่ำ';
      case 'SUBMITTED':
        return 'ยื่นใบสมัครแล้ว';
      case 'SHORTLISTED':
        return 'ผ่านคัดกรอง';
      case 'INTERVIEWING':
        return 'กำลังสัมภาษณ์';
      case 'SELECTED':
        return 'ได้รับคัดเลือก';
      case 'REJECTED':
        return 'ไม่ผ่านคัดเลือก';
      case 'WITHDRAWN':
        return 'ถอนตัว';
      default:
        return status;
    }
  }

  getStatusTone(status: string): StatusTone {
    switch (status) {
      case 'APPROVED':
      case 'READY_NOW':
      case 'SELECTED':
      case 'LOW':
        return 'success';
      case 'SHORTLISTED':
      case 'INTERVIEWING':
      case 'ONE_TO_TWO_YEARS':
        return 'info';
      case 'DRAFT':
      case 'SUBMITTED':
      case 'MEDIUM':
      case 'THREE_PLUS_YEARS':
        return 'warning';
      case 'CRITICAL':
      case 'HIGH':
      case 'REJECTED':
        return 'danger';
      default:
        return 'neutral';
    }
  }

  selectTab(tab: WorkforceTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.statusFilter.set('ALL');
  }

  selectKeyPosition(kp: KeyPositionDto): void {
    this.selectedKeyPositionId.set(kp.id);
  }

  getBudgetFillPercent(b: HeadcountBudgetDto): number {
    if (b.plannedHeadcount <= 0) return 0;
    return Math.min(100, Math.round((b.filledHeadcount / b.plannedHeadcount) * 100));
  }

  formatDate(value: string | null): string {
    return formatThaiDate(value);
  }

  formatCurrency(value: number | null): string {
    return formatCurrencyAmount(value);
  }
}
