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
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin, of } from 'rxjs';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { LOOKUP_PAGE_SIZE } from '../../../../shared/utils/pagination.helper';
import { EmployeesService } from '../../../employees/data-access/employees.service';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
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
import { formatPercentValue, formatThaiDate } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { PerformanceService } from '../../data-access/performance.service';
import {
  EmployeeGoalDto,
  Feedback360RequestDto,
  MeritBonusMatrixDto,
  PerformanceCycleDto,
  PerformanceImprovementPlanDto,
  PerformanceReviewDto,
} from '../../models/performance.models';
import { PerformanceAnalyticsBandComponent } from '../../ui/performance-analytics-band/performance-analytics-band.component';

type PerformanceTab =
  | 'goals'
  | 'analytics'
  | 'reviews'
  | 'cycles'
  | 'feedback360'
  | 'meritMatrix'
  | 'pip';
type DrawerKind =
  | 'goal'
  | 'progress'
  | 'reviewSubmit'
  | 'cycle'
  | 'feedback360Create'
  | 'feedback360Respond'
  | 'meritMatrix'
  | 'pip'
  | null;

@Component({
  selector: 'app-performance-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    DataTableComponent,
    StateContainerComponent,
    StatusIndicatorComponent,
    SlideDrawerComponent,
    FormFieldComponent,
    SelectDropdownComponent,
    PerformanceAnalyticsBandComponent,
  ],
  templateUrl: './performance-page.component.html',
  styleUrl: './performance-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PerformancePageComponent implements OnInit {
  private readonly performanceService = inject(PerformanceService);
  private readonly employeesService = inject(EmployeesService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly activeTab = signal<PerformanceTab>('goals');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly cycles = signal<PerformanceCycleDto[]>([]);
  readonly goals = signal<EmployeeGoalDto[]>([]);
  readonly reviews = signal<PerformanceReviewDto[]>([]);
  readonly feedback360List = signal<Feedback360RequestDto[]>([]);
  readonly meritMatrices = signal<MeritBonusMatrixDto[]>([]);
  readonly pips = signal<PerformanceImprovementPlanDto[]>([]);
  readonly employees = signal<EmployeeListItemDto[]>([]);
  readonly selectedFeedback360 = signal<Feedback360RequestDto | null>(null);

  readonly relationshipOptions: readonly SelectDropdownOption[] = [
    { value: 'PEER', label: 'PEER (เพื่อนร่วมงาน)' },
    { value: 'MANAGER', label: 'MANAGER (หัวหน้า)' },
    { value: 'SUBORDINATE', label: 'SUBORDINATE (ลูกน้อง)' },
  ];

  readonly employeeOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'เลือกพนักงาน' },
    ...this.employees().map((e) => ({
      value: e.id,
      label: `${e.employeeCode} - ${e.firstName} ${e.lastName}`,
    })),
  ]);

  readonly frameworkTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'KPI', label: 'KPI' },
    { value: 'OKR', label: 'OKR' },
  ];

  readonly goalStatusOptions: readonly SelectDropdownOption[] = [
    { value: 'IN_PROGRESS', label: 'IN_PROGRESS' },
    { value: 'COMPLETED', label: 'COMPLETED' },
  ];

  readonly cycleOptions = computed<SelectDropdownOption[]>(() =>
    this.cycles().map((c) => ({ value: c.id, label: `${c.code} - ${c.name}` })),
  );

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly searchQuery = signal('');
  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);

  readonly activeDrawer = signal<DrawerKind>(null);
  readonly selectedGoal = signal<EmployeeGoalDto | null>(null);
  readonly selectedReview = signal<PerformanceReviewDto | null>(null);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('performance.manage'));

  readonly goalForm = this.formBuilder.nonNullable.group({
    cycleId: ['', [Validators.required]],
    employeeId: [''],
    frameworkType: ['KPI', [Validators.required]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    metricUnit: ['%', [Validators.required, Validators.maxLength(40)]],
    targetValue: [100, [Validators.required, Validators.min(1)]],
    currentValue: [0, [Validators.required, Validators.min(0)]],
    weightPercent: [25, [Validators.required, Validators.min(1), Validators.max(100)]],
    dueDate: ['', [Validators.required]],
  });

  readonly progressForm = this.formBuilder.nonNullable.group({
    currentValue: [0, [Validators.required, Validators.min(0)]],
    status: ['IN_PROGRESS', [Validators.required]],
  });

  readonly reviewSubmitForm = this.formBuilder.nonNullable.group({
    overallScore: [4, [Validators.required, Validators.min(1), Validators.max(5)]],
    strengths: [''],
    improvements: [''],
  });

  readonly cycleForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    periodStart: ['', [Validators.required]],
    periodEnd: ['', [Validators.required]],
    selfReviewDueDate: ['', [Validators.required]],
    managerReviewDueDate: ['', [Validators.required]],
  });

  readonly feedback360Form = this.formBuilder.nonNullable.group({
    cycleId: ['', [Validators.required]],
    subjectEmployeeId: ['', [Validators.required]],
    reviewerEmployeeId: ['', [Validators.required]],
    relationship: ['PEER', [Validators.required]],
    dueDate: ['', [Validators.required]],
  });

  readonly feedback360RespondForm = this.formBuilder.nonNullable.group({
    collaborationRating: [4, [Validators.required, Validators.min(1), Validators.max(5)]],
    executionRating: [4, [Validators.required, Validators.min(1), Validators.max(5)]],
    leadershipRating: [4, [Validators.required, Validators.min(1), Validators.max(5)]],
    strengths: ['', [Validators.required, Validators.maxLength(500)]],
    areasForImprovement: ['', [Validators.required, Validators.maxLength(500)]],
  });

  readonly meritMatrixForm = this.formBuilder.nonNullable.group({
    cycleId: ['', [Validators.required]],
    ratingGrade: ['A', [Validators.required, Validators.maxLength(16)]],
    minScore: [4.0, [Validators.required]],
    maxScore: [5.0, [Validators.required]],
    meritIncreasePercent: [6, [Validators.required, Validators.min(0)]],
    bonusMultiplierPercent: [150, [Validators.required, Validators.min(0)]],
    notes: [''],
  });

  readonly pipForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    managerEmployeeId: ['', [Validators.required]],
    cycleId: [''],
    startDate: ['', [Validators.required]],
    endDate: ['', [Validators.required]],
    focusAreas: ['', [Validators.required, Validators.maxLength(500)]],
    successCriteria: ['', [Validators.required, Validators.maxLength(500)]],
  });

  readonly goalColumns: DataTableColumn[] = [
    { key: 'title', label: 'เป้าหมาย KPI / OKR' },
    { key: 'frameworkType', label: 'รูปแบบ' },
    { key: 'cycleName', label: 'รอบประเมิน' },
    { key: 'achievementPercent', label: 'ความสำเร็จ', align: 'right', isNumeric: true },
    { key: 'weightPercent', label: 'น้ำหนัก (%)', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly reviewColumns: DataTableColumn[] = [
    { key: 'employeeName', label: 'ผู้ถูกประเมิน' },
    { key: 'reviewerName', label: 'ผู้ประเมิน' },
    { key: 'reviewType', label: 'ประเภท' },
    { key: 'cycleName', label: 'รอบประเมิน' },
    { key: 'overallScore', label: 'คะแนน', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly cycleColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสรอบ' },
    { key: 'name', label: 'ชื่อรอบประเมิน' },
    { key: 'periodStart', label: 'วันเริ่มต้น', isNumeric: true },
    { key: 'periodEnd', label: 'วันสิ้นสุด', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly feedback360Columns: DataTableColumn[] = [
    { key: 'subjectName', label: 'ผู้ถูกประเมิน' },
    { key: 'reviewerName', label: 'ผู้ประเมิน' },
    { key: 'relationship', label: 'ความสัมพันธ์' },
    { key: 'dueDate', label: 'กำหนดส่ง', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly meritMatrixColumns: DataTableColumn[] = [
    { key: 'ratingGrade', label: 'เกรด' },
    { key: 'cycleName', label: 'รอบประเมิน' },
    { key: 'minScore', label: 'คะแนนต่ำสุด', align: 'right', isNumeric: true },
    { key: 'maxScore', label: 'คะแนนสูงสุด', align: 'right', isNumeric: true },
    { key: 'meritIncreasePercent', label: 'ปรับเงินเดือน (%)', align: 'right', isNumeric: true },
    { key: 'bonusMultiplierPercent', label: 'โบนัส (%)', align: 'right', isNumeric: true },
  ];

  readonly pipColumns: DataTableColumn[] = [
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'managerName', label: 'หัวหน้าผู้ดูแล' },
    { key: 'startDate', label: 'วันเริ่มต้น', isNumeric: true },
    { key: 'endDate', label: 'วันสิ้นสุด', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly goalActions: DataTableAction<EmployeeGoalDto>[] = [
    { key: 'progress', label: 'อัปเดตผล', onClick: (row) => this.handleGoalAction(row) },
  ];
  readonly reviewActions: DataTableAction<PerformanceReviewDto>[] = [
    { key: 'submit', label: 'ส่งผลประเมิน', onClick: (row) => this.handleReviewAction(row) },
  ];
  readonly cycleActions: DataTableAction<PerformanceCycleDto>[] = [
    {
      key: 'activate',
      label: 'เปิดใช้งาน',
      isVisible: (row) => row.status === 'DRAFT',
      onClick: (row) => this.handleCycleAction('activate', row),
    },
    {
      key: 'close',
      label: 'ปิดรอบ',
      isVisible: (row) => row.status === 'ACTIVE',
      onClick: (row) => this.handleCycleAction('close', row),
    },
  ];

  readonly filteredGoals = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.goals();
    }
    return this.goals().filter(
      (g) => g.title.toLowerCase().includes(q) || g.cycleName.toLowerCase().includes(q),
    );
  });

  readonly filteredReviews = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.reviews();
    }
    return this.reviews().filter(
      (r) => r.employeeName.toLowerCase().includes(q) || r.reviewerName.toLowerCase().includes(q),
    );
  });

  readonly filteredCycles = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.cycles();
    }
    return this.cycles().filter(
      (c) => c.code.toLowerCase().includes(q) || c.name.toLowerCase().includes(q),
    );
  });

  readonly feedback360Actions: DataTableAction<Feedback360RequestDto>[] = [
    {
      key: 'respond',
      label: 'ส่งผลประเมิน 360°',
      isVisible: (row) => row.status === 'PENDING',
      onClick: (row) => this.openFeedback360RespondDrawer(row),
    },
  ];

  readonly pipActions: DataTableAction<PerformanceImprovementPlanDto>[] = [
    {
      key: 'pass',
      label: 'ผ่านแผน PIP',
      isVisible: (row) => row.status === 'ACTIVE',
      onClick: (row) => this.completePip(row, true),
    },
    {
      key: 'fail',
      label: 'ไม่ผ่านแผน',
      variant: 'danger',
      isVisible: (row) => row.status === 'ACTIVE',
      onClick: (row) => this.completePip(row, false),
    },
  ];

  readonly activeCount = computed(() => {
    const tab = this.activeTab();
    if (tab === 'goals') return this.goals().length;
    if (tab === 'analytics') return this.goals().length + this.reviews().length;
    if (tab === 'reviews') return this.reviews().length;
    if (tab === 'cycles') return this.cycles().length;
    if (tab === 'feedback360') return this.feedback360List().length;
    if (tab === 'meritMatrix') return this.meritMatrices().length;
    return this.pips().length;
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const manage = this.canManage();
    forkJoin({
      cycles: this.performanceService.getCycles(),
      goals: manage ? this.performanceService.getAllGoals() : this.performanceService.getMyGoals(),
      reviews: this.performanceService.getReviews(!manage),
      feedback360: manage
        ? this.performanceService.getFeedback360()
        : this.performanceService.getMyPendingFeedback360(),
      meritMatrices: manage
        ? this.performanceService.getMeritMatrix()
        : of<MeritBonusMatrixDto[]>([]),
      pips: manage
        ? this.performanceService.getPips()
        : of<PerformanceImprovementPlanDto[]>([]),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.cycles.set(res.cycles);
          this.goals.set(res.goals);
          this.reviews.set(res.reviews);
          this.feedback360List.set(res.feedback360);
          this.meritMatrices.set(res.meritMatrices);
          this.pips.set(res.pips);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลประเมินผลงานได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  selectTab(tab: PerformanceTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.page.set(1);
  }

  openGoalDrawer(): void {
    this.formError.set(null);
    this.goalForm.reset({
      cycleId: this.cycles()[0]?.id ?? '',
      employeeId: '',
      frameworkType: 'KPI',
      title: '',
      metricUnit: '%',
      targetValue: 100,
      currentValue: 0,
      weightPercent: 25,
      dueDate: '',
    });
    if (this.canManage()) {
      this.loadEmployeeLookups();
    }
    this.activeDrawer.set('goal');
  }

  openCycleDrawer(): void {
    this.formError.set(null);
    this.cycleForm.reset({
      code: '',
      name: '',
      periodStart: '',
      periodEnd: '',
      selfReviewDueDate: '',
      managerReviewDueDate: '',
    });
    this.activeDrawer.set('cycle');
  }

  openFeedback360CreateDrawer(): void {
    this.formError.set(null);
    this.feedback360Form.reset({
      cycleId: this.cycles()[0]?.id ?? '',
      subjectEmployeeId: '',
      reviewerEmployeeId: '',
      relationship: 'PEER',
      dueDate: '',
    });
    this.loadEmployeeLookups();
    this.activeDrawer.set('feedback360Create');
  }

  openFeedback360RespondDrawer(req: Feedback360RequestDto): void {
    this.selectedFeedback360.set(req);
    this.formError.set(null);
    this.feedback360RespondForm.reset({
      collaborationRating: 4,
      executionRating: 4,
      leadershipRating: 4,
      strengths: '',
      areasForImprovement: '',
    });
    this.activeDrawer.set('feedback360Respond');
  }

  openMeritMatrixDrawer(): void {
    this.formError.set(null);
    this.meritMatrixForm.reset({
      cycleId: this.cycles()[0]?.id ?? '',
      ratingGrade: 'A',
      minScore: 4.0,
      maxScore: 5.0,
      meritIncreasePercent: 6,
      bonusMultiplierPercent: 150,
      notes: '',
    });
    this.activeDrawer.set('meritMatrix');
  }

  openPipDrawer(): void {
    this.formError.set(null);
    this.pipForm.reset({
      employeeId: '',
      managerEmployeeId: '',
      cycleId: this.cycles()[0]?.id ?? '',
      startDate: '',
      endDate: '',
      focusAreas: '',
      successCriteria: '',
    });
    this.loadEmployeeLookups();
    this.activeDrawer.set('pip');
  }

  submitFeedback360Create(): void {
    if (this.feedback360Form.invalid || this.isSubmitting()) {
      this.feedback360Form.markAllAsTouched();
      return;
    }
    const v = this.feedback360Form.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.performanceService
      .createFeedback360({
        cycleId: v.cycleId,
        subjectEmployeeId: v.subjectEmployeeId,
        reviewerEmployeeId: v.reviewerEmployeeId,
        relationship: v.relationship,
        dueDate: v.dueDate,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('ส่งคำขอประเมิน 360° เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.feedback360Form),
      });
  }

  submitFeedback360Respond(): void {
    const target = this.selectedFeedback360();
    if (!target || this.feedback360RespondForm.invalid || this.isSubmitting()) {
      this.feedback360RespondForm.markAllAsTouched();
      return;
    }
    const v = this.feedback360RespondForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.performanceService
      .respondFeedback360(target.id, {
        collaborationRating: Number(v.collaborationRating),
        executionRating: Number(v.executionRating),
        leadershipRating: Number(v.leadershipRating),
        strengths: v.strengths.trim(),
        areasForImprovement: v.areasForImprovement.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('ส่งผลการประเมิน 360° เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.feedback360RespondForm),
      });
  }

  submitMeritMatrix(): void {
    if (this.meritMatrixForm.invalid || this.isSubmitting()) {
      this.meritMatrixForm.markAllAsTouched();
      return;
    }
    const v = this.meritMatrixForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.performanceService
      .createMeritMatrix({
        cycleId: v.cycleId,
        ratingGrade: v.ratingGrade.trim(),
        minScore: Number(v.minScore),
        maxScore: Number(v.maxScore),
        meritIncreasePercent: Number(v.meritIncreasePercent),
        bonusMultiplierPercent: Number(v.bonusMultiplierPercent),
        notes: v.notes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เพิ่มเกณฑ์ Merit & Bonus Matrix เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.meritMatrixForm),
      });
  }

  submitPip(): void {
    if (this.pipForm.invalid || this.isSubmitting()) {
      this.pipForm.markAllAsTouched();
      return;
    }
    const v = this.pipForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.performanceService
      .createPip({
        employeeId: v.employeeId,
        managerEmployeeId: v.managerEmployeeId,
        cycleId: v.cycleId || null,
        startDate: v.startDate,
        endDate: v.endDate,
        focusAreas: v.focusAreas.trim(),
        successCriteria: v.successCriteria.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เปิดแผนพัฒนาผลงาน (PIP) เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.pipForm),
      });
  }

  completePip(row: PerformanceImprovementPlanDto, isSuccess: boolean): void {
    if (!this.canManage()) return;
    this.performanceService
      .completePip(row.id, {
        isSuccess,
        outcomeNotes: isSuccess ? 'ผ่านเกณฑ์แผนพัฒนา' : 'ไม่ผ่านเกณฑ์ตามกำหนด',
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(isSuccess ? 'ปิดแผน PIP (ผ่านเกณฑ์) แล้ว' : 'ปิดแผน PIP (ไม่ผ่าน) แล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตสถานะ PIP ได้'));
        },
      });
  }

  private loadEmployeeLookups(): void {
    if (this.employees().length > 0) return;
    this.employeesService
      .getEmployees({ page: 1, pageSize: LOOKUP_PAGE_SIZE })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.employees.set(res.items),
      });
  }

  handleGoalAction(row: EmployeeGoalDto): void {
    this.selectedGoal.set(row);
    this.formError.set(null);
    this.progressForm.reset({
      currentValue: row.currentValue,
      status: row.status,
    });
    this.activeDrawer.set('progress');
  }

  handleReviewAction(row: PerformanceReviewDto): void {
    this.selectedReview.set(row);
    this.formError.set(null);
    this.reviewSubmitForm.reset({
      overallScore: row.overallScore ?? 4,
      strengths: row.strengths ?? '',
      improvements: row.improvements ?? '',
    });
    this.activeDrawer.set('reviewSubmit');
  }

  handleCycleAction(actionKey: string, row: PerformanceCycleDto): void {
    if (!this.canManage()) {
      return;
    }
    const status = actionKey === 'activate' ? 'ACTIVE' : 'CLOSED';
    this.performanceService
      .changeCycleStatus(row.id, { status })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set('อัปเดตสถานะรอบประเมินเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถเปลี่ยนสถานะรอบได้'));
        },
      });
  }

  submitGoal(): void {
    if (this.goalForm.invalid) {
      this.goalForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.goalForm.getRawValue();
    this.performanceService
      .createGoal({
        cycleId: raw.cycleId,
        employeeId: this.canManage() && raw.employeeId ? raw.employeeId : null,
        frameworkType: raw.frameworkType,
        title: raw.title.trim(),
        metricUnit: raw.metricUnit.trim(),
        targetValue: Number(raw.targetValue),
        currentValue: Number(raw.currentValue),
        weightPercent: Number(raw.weightPercent),
        dueDate: raw.dueDate,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างเป้าหมาย KPI / OKR เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.goalForm);
        },
      });
  }

  submitProgress(): void {
    const goal = this.selectedGoal();
    if (!goal || this.progressForm.invalid) {
      this.progressForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.progressForm.getRawValue();
    this.performanceService
      .updateGoalProgress(goal.id, {
        currentValue: Number(raw.currentValue),
        status: raw.status,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('อัปเดตความคืบหน้าเป้าหมายเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.progressForm);
        },
      });
  }

  submitReview(): void {
    const review = this.selectedReview();
    if (!review || this.reviewSubmitForm.invalid) {
      this.reviewSubmitForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.reviewSubmitForm.getRawValue();
    this.performanceService
      .submitReview(review.id, {
        overallScore: Number(raw.overallScore),
        strengths: raw.strengths.trim() || null,
        improvements: raw.improvements.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('ส่งแบบประเมินผลงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.reviewSubmitForm);
        },
      });
  }

  submitCycle(): void {
    if (this.cycleForm.invalid) {
      this.cycleForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.cycleForm.getRawValue();
    this.performanceService
      .createCycle({
        code: raw.code.trim(),
        name: raw.name.trim(),
        periodStart: raw.periodStart,
        periodEnd: raw.periodEnd,
        selfReviewDueDate: raw.selfReviewDueDate,
        managerReviewDueDate: raw.managerReviewDueDate,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างรอบประเมินผลงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.cycleForm);
        },
      });
  }

  formatPercent(value: number | null): string {
    return formatPercentValue(value);
  }

  clampPercent(value: number | null): number {
    const n = Number(value ?? 0);
    if (n < 0) return 0;
    if (n > 100) return 100;
    return Math.round(n);
  }

  formatDate(value: string | null): string {
    return formatThaiDate(value);
  }

  getStatusTone(status: string): 'success' | 'warning' | 'danger' | 'info' | 'neutral' {
    switch (status) {
      case 'ACTIVE':
      case 'COMPLETED':
      case 'SUBMITTED':
      case 'ACKNOWLEDGED':
        return 'success';
      case 'IN_PROGRESS':
        return 'info';
      case 'DRAFT':
      case 'PENDING':
        return 'warning';
      case 'CLOSED':
      case 'CANCELLED':
        return 'danger';
      default:
        return 'neutral';
    }
  }

  private handleFormError(err: unknown, form: FormGroup): void {
    if (err instanceof HttpErrorResponse && err.error) {
      applyProblemDetailsErrors(err.error as ProblemDetails, form);
    }
    this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกข้อมูลได้'));
  }
}
