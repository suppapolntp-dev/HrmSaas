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
import { formatCurrencyAmount, formatThaiDate } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { EmployeesService } from '../../../employees/data-access/employees.service';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { OrganizationService } from '../../../organization/data-access/organization.service';
import { BranchDto, DepartmentDto, PositionDto } from '../../../organization/models/organization.models';
import { RecruitmentService } from '../../data-access/recruitment.service';
import {
  JobApplicationDto,
  JobPostingDto,
  OnboardingTaskDto,
} from '../../models/recruitment.models';

type RecruitmentTab = 'postings' | 'applications' | 'onboarding';
type DrawerKind = 'posting' | 'application' | 'stage' | 'onboarding' | null;

@Component({
  selector: 'app-recruitment-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    DataTableComponent,
    StateContainerComponent,
    StatusIndicatorComponent,
    SlideDrawerComponent,
    FormFieldComponent,
    SelectDropdownComponent,
  ],
  templateUrl: './recruitment-page.component.html',
  styleUrl: './recruitment-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RecruitmentPageComponent implements OnInit {
  private readonly recruitmentService = inject(RecruitmentService);
  private readonly organizationService = inject(OrganizationService);
  private readonly employeesService = inject(EmployeesService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly activeTab = signal<RecruitmentTab>('postings');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly postings = signal<JobPostingDto[]>([]);
  readonly applications = signal<JobApplicationDto[]>([]);
  readonly onboardingTasks = signal<OnboardingTaskDto[]>([]);

  readonly stageOptions: readonly SelectDropdownOption[] = [
    { value: 'APPLIED', label: 'APPLIED' },
    { value: 'SCREENING', label: 'SCREENING' },
    { value: 'INTERVIEW', label: 'INTERVIEW' },
    { value: 'OFFER', label: 'OFFER' },
    { value: 'HIRED', label: 'HIRED' },
    { value: 'REJECTED', label: 'REJECTED' },
  ];

  readonly onboardingCategoryOptions: readonly SelectDropdownOption[] = [
    { value: 'IT_SETUP', label: 'IT_SETUP' },
    { value: 'HR_DOCS', label: 'HR_DOCS' },
    { value: 'ORIENTATION', label: 'ORIENTATION' },
  ];

  readonly departmentOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'เลือกแผนก' },
    ...this.departments().map((d) => ({ value: d.id, label: d.name })),
  ]);

  readonly positionOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'เลือกตำแหน่ง' },
    ...this.positions().map((p) => ({ value: p.id, label: p.title })),
  ]);

  readonly branchOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'เลือกสาขา' },
    ...this.branches().map((b) => ({ value: b.id, label: b.name })),
  ]);

  readonly jobPostingOptions = computed<SelectDropdownOption[]>(() =>
    this.postings().map((p) => ({ value: p.id, label: `${p.code} - ${p.title}` })),
  );

  readonly employeeOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'เลือกพนักงาน' },
    ...this.employees().map((e) => ({
      value: e.id,
      label: `${e.employeeCode} - ${e.firstName} ${e.lastName}`,
    })),
  ]);

  readonly departments = signal<DepartmentDto[]>([]);
  readonly positions = signal<PositionDto[]>([]);
  readonly branches = signal<BranchDto[]>([]);
  readonly employees = signal<EmployeeListItemDto[]>([]);

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly searchQuery = signal('');
  readonly stageFilter = signal('');
  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);

  readonly activeDrawer = signal<DrawerKind>(null);
  readonly selectedApplication = signal<JobApplicationDto | null>(null);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('recruitment.manage'));

  readonly openPostingsCount = computed(() => {
    let count = 0;
    for (const p of this.postings()) {
      if (p.status === 'PUBLISHED') count += 1;
    }
    return count;
  });

  readonly openHeadcountTotal = computed(() => {
    let total = 0;
    for (const p of this.postings()) {
      if (p.status === 'PUBLISHED') total += p.headcount;
    }
    return total;
  });

  readonly pipelineProgressPercent = computed(() => {
    const apps = this.applications();
    if (apps.length === 0) return 0;
    let progressed = 0;
    for (const a of apps) {
      if (a.stage !== 'APPLIED' && a.stage !== 'REJECTED') progressed += 1;
    }
    return Math.round((progressed / apps.length) * 100);
  });

  readonly onboardingCompletionPercent = computed(() => {
    const tasks = this.onboardingTasks();
    if (tasks.length === 0) return 0;
    let done = 0;
    for (const t of tasks) {
      if (t.status === 'COMPLETED') done += 1;
    }
    return Math.round((done / tasks.length) * 100);
  });

  readonly hiredCount = computed(() => this.stageCounts().HIRED);

  readonly activeOnboardingCount = computed(() => {
    let count = 0;
    for (const t of this.onboardingTasks()) {
      if (t.status !== 'COMPLETED') count += 1;
    }
    return count;
  });

  readonly stageCounts = computed(() => {
    const counts = { APPLIED: 0, SCREENING: 0, INTERVIEW: 0, OFFER: 0, HIRED: 0, REJECTED: 0 };
    for (const app of this.applications()) {
      if (app.stage in counts) {
        counts[app.stage as keyof typeof counts] += 1;
      }
    }
    return counts;
  });

  readonly postingForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    title: ['', [Validators.required, Validators.maxLength(150)]],
    departmentId: ['', [Validators.required]],
    positionId: ['', [Validators.required]],
    branchId: ['', [Validators.required]],
    employmentType: ['FULL_TIME', [Validators.required]],
    headcount: [1, [Validators.required, Validators.min(1)]],
    minSalary: [''],
    maxSalary: [''],
    description: ['', [Validators.required]],
    closingDate: [''],
  });

  readonly applicationForm = this.formBuilder.nonNullable.group({
    jobPostingId: ['', [Validators.required]],
    candidateFullName: ['', [Validators.required, Validators.maxLength(150)]],
    email: ['', [Validators.required, Validators.email]],
    phone: ['', [Validators.required, Validators.maxLength(40)]],
    resumeUrl: [''],
    expectedSalary: [''],
  });

  readonly stageForm = this.formBuilder.nonNullable.group({
    stage: ['SCREENING', [Validators.required]],
    evaluationScore: [''],
    evaluationNotes: [''],
  });

  readonly onboardingForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    title: ['', [Validators.required, Validators.maxLength(150)]],
    category: ['IT_SETUP', [Validators.required]],
    dueDate: ['', [Validators.required]],
    notes: [''],
  });

  readonly postingColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสประกาศ' },
    { key: 'title', label: 'ตำแหน่งที่เปิดรับ' },
    { key: 'departmentName', label: 'แผนก' },
    { key: 'branchName', label: 'สาขา' },
    { key: 'headcount', label: 'อัตรา', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly applicationColumns: DataTableColumn[] = [
    { key: 'candidateFullName', label: 'ผู้สมัคร' },
    { key: 'jobPostingTitle', label: 'ตำแหน่งที่สมัคร' },
    { key: 'email', label: 'อีเมล' },
    { key: 'expectedSalary', label: 'เงินเดือนที่คาดหวัง', align: 'right', isNumeric: true },
    { key: 'appliedAt', label: 'วันที่สมัคร', isNumeric: true },
    { key: 'stage', label: 'ขั้นตอน' },
  ];

  readonly onboardingColumns: DataTableColumn[] = [
    { key: 'employeeName', label: 'พนักงานใหม่' },
    { key: 'title', label: 'รายการเตรียมความพร้อม' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'dueDate', label: 'กำหนดเสร็จ', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly postingActions: DataTableAction<JobPostingDto>[] = [
    {
      key: 'publish',
      label: 'เผยแพร่',
      isVisible: (row) => row.status === 'DRAFT',
      onClick: (row) => this.handlePostingAction('publish', row),
    },
    {
      key: 'close',
      label: 'ปิดรับ',
      isVisible: (row) => row.status === 'PUBLISHED',
      onClick: (row) => this.handlePostingAction('close', row),
    },
  ];

  readonly applicationActions: DataTableAction<JobApplicationDto>[] = [
    {
      key: 'stage',
      label: 'อัปเดตขั้นตอน',
      onClick: (row) => this.handleApplicationAction(row),
    },
  ];

  readonly onboardingActions: DataTableAction<OnboardingTaskDto>[] = [
    {
      key: 'complete',
      label: 'ทำเสร็จแล้ว',
      isVisible: (row) => row.status !== 'COMPLETED',
      onClick: (row) => this.handleOnboardingAction(row),
    },
  ];

  readonly filteredPostings = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.postings();
    }
    return this.postings().filter(
      (item) =>
        item.code.toLowerCase().includes(q) ||
        item.title.toLowerCase().includes(q) ||
        item.departmentName.toLowerCase().includes(q),
    );
  });

  readonly filteredApplications = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.applications();
    }
    return this.applications().filter(
      (item) =>
        item.candidateFullName.toLowerCase().includes(q) ||
        item.jobPostingTitle.toLowerCase().includes(q) ||
        item.email.toLowerCase().includes(q),
    );
  });

  readonly filteredOnboarding = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.onboardingTasks();
    }
    return this.onboardingTasks().filter(
      (item) =>
        item.employeeName.toLowerCase().includes(q) ||
        item.title.toLowerCase().includes(q) ||
        item.category.toLowerCase().includes(q),
    );
  });

  readonly activeItemsCount = computed(() => {
    const tab = this.activeTab();
    if (tab === 'postings') {
      return this.postings().length;
    }
    if (tab === 'applications') {
      return this.applications().length;
    }
    return this.onboardingTasks().length;
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      postings: this.recruitmentService.getPostings(),
      applications: this.recruitmentService.getApplications(),
      onboarding: this.recruitmentService.getOnboardingTasks(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.postings.set(result.postings);
          this.applications.set(result.applications);
          this.onboardingTasks.set(result.onboarding);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลสรรหาบุคลากรได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  selectTab(tab: RecruitmentTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.page.set(1);
  }

  openPostingDrawer(): void {
    this.formError.set(null);
    this.postingForm.reset({
      code: '',
      title: '',
      departmentId: '',
      positionId: '',
      branchId: '',
      employmentType: 'FULL_TIME',
      headcount: 1,
      minSalary: '',
      maxSalary: '',
      description: '',
      closingDate: '',
    });
    this.loadOrganizationLookups();
    this.activeDrawer.set('posting');
  }

  openApplicationDrawer(): void {
    this.formError.set(null);
    this.applicationForm.reset({
      jobPostingId: this.postings()[0]?.id ?? '',
      candidateFullName: '',
      email: '',
      phone: '',
      resumeUrl: '',
      expectedSalary: '',
    });
    this.activeDrawer.set('application');
  }

  openOnboardingDrawer(): void {
    this.formError.set(null);
    this.onboardingForm.reset({
      employeeId: '',
      title: '',
      category: 'IT_SETUP',
      dueDate: '',
      notes: '',
    });
    this.loadEmployeeLookups();
    this.activeDrawer.set('onboarding');
  }

  handlePostingAction(actionKey: string, row: JobPostingDto): void {
    if (!this.canManage()) {
      return;
    }
    const call =
      actionKey === 'publish'
        ? this.recruitmentService.publishPosting(row.id)
        : this.recruitmentService.closePosting(row.id);

    call.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.feedbackSuccess.set('อัปเดตสถานะประกาศรับสมัครงานเรียบร้อยแล้ว');
        this.loadData();
      },
      error: (err: unknown) => {
        this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตประกาศงานได้'));
      },
    });
  }

  handleApplicationAction(row: JobApplicationDto): void {
    if (!this.canManage()) {
      return;
    }
    this.selectedApplication.set(row);
    this.formError.set(null);
    this.stageForm.reset({
      stage: row.stage,
      evaluationScore: row.evaluationScore !== null ? String(row.evaluationScore) : '',
      evaluationNotes: row.evaluationNotes ?? '',
    });
    this.activeDrawer.set('stage');
  }

  handleOnboardingAction(row: OnboardingTaskDto): void {
    if (!this.canManage()) {
      return;
    }
    this.recruitmentService
      .updateOnboardingTaskStatus(row.id, { status: 'COMPLETED', notes: row.notes })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set('บันทึกความคืบหน้า Onboarding เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตงานได้'));
        },
      });
  }

  submitPosting(): void {
    if (this.postingForm.invalid) {
      this.postingForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.postingForm.getRawValue();
    this.recruitmentService
      .createPosting({
        code: raw.code.trim(),
        title: raw.title.trim(),
        departmentId: raw.departmentId,
        positionId: raw.positionId,
        branchId: raw.branchId,
        employmentType: raw.employmentType,
        headcount: Number(raw.headcount),
        minSalary: raw.minSalary ? Number(raw.minSalary) : null,
        maxSalary: raw.maxSalary ? Number(raw.maxSalary) : null,
        description: raw.description.trim(),
        closingDate: raw.closingDate || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างประกาศรับสมัครงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.postingForm);
        },
      });
  }

  submitApplication(): void {
    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.applicationForm.getRawValue();
    this.recruitmentService
      .createApplication({
        jobPostingId: raw.jobPostingId,
        candidateFullName: raw.candidateFullName.trim(),
        email: raw.email.trim(),
        phone: raw.phone.trim(),
        resumeUrl: raw.resumeUrl.trim() || null,
        expectedSalary: raw.expectedSalary ? Number(raw.expectedSalary) : null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เพิ่มข้อมูลผู้สมัครงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.applicationForm);
        },
      });
  }

  submitStageUpdate(): void {
    const app = this.selectedApplication();
    if (!app || this.stageForm.invalid) {
      this.stageForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.stageForm.getRawValue();
    this.recruitmentService
      .updateApplicationStage(app.id, {
        stage: raw.stage,
        interviewAt: app.interviewAt,
        interviewerEmployeeId: app.interviewerEmployeeId,
        evaluationScore: raw.evaluationScore ? Number(raw.evaluationScore) : null,
        evaluationNotes: raw.evaluationNotes.trim() || null,
        hiredEmployeeId: app.hiredEmployeeId,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('อัปเดตขั้นตอนผู้สมัครเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.stageForm);
        },
      });
  }

  submitOnboarding(): void {
    if (this.onboardingForm.invalid) {
      this.onboardingForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.onboardingForm.getRawValue();
    this.recruitmentService
      .createOnboardingTask({
        employeeId: raw.employeeId,
        assigneeEmployeeId: null,
        title: raw.title.trim(),
        category: raw.category,
        dueDate: raw.dueDate,
        notes: raw.notes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เพิ่มงาน Onboarding เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.onboardingForm);
        },
      });
  }

  formatDate(value: string | null): string {
    return formatThaiDate(value);
  }

  formatSalary(value: number | null): string {
    return formatCurrencyAmount(value);
  }

  getInitials(name: string): string {
    const parts = name.trim().split(/\s+/);
    if (parts.length === 0 || !parts[0]) return '?';
    if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
    return `${parts[0].charAt(0)}${parts[1].charAt(0)}`.toUpperCase();
  }

  getStatusTone(status: string): 'success' | 'warning' | 'danger' | 'info' | 'neutral' {
    switch (status) {
      case 'PUBLISHED':
      case 'HIRED':
      case 'COMPLETED':
        return 'success';
      case 'INTERVIEW':
      case 'OFFER':
      case 'IN_PROGRESS':
        return 'info';
      case 'SCREENING':
      case 'APPLIED':
      case 'PENDING':
        return 'warning';
      case 'REJECTED':
      case 'CLOSED':
        return 'danger';
      default:
        return 'neutral';
    }
  }

  private loadOrganizationLookups(): void {
    if (this.departments().length > 0 && this.positions().length > 0 && this.branches().length > 0) {
      return;
    }
    forkJoin({
      departments: this.organizationService.getDepartments(),
      positions: this.organizationService.getPositions(),
      branches: this.organizationService.getBranches(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.departments.set(res.departments);
          this.positions.set(res.positions);
          this.branches.set(res.branches);
        },
      });
  }

  private loadEmployeeLookups(): void {
    if (this.employees().length > 0) {
      return;
    }
    this.employeesService
      .getEmployees({ page: 1, pageSize: 100 })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.employees.set(res.items),
      });
  }

  private handleFormError(err: unknown, form: FormGroup): void {
    if (err instanceof HttpErrorResponse && err.error) {
      applyProblemDetailsErrors(err.error as ProblemDetails, form);
    }
    this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกข้อมูลได้'));
  }
}
