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
import { forkJoin } from 'rxjs';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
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
  PerformanceCycleDto,
  PerformanceReviewDto,
} from '../../models/performance.models';
import { PerformanceAnalyticsBandComponent } from '../../ui/performance-analytics-band/performance-analytics-band.component';

type PerformanceTab = 'goals' | 'analytics' | 'reviews' | 'cycles';
type DrawerKind = 'goal' | 'progress' | 'reviewSubmit' | 'cycle' | null;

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
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly activeTab = signal<PerformanceTab>('goals');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly cycles = signal<PerformanceCycleDto[]>([]);
  readonly goals = signal<EmployeeGoalDto[]>([]);
  readonly reviews = signal<PerformanceReviewDto[]>([]);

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

  readonly activeCount = computed(() => {
    const tab = this.activeTab();
    if (tab === 'goals') {
      return this.goals().length;
    }
    if (tab === 'analytics') {
      return this.goals().length + this.reviews().length;
    }
    if (tab === 'reviews') {
      return this.reviews().length;
    }
    return this.cycles().length;
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      cycles: this.performanceService.getCycles(),
      goals: this.canManage()
        ? this.performanceService.getAllGoals()
        : this.performanceService.getMyGoals(),
      reviews: this.performanceService.getReviews(!this.canManage()),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.cycles.set(res.cycles);
          this.goals.set(res.goals);
          this.reviews.set(res.reviews);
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
      frameworkType: 'KPI',
      title: '',
      metricUnit: '%',
      targetValue: 100,
      currentValue: 0,
      weightPercent: 25,
      dueDate: '',
    });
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
        employeeId: null,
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
