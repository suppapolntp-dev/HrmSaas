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
import { Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ProblemDetails } from '../../../../shared/models/api-response.model';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import {
  DatePickerModalComponent,
  DatePickerPreset,
  DateSelectionRange,
} from '../../../../shared/ui/date-picker-modal/date-picker-modal.component';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { applyProblemDetailsErrors } from '../../../../shared/utils/form-error.helper';
import { formatCurrencyAmount } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { OrganizationService } from '../../../organization/data-access/organization.service';
import {
  BranchDto,
  DepartmentDto,
  JobGradeDto,
  PositionDto,
} from '../../../organization/models/organization.models';
import { EmployeesService } from '../../data-access/employees.service';

@Component({
  selector: 'app-employee-onboarding-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    StateContainerComponent,
    FormFieldComponent,
    DatePickerModalComponent,
    SelectDropdownComponent,
  ],
  templateUrl: './employee-onboarding-page.component.html',
  styleUrl: './employee-onboarding-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmployeeOnboardingPageComponent implements OnInit {
  private readonly employeesService = inject(EmployeesService);
  private readonly organizationService = inject(OrganizationService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly branches = signal<BranchDto[]>([]);
  readonly departments = signal<DepartmentDto[]>([]);
  readonly positions = signal<PositionDto[]>([]);
  readonly jobGrades = signal<JobGradeDto[]>([]);

  readonly currentStep = signal<1 | 2 | 3>(1);
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly isSubmitting = signal(false);
  readonly submitError = signal<string | null>(null);
  readonly dateModalTarget = signal<'HIRE' | 'PROBATION' | null>(null);

  readonly onboardingPresets: readonly DatePickerPreset[] = [
    { id: 'today', label: 'วันนี้', mode: 'single', startOffsetDays: 0, endOffsetDays: 0 },
    { id: 'prob90', label: 'ทดลองงาน 90 วัน', mode: 'range', startOffsetDays: 0, endOffsetDays: 90 },
    { id: 'prob119', label: '119 วัน (กฎหมาย)', mode: 'range', startOffsetDays: 0, endOffsetDays: 119 },
  ];

  readonly statusOptions: readonly SelectDropdownOption[] = [
    { value: 'PROBATION', label: 'ทดลองงาน' },
    { value: 'ACTIVE', label: 'ปฏิบัติงาน (งานประจำ)' },
  ];

  readonly ssoProviders = [
    { id: 'google', label: 'Google Workspace' },
    { id: 'microsoft', label: 'Microsoft 365' },
    { id: 'line', label: 'LINE' },
    { id: 'facebook', label: 'Facebook' },
  ] as const;
  readonly linkedProviders = signal<string[]>([]);
  readonly employmentStatusValue = signal<string>('PROBATION');
  readonly contractTypeValue = signal<string>('PROBATION');
  readonly showProbationEndDate = computed(
    () => this.employmentStatusValue() === 'PROBATION' || this.contractTypeValue() === 'CONTRACT',
  );

  readonly contractTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'PROBATION', label: 'ทดลองงาน' },
    { value: 'PERMANENT', label: 'พนักงานประจำ' },
    { value: 'CONTRACT', label: 'สัญญาจ้าง' },
  ];

  readonly paymentCycleOptions: readonly SelectDropdownOption[] = [
    { value: 'MONTHLY', label: 'รายเดือน' },
    { value: 'BIWEEKLY', label: 'รายปักษ์' },
  ];

  readonly branchOptions = computed<SelectDropdownOption[]>(() =>
    this.branches().map((b) => ({ value: b.id, label: b.name })),
  );

  readonly departmentOptions = computed<SelectDropdownOption[]>(() =>
    this.departments().map((d) => ({ value: d.id, label: d.name })),
  );

  readonly positionOptions = computed<SelectDropdownOption[]>(() =>
    this.positions().map((p) => ({ value: p.id, label: p.title })),
  );

  readonly jobGradeOptions = computed<SelectDropdownOption[]>(() =>
    this.jobGrades().map((g) => ({ value: g.id, label: g.name })),
  );

  readonly onboardingForm = this.formBuilder.nonNullable.group({
    employeeCode: ['', [Validators.required, Validators.maxLength(50)]],
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]],
    branchId: ['', [Validators.required]],
    departmentId: ['', [Validators.required]],
    positionId: ['', [Validators.required]],
    jobGradeId: ['', [Validators.required]],
    hireDate: [this.todayIso(), [Validators.required]],
    probationEndDate: [''],
    employmentStatus: ['PROBATION', [Validators.required]],
    contractType: ['PROBATION', [Validators.required]],
    baseSalary: [30000, [Validators.required, Validators.min(1)]],
    paymentCycle: ['MONTHLY', [Validators.required]],
    email: [''],
    initialPassword: [''],
  });

  ngOnInit(): void {
    this.onboardingForm.controls.employmentStatus.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((status) => {
        this.employmentStatusValue.set(status);
        if (status === 'ACTIVE' && this.onboardingForm.controls.contractType.value === 'PROBATION') {
          this.onboardingForm.controls.contractType.setValue('PERMANENT');
        }
        if (!this.showProbationEndDate()) {
          this.onboardingForm.controls.probationEndDate.setValue('');
        }
      });
    this.onboardingForm.controls.contractType.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((contractType) => {
        this.contractTypeValue.set(contractType);
        if (!this.showProbationEndDate()) {
          this.onboardingForm.controls.probationEndDate.setValue('');
        }
      });
    this.loadLookups();
  }

  toggleProvider(id: string): void {
    const current = this.linkedProviders();
    if (current.includes(id)) {
      this.linkedProviders.set(current.filter((p) => p !== id));
    } else {
      this.linkedProviders.set([...current, id]);
    }
  }

  isProviderLinked(id: string): boolean {
    return this.linkedProviders().includes(id);
  }

  loadLookups(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      branches: this.organizationService.getBranches(),
      departments: this.organizationService.getDepartments(),
      positions: this.organizationService.getPositions(),
      grades: this.organizationService.getJobGrades(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.branches.set(res.branches);
          this.departments.set(res.departments);
          this.positions.set(res.positions);
          this.jobGrades.set(res.grades);
          this.onboardingForm.patchValue({
            branchId: res.branches[0]?.id ?? '',
            departmentId: res.departments[0]?.id ?? '',
            positionId: res.positions[0]?.id ?? '',
            jobGradeId: res.grades[0]?.id ?? '',
          });
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.branches.set([]);
          this.departments.set([]);
          this.positions.set([]);
          this.jobGrades.set([]);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลตั้งต้นสำหรับรับพนักงานใหม่ได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  goToStep(step: 1 | 2 | 3): void {
    if (step > 1 && !this.isStep1Valid()) {
      this.markStep1Touched();
      return;
    }
    if (step > 2 && !this.isStep2Valid()) {
      this.markStep2Touched();
      return;
    }
    this.currentStep.set(step);
  }

  nextStep(): void {
    const step = this.currentStep();
    if (step === 1) {
      if (!this.isStep1Valid()) {
        this.markStep1Touched();
        return;
      }
      this.currentStep.set(2);
    } else if (step === 2) {
      if (!this.isStep2Valid()) {
        this.markStep2Touched();
        return;
      }
      this.currentStep.set(3);
    }
  }

  prevStep(): void {
    const step = this.currentStep();
    if (step === 3) {
      this.currentStep.set(2);
    } else if (step === 2) {
      this.currentStep.set(1);
    }
  }

  getInitials(): string {
    const raw = this.onboardingForm.getRawValue();
    const f = raw.firstName.trim().charAt(0).toUpperCase();
    const l = raw.lastName.trim().charAt(0).toUpperCase();
    return `${f}${l}` || 'EM';
  }

  getBranchName(id: string): string {
    return this.branches().find((b) => b.id === id)?.name ?? '—';
  }

  getDepartmentName(id: string): string {
    return this.departments().find((d) => d.id === id)?.name ?? '—';
  }

  getPositionTitle(id: string): string {
    return this.positions().find((p) => p.id === id)?.title ?? '—';
  }

  getJobGradeName(id: string): string {
    return this.jobGrades().find((g) => g.id === id)?.name ?? '—';
  }

  formatSalary(amount: number): string {
    return formatCurrencyAmount(amount);
  }

  private isStep1Valid(): boolean {
    const c = this.onboardingForm.controls;
    return (
      c.employeeCode.valid &&
      c.firstName.valid &&
      c.lastName.valid &&
      c.branchId.valid &&
      c.departmentId.valid &&
      c.positionId.valid &&
      c.jobGradeId.valid &&
      c.hireDate.valid &&
      c.employmentStatus.valid
    );
  }

  private markStep1Touched(): void {
    const c = this.onboardingForm.controls;
    c.employeeCode.markAsTouched();
    c.firstName.markAsTouched();
    c.lastName.markAsTouched();
    c.branchId.markAsTouched();
    c.departmentId.markAsTouched();
    c.positionId.markAsTouched();
    c.jobGradeId.markAsTouched();
    c.hireDate.markAsTouched();
  }

  private isStep2Valid(): boolean {
    const c = this.onboardingForm.controls;
    return c.contractType.valid && c.paymentCycle.valid && c.baseSalary.valid;
  }

  private markStep2Touched(): void {
    const c = this.onboardingForm.controls;
    c.contractType.markAsTouched();
    c.paymentCycle.markAsTouched();
    c.baseSalary.markAsTouched();
  }

  submitOnboarding(): void {
    if (this.onboardingForm.invalid) {
      this.onboardingForm.markAllAsTouched();
      return;
    }

    const raw = this.onboardingForm.getRawValue();
    this.isSubmitting.set(true);
    this.submitError.set(null);

    this.employeesService
      .onboardEmployee({
        employeeCode: raw.employeeCode.trim().toUpperCase(),
        firstName: raw.firstName.trim(),
        lastName: raw.lastName.trim(),
        branchId: raw.branchId,
        departmentId: raw.departmentId,
        positionId: raw.positionId,
        jobGradeId: raw.jobGradeId,
        hireDate: raw.hireDate,
        probationEndDate:
          this.showProbationEndDate() && raw.probationEndDate.trim().length > 0
            ? raw.probationEndDate
            : null,
        employmentStatus: raw.employmentStatus,
        contractType: raw.contractType,
        baseSalary: Number(raw.baseSalary),
        paymentCycle: raw.paymentCycle,
        email: raw.email.trim().length > 0 ? raw.email.trim() : null,
        initialPassword: raw.initialPassword.trim().length > 0 ? raw.initialPassword.trim() : null,
        roleId: null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSubmitting.set(false);
          void this.router.navigate(['/employees', created.id]);
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          if (err instanceof HttpErrorResponse && err.error && typeof err.error === 'object') {
            const unmapped = applyProblemDetailsErrors(err.error as ProblemDetails, this.onboardingForm);
            if (unmapped.length > 0) {
              this.submitError.set(unmapped[0]);
              return;
            }
          }
          this.submitError.set(extractProblemDetailsMessage(err, 'ไม่สามารถรับพนักงานใหม่ได้'));
        },
      });
  }

  private todayIso(): string {
    const now = new Date();
    const y = now.getFullYear();
    const m = String(now.getMonth() + 1).padStart(2, '0');
    const d = String(now.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }

  openDateModal(target: 'HIRE' | 'PROBATION'): void {
    this.dateModalTarget.set(target);
  }

  onDateModalApplied(range: DateSelectionRange): void {
    const target = this.dateModalTarget();
    if (target === 'HIRE') {
      this.onboardingForm.controls.hireDate.setValue(range.startDate);
      if (range.endDate !== range.startDate) {
        this.onboardingForm.controls.probationEndDate.setValue(range.endDate);
      }
      this.onboardingForm.controls.hireDate.markAsTouched();
    } else if (target === 'PROBATION') {
      if (range.endDate !== range.startDate) {
        this.onboardingForm.controls.hireDate.setValue(range.startDate);
        this.onboardingForm.controls.probationEndDate.setValue(range.endDate);
      } else {
        this.onboardingForm.controls.probationEndDate.setValue(range.endDate);
      }
    }
    this.dateModalTarget.set(null);
  }

  onDateModalCleared(): void {
    if (this.dateModalTarget() === 'PROBATION') {
      this.onboardingForm.controls.probationEndDate.setValue('');
    }
    this.dateModalTarget.set(null);
  }

  formatDateDisplay(iso: string): string {
    if (!iso) {
      return 'เลือกวันที่...';
    }
    const parts = iso.split('-');
    if (parts.length !== 3) {
      return iso;
    }
    const year = Number(parts[0]);
    const month = Number(parts[1]);
    const day = Number(parts[2]);
    if (Number.isNaN(year) || Number.isNaN(month) || Number.isNaN(day)) {
      return iso;
    }
    return `${String(day).padStart(2, '0')}/${String(month).padStart(2, '0')}/${year + 543}`;
  }
}
