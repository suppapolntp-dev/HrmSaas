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
import { forkJoin } from 'rxjs';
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
import { PlatformService } from '../../data-access/platform.service';
import {
  SaasPlanDto,
  TenantBillingSnapshotDto,
  TenantFeatureFlagDto,
  TenantSubscriptionDto,
} from '../../models/platform.models';

type PlatformTab = 'plans' | 'tenants' | 'flags' | 'billing';

@Component({
  selector: 'app-platform-page',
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
  templateUrl: './platform-page.component.html',
  styleUrl: './platform-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PlatformPageComponent implements OnInit {
  private readonly platformService = inject(PlatformService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<PlatformTab>('plans');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackMessage = signal<string | null>(null);

  readonly plans = signal<SaasPlanDto[]>([]);
  readonly subscriptions = signal<TenantSubscriptionDto[]>([]);
  readonly featureFlags = signal<TenantFeatureFlagDto[]>([]);
  readonly billingSnapshots = signal<TenantBillingSnapshotDto[]>([]);

  readonly selectedTenantFilter = signal<string>('');
  readonly editingPlanId = signal<string | null>(null);

  readonly isPlanDrawerOpen = signal(false);
  readonly isProvisionDrawerOpen = signal(false);
  readonly isFlagDrawerOpen = signal(false);
  readonly isBillingDrawerOpen = signal(false);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly plansPage = signal(1);
  readonly tenantsPage = signal(1);
  readonly flagsPage = signal(1);
  readonly billingPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('platform.manage'));

  readonly activePlansCount = computed(() => this.plans().filter((p) => p.isActive).length);

  readonly activeTenantsCount = computed(
    () => this.subscriptions().filter((s) => s.status === 'ACTIVE').length,
  );

  readonly totalActiveEmployees = computed(() =>
    this.subscriptions().reduce((acc, s) => acc + s.activeEmployeeCount, 0),
  );

  readonly enabledFlagsCount = computed(
    () => this.featureFlags().filter((f) => f.isEnabled).length,
  );

  readonly totalBillingAmount = computed(() =>
    this.billingSnapshots().reduce((acc, b) => acc + b.totalAmount, 0),
  );

  readonly filteredFeatureFlags = computed(() => {
    const filter = this.selectedTenantFilter();
    if (!filter) {
      return this.featureFlags();
    }
    return this.featureFlags().filter((f) => f.tenantId === filter);
  });

  readonly isEmptyCurrentTab = computed(() => {
    switch (this.activeTab()) {
      case 'plans':
        return this.plans().length === 0;
      case 'tenants':
        return this.subscriptions().length === 0;
      case 'flags':
        return this.filteredFeatureFlags().length === 0;
      case 'billing':
        return this.billingSnapshots().length === 0;
    }
  });

  readonly planDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.plans().map((p) => ({
      value: p.id,
      label: `${p.code} — ${p.name} (${this.formatCurrency(p.monthlyPricePerSeat)}/คน)`,
    })),
  );

  readonly tenantDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.subscriptions().map((s) => ({
      value: s.tenantId,
      label: `${s.tenantCode} — ${s.tenantName}`,
    })),
  );

  readonly tenantFilterOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ทุกองค์กร (All Tenants)' },
    ...this.tenantDropdownOptions(),
  ]);

  readonly planCodeOptions: SelectDropdownOption[] = [
    { value: 'STARTER', label: 'STARTER' },
    { value: 'GROWTH', label: 'GROWTH' },
    { value: 'ENTERPRISE', label: 'ENTERPRISE' },
  ];

  readonly billingCycleOptions: SelectDropdownOption[] = [
    { value: 'MONTHLY', label: 'รายเดือน (Monthly)' },
    { value: 'ANNUAL', label: 'รายปี (Annual)' },
  ];

  readonly subscriptionStatusOptions: SelectDropdownOption[] = [
    { value: 'ACTIVE', label: 'ใช้งานปกติ (ACTIVE)' },
    { value: 'TRIAL', label: 'ทดลองใช้ (TRIAL)' },
  ];

  readonly booleanOptions: SelectDropdownOption[] = [
    { value: 'true', label: 'เปิดใช้งาน (Enabled)' },
    { value: 'false', label: 'ปิดใช้งาน (Disabled)' },
  ];

  readonly planColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสแพ็กเกจ', isMono: true },
    { key: 'name', label: 'ชื่อแพ็กเกจ' },
    { key: 'baseMonthlyFee', label: 'ค่าบริการพื้นฐาน', align: 'right', isNumeric: true },
    { key: 'monthlyPricePerSeat', label: 'ราคาต่อคน/เดือน', align: 'right', isNumeric: true },
    { key: 'maxEmployees', label: 'สูงสุด (คน)', align: 'right', isNumeric: true },
    { key: 'statusLabel', label: 'สถานะ' },
  ];

  readonly tenantColumns: DataTableColumn[] = [
    { key: 'tenantCode', label: 'รหัสองค์กร', isMono: true },
    { key: 'tenantName', label: 'ชื่อองค์กร' },
    { key: 'planName', label: 'แพ็กเกจ' },
    { key: 'billingCycle', label: 'รอบบิล' },
    { key: 'activeEmployeeCount', label: 'พนักงาน Active', align: 'right', isNumeric: true },
    { key: 'activeSeatLimit', label: 'โควตาที่นั่ง', align: 'right', isNumeric: true },
    { key: 'nextBillingDate', label: 'วันตัดรอบถัดไป' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly flagColumns: DataTableColumn[] = [
    { key: 'tenantCode', label: 'รหัสองค์กร', isMono: true },
    { key: 'tenantName', label: 'ชื่อองค์กร' },
    { key: 'moduleKey', label: 'Module Key', isMono: true },
    { key: 'updatedReason', label: 'เหตุผลล่าสุด' },
    { key: 'flagStatus', label: 'สถานะ' },
  ];

  readonly billingColumns: DataTableColumn[] = [
    { key: 'billingMonth', label: 'รอบเดือน', isMono: true },
    { key: 'tenantCode', label: 'รหัสองค์กร', isMono: true },
    { key: 'tenantName', label: 'ชื่อองค์กร' },
    { key: 'planName', label: 'แพ็กเกจ' },
    { key: 'activeEmployeeCount', label: 'Active Seats', align: 'right', isNumeric: true },
    { key: 'baseFee', label: 'ค่าพื้นฐาน', align: 'right', isNumeric: true },
    { key: 'totalAmount', label: 'ยอดรวมสุทธิ', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะบิล' },
  ];

  readonly planTableRows = computed(() =>
    this.plans().map((p) => ({
      ...p,
      statusLabel: p.isActive ? 'ACTIVE' : 'INACTIVE',
    })),
  );

  readonly flagTableRows = computed(() =>
    this.filteredFeatureFlags().map((f) => ({
      ...f,
      updatedReason: f.updatedReason || '-',
      flagStatus: f.isEnabled ? 'ENABLED' : 'DISABLED',
    })),
  );

  readonly planForm = this.formBuilder.group({
    code: ['GROWTH', Validators.required],
    name: ['', Validators.required],
    baseMonthlyFee: [2490, [Validators.required, Validators.min(0)]],
    monthlyPricePerSeat: [79, [Validators.required, Validators.min(0)]],
    currency: ['THB', Validators.required],
    maxEmployees: [250, [Validators.required, Validators.min(1)]],
    includedModulesCsv: ['core_hrm,attendance,leave,ess_portal', Validators.required],
    isActive: ['true', Validators.required],
  });

  readonly provisionForm = this.formBuilder.group({
    tenantCode: ['', Validators.required],
    tenantName: ['', Validators.required],
    companyCode: ['', Validators.required],
    companyLegalName: ['', Validators.required],
    taxId: [''],
    ssoEmployerCode: [''],
    saasPlanId: ['', Validators.required],
    billingCycle: ['MONTHLY', Validators.required],
    subscriptionStatus: ['ACTIVE', Validators.required],
  });

  readonly flagForm = this.formBuilder.group({
    tenantId: ['', Validators.required],
    moduleKey: ['', Validators.required],
    isEnabled: ['true', Validators.required],
    updatedReason: [''],
  });

  readonly billingForm = this.formBuilder.group({
    tenantId: ['', Validators.required],
    billingMonth: [this.getCurrentYearMonth(), [Validators.required, Validators.pattern(/^\d{4}-\d{2}$/)]],
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      plans: this.platformService.getPlans(),
      subscriptions: this.platformService.getTenantSubscriptions(),
      featureFlags: this.platformService.getFeatureFlags(),
      billingSnapshots: this.platformService.getBillingSnapshots(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.plans.set(res.plans);
          this.subscriptions.set(res.subscriptions);
          this.featureFlags.set(res.featureFlags);
          this.billingSnapshots.set(res.billingSnapshots);
          this.isLoading.set(false);
        },
        error: (err) => {
          this.plans.set([]);
          this.subscriptions.set([]);
          this.featureFlags.set([]);
          this.billingSnapshots.set([]);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลแพลตฟอร์ม SaaS ได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  openCreatePlanDrawer(): void {
    this.formError.set(null);
    this.editingPlanId.set(null);
    this.planForm.controls.code.enable();
    this.planForm.reset({
      code: 'GROWTH',
      name: '',
      baseMonthlyFee: 2490,
      monthlyPricePerSeat: 79,
      currency: 'THB',
      maxEmployees: 250,
      includedModulesCsv: 'core_hrm,attendance,leave,ess_portal',
      isActive: 'true',
    });
    this.isPlanDrawerOpen.set(true);
  }

  openEditPlanDrawer(plan: SaasPlanDto): void {
    this.formError.set(null);
    this.editingPlanId.set(plan.id);
    this.planForm.controls.code.disable();
    this.planForm.reset({
      code: plan.code,
      name: plan.name,
      baseMonthlyFee: plan.baseMonthlyFee,
      monthlyPricePerSeat: plan.monthlyPricePerSeat,
      currency: plan.currency,
      maxEmployees: plan.maxEmployees,
      includedModulesCsv: plan.includedModulesCsv,
      isActive: plan.isActive ? 'true' : 'false',
    });
    this.isPlanDrawerOpen.set(true);
  }

  submitPlan(): void {
    if (this.planForm.invalid) {
      this.planForm.markAllAsTouched();
      return;
    }

    const raw = this.planForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    const editId = this.editingPlanId();
    const request$ = editId
      ? this.platformService.updatePlan(editId, {
          name: raw.name!,
          monthlyPricePerSeat: Number(raw.monthlyPricePerSeat),
          baseMonthlyFee: Number(raw.baseMonthlyFee),
          maxEmployees: Number(raw.maxEmployees),
          includedModulesCsv: raw.includedModulesCsv!,
          isActive: raw.isActive === 'true',
        })
      : this.platformService.createPlan({
          code: raw.code!,
          name: raw.name!,
          monthlyPricePerSeat: Number(raw.monthlyPricePerSeat),
          baseMonthlyFee: Number(raw.baseMonthlyFee),
          currency: raw.currency!,
          maxEmployees: Number(raw.maxEmployees),
          includedModulesCsv: raw.includedModulesCsv!,
          isActive: raw.isActive === 'true',
        });

    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.isPlanDrawerOpen.set(false);
        this.feedbackMessage.set(
          editId ? 'อัปเดตแพ็กเกจ SaaS เรียบร้อยแล้ว' : 'สร้างแพ็กเกจ SaaS เรียบร้อยแล้ว',
        );
        this.loadData();
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.formError.set(extractProblemDetailsMessage(err, 'บันทึกแพ็กเกจ SaaS ไม่สำเร็จ'));
      },
    });
  }

  openProvisionDrawer(): void {
    this.formError.set(null);
    this.provisionForm.reset({
      tenantCode: '',
      tenantName: '',
      companyCode: '',
      companyLegalName: '',
      taxId: '',
      ssoEmployerCode: '',
      saasPlanId: this.plans()[0]?.id ?? '',
      billingCycle: 'MONTHLY',
      subscriptionStatus: 'ACTIVE',
    });
    this.isProvisionDrawerOpen.set(true);
  }

  submitProvisionTenant(): void {
    if (this.provisionForm.invalid) {
      this.provisionForm.markAllAsTouched();
      return;
    }

    const raw = this.provisionForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.platformService
      .provisionTenant({
        tenantCode: raw.tenantCode!,
        tenantName: raw.tenantName!,
        companyCode: raw.companyCode!,
        companyLegalName: raw.companyLegalName!,
        taxId: raw.taxId || null,
        ssoEmployerCode: raw.ssoEmployerCode || null,
        saasPlanId: raw.saasPlanId!,
        billingCycle: raw.billingCycle!,
        subscriptionStatus: raw.subscriptionStatus!,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSubmitting.set(false);
          this.isProvisionDrawerOpen.set(false);
          this.feedbackMessage.set(
            `Provision องค์กร ${created.tenantCode} พร้อมบริษัทเริ่มต้นและ Feature Flags เรียบร้อยแล้ว`,
          );
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'Provision องค์กรไม่สำเร็จ'));
        },
      });
  }

  openFlagDrawer(flag?: TenantFeatureFlagDto): void {
    this.formError.set(null);
    this.flagForm.reset({
      tenantId: flag?.tenantId ?? (this.selectedTenantFilter() || this.subscriptions()[0]?.tenantId || ''),
      moduleKey: flag?.moduleKey ?? '',
      isEnabled: flag ? (flag.isEnabled ? 'true' : 'false') : 'true',
      updatedReason: flag?.updatedReason ?? '',
    });
    this.isFlagDrawerOpen.set(true);
  }

  toggleFeatureFlag(flag: TenantFeatureFlagDto): void {
    this.platformService
      .upsertFeatureFlag({
        tenantId: flag.tenantId,
        moduleKey: flag.moduleKey,
        isEnabled: !flag.isEnabled,
        updatedReason: !flag.isEnabled ? 'Enabled by SuperAdmin' : 'Disabled by SuperAdmin',
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(
            `${!flag.isEnabled ? 'เปิด' : 'ปิด'}ใช้งานโมดูล ${flag.moduleKey} ของ ${flag.tenantCode} แล้ว`,
          );
          this.loadData();
        },
        error: (err) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดต Feature Flag ได้'),
          );
        },
      });
  }

  submitFlag(): void {
    if (this.flagForm.invalid) {
      this.flagForm.markAllAsTouched();
      return;
    }

    const raw = this.flagForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.platformService
      .upsertFeatureFlag({
        tenantId: raw.tenantId!,
        moduleKey: raw.moduleKey!,
        isEnabled: raw.isEnabled === 'true',
        updatedReason: raw.updatedReason || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isFlagDrawerOpen.set(false);
          this.feedbackMessage.set('บันทึก Feature Flag เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'บันทึก Feature Flag ไม่สำเร็จ'));
        },
      });
  }

  openBillingDrawer(): void {
    this.formError.set(null);
    this.billingForm.reset({
      tenantId: this.subscriptions()[0]?.tenantId ?? '',
      billingMonth: this.getCurrentYearMonth(),
    });
    this.isBillingDrawerOpen.set(true);
  }

  submitGenerateBilling(): void {
    if (this.billingForm.invalid) {
      this.billingForm.markAllAsTouched();
      return;
    }

    const raw = this.billingForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.platformService
      .generateBillingSnapshot({
        tenantId: raw.tenantId!,
        billingMonth: raw.billingMonth!,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (snap) => {
          this.isSubmitting.set(false);
          this.isBillingDrawerOpen.set(false);
          this.feedbackMessage.set(
            `สร้างบิล ${snap.billingMonth} สำหรับ ${snap.tenantCode} (${snap.activeEmployeeCount} ที่นั่ง) เรียบร้อยแล้ว`,
          );
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'สร้างบิลรายหัวไม่สำเร็จ'));
        },
      });
  }

  updateBillingStatus(snapshot: TenantBillingSnapshotDto, nextStatus: 'ISSUED' | 'PAID'): void {
    this.platformService
      .updateBillingSnapshotStatus(snapshot.id, nextStatus)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(
            `อัปเดตสถานะบิล ${snapshot.billingMonth} (${snapshot.tenantCode}) เป็น ${nextStatus} แล้ว`,
          );
          this.loadData();
        },
        error: (err) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตสถานะบิลได้'),
          );
        },
      });
  }

  splitModules(csv: string): string[] {
    return csv
      .split(',')
      .map((s) => s.trim())
      .filter((s) => s.length > 0);
  }

  formatCurrency(amount: number): string {
    return formatCurrencyAmount(amount);
  }

  formatDate(value: string): string {
    return formatThaiDate(value);
  }

  getStatusTone(status: string): StatusTone {
    switch (status) {
      case 'ACTIVE':
      case 'ENABLED':
      case 'PAID':
        return 'success';
      case 'TRIAL':
      case 'ISSUED':
        return 'info';
      case 'PAST_DUE':
      case 'DRAFT':
        return 'warning';
      case 'SUSPENDED':
      case 'INACTIVE':
      case 'DISABLED':
        return 'danger';
      default:
        return 'neutral';
    }
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'ACTIVE':
        return 'ใช้งานปกติ';
      case 'TRIAL':
        return 'ทดลองใช้';
      case 'PAST_DUE':
        return 'ค้างชำระ';
      case 'SUSPENDED':
        return 'ระงับชั่วคราว';
      case 'INACTIVE':
        return 'ปิดใช้งาน';
      case 'ENABLED':
        return 'เปิดใช้งาน';
      case 'DISABLED':
        return 'ปิดใช้งาน';
      case 'DRAFT':
        return 'ร่าง (Draft)';
      case 'ISSUED':
        return 'ออกบิลแล้ว';
      case 'PAID':
        return 'ชำระแล้ว';
      default:
        return status;
    }
  }

  private getCurrentYearMonth(): string {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    return `${year}-${month}`;
  }
}
