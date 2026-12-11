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
import { AppLocale, I18nService } from '../../../../core/i18n/i18n.service';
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
import { IntegrationsService } from '../../data-access/integrations.service';
import {
  AccountingExportLogDto,
  AccountingGlMappingDto,
  BiometricDeviceDto,
  IntegrationsBranchOptionDto,
  IntegrationsPayrollPeriodOptionDto,
  SsoProviderConfigDto,
} from '../../models/integrations.models';

type IntegrationsTab = 'sso' | 'biometric' | 'gl' | 'i18n';

@Component({
  selector: 'app-integrations-page',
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
  templateUrl: './integrations-page.component.html',
  styleUrl: './integrations-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class IntegrationsPageComponent implements OnInit {
  private readonly integrationsService = inject(IntegrationsService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  readonly i18n = inject(I18nService);

  readonly activeTab = signal<IntegrationsTab>('sso');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly glSubView = signal<'mappings' | 'history'>('mappings');
  readonly searchQuery = signal('');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackMessage = signal<string | null>(null);

  readonly ssoConfigs = signal<SsoProviderConfigDto[]>([]);
  readonly biometricDevices = signal<BiometricDeviceDto[]>([]);
  readonly glMappings = signal<AccountingGlMappingDto[]>([]);
  readonly exportLogs = signal<AccountingExportLogDto[]>([]);

  readonly branches = signal<IntegrationsBranchOptionDto[]>([]);
  readonly payrollPeriods = signal<IntegrationsPayrollPeriodOptionDto[]>([]);
  readonly ssoProviderTypes = signal<string[]>([]);
  readonly biometricVendors = signal<string[]>([]);
  readonly accountingTargetSystems = signal<string[]>([]);
  readonly glEntrySides = signal<string[]>([]);

  readonly isSsoDrawerOpen = signal(false);
  readonly isDeviceDrawerOpen = signal(false);
  readonly isGlMappingDrawerOpen = signal(false);
  readonly isGlExportDrawerOpen = signal(false);
  readonly editingSsoId = signal<string | null>(null);
  readonly editingGlMappingId = signal<string | null>(null);
  readonly isSubmitting = signal(false);
  readonly syncingDeviceId = signal<string | null>(null);
  readonly formError = signal<string | null>(null);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly ssoPage = signal(1);
  readonly biometricPage = signal(1);
  readonly glMappingsPage = signal(1);
  readonly exportLogsPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('integrations.manage'));

  readonly enabledSsoCount = computed(() =>
    this.ssoConfigs().filter((x) => x.isEnabled).length,
  );
  readonly activeDeviceCount = computed(() =>
    this.biometricDevices().filter((x) => x.isActive).length,
  );
  readonly activeGlMappingCount = computed(() =>
    this.glMappings().filter((x) => x.isActive).length,
  );

  readonly filteredSsoConfigs = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const list = this.ssoConfigs();
    if (!q) {
      return list;
    }
    return list.filter(
      (item) =>
        item.displayName.toLowerCase().includes(q) ||
        item.providerType.toLowerCase().includes(q) ||
        item.clientId.toLowerCase().includes(q) ||
        item.issuerUrl.toLowerCase().includes(q),
    );
  });

  readonly filteredBiometricDevices = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const list = this.biometricDevices();
    if (!q) {
      return list;
    }
    return list.filter(
      (d) =>
        d.deviceName.toLowerCase().includes(q) ||
        d.deviceCode.toLowerCase().includes(q) ||
        d.vendor.toLowerCase().includes(q) ||
        (d.branchName ?? '').toLowerCase().includes(q) ||
        (d.ipAddress ?? '').toLowerCase().includes(q),
    );
  });

  readonly filteredGlMappings = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const list = this.glMappings();
    if (!q) {
      return list;
    }
    return list.filter(
      (m) =>
        m.glAccountCode.toLowerCase().includes(q) ||
        m.glAccountName.toLowerCase().includes(q) ||
        m.payrollComponentCode.toLowerCase().includes(q) ||
        m.targetSystem.toLowerCase().includes(q),
    );
  });

  readonly filteredExportLogs = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const list = this.exportLogs();
    if (!q) {
      return list;
    }
    return list.filter(
      (l) =>
        l.targetSystem.toLowerCase().includes(q) ||
        l.periodCode.toLowerCase().includes(q) ||
        l.status.toLowerCase().includes(q),
    );
  });

  readonly isEmptyCurrentTab = computed(() => {
    const tab = this.activeTab();
    if (tab === 'sso') {
      return this.ssoConfigs().length === 0;
    }
    if (tab === 'biometric') {
      return this.biometricDevices().length === 0;
    }
    if (tab === 'gl') {
      if (this.glSubView() === 'mappings') {
        return this.glMappings().length === 0;
      }
      return this.exportLogs().length === 0;
    }
    return false;
  });

  readonly ssoTypeOptions = computed<SelectDropdownOption[]>(() =>
    this.ssoProviderTypes().map((item) => ({ value: item, label: item })),
  );

  readonly vendorOptions = computed<SelectDropdownOption[]>(() =>
    this.biometricVendors().map((item) => ({ value: item, label: item })),
  );

  readonly branchOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ไม่ระบุสาขา' },
    ...this.branches().map((b) => ({ value: b.id, label: `${b.code} — ${b.name}` })),
  ]);

  readonly targetSystemOptions = computed<SelectDropdownOption[]>(() =>
    this.accountingTargetSystems().map((item) => ({ value: item, label: item })),
  );

  readonly entrySideOptions = computed<SelectDropdownOption[]>(() =>
    this.glEntrySides().map((item) => ({ value: item, label: item })),
  );

  readonly payrollPeriodOptions = computed<SelectDropdownOption[]>(() =>
    this.payrollPeriods().map((p) => ({
      value: p.id,
      label: `${p.periodCode} (${p.status})`,
    })),
  );

  readonly ssoColumns: DataTableColumn[] = [
    { key: 'providerType', label: 'โปรโตคอล', sortable: true },
    { key: 'displayName', label: 'ชื่อผู้ให้บริการ', sortable: true },
    { key: 'issuerUrl', label: 'Issuer URL', sortable: false },
    { key: 'clientId', label: 'Client ID', sortable: false },
    { key: 'isEnabled', label: 'สถานะ', sortable: true },
  ];

  readonly biometricColumns: DataTableColumn[] = [
    { key: 'deviceCode', label: 'รหัสเครื่อง', sortable: true },
    { key: 'deviceName', label: 'ชื่อเครื่องสแกน', sortable: true },
    { key: 'vendor', label: 'ผู้ผลิต', sortable: true },
    { key: 'branchName', label: 'สาขา', sortable: true },
    { key: 'ipAddress', label: 'IP Address', sortable: false },
    { key: 'lastSyncAtUtc', label: 'ซิงค์ล่าสุด', sortable: true },
    { key: 'isActive', label: 'สถานะ', sortable: true },
  ];

  readonly glMappingColumns: DataTableColumn[] = [
    { key: 'targetSystem', label: 'ระบบบัญชี', sortable: true },
    { key: 'payrollComponentCode', label: 'รหัสรายการเงินเดือน', sortable: true },
    { key: 'glAccountCode', label: 'รหัสบัญชี GL', sortable: true },
    { key: 'glAccountName', label: 'ชื่อบัญชี GL', sortable: false },
    { key: 'entrySide', label: 'ฝั่งบัญชี', sortable: true },
    { key: 'costCenterCode', label: 'Cost Center', sortable: false },
    { key: 'isActive', label: 'สถานะ', sortable: true },
  ];

  readonly exportLogColumns: DataTableColumn[] = [
    { key: 'periodCode', label: 'งวดเงินเดือน', sortable: true },
    { key: 'targetSystem', label: 'ระบบบัญชี', sortable: true },
    { key: 'totalDebit', label: 'ยอดเดบิต', sortable: true, align: 'right' },
    { key: 'totalCredit', label: 'ยอดเครดิต', sortable: true, align: 'right' },
    { key: 'entryCount', label: 'จำนวนรายการ', sortable: true, align: 'right' },
    { key: 'status', label: 'สถานะ', sortable: true },
    { key: 'exportedAtUtc', label: 'วันที่ส่งออก', sortable: true },
  ];

  readonly ssoForm = this.formBuilder.nonNullable.group({
    providerType: ['OIDC', Validators.required],
    displayName: ['', Validators.required],
    issuerUrl: ['', Validators.required],
    clientId: ['', Validators.required],
    metadataUrl: [''],
    isEnabled: [true],
    autoProvisionUsers: [false],
  });

  readonly deviceForm = this.formBuilder.nonNullable.group({
    deviceCode: ['', Validators.required],
    deviceName: ['', Validators.required],
    vendor: ['ZKTECO', Validators.required],
    branchId: [''],
    ipAddress: [''],
    webhookSecret: [''],
    isActive: [true],
  });

  readonly glMappingForm = this.formBuilder.nonNullable.group({
    targetSystem: ['FLOWACCOUNT', Validators.required],
    payrollComponentCode: ['', Validators.required],
    glAccountCode: ['', Validators.required],
    glAccountName: ['', Validators.required],
    entrySide: ['DEBIT', Validators.required],
    costCenterCode: [''],
    isActive: [true],
  });

  readonly glExportForm = this.formBuilder.nonNullable.group({
    payrollPeriodId: ['', Validators.required],
    targetSystem: ['FLOWACCOUNT', Validators.required],
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      options: this.integrationsService.getOptions(),
      sso: this.integrationsService.getSsoConfigs(),
      devices: this.integrationsService.getBiometricDevices(),
      mappings: this.integrationsService.getGlMappings(),
      logs: this.integrationsService.getExportLogs(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ options, sso, devices, mappings, logs }) => {
          this.branches.set([...options.branches]);
          this.payrollPeriods.set([...options.payrollPeriods]);
          this.ssoProviderTypes.set([...options.ssoProviderTypes]);
          this.biometricVendors.set([...options.biometricVendors]);
          this.accountingTargetSystems.set([...options.accountingTargetSystems]);
          this.glEntrySides.set([...options.glEntrySides]);

          this.ssoConfigs.set(sso);
          this.biometricDevices.set(devices);
          this.glMappings.set(mappings);
          this.exportLogs.set(logs);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.ssoConfigs.set([]);
          this.biometricDevices.set([]);
          this.glMappings.set([]);
          this.exportLogs.set([]);
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลการเชื่อมต่อระบบได้'));
          this.isLoading.set(false);
        },
      });
  }

  setLocale(locale: AppLocale): void {
    this.i18n.setLocale(locale);
    this.feedbackMessage.set(
      this.i18n.t(
        'เปลี่ยนภาษาหน้าจอเป็นภาษาไทยแล้ว',
        'Display language switched to English',
      ),
    );
  }

  openSsoDrawer(existing?: SsoProviderConfigDto): void {
    this.formError.set(null);
    if (existing) {
      this.editingSsoId.set(existing.id);
      this.ssoForm.reset({
        providerType: existing.providerType,
        displayName: existing.displayName,
        issuerUrl: existing.issuerUrl,
        clientId: existing.clientId,
        metadataUrl: existing.metadataUrl ?? '',
        isEnabled: existing.isEnabled,
        autoProvisionUsers: existing.autoProvisionUsers,
      });
    } else {
      this.editingSsoId.set(null);
      const defaultType = this.ssoProviderTypes()[0] ?? 'OIDC';
      this.ssoForm.reset({
        providerType: defaultType,
        displayName: '',
        issuerUrl: '',
        clientId: '',
        metadataUrl: '',
        isEnabled: true,
        autoProvisionUsers: false,
      });
    }
    this.isSsoDrawerOpen.set(true);
  }

  submitSsoConfig(): void {
    if (this.ssoForm.invalid || this.isSubmitting()) {
      this.ssoForm.markAllAsTouched();
      return;
    }

    const raw = this.ssoForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.integrationsService
      .upsertSsoConfig({
        id: this.editingSsoId(),
        providerType: raw.providerType,
        displayName: raw.displayName.trim(),
        issuerUrl: raw.issuerUrl.trim(),
        clientId: raw.clientId.trim(),
        metadataUrl: raw.metadataUrl.trim() ? raw.metadataUrl.trim() : null,
        isEnabled: raw.isEnabled,
        autoProvisionUsers: raw.autoProvisionUsers,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isSsoDrawerOpen.set(false);
          this.feedbackMessage.set(
            this.i18n.t('บันทึกการตั้งค่า SSO เรียบร้อย', 'SSO configuration saved'),
          );
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกการตั้งค่า SSO ได้'));
        },
      });
  }

  toggleSsoConfig(item: SsoProviderConfigDto): void {
    this.integrationsService
      .toggleSsoConfig(item.id, !item.isEnabled)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(
            this.i18n.t('อัปเดตสถานะ SSO เรียบร้อย', 'SSO status updated'),
          );
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถเปลี่ยนสถานะ SSO ได้'));
        },
      });
  }

  openDeviceDrawer(): void {
    this.formError.set(null);
    const defaultVendor = this.biometricVendors()[0] ?? 'ZKTECO';
    this.deviceForm.reset({
      deviceCode: '',
      deviceName: '',
      vendor: defaultVendor,
      branchId: this.branches()[0]?.id ?? '',
      ipAddress: '',
      webhookSecret: '',
      isActive: true,
    });
    this.isDeviceDrawerOpen.set(true);
  }

  submitDevice(): void {
    if (this.deviceForm.invalid || this.isSubmitting()) {
      this.deviceForm.markAllAsTouched();
      return;
    }

    const raw = this.deviceForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.integrationsService
      .createBiometricDevice({
        deviceCode: raw.deviceCode.trim(),
        deviceName: raw.deviceName.trim(),
        vendor: raw.vendor,
        branchId: raw.branchId.trim() ? raw.branchId.trim() : null,
        ipAddress: raw.ipAddress.trim() ? raw.ipAddress.trim() : null,
        webhookSecret: raw.webhookSecret.trim() ? raw.webhookSecret.trim() : null,
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isDeviceDrawerOpen.set(false);
          this.feedbackMessage.set(
            this.i18n.t('เพิ่มเครื่องสแกนเวลาเรียบร้อย', 'Biometric device registered'),
          );
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถเพิ่มเครื่องสแกนเวลาได้'));
        },
      });
  }

  syncDevice(device: BiometricDeviceDto): void {
    if (this.syncingDeviceId() !== null) {
      return;
    }
    this.syncingDeviceId.set(device.id);
    this.integrationsService
      .syncBiometricDevice(device.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.syncingDeviceId.set(null);
          this.feedbackMessage.set(
            this.i18n.t(
              `ซิงค์เครื่อง ${device.deviceCode} เรียบร้อย`,
              `Synced device ${device.deviceCode}`,
            ),
          );
          this.loadData();
        },
        error: (err: unknown) => {
          this.syncingDeviceId.set(null);
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถซิงค์เครื่องสแกนเวลาได้'));
        },
      });
  }

  openGlMappingDrawer(existing?: AccountingGlMappingDto): void {
    this.formError.set(null);
    if (existing) {
      this.editingGlMappingId.set(existing.id);
      this.glMappingForm.reset({
        targetSystem: existing.targetSystem,
        payrollComponentCode: existing.payrollComponentCode,
        glAccountCode: existing.glAccountCode,
        glAccountName: existing.glAccountName,
        entrySide: existing.entrySide,
        costCenterCode: existing.costCenterCode ?? '',
        isActive: existing.isActive,
      });
    } else {
      this.editingGlMappingId.set(null);
      const defaultSystem = this.accountingTargetSystems()[0] ?? 'FLOWACCOUNT';
      const defaultSide = this.glEntrySides()[0] ?? 'DEBIT';
      this.glMappingForm.reset({
        targetSystem: defaultSystem,
        payrollComponentCode: '',
        glAccountCode: '',
        glAccountName: '',
        entrySide: defaultSide,
        costCenterCode: '',
        isActive: true,
      });
    }
    this.isGlMappingDrawerOpen.set(true);
  }

  submitGlMapping(): void {
    if (this.glMappingForm.invalid || this.isSubmitting()) {
      this.glMappingForm.markAllAsTouched();
      return;
    }

    const raw = this.glMappingForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.integrationsService
      .upsertGlMapping({
        id: this.editingGlMappingId(),
        targetSystem: raw.targetSystem,
        payrollComponentCode: raw.payrollComponentCode.trim(),
        glAccountCode: raw.glAccountCode.trim(),
        glAccountName: raw.glAccountName.trim(),
        entrySide: raw.entrySide,
        costCenterCode: raw.costCenterCode.trim() ? raw.costCenterCode.trim() : null,
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isGlMappingDrawerOpen.set(false);
          this.feedbackMessage.set(
            this.i18n.t('บันทึกผังบัญชี GL เรียบร้อย', 'GL mapping saved'),
          );
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกผังบัญชี GL ได้'));
        },
      });
  }

  deleteGlMapping(mapping: AccountingGlMappingDto): void {
    this.integrationsService
      .deleteGlMapping(mapping.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(
            this.i18n.t('ลบผังบัญชี GL เรียบร้อย', 'GL mapping deleted'),
          );
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถลบผังบัญชี GL ได้'));
        },
      });
  }

  openGlExportDrawer(): void {
    this.formError.set(null);
    const defaultPeriodId = this.payrollPeriods()[0]?.id ?? '';
    const defaultSystem = this.accountingTargetSystems()[0] ?? 'FLOWACCOUNT';
    this.glExportForm.reset({
      payrollPeriodId: defaultPeriodId,
      targetSystem: defaultSystem,
    });
    this.isGlExportDrawerOpen.set(true);
  }

  submitGlExport(): void {
    if (this.glExportForm.invalid || this.isSubmitting()) {
      this.glExportForm.markAllAsTouched();
      return;
    }

    const raw = this.glExportForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.integrationsService
      .runGlExport({
        payrollPeriodId: raw.payrollPeriodId,
        targetSystem: raw.targetSystem,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isGlExportDrawerOpen.set(false);
          this.feedbackMessage.set(
            this.i18n.t('ส่งออกข้อมูลบัญชี GL เรียบร้อย', 'GL export completed'),
          );
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถส่งออกข้อมูลบัญชี GL ได้'));
        },
      });
  }

  formatDate(value: string | null | undefined): string {
    if (!value) {
      return '-';
    }
    return formatThaiDate(value);
  }

  formatCurrency(value: number | null | undefined): string {
    if (value === null || value === undefined) {
      return '-';
    }
    return formatCurrencyAmount(value);
  }

  getActiveLabel(isActive: boolean): string {
    if (isActive) {
      return this.i18n.t('เปิดใช้งาน', 'Enabled');
    }
    return this.i18n.t('ปิดใช้งาน', 'Disabled');
  }

  getActiveTone(isActive: boolean): StatusTone {
    return isActive ? 'success' : 'neutral';
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'EXPORTED':
        return this.i18n.t('ส่งออกแล้ว', 'Exported');
      case 'GENERATED':
        return this.i18n.t('สร้างรายการแล้ว', 'Generated');
      case 'FAILED':
        return this.i18n.t('ล้มเหลว', 'Failed');
      default:
        return status;
    }
  }

  getStatusTone(status: string): StatusTone {
    switch (status) {
      case 'EXPORTED':
        return 'success';
      case 'GENERATED':
        return 'info';
      case 'FAILED':
        return 'danger';
      default:
        return 'neutral';
    }
  }
}
