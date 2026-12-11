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
import { ExpensesService } from '../../data-access/expenses.service';
import {
  CashAdvanceDto,
  ExpenseCategoryDto,
  ExpenseClaimDto,
  MileagePerDiemRateDto,
} from '../../models/expenses.models';

type ExpenseTab = 'my' | 'all' | 'categories' | 'rates' | 'advances';
type DrawerKind = 'claim' | 'category' | 'rate' | 'advance' | 'settle' | null;

@Component({
  selector: 'app-expenses-page',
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
  templateUrl: './expenses-page.component.html',
  styleUrl: './expenses-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExpensesPageComponent implements OnInit {
  private readonly expensesService = inject(ExpensesService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly activeTab = signal<ExpenseTab>('my');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly categoryOptions = computed<SelectDropdownOption[]>(() =>
    this.categories().map((c) => ({ value: c.id, label: c.name })),
  );
  readonly myClaims = signal<ExpenseClaimDto[]>([]);
  readonly allClaims = signal<ExpenseClaimDto[]>([]);
  readonly categories = signal<ExpenseCategoryDto[]>([]);
  readonly rates = signal<MileagePerDiemRateDto[]>([]);
  readonly myAdvances = signal<CashAdvanceDto[]>([]);
  readonly allAdvances = signal<CashAdvanceDto[]>([]);
  readonly selectedAdvance = signal<CashAdvanceDto | null>(null);

  readonly rateTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'MILEAGE_PER_KM', label: 'MILEAGE_PER_KM (บาท/กม.)' },
    { value: 'PER_DIEM_DOMESTIC', label: 'PER_DIEM_DOMESTIC (เบี้ยเลี้ยงในประเทศ)' },
    { value: 'PER_DIEM_OVERSEAS', label: 'PER_DIEM_OVERSEAS (เบี้ยเลี้ยงต่างประเทศ)' },
  ];

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly searchQuery = signal('');
  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);

  readonly activeDrawer = signal<DrawerKind>(null);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('expense.manage'));

  readonly targetClaims = computed(() => {
    if (this.activeTab() === 'all' && this.canManage()) {
      return this.allClaims();
    }
    return this.myClaims();
  });

  readonly pendingCount = computed(() => {
    let count = 0;
    for (const c of this.targetClaims()) {
      if (c.status === 'PENDING') count += 1;
    }
    return count;
  });

  readonly pendingTotalAmount = computed(() => {
    let sum = 0;
    for (const c of this.targetClaims()) {
      if (c.status === 'PENDING') sum += Number(c.amount ?? 0);
    }
    return sum;
  });

  readonly approvedTotalAmount = computed(() => {
    let sum = 0;
    for (const c of this.targetClaims()) {
      if (c.status === 'APPROVED') sum += Number(c.amount ?? 0);
    }
    return sum;
  });

  readonly reimbursedTotalAmount = computed(() => {
    let sum = 0;
    for (const c of this.targetClaims()) {
      if (c.status === 'REIMBURSED') sum += Number(c.amount ?? 0);
    }
    return sum;
  });

  readonly claimForm = this.formBuilder.nonNullable.group({
    expenseCategoryId: ['', [Validators.required]],
    expenseDate: ['', [Validators.required]],
    amount: [0, [Validators.required, Validators.min(1)]],
    currency: ['THB', [Validators.required]],
    description: ['', [Validators.required, Validators.maxLength(300)]],
    receiptReference: [''],
  });

  readonly categoryForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    maxAmountPerClaim: [''],
    requiresReceipt: [true],
    isActive: [true],
  });

  readonly rateForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    rateType: ['MILEAGE_PER_KM', [Validators.required]],
    rateAmount: [6, [Validators.required, Validators.min(0)]],
    currency: ['THB', [Validators.required]],
    effectiveFrom: ['', [Validators.required]],
    effectiveTo: [''],
    isActive: [true],
  });

  readonly advanceForm = this.formBuilder.nonNullable.group({
    purpose: ['', [Validators.required, Validators.maxLength(300)]],
    requestedAmount: [2000, [Validators.required, Validators.min(1)]],
    currency: ['THB', [Validators.required]],
    neededByDate: ['', [Validators.required]],
  });

  readonly settleForm = this.formBuilder.nonNullable.group({
    totalSpentAmount: [0, [Validators.required, Validators.min(0)]],
    notes: [''],
  });

  readonly claimColumns: DataTableColumn[] = [
    { key: 'claimNumber', label: 'เลขที่คำขอ' },
    { key: 'categoryName', label: 'หมวดหมู่' },
    { key: 'description', label: 'รายละเอียด' },
    { key: 'expenseDate', label: 'วันที่จ่าย', isNumeric: true },
    { key: 'amount', label: 'จำนวนเงิน', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly allClaimColumns: DataTableColumn[] = [
    { key: 'claimNumber', label: 'เลขที่คำขอ' },
    { key: 'employeeName', label: 'ผู้เบิก' },
    { key: 'categoryName', label: 'หมวดหมู่' },
    { key: 'expenseDate', label: 'วันที่จ่าย', isNumeric: true },
    { key: 'amount', label: 'จำนวนเงิน', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly categoryColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสหมวดหมู่' },
    { key: 'name', label: 'ชื่อหมวดหมู่' },
    { key: 'maxAmountPerClaim', label: 'เพดานต่อครั้ง', align: 'right', isNumeric: true },
    { key: 'isActive', label: 'สถานะ' },
  ];

  readonly rateColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสเรต' },
    { key: 'name', label: 'ชื่ออัตราเบิก' },
    { key: 'rateType', label: 'ประเภท' },
    { key: 'rateAmount', label: 'อัตรา (บาท)', align: 'right', isNumeric: true },
    { key: 'effectiveFrom', label: 'มีผลตั้งแต่', isNumeric: true },
    { key: 'isActive', label: 'สถานะ' },
  ];

  readonly advanceColumns: DataTableColumn[] = [
    { key: 'advanceNumber', label: 'เลขที่ใบเบิก' },
    { key: 'employeeName', label: 'ผู้ขอเบิก' },
    { key: 'purpose', label: 'วัตถุประสงค์' },
    { key: 'requestedAmount', label: 'วงเงิน', align: 'right', isNumeric: true },
    { key: 'neededByDate', label: 'วันที่ต้องใช้', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly advanceActions: DataTableAction<CashAdvanceDto>[] = [
    {
      key: 'approve',
      label: 'อนุมัติ',
      isVisible: (row) => this.canManage() && row.status === 'PENDING',
      onClick: (row) => this.decideAdvance(row, true),
    },
    {
      key: 'disburse',
      label: 'จ่ายเงินแล้ว',
      isVisible: (row) => this.canManage() && row.status === 'APPROVED',
      onClick: (row) => this.disburseAdvance(row),
    },
    {
      key: 'settle',
      label: 'เคลียร์บิล',
      isVisible: (row) => row.status === 'DISBURSED',
      onClick: (row) => this.openSettleDrawer(row),
    },
  ];

  readonly displayAdvances = computed(() =>
    this.canManage() ? this.allAdvances() : this.myAdvances(),
  );

  readonly myClaimActions: DataTableAction<ExpenseClaimDto>[] = [
    {
      key: 'cancel',
      label: 'ยกเลิกคำขอ',
      variant: 'danger',
      isVisible: (row) => row.status === 'PENDING',
      onClick: (row) => this.handleMyClaimAction(row),
    },
  ];
  readonly manageClaimActions: DataTableAction<ExpenseClaimDto>[] = [
    {
      key: 'reimburse',
      label: 'จ่ายคืนเงินแล้ว',
      isVisible: (row) => row.status === 'APPROVED',
      onClick: (row) => this.handleManageClaimAction(row),
    },
  ];

  readonly filteredMyClaims = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.myClaims();
    }
    return this.myClaims().filter(
      (c) =>
        c.claimNumber.toLowerCase().includes(q) ||
        c.categoryName.toLowerCase().includes(q) ||
        c.description.toLowerCase().includes(q),
    );
  });

  readonly filteredAllClaims = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return this.allClaims();
    }
    return this.allClaims().filter(
      (c) =>
        c.claimNumber.toLowerCase().includes(q) ||
        c.employeeName.toLowerCase().includes(q) ||
        c.categoryName.toLowerCase().includes(q),
    );
  });

  readonly activeCount = computed(() => {
    const tab = this.activeTab();
    if (tab === 'my') return this.myClaims().length;
    if (tab === 'all') return this.allClaims().length;
    if (tab === 'categories') return this.categories().length;
    if (tab === 'rates') return this.rates().length;
    return this.displayAdvances().length;
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const manage = this.canManage();
    forkJoin({
      categories: this.expensesService.getCategories(manage),
      myClaims: this.expensesService.getMyClaims(),
      allClaims: manage ? this.expensesService.getAllClaims() : of([]),
      rates: this.expensesService.getRates(manage),
      myAdvances: this.expensesService.getMyAdvances(),
      allAdvances: manage ? this.expensesService.getAllAdvances() : of([]),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.categories.set(res.categories);
          this.myClaims.set(res.myClaims);
          this.allClaims.set(res.allClaims);
          this.rates.set(res.rates);
          this.myAdvances.set(res.myAdvances);
          this.allAdvances.set(res.allAdvances);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลเบิกค่าใช้จ่ายได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  selectTab(tab: ExpenseTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.page.set(1);
  }

  openClaimDrawer(): void {
    this.formError.set(null);
    this.claimForm.reset({
      expenseCategoryId: this.categories()[0]?.id ?? '',
      expenseDate: '',
      amount: 0,
      currency: 'THB',
      description: '',
      receiptReference: '',
    });
    this.activeDrawer.set('claim');
  }

  openCategoryDrawer(): void {
    this.formError.set(null);
    this.categoryForm.reset({
      code: '',
      name: '',
      maxAmountPerClaim: '',
      requiresReceipt: true,
      isActive: true,
    });
    this.activeDrawer.set('category');
  }

  openRateDrawer(): void {
    this.formError.set(null);
    this.rateForm.reset({
      code: '',
      name: '',
      rateType: 'MILEAGE_PER_KM',
      rateAmount: 6,
      currency: 'THB',
      effectiveFrom: '',
      effectiveTo: '',
      isActive: true,
    });
    this.activeDrawer.set('rate');
  }

  openAdvanceDrawer(): void {
    this.formError.set(null);
    this.advanceForm.reset({
      purpose: '',
      requestedAmount: 2000,
      currency: 'THB',
      neededByDate: '',
    });
    this.activeDrawer.set('advance');
  }

  openSettleDrawer(adv: CashAdvanceDto): void {
    this.selectedAdvance.set(adv);
    this.formError.set(null);
    this.settleForm.reset({
      totalSpentAmount: adv.requestedAmount,
      notes: '',
    });
    this.activeDrawer.set('settle');
  }

  submitRate(): void {
    if (this.rateForm.invalid || this.isSubmitting()) {
      this.rateForm.markAllAsTouched();
      return;
    }
    const v = this.rateForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.expensesService
      .createRate({
        code: v.code.trim(),
        name: v.name.trim(),
        rateType: v.rateType,
        rateAmount: Number(v.rateAmount),
        currency: v.currency.trim(),
        effectiveFrom: v.effectiveFrom,
        effectiveTo: v.effectiveTo.trim() || null,
        isActive: v.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เพิ่มอัตราค่าน้ำมัน/เบี้ยเลี้ยงเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.rateForm),
      });
  }

  submitAdvance(): void {
    if (this.advanceForm.invalid || this.isSubmitting()) {
      this.advanceForm.markAllAsTouched();
      return;
    }
    const v = this.advanceForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.expensesService
      .requestAdvance({
        purpose: v.purpose.trim(),
        requestedAmount: Number(v.requestedAmount),
        currency: v.currency.trim(),
        neededByDate: v.neededByDate,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('ส่งคำขอเบิกเงินทดรองจ่ายเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.advanceForm),
      });
  }

  decideAdvance(adv: CashAdvanceDto, approve: boolean): void {
    if (!this.canManage()) return;
    this.expensesService
      .decideAdvance(adv.id, { approve, rejectionReason: approve ? null : 'ไม่อนุมัติคำขอ' })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(approve ? 'อนุมัติเงินทดรองจ่ายแล้ว' : 'ปฏิเสธเงินทดรองจ่ายแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถดำเนินการได้'));
        },
      });
  }

  disburseAdvance(adv: CashAdvanceDto): void {
    if (!this.canManage()) return;
    this.expensesService
      .disburseAdvance(adv.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`บันทึกการจ่ายเงินทดรอง ${adv.advanceNumber} แล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกจ่ายเงินได้'));
        },
      });
  }

  submitSettle(): void {
    const target = this.selectedAdvance();
    if (!target || this.settleForm.invalid || this.isSubmitting()) {
      this.settleForm.markAllAsTouched();
      return;
    }
    const v = this.settleForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);
    this.expensesService
      .settleAdvance(target.id, {
        totalSpentAmount: Number(v.totalSpentAmount),
        notes: v.notes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set(`เคลียร์บิลเงินทดรอง ${target.advanceNumber} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => this.handleFormError(err, this.settleForm),
      });
  }

  handleMyClaimAction(row: ExpenseClaimDto): void {
    this.expensesService
      .cancelClaim(row.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set('ยกเลิกคำขอเบิกค่าใช้จ่ายเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถยกเลิกคำขอได้'));
        },
      });
  }

  handleManageClaimAction(row: ExpenseClaimDto): void {
    if (!this.canManage()) {
      return;
    }
    this.expensesService
      .reimburseClaim(row.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set('บันทึกสถานะจ่ายคืนเงินเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกการจ่ายคืนได้'));
        },
      });
  }

  submitClaim(): void {
    if (this.claimForm.invalid) {
      this.claimForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.claimForm.getRawValue();
    this.expensesService
      .submitClaim({
        expenseCategoryId: raw.expenseCategoryId,
        expenseDate: raw.expenseDate,
        amount: Number(raw.amount),
        currency: raw.currency,
        description: raw.description.trim(),
        receiptReference: raw.receiptReference.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('ส่งคำขอเบิกค่าใช้จ่ายเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.claimForm);
        },
      });
  }

  submitCategory(): void {
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.categoryForm.getRawValue();
    this.expensesService
      .createCategory({
        code: raw.code.trim(),
        name: raw.name.trim(),
        maxAmountPerClaim: raw.maxAmountPerClaim ? Number(raw.maxAmountPerClaim) : null,
        requiresReceipt: raw.requiresReceipt,
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เพิ่มหมวดหมู่ค่าใช้จ่ายเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.categoryForm);
        },
      });
  }

  formatDate(value: string | null): string {
    return formatThaiDate(value);
  }

  formatMoney(value: number | null, currency = 'THB'): string {
    return formatCurrencyAmount(value, currency);
  }

  getStatusTone(status: string): 'success' | 'warning' | 'danger' | 'info' | 'neutral' {
    switch (status) {
      case 'REIMBURSED':
      case 'APPROVED':
        return 'success';
      case 'PENDING':
        return 'warning';
      case 'REJECTED':
      case 'CANCELLED':
        return 'danger';
      default:
        return 'neutral';
    }
  }

  private handleFormError(err: unknown, form: FormGroup): void {
    this.isSubmitting.set(false);
    if (err instanceof HttpErrorResponse && err.error) {
      applyProblemDetailsErrors(err.error as ProblemDetails, form);
    }
    this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกข้อมูลได้'));
  }
}
