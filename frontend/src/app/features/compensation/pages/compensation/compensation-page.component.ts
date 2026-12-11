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
import { forkJoin, of } from 'rxjs';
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
import { CompensationService } from '../../data-access/compensation.service';
import { OrganizationService } from '../../../organization/data-access/organization.service';
import { JobGradeDto } from '../../../organization/models/organization.models';
import {
  EmployeeLoanDto,
  GroupInsurancePolicyDto,
  SalaryStructureDto,
  WelfareClaimDto,
  WelfarePolicyDto,
} from '../../models/compensation.models';

type CompensationTab = 'my-welfare' | 'claims-loans' | 'manage';
type ManageSubTab = 'structures' | 'claims' | 'insurance' | 'loans';

@Component({
  selector: 'app-compensation-page',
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
  templateUrl: './compensation-page.component.html',
  styleUrl: './compensation-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CompensationPageComponent implements OnInit {
  private readonly compensationService = inject(CompensationService);
  private readonly organizationService = inject(OrganizationService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly isPolicyDrawerOpen = signal(false);
  readonly isSavingPolicy = signal(false);
  readonly policyFormError = signal<string | null>(null);
  readonly policySuccessMessage = signal<string | null>(null);

  readonly benefitCategoryOptions: readonly SelectDropdownOption[] = [
    { value: 'MEDICAL', label: 'ค่ารักษาพยาบาล (OPD / IPD)' },
    { value: 'DENTAL', label: 'ทันตกรรม' },
    { value: 'OPTICAL', label: 'แว่นตา / สายตา' },
    { value: 'FITNESS', label: 'สุขภาพ / ฟิตเนส' },
    { value: 'EDUCATION', label: 'อบรม / พัฒนาทักษะ' },
    { value: 'OTHER', label: 'สวัสดิการอื่นๆ' },
  ];

  readonly jobGrades = signal<JobGradeDto[]>([]);
  readonly jobGradeOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ทุกระดับพนักงาน' },
    ...this.jobGrades().map((g) => ({ value: g.id, label: `${g.code} · ${g.name}` })),
  ]);

  readonly policyForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    name: ['', [Validators.required, Validators.maxLength(160)]],
    category: ['MEDICAL', [Validators.required]],
    jobGradeId: [''],
    annualLimitAmount: [5000, [Validators.required, Validators.min(1)]],
    minTenureMonths: [0, [Validators.required, Validators.min(0)]],
    requiresReceipt: [true],
    isActive: [true],
  });

  readonly activeTab = signal<CompensationTab>('my-welfare');
  readonly policyViewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly claimsViewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly manageViewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly manageSubTab = signal<ManageSubTab>('structures');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly welfarePolicies = signal<WelfarePolicyDto[]>([]);
  readonly myWelfareClaims = signal<WelfareClaimDto[]>([]);
  readonly myLoans = signal<EmployeeLoanDto[]>([]);

  readonly salaryStructures = signal<SalaryStructureDto[]>([]);
  readonly allWelfareClaims = signal<WelfareClaimDto[]>([]);
  readonly insurancePolicies = signal<GroupInsurancePolicyDto[]>([]);
  readonly allLoans = signal<EmployeeLoanDto[]>([]);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly policyPage = signal(1);
  readonly claimPage = signal(1);
  readonly loanPage = signal(1);
  readonly structurePage = signal(1);
  readonly insurancePage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('compensation.manage'));
  readonly canViewWelfare = computed(() => this.authSessionStore.hasPermission('portal.welfare.read'));

  readonly totalAnnualBenefitLimit = computed(() => {
    let sum = 0;
    for (const p of this.welfarePolicies()) {
      sum += Number(p.annualLimitAmount ?? 0);
    }
    return sum;
  });

  readonly myClaimsTotalAmount = computed(() => {
    let sum = 0;
    for (const c of this.myWelfareClaims()) {
      sum += Number(c.amount ?? 0);
    }
    return sum;
  });

  readonly myActiveLoansBalance = computed(() => {
    let sum = 0;
    for (const l of this.myLoans()) {
      sum += Number(l.remainingBalance ?? 0);
    }
    return sum;
  });

  readonly pendingClaimsCount = computed(() => {
    const pool = this.canManage() ? this.allWelfareClaims() : this.myWelfareClaims();
    let count = 0;
    for (const c of pool) {
      if (c.status.toUpperCase() === 'PENDING') count += 1;
    }
    return count;
  });

  readonly isEmpty = computed(() => {
    const tab = this.activeTab();
    if (tab === 'my-welfare') {
      return this.welfarePolicies().length === 0;
    }
    if (tab === 'claims-loans') {
      return this.myWelfareClaims().length === 0 && this.myLoans().length === 0;
    }
    return (
      this.salaryStructures().length === 0 &&
      this.allWelfareClaims().length === 0 &&
      this.insurancePolicies().length === 0 &&
      this.allLoans().length === 0
    );
  });

  readonly welfarePolicyColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัส', isMono: true },
    { key: 'name', label: 'ชื่อสวัสดิการ' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'annualLimitAmount', label: 'วงเงินต่อปี', align: 'right', isNumeric: true },
    { key: 'minTenureMonths', label: 'อายุงานขั้นต่ำ (เดือน)', align: 'right', isNumeric: true },
  ];

  readonly welfareClaimColumns: DataTableColumn[] = [
    { key: 'policyName', label: 'สวัสดิการ' },
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'claimDate', label: 'วันที่เบิก' },
    { key: 'amount', label: 'จำนวนเงิน', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly loanColumns: DataTableColumn[] = [
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'loanType', label: 'ประเภทสินเชื่อ' },
    { key: 'principalAmount', label: 'วงเงินกู้', align: 'right', isNumeric: true },
    { key: 'remainingBalance', label: 'ยอดคงเหลือ', align: 'right', isNumeric: true },
    { key: 'startPeriodCode', label: 'เริ่มหักงวด', isMono: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly salaryStructureColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสโครงสร้าง', isMono: true },
    { key: 'name', label: 'ชื่อโครงสร้าง' },
    { key: 'jobGradeName', label: 'ระดับตำแหน่ง' },
    { key: 'minSalary', label: 'ต่ำสุด', align: 'right', isNumeric: true },
    { key: 'midSalary', label: 'กลาง', align: 'right', isNumeric: true },
    { key: 'maxSalary', label: 'สูงสุด', align: 'right', isNumeric: true },
  ];

  readonly insurancePolicyColumns: DataTableColumn[] = [
    { key: 'policyNumber', label: 'เลขที่กรมธรรม์', isMono: true },
    { key: 'providerName', label: 'บริษัทประกัน' },
    { key: 'planName', label: 'แผนความคุ้มครอง' },
    { key: 'employerPremiumMonthly', label: 'เบี้ย/เดือน', align: 'right', isNumeric: true },
    { key: 'coverageEndDate', label: 'วันสิ้นสุดคุ้มครอง' },
  ];

  ngOnInit(): void {
    if (!this.canViewWelfare() && this.canManage()) {
      this.activeTab.set('manage');
    }
    this.loadData();
  }

  selectTab(tab: CompensationTab): void {
    this.activeTab.set(tab);
  }

  formatCurrency(value: unknown): string {
    return formatCurrencyAmount(Number(value ?? 0));
  }

  formatDate(value: unknown): string {
    return formatThaiDate(String(value ?? ''));
  }

  getStatusTone(status: string): StatusTone {
    const normalized = status.toUpperCase();
    if (normalized === 'APPROVED' || normalized === 'PAID' || normalized === 'ACTIVE' || normalized === 'SETTLED') {
      return 'success';
    }
    if (normalized === 'REJECTED' || normalized === 'CANCELLED') {
      return 'danger';
    }
    if (normalized === 'PENDING') {
      return 'warning';
    }
    return 'neutral';
  }

  openPolicyDrawer(): void {
    this.policyFormError.set(null);
    this.policyForm.reset({
      code: '',
      name: '',
      category: 'MEDICAL',
      jobGradeId: '',
      annualLimitAmount: 5000,
      minTenureMonths: 0,
      requiresReceipt: true,
      isActive: true,
    });
    if (this.jobGrades().length === 0) {
      this.organizationService
        .getJobGrades()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (grades) => this.jobGrades.set(grades),
          error: () => this.jobGrades.set([]),
        });
    }
    this.isPolicyDrawerOpen.set(true);
  }

  closePolicyDrawer(): void {
    this.isPolicyDrawerOpen.set(false);
    this.policyFormError.set(null);
  }

  submitPolicyForm(): void {
    if (this.policyForm.invalid) {
      this.policyForm.markAllAsTouched();
      this.policyFormError.set('กรุณากรอกรหัส ชื่อสวัสดิการ และวงเงินให้ครบถ้วน');
      return;
    }

    const raw = this.policyForm.getRawValue();
    this.isSavingPolicy.set(true);
    this.policyFormError.set(null);

    this.compensationService
      .createWelfarePolicy({
        code: raw.code.trim(),
        name: raw.name.trim(),
        category: raw.category,
        annualLimitAmount: Number(raw.annualLimitAmount),
        jobGradeId: raw.jobGradeId || null,
        minTenureMonths: Number(raw.minTenureMonths),
        requiresReceipt: raw.requiresReceipt,
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSavingPolicy.set(false);
          this.isPolicyDrawerOpen.set(false);
          this.policySuccessMessage.set(`เพิ่มสวัสดิการ "${created.name}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSavingPolicy.set(false);
          this.policyFormError.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกนโยบายสวัสดิการได้'),
          );
        },
      });
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const canManage = this.canManage();

    forkJoin({
      policies: this.compensationService.getWelfarePolicies(),
      myClaims: this.compensationService.getMyWelfareClaims(),
      myLoans: this.compensationService.getMyLoans(),
      structures: canManage ? this.compensationService.getSalaryStructures() : of([]),
      allClaims: canManage ? this.compensationService.getAllWelfareClaims() : of([]),
      insurance: canManage ? this.compensationService.getInsurancePolicies() : of([]),
      allLoans: canManage ? this.compensationService.getAllLoans() : of([]),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.welfarePolicies.set(res.policies);
          this.myWelfareClaims.set(res.myClaims);
          this.myLoans.set(res.myLoans);
          this.salaryStructures.set(res.structures);
          this.allWelfareClaims.set(res.allClaims);
          this.insurancePolicies.set(res.insurance);
          this.allLoans.set(res.allLoans);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.isLoading.set(false);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลค่าตอบแทนและสวัสดิการได้'),
          );
        },
      });
  }
}
