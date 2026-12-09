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
import { AssetsService } from '../../data-access/assets.service';
import { AssetAssignmentDto, CompanyAssetDto } from '../../models/assets.models';

type AssetTab = 'my' | 'inventory' | 'assignments';
type DrawerKind = 'create' | 'assign' | 'return' | null;

@Component({
  selector: 'app-assets-page',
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
  templateUrl: './assets-page.component.html',
  styleUrl: './assets-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AssetsPageComponent implements OnInit {
  private readonly assetsService = inject(AssetsService);
  private readonly employeesService = inject(EmployeesService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly activeTab = signal<AssetTab>('my');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');

  readonly assetCategoryOptions: readonly SelectDropdownOption[] = [
    { value: 'LAPTOP', label: 'LAPTOP' },
    { value: 'MONITOR', label: 'MONITOR' },
    { value: 'ACCESS_CARD', label: 'ACCESS_CARD' },
    { value: 'PHONE', label: 'PHONE' },
  ];

  readonly employeeOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'เลือกพนักงาน' },
    ...this.employees().map((emp) => ({
      value: emp.id,
      label: `${emp.employeeCode} - ${emp.firstName} ${emp.lastName}`,
    })),
  ]);
  readonly myAssets = signal<CompanyAssetDto[]>([]);
  readonly allAssets = signal<CompanyAssetDto[]>([]);
  readonly assignments = signal<AssetAssignmentDto[]>([]);
  readonly employees = signal<EmployeeListItemDto[]>([]);

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly searchQuery = signal('');
  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);

  readonly activeDrawer = signal<DrawerKind>(null);
  readonly selectedAsset = signal<CompanyAssetDto | null>(null);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('asset.manage'));

  readonly assetPool = computed(() => (this.canManage() ? this.allAssets() : this.myAssets()));

  readonly availableCount = computed(() => {
    let count = 0;
    for (const a of this.assetPool()) {
      if (a.status === 'AVAILABLE') count += 1;
    }
    return count;
  });

  readonly assignedCount = computed(() => {
    let count = 0;
    for (const a of this.assetPool()) {
      if (a.status === 'ASSIGNED') count += 1;
    }
    return count;
  });

  readonly maintenanceCount = computed(() => {
    let count = 0;
    for (const a of this.assetPool()) {
      if (a.status === 'MAINTENANCE') count += 1;
    }
    return count;
  });

  readonly totalPurchaseValue = computed(() => {
    let sum = 0;
    for (const a of this.assetPool()) {
      sum += Number(a.purchaseCost ?? 0);
    }
    return sum;
  });

  readonly assetForm = this.formBuilder.nonNullable.group({
    assetTag: ['', [Validators.required, Validators.maxLength(40)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    category: ['LAPTOP', [Validators.required]],
    serialNumber: [''],
    purchaseDate: [''],
    purchaseCost: [''],
  });

  readonly assignForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    expectedReturnDate: [''],
    conditionOnAssign: ['GOOD', [Validators.required]],
    notes: [''],
  });

  readonly returnForm = this.formBuilder.nonNullable.group({
    conditionOnReturn: ['GOOD', [Validators.required]],
    sendToMaintenance: [false],
    notes: [''],
  });

  readonly assetColumns: DataTableColumn[] = [
    { key: 'assetTag', label: 'รหัสทรัพย์สิน' },
    { key: 'name', label: 'ชื่ออุปกรณ์' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'serialNumber', label: 'Serial Number' },
    { key: 'currentHolderName', label: 'ผู้ถือครองปัจจุบัน' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly assignmentColumns: DataTableColumn[] = [
    { key: 'assetTag', label: 'รหัสทรัพย์สิน' },
    { key: 'assetName', label: 'อุปกรณ์' },
    { key: 'employeeName', label: 'ผู้เบิก' },
    { key: 'assignedAt', label: 'วันที่เบิก', isNumeric: true },
    { key: 'returnedAt', label: 'วันที่คืน', isNumeric: true },
    { key: 'conditionOnAssign', label: 'สภาพตอนเบิก' },
  ];

  readonly inventoryActions: DataTableAction<CompanyAssetDto>[] = [
    {
      key: 'assign',
      label: 'มอบหมาย',
      isVisible: (row) => row.status === 'AVAILABLE',
      onClick: (row) => this.handleInventoryAction('assign', row),
    },
    {
      key: 'return',
      label: 'รับคืน',
      isVisible: (row) => row.status === 'ASSIGNED',
      onClick: (row) => this.handleInventoryAction('return', row),
    },
  ];

  readonly filteredMyAssets = computed(() => this.filterAssets(this.myAssets()));
  readonly filteredAllAssets = computed(() => this.filterAssets(this.allAssets()));

  readonly activeCount = computed(() => {
    const tab = this.activeTab();
    if (tab === 'my') {
      return this.myAssets().length;
    }
    if (tab === 'inventory') {
      return this.allAssets().length;
    }
    return this.assignments().length;
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      myAssets: this.assetsService.getMyAssets(),
      allAssets: this.canManage() ? this.assetsService.getAssets() : of([]),
      assignments: this.canManage() ? this.assetsService.getAssignments() : of([]),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.myAssets.set(res.myAssets);
          this.allAssets.set(res.allAssets);
          this.assignments.set(res.assignments);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลทรัพย์สินบริษัทได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  selectTab(tab: AssetTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.page.set(1);
  }

  openCreateDrawer(): void {
    this.formError.set(null);
    this.assetForm.reset({
      assetTag: '',
      name: '',
      category: 'LAPTOP',
      serialNumber: '',
      purchaseDate: '',
      purchaseCost: '',
    });
    this.activeDrawer.set('create');
  }

  handleInventoryAction(actionKey: string, row: CompanyAssetDto): void {
    if (!this.canManage()) {
      return;
    }
    this.selectedAsset.set(row);
    this.formError.set(null);

    if (actionKey === 'assign') {
      this.assignForm.reset({
        employeeId: '',
        expectedReturnDate: '',
        conditionOnAssign: 'GOOD',
        notes: '',
      });
      this.loadEmployees();
      this.activeDrawer.set('assign');
      return;
    }

    if (actionKey === 'return') {
      this.returnForm.reset({
        conditionOnReturn: 'GOOD',
        sendToMaintenance: false,
        notes: '',
      });
      this.activeDrawer.set('return');
    }
  }

  submitCreateAsset(): void {
    if (this.assetForm.invalid) {
      this.assetForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.assetForm.getRawValue();
    this.assetsService
      .createAsset({
        assetTag: raw.assetTag.trim(),
        name: raw.name.trim(),
        category: raw.category,
        serialNumber: raw.serialNumber.trim() || null,
        purchaseDate: raw.purchaseDate || null,
        purchaseCost: raw.purchaseCost ? Number(raw.purchaseCost) : null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เพิ่มทะเบียนทรัพย์สินเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.assetForm);
        },
      });
  }

  submitAssignAsset(): void {
    const asset = this.selectedAsset();
    if (!asset || this.assignForm.invalid) {
      this.assignForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.assignForm.getRawValue();
    this.assetsService
      .assignAsset(asset.id, {
        employeeId: raw.employeeId,
        expectedReturnDate: raw.expectedReturnDate || null,
        conditionOnAssign: raw.conditionOnAssign,
        notes: raw.notes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('มอบหมายทรัพย์สินให้พนักงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.assignForm);
        },
      });
  }

  submitReturnAsset(): void {
    const asset = this.selectedAsset();
    if (!asset || this.returnForm.invalid) {
      this.returnForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.returnForm.getRawValue();
    this.assetsService
      .returnAsset(asset.id, {
        conditionOnReturn: raw.conditionOnReturn,
        sendToMaintenance: raw.sendToMaintenance,
        notes: raw.notes.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('บันทึกการรับคืนทรัพย์สินเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.returnForm);
        },
      });
  }

  formatDate(value: string | null): string {
    return formatThaiDate(value);
  }

  formatMoney(value: number | null): string {
    return formatCurrencyAmount(value);
  }

  formatCategoryLabel(category: string): string {
    if (category === 'LAPTOP') return 'Laptop / คอมพิวเตอร์';
    if (category === 'MONITOR') return 'จอภาพ (Monitor)';
    if (category === 'ACCESS_CARD') return 'บัตรเข้าอาคาร';
    if (category === 'PHONE') return 'โทรศัพท์';
    return category;
  }

  getStatusTone(status: string): 'success' | 'warning' | 'danger' | 'info' | 'neutral' {
    switch (status) {
      case 'AVAILABLE':
        return 'success';
      case 'ASSIGNED':
        return 'info';
      case 'MAINTENANCE':
        return 'warning';
      case 'RETIRED':
        return 'danger';
      default:
        return 'neutral';
    }
  }

  private filterAssets(items: CompanyAssetDto[]): CompanyAssetDto[] {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) {
      return items;
    }
    return items.filter(
      (a) =>
        a.assetTag.toLowerCase().includes(q) ||
        a.name.toLowerCase().includes(q) ||
        (a.currentHolderName ?? '').toLowerCase().includes(q),
    );
  }

  private loadEmployees(): void {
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
