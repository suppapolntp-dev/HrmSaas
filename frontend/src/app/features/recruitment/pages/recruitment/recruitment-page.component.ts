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
import { LOOKUP_PAGE_SIZE } from '../../../../shared/utils/pagination.helper';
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
  HeadcountRequisitionDto,
  InterviewScheduleDto,
  JobApplicationDto,
  JobOfferDto,
  JobPostingDto,
  OnboardingTaskDto,
} from '../../models/recruitment.models';

type RecruitmentTab =
  | 'postings'
  | 'applications'
  | 'onboarding'
  | 'requisitions'
  | 'interviews'
  | 'offers';
type DrawerKind =
  | 'posting'
  | 'application'
  | 'stage'
  | 'onboarding'
  | 'requisition'
  | 'interview'
  | 'scorecard'
  | 'offer'
  | null;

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
  readonly requisitions = signal<HeadcountRequisitionDto[]>([]);
  readonly interviews = signal<InterviewScheduleDto[]>([]);
  readonly offers = signal<JobOfferDto[]>([]);
  readonly selectedInterview = signal<InterviewScheduleDto | null>(null);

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

  readonly applicationOptions = computed<SelectDropdownOption[]>(() =>
    this.applications().map((a) => ({
      value: a.id,
      label: `${a.candidateFullName} (${a.jobPostingTitle})`,
    })),
  );

  readonly interviewTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'PHONE_SCREEN', label: 'PHONE_SCREEN' },
    { value: 'TECHNICAL', label: 'TECHNICAL' },
    { value: 'CULTURE_FIT', label: 'CULTURE_FIT' },
    { value: 'FINAL', label: 'FINAL' },
  ];

  readonly recommendationOptions: readonly SelectDropdownOption[] = [
    { value: 'STRONG_HIRE', label: 'STRONG_HIRE' },
    { value: 'HIRE', label: 'HIRE' },
    { value: 'NO_HIRE', label: 'NO_HIRE' },
    { value: 'STRONG_NO_HIRE', label: 'STRONG_NO_HIRE' },
  ];

  readonly employmentTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'FULL_TIME', label: 'พนักงานประจำ (FULL_TIME)' },
    { value: 'CONTRACT', label: 'สัญญาจ้าง (CONTRACT)' },
    { value: 'PART_TIME', label: 'พาร์ทไทม์ (PART_TIME)' },
    { value: 'INTERN', label: 'นักศึกษาฝึกงาน (INTERN)' },
  ];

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
    interviewAt: [''],
    interviewerEmployeeId: [''],
    evaluationScore: [''],
    evaluationNotes: [''],
  });

  readonly onboardingForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    assigneeEmployeeId: [''],
    title: ['', [Validators.required, Validators.maxLength(150)]],
    category: ['IT_SETUP', [Validators.required]],
    dueDate: ['', [Validators.required]],
    notes: [''],
  });

  readonly requisitionForm = this.formBuilder.nonNullable.group({
    departmentId: ['', [Validators.required]],
    positionId: ['', [Validators.required]],
    headcountCount: [1, [Validators.required, Validators.min(1)]],
    employmentType: ['FULL_TIME', [Validators.required]],
    justification: ['', [Validators.required, Validators.maxLength(500)]],
    targetStartDate: ['', [Validators.required]],
    submitImmediately: [true],
  });

  readonly interviewForm = this.formBuilder.nonNullable.group({
    jobApplicationId: ['', [Validators.required]],
    roundNumber: [1, [Validators.required, Validators.min(1)]],
    interviewType: ['TECHNICAL', [Validators.required]],
    scheduledAtLocal: ['', [Validators.required]],
    durationMinutes: [45, [Validators.required, Validators.min(15)]],
    locationOrLink: ['', [Validators.required, Validators.maxLength(300)]],
    interviewerEmployeeId: [''],
    notes: [''],
  });

  readonly scorecardForm = this.formBuilder.nonNullable.group({
    technicalScore: [4, [Validators.required, Validators.min(1), Validators.max(5)]],
    communicationScore: [4, [Validators.required, Validators.min(1), Validators.max(5)]],
    cultureFitScore: [4, [Validators.required, Validators.min(1), Validators.max(5)]],
    overallRecommendation: ['HIRE', [Validators.required]],
    comments: ['', [Validators.required, Validators.maxLength(500)]],
  });

  readonly offerForm = this.formBuilder.nonNullable.group({
    jobApplicationId: ['', [Validators.required]],
    positionId: ['', [Validators.required]],
    offeredBaseSalary: [35000, [Validators.required, Validators.min(1)]],
    currency: ['THB', [Validators.required]],
    proposedStartDate: ['', [Validators.required]],
    expiresAtDate: ['', [Validators.required]],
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

  readonly requisitionColumns: DataTableColumn[] = [
    { key: 'requisitionNumber', label: 'เลขที่ใบขอ' },
    { key: 'positionTitle', label: 'ตำแหน่ง' },
    { key: 'departmentName', label: 'แผนก' },
    { key: 'headcountCount', label: 'อัตรา', align: 'right', isNumeric: true },
    { key: 'targetStartDate', label: 'วันเริ่มงาน', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly interviewColumns: DataTableColumn[] = [
    { key: 'candidateName', label: 'ผู้สมัคร' },
    { key: 'roundNumber', label: 'รอบที่', align: 'right', isNumeric: true },
    { key: 'interviewType', label: 'ประเภท' },
    { key: 'scheduledAtUtc', label: 'วัน-เวลา', isNumeric: true },
    { key: 'locationOrLink', label: 'สถานที่ / ลิงก์' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly offerColumns: DataTableColumn[] = [
    { key: 'offerNumber', label: 'เลขที่ Offer' },
    { key: 'candidateName', label: 'ผู้สมัคร' },
    { key: 'positionTitle', label: 'ตำแหน่ง' },
    { key: 'offeredBaseSalary', label: 'เงินเดือนเสนอ', align: 'right', isNumeric: true },
    { key: 'proposedStartDate', label: 'วันเริ่มงาน', isNumeric: true },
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

  readonly requisitionActions: DataTableAction<HeadcountRequisitionDto>[] = [
    {
      key: 'approve',
      label: 'อนุมัติ',
      isVisible: (row) => row.status === 'PENDING',
      onClick: (row) => this.decideRequisition(row, true),
    },
    {
      key: 'reject',
      label: 'ไม่อนุมัติ',
      variant: 'danger',
      isVisible: (row) => row.status === 'PENDING',
      onClick: (row) => this.decideRequisition(row, false),
    },
  ];

  readonly interviewActions: DataTableAction<InterviewScheduleDto>[] = [
    {
      key: 'scorecard',
      label: 'บันทึก Scorecard',
      onClick: (row) => this.openScorecardDrawer(row),
    },
  ];

  readonly offerActions: DataTableAction<JobOfferDto>[] = [
    {
      key: 'send',
      label: 'ส่ง Offer',
      isVisible: (row) => row.status === 'DRAFT',
      onClick: (row) => this.sendOffer(row),
    },
    {
      key: 'accept',
      label: 'ตอบรับเข้าทำงาน',
      isVisible: (row) => row.status === 'SENT',
      onClick: (row) => this.respondOffer(row, true),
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

  readonly filteredRequisitions = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.requisitions();
    return this.requisitions().filter(
      (item) =>
        item.requisitionNumber.toLowerCase().includes(q) ||
        item.positionTitle.toLowerCase().includes(q) ||
        item.departmentName.toLowerCase().includes(q),
    );
  });

  readonly filteredInterviews = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.interviews();
    return this.interviews().filter(
      (item) =>
        item.candidateName.toLowerCase().includes(q) ||
        item.interviewType.toLowerCase().includes(q) ||
        item.locationOrLink.toLowerCase().includes(q),
    );
  });

  readonly filteredOffers = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.offers();
    return this.offers().filter(
      (item) =>
        item.offerNumber.toLowerCase().includes(q) ||
        item.candidateName.toLowerCase().includes(q) ||
        item.positionTitle.toLowerCase().includes(q),
    );
  });

  readonly activeItemsCount = computed(() => {
    const tab = this.activeTab();
    if (tab === 'postings') return this.postings().length;
    if (tab === 'applications') return this.applications().length;
    if (tab === 'onboarding') return this.onboardingTasks().length;
    if (tab === 'requisitions') return this.requisitions().length;
    if (tab === 'interviews') return this.interviews().length;
    return this.offers().length;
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
      requisitions: this.recruitmentService.getRequisitions(),
      interviews: this.recruitmentService.getInterviews(),
      offers: this.recruitmentService.getOffers(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.postings.set(result.postings);
          this.applications.set(result.applications);
          this.onboardingTasks.set(result.onboarding);
          this.requisitions.set(result.requisitions);
          this.interviews.set(result.interviews);
          this.offers.set(result.offers);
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

  openRequisitionDrawer(): void {
    this.formError.set(null);
    this.requisitionForm.reset({
      departmentId: '',
      positionId: '',
      headcountCount: 1,
      employmentType: 'FULL_TIME',
      justification: '',
      targetStartDate: '',
    });
    this.loadOrganizationLookups();
    this.activeDrawer.set('requisition');
  }

  openInterviewDrawer(): void {
    this.formError.set(null);
    this.interviewForm.reset({
      jobApplicationId: this.applications()[0]?.id ?? '',
      roundNumber: 1,
      interviewType: 'TECHNICAL',
      scheduledAtLocal: '',
      durationMinutes: 45,
      locationOrLink: '',
      notes: '',
    });
    this.activeDrawer.set('interview');
  }

  openScorecardDrawer(interview: InterviewScheduleDto): void {
    this.selectedInterview.set(interview);
    this.formError.set(null);
    this.scorecardForm.reset({
      technicalScore: 4,
      communicationScore: 4,
      cultureFitScore: 4,
      overallRecommendation: 'HIRE',
      comments: '',
    });
    this.activeDrawer.set('scorecard');
  }

  openOfferDrawer(): void {
    this.formError.set(null);
    this.offerForm.reset({
      jobApplicationId: this.applications()[0]?.id ?? '',
      positionId: this.positions()[0]?.id ?? '',
      offeredBaseSalary: 35000,
      currency: 'THB',
      proposedStartDate: '',
      expiresAtDate: '',
    });
    this.loadOrganizationLookups();
    this.activeDrawer.set('offer');
  }

  submitRequisition(): void {
    if (this.requisitionForm.invalid || this.isSubmitting()) {
      this.requisitionForm.markAllAsTouched();
      return;
    }
    const v = this.requisitionForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.recruitmentService
      .createRequisition({
        departmentId: v.departmentId,
        positionId: v.positionId,
        headcountCount: Number(v.headcountCount),
        employmentType: v.employmentType,
        justification: v.justification.trim(),
        targetStartDate: v.targetStartDate,
        submitImmediately: v.submitImmediately,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างใบขออัตรากำลังใหม่เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.requisitionForm),
      });
  }

  decideRequisition(row: HeadcountRequisitionDto, approve: boolean): void {
    if (!this.canManage()) return;
    this.recruitmentService
      .decideRequisition(row.id, { approve, rejectionReason: approve ? null : 'ไม่อนุมัติตามงบประมาณ' })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(approve ? 'อนุมัติใบขออัตรากำลังแล้ว' : 'ปฏิเสธใบขออัตรากำลังแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถดำเนินการได้'));
        },
      });
  }

  submitInterview(): void {
    if (this.interviewForm.invalid || this.isSubmitting()) {
      this.interviewForm.markAllAsTouched();
      return;
    }
    const v = this.interviewForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.recruitmentService
      .scheduleInterview({
        jobApplicationId: v.jobApplicationId,
        roundNumber: Number(v.roundNumber),
        interviewType: v.interviewType,
        scheduledAtUtc: new Date(v.scheduledAtLocal).toISOString(),
        durationMinutes: Number(v.durationMinutes),
        locationOrLink: v.locationOrLink.trim(),
        interviewerEmployeeIds: v.interviewerEmployeeId ? [v.interviewerEmployeeId] : [],
        notes: v.notes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('นัดหมายการสัมภาษณ์เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.interviewForm),
      });
  }

  submitScorecard(): void {
    const target = this.selectedInterview();
    if (!target || this.scorecardForm.invalid || this.isSubmitting()) {
      this.scorecardForm.markAllAsTouched();
      return;
    }
    const v = this.scorecardForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.recruitmentService
      .submitScorecard(target.id, {
        technicalScore: Number(v.technicalScore),
        communicationScore: Number(v.communicationScore),
        cultureFitScore: Number(v.cultureFitScore),
        overallRecommendation: v.overallRecommendation,
        comments: v.comments.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('บันทึกผลการประเมินสัมภาษณ์ (Scorecard) เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.scorecardForm),
      });
  }

  submitOffer(): void {
    if (this.offerForm.invalid || this.isSubmitting()) {
      this.offerForm.markAllAsTouched();
      return;
    }
    const v = this.offerForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.recruitmentService
      .createOffer({
        jobApplicationId: v.jobApplicationId,
        positionId: v.positionId,
        offeredBaseSalary: Number(v.offeredBaseSalary),
        currency: v.currency.trim(),
        proposedStartDate: v.proposedStartDate,
        expiresAtDate: v.expiresAtDate,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างเอกสาร Offer Letter เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.offerForm),
      });
  }

  sendOffer(row: JobOfferDto): void {
    if (!this.canManage()) return;
    this.recruitmentService
      .sendOffer(row.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`ส่ง Offer ${row.offerNumber} ให้ผู้สมัครเรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถส่ง Offer ได้'));
        },
      });
  }

  respondOffer(row: JobOfferDto, accept: boolean): void {
    if (!this.canManage()) return;
    this.recruitmentService
      .respondOffer(row.id, { accept, candidateNotes: accept ? 'ผู้สมัครตอบรับข้อเสนอ' : 'ปฏิเสธข้อเสนอ' })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(accept ? `บันทึกผู้สมัครตอบรับ Offer ${row.offerNumber} แล้ว` : `บันทึกปฏิเสธ Offer ${row.offerNumber} แล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตสถานะ Offer ได้'));
        },
      });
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
        interviewAt: raw.interviewAt ? new Date(raw.interviewAt).toISOString() : app.interviewAt,
        interviewerEmployeeId: raw.interviewerEmployeeId || app.interviewerEmployeeId,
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
        assigneeEmployeeId: raw.assigneeEmployeeId || null,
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
      .getEmployees({ page: 1, pageSize: LOOKUP_PAGE_SIZE })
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
