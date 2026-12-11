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
import { formatCurrencyAmount, formatPercentValue, formatThaiDate } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { OrganizationService } from '../../../organization/data-access/organization.service';
import { DepartmentDto } from '../../../organization/models/organization.models';
import { LearningService } from '../../data-access/learning.service';
import {
  CourseEnrollmentDto,
  EmployeeSkillDto,
  LearningCourseDto,
  SkillDefinitionDto,
  TrainingBudgetDto,
  TrainingComplianceReportDto,
} from '../../models/learning.models';

type LearningTab = 'courses' | 'enrollments' | 'skills' | 'budgets' | 'compliance';
type DrawerKind = 'course' | 'skill' | 'progress' | 'budget' | 'compliance' | null;

@Component({
  selector: 'app-learning-page',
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
  templateUrl: './learning-page.component.html',
  styleUrl: './learning-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LearningPageComponent implements OnInit {
  private readonly learningService = inject(LearningService);
  private readonly organizationService = inject(OrganizationService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly activeTab = signal<LearningTab>('courses');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly courseCategoryOptions: readonly SelectDropdownOption[] = [
    { value: 'TECHNICAL', label: 'TECHNICAL' },
    { value: 'COMPLIANCE', label: 'COMPLIANCE' },
    { value: 'LEADERSHIP', label: 'LEADERSHIP' },
  ];
  readonly courses = signal<LearningCourseDto[]>([]);
  readonly enrollments = signal<CourseEnrollmentDto[]>([]);
  readonly skills = signal<SkillDefinitionDto[]>([]);
  readonly employeeSkills = signal<EmployeeSkillDto[]>([]);
  readonly budgets = signal<TrainingBudgetDto[]>([]);
  readonly complianceReports = signal<TrainingComplianceReportDto[]>([]);
  readonly departments = signal<DepartmentDto[]>([]);

  readonly skillOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ไม่ระบุทักษะ' },
    ...this.skills().map((s) => ({ value: s.id, label: `${s.code} · ${s.name}` })),
  ]);

  readonly departmentOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'งบกลางทั้งองค์กร' },
    ...this.departments().map((d) => ({ value: d.id, label: d.name })),
  ]);

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly searchQuery = signal('');
  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);

  readonly activeDrawer = signal<DrawerKind>(null);
  readonly selectedEnrollment = signal<CourseEnrollmentDto | null>(null);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('learning.manage'));
  readonly canManageCompliance = computed(() =>
    this.authSessionStore.hasPermission('learning.compliance.manage'),
  );

  readonly publishedCoursesCount = computed(() => {
    let count = 0;
    for (const c of this.courses()) {
      if (c.status === 'PUBLISHED') count += 1;
    }
    return count;
  });

  readonly completedEnrollmentsCount = computed(() => {
    let count = 0;
    for (const e of this.enrollments()) {
      if (e.status === 'COMPLETED') count += 1;
    }
    return count;
  });

  readonly avgLearningProgress = computed(() => {
    const list = this.enrollments();
    if (list.length === 0) return 0;
    let sum = 0;
    for (const e of list) {
      sum += Number(e.progressPercent ?? 0);
    }
    return Math.round(sum / list.length);
  });

  readonly courseForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    category: ['TECHNICAL', [Validators.required]],
    skillDefinitionId: [''],
    durationMinutes: [60, [Validators.required, Validators.min(5)]],
    passingScore: [70, [Validators.required, Validators.min(0), Validators.max(100)]],
    contentUrl: [''],
    isMandatory: [false],
    publishImmediately: [true],
  });

  readonly skillForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    category: ['CORE', [Validators.required]],
    description: [''],
    isActive: [true],
  });

  readonly progressForm = this.formBuilder.nonNullable.group({
    progressPercent: [100, [Validators.required, Validators.min(0), Validators.max(100)]],
    assessmentScore: [''],
  });

  readonly budgetForm = this.formBuilder.nonNullable.group({
    fiscalYear: [new Date().getFullYear(), [Validators.required, Validators.min(2000), Validators.max(2100)]],
    departmentId: [''],
    code: ['', [Validators.required, Validators.maxLength(40)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    allocatedAmount: [100000, [Validators.required, Validators.min(0)]],
    committedAmount: [0, [Validators.required, Validators.min(0)]],
    spentAmount: [0, [Validators.required, Validators.min(0)]],
    currency: ['THB', [Validators.required, Validators.maxLength(10)]],
  });

  readonly complianceForm = this.formBuilder.nonNullable.group({
    reportingYear: [new Date().getFullYear(), [Validators.required, Validators.min(2000), Validators.max(2100)]],
    notes: [''],
  });

  readonly courseColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสวิชา' },
    { key: 'title', label: 'ชื่อหลักสูตร' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'durationMinutes', label: 'เวลา (นาที)', align: 'right', isNumeric: true },
    { key: 'passingScore', label: 'เกณฑ์ผ่าน', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly enrollmentColumns: DataTableColumn[] = [
    { key: 'courseCode', label: 'รหัสวิชา' },
    { key: 'courseTitle', label: 'หลักสูตร' },
    { key: 'progressPercent', label: 'ความคืบหน้า', align: 'right', isNumeric: true },
    { key: 'assessmentScore', label: 'คะแนน', align: 'right', isNumeric: true },
    { key: 'enrolledAt', label: 'วันที่ลงทะเบียน', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly skillColumns: DataTableColumn[] = [
    { key: 'skillCode', label: 'รหัสทักษะ' },
    { key: 'skillName', label: 'ทักษะ' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'proficiencyLevel', label: 'ระดับปัจจุบัน', align: 'right', isNumeric: true },
    { key: 'targetLevel', label: 'ระดับเป้าหมาย', align: 'right', isNumeric: true },
  ];

  readonly budgetColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสงบประมาณ' },
    { key: 'name', label: 'ชื่องบประมาณ' },
    { key: 'fiscalYear', label: 'ปีงบประมาณ', align: 'right', isNumeric: true },
    { key: 'allocatedAmount', label: 'งบที่จัดสรร', align: 'right', isNumeric: true },
    { key: 'spentAmount', label: 'ใช้ไปแล้ว', align: 'right', isNumeric: true },
    { key: 'remainingAmount', label: 'คงเหลือ', align: 'right', isNumeric: true },
    { key: 'isActive', label: 'สถานะ' },
  ];

  readonly complianceColumns: DataTableColumn[] = [
    { key: 'reportNumber', label: 'เลขที่รายงาน' },
    { key: 'reportingYear', label: 'ปีที่รายงาน', align: 'right', isNumeric: true },
    { key: 'trainedEmployeesCount', label: 'ผ่านอบรม (คน)', align: 'right', isNumeric: true },
    { key: 'totalEmployeesCount', label: 'พนักงานทั้งหมด', align: 'right', isNumeric: true },
    { key: 'totalTrainingHours', label: 'ชั่วโมงอบรมรวม', align: 'right', isNumeric: true },
    { key: 'complianceRatePercent', label: 'อัตราผ่านเกณฑ์', align: 'right', isNumeric: true },
    { key: 'submissionStatus', label: 'สถานะ' },
  ];

  readonly courseActions: DataTableAction<LearningCourseDto>[] = [
    { key: 'enroll', label: 'ลงทะเบียนเรียน', onClick: (row) => this.handleCourseAction(row) },
  ];
  readonly enrollmentActions: DataTableAction<CourseEnrollmentDto>[] = [
    { key: 'progress', label: 'อัปเดตความคืบหน้า', onClick: (row) => this.handleEnrollmentAction(row) },
  ];

  readonly filteredCourses = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.courses();
    }
    return this.courses().filter(
      (c) => c.code.toLowerCase().includes(q) || c.title.toLowerCase().includes(q),
    );
  });

  readonly filteredEnrollments = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.enrollments();
    }
    return this.enrollments().filter(
      (e) => e.courseCode.toLowerCase().includes(q) || e.courseTitle.toLowerCase().includes(q),
    );
  });

  readonly filteredSkills = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.employeeSkills();
    }
    return this.employeeSkills().filter(
      (s) => s.skillCode.toLowerCase().includes(q) || s.skillName.toLowerCase().includes(q),
    );
  });

  readonly filteredBudgets = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.budgets();
    }
    return this.budgets().filter(
      (b) => b.code.toLowerCase().includes(q) || b.name.toLowerCase().includes(q),
    );
  });

  readonly filteredComplianceReports = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.complianceReports();
    }
    return this.complianceReports().filter(
      (r) => r.reportNumber.toLowerCase().includes(q) || String(r.reportingYear).includes(q),
    );
  });

  readonly activeCount = computed(() => {
    const tab = this.activeTab();
    if (tab === 'courses') {
      return this.courses().length;
    }
    if (tab === 'enrollments') {
      return this.enrollments().length;
    }
    if (tab === 'budgets') {
      return this.budgets().length;
    }
    if (tab === 'compliance') {
      return this.complianceReports().length;
    }
    return this.employeeSkills().length;
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      courses: this.learningService.getCourses(this.canManage()),
      enrollments: this.learningService.getMyEnrollments(),
      skills: this.learningService.getSkills(),
      employeeSkills: this.learningService.getEmployeeSkills(),
      budgets: this.learningService.getBudgets(),
      complianceReports: this.learningService.getThaiSkillDevReports(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.courses.set(res.courses);
          this.enrollments.set(res.enrollments);
          this.skills.set(res.skills);
          this.employeeSkills.set(res.employeeSkills);
          this.budgets.set(res.budgets);
          this.complianceReports.set(res.complianceReports);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลหลักสูตรและทักษะได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  selectTab(tab: LearningTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.page.set(1);
  }

  openCourseDrawer(): void {
    this.formError.set(null);
    this.courseForm.reset({
      code: '',
      title: '',
      category: 'TECHNICAL',
      skillDefinitionId: '',
      durationMinutes: 60,
      passingScore: 70,
      contentUrl: '',
      isMandatory: false,
      publishImmediately: true,
    });
    this.activeDrawer.set('course');
  }

  openSkillDrawer(): void {
    this.formError.set(null);
    this.skillForm.reset({ code: '', name: '', category: 'CORE', description: '', isActive: true });
    this.activeDrawer.set('skill');
  }

  openBudgetDrawer(): void {
    this.formError.set(null);
    this.budgetForm.reset({
      fiscalYear: new Date().getFullYear(),
      departmentId: '',
      code: '',
      name: '',
      allocatedAmount: 100000,
      committedAmount: 0,
      spentAmount: 0,
      currency: 'THB',
    });
    if (this.departments().length === 0) {
      this.organizationService
        .getDepartments()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (list) => this.departments.set(list),
          error: () => this.departments.set([]),
        });
    }
    this.activeDrawer.set('budget');
  }

  openComplianceDrawer(): void {
    this.formError.set(null);
    this.complianceForm.reset({
      reportingYear: new Date().getFullYear(),
      notes: '',
    });
    this.activeDrawer.set('compliance');
  }

  handleCourseAction(row: LearningCourseDto): void {
    this.learningService
      .enroll({ courseId: row.id })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`ลงทะเบียนหลักสูตร ${row.title} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถลงทะเบียนหลักสูตรได้'));
        },
      });
  }

  handleEnrollmentAction(row: CourseEnrollmentDto): void {
    this.selectedEnrollment.set(row);
    this.formError.set(null);
    this.progressForm.reset({
      progressPercent: row.progressPercent,
      assessmentScore: row.assessmentScore !== null ? String(row.assessmentScore) : '',
    });
    this.activeDrawer.set('progress');
  }

  submitCourse(): void {
    if (this.courseForm.invalid) {
      this.courseForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.courseForm.getRawValue();
    this.learningService
      .createCourse({
        code: raw.code.trim(),
        title: raw.title.trim(),
        category: raw.category,
        skillDefinitionId: raw.skillDefinitionId || null,
        durationMinutes: Number(raw.durationMinutes),
        isMandatory: raw.isMandatory,
        contentUrl: raw.contentUrl.trim() || null,
        passingScore: Number(raw.passingScore),
        publishImmediately: raw.publishImmediately,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างหลักสูตรอบรมเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.courseForm);
        },
      });
  }

  submitSkill(): void {
    if (this.skillForm.invalid) {
      this.skillForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.skillForm.getRawValue();
    this.learningService
      .createSkill({
        code: raw.code.trim(),
        name: raw.name.trim(),
        category: raw.category,
        description: raw.description.trim() || null,
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เพิ่มนิยามทักษะเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.skillForm);
        },
      });
  }

  submitProgress(): void {
    const enr = this.selectedEnrollment();
    if (!enr || this.progressForm.invalid) {
      this.progressForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.progressForm.getRawValue();
    this.learningService
      .updateProgress(enr.id, {
        progressPercent: Number(raw.progressPercent),
        assessmentScore: raw.assessmentScore ? Number(raw.assessmentScore) : null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('อัปเดตความคืบหน้าการเรียนเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.progressForm);
        },
      });
  }

  submitBudget(): void {
    if (this.budgetForm.invalid) {
      this.budgetForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.budgetForm.getRawValue();
    this.learningService
      .createBudget({
        fiscalYear: Number(raw.fiscalYear),
        departmentId: raw.departmentId || null,
        code: raw.code.trim(),
        name: raw.name.trim(),
        allocatedAmount: Number(raw.allocatedAmount),
        committedAmount: Number(raw.committedAmount),
        spentAmount: Number(raw.spentAmount),
        currency: raw.currency.trim() || 'THB',
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างงบประมาณอบรมเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.budgetForm);
        },
      });
  }

  submitCompliance(): void {
    if (this.complianceForm.invalid) {
      this.complianceForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.complianceForm.getRawValue();
    this.learningService
      .generateThaiSkillDevReport({
        reportingYear: Number(raw.reportingYear),
        notes: raw.notes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างรายงาน พ.ร.บ. ฝีมือแรงงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.complianceForm);
        },
      });
  }

  formatMoney(value: number | null, currency = 'THB'): string {
    return formatCurrencyAmount(value, currency);
  }

  formatPercent(value: number | null): string {
    return formatPercentValue(value);
  }

  formatDate(value: string | null): string {
    return formatThaiDate(value);
  }

  formatDuration(minutes: number): string {
    if (minutes < 60) return `${minutes} นาที`;
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return mins > 0 ? `${hours} ชม. ${mins} น.` : `${hours} ชม.`;
  }

  skillProgressPercent(current: number, target: number): number {
    if (target <= 0) return 0;
    const pct = Math.round((current / target) * 100);
    if (pct < 0) return 0;
    if (pct > 100) return 100;
    return pct;
  }

  getStatusTone(status: string): 'success' | 'warning' | 'danger' | 'info' | 'neutral' {
    switch (status) {
      case 'PUBLISHED':
      case 'COMPLETED':
      case 'APPROVED':
        return 'success';
      case 'IN_PROGRESS':
      case 'ENROLLED':
      case 'SUBMITTED':
        return 'info';
      case 'DRAFT':
        return 'warning';
      case 'FAILED':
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
