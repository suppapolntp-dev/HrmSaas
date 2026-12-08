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
import { ExpenseCategoryDto, ExpenseClaimDto } from '../../models/expenses.models';

type ExpenseTab = 'my' | 'all' | 'categories';
type DrawerKind = 'claim' | 'category' | null;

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
    if (tab === 'my') {
      return this.myClaims().length;
    }
    if (tab === 'all') {
      return this.allClaims().length;
    }
    return this.categories().length;
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      categories: this.expensesService.getCategories(this.canManage()),
      myClaims: this.expensesService.getMyClaims(),
      allClaims: this.canManage() ? this.expensesService.getAllClaims() : of([]),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.categories.set(res.categories);
          this.myClaims.set(res.myClaims);
          this.allClaims.set(res.allClaims);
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
    });
    this.activeDrawer.set('category');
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
        isActive: true,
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
    if (err instanceof HttpErrorResponse && err.error) {
      applyProblemDetailsErrors(err.error as ProblemDetails, form);
    }
    this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกข้อมูลได้'));
  }
}
