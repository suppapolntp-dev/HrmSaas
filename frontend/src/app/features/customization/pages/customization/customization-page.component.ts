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
import { formatThaiDateTime } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { CustomizationService } from '../../data-access/customization.service';
import {
  CustomFieldDefinitionDto,
  TenantWebhookDto,
  WebhookDeliveryLogDto,
} from '../../models/customization.models';

type CustomizationTab = 'custom-fields' | 'webhooks' | 'delivery-logs';

@Component({
  selector: 'app-customization-page',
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
  templateUrl: './customization-page.component.html',
  styleUrl: './customization-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CustomizationPageComponent implements OnInit {
  private readonly customizationService = inject(CustomizationService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<CustomizationTab>('custom-fields');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly selectedEntityFilter = signal<string>('');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackMessage = signal<string | null>(null);

  readonly customFields = signal<CustomFieldDefinitionDto[]>([]);
  readonly webhooks = signal<TenantWebhookDto[]>([]);
  readonly deliveryLogs = signal<WebhookDeliveryLogDto[]>([]);

  readonly isCustomFieldDrawerOpen = signal(false);
  readonly isWebhookDrawerOpen = signal(false);
  readonly isLogDrawerOpen = signal(false);
  readonly selectedDeliveryLog = signal<WebhookDeliveryLogDto | null>(null);
  readonly isSubmitting = signal(false);
  readonly testingWebhookId = signal<string | null>(null);
  readonly formError = signal<string | null>(null);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly customFieldsPage = signal(1);
  readonly webhooksPage = signal(1);
  readonly logsPage = signal(1);

  readonly canManage = computed(() =>
    this.authSessionStore.hasPermission('settings.customization.manage'),
  );

  openDeliveryLogDrawer(log: WebhookDeliveryLogDto): void {
    this.selectedDeliveryLog.set(log);
    this.isLogDrawerOpen.set(true);
  }

  formatPayloadJson(raw: string): string {
    try {
      return JSON.stringify(JSON.parse(raw), null, 2);
    } catch {
      return raw;
    }
  }

  readonly entityFilterOptions: readonly SelectDropdownOption[] = [
    { value: '', label: 'ทุกเอนทิตี (All Entities)' },
    { value: 'EMPLOYEE', label: 'พนักงาน (EMPLOYEE)' },
    { value: 'LEAVE', label: 'การลา (LEAVE)' },
    { value: 'EXPENSE', label: 'เบิกค่าใช้จ่าย (EXPENSE)' },
  ];

  readonly entityNameOptions: readonly SelectDropdownOption[] = [
    { value: 'EMPLOYEE', label: 'พนักงาน (EMPLOYEE)' },
    { value: 'LEAVE', label: 'การลา (LEAVE)' },
    { value: 'EXPENSE', label: 'เบิกค่าใช้จ่าย (EXPENSE)' },
  ];

  readonly dataTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'TEXT', label: 'ข้อความ (TEXT)' },
    { value: 'NUMBER', label: 'ตัวเลข (NUMBER)' },
    { value: 'DATE', label: 'วันที่ (DATE)' },
    { value: 'BOOLEAN', label: 'ใช่/ไม่ใช่ (BOOLEAN)' },
    { value: 'SELECT', label: 'ตัวเลือก (SELECT)' },
  ];

  readonly filteredCustomFields = computed(() => {
    const filter = this.selectedEntityFilter();
    const list = this.customFields();
    if (!filter) {
      return list;
    }
    return list.filter((item) => item.entityName === filter);
  });

  readonly activeCustomFieldCount = computed(
    () => this.customFields().filter((item) => item.isActive).length,
  );

  readonly activeWebhookCount = computed(
    () => this.webhooks().filter((item) => item.isActive).length,
  );

  readonly successfulDeliveryRate = computed(() => {
    const logs = this.deliveryLogs();
    if (logs.length === 0) {
      return 0;
    }
    const successCount = logs.filter((item) => item.isSuccess).length;
    return Math.round((successCount / logs.length) * 100);
  });

  readonly isEmptyCurrentTab = computed(() => {
    const tab = this.activeTab();
    if (tab === 'custom-fields') {
      return this.filteredCustomFields().length === 0;
    }
    if (tab === 'webhooks') {
      return this.webhooks().length === 0;
    }
    return this.deliveryLogs().length === 0;
  });

  readonly customFieldColumns: readonly DataTableColumn[] = [
    { key: 'entityName', label: 'เอนทิตี', sortable: true },
    { key: 'fieldKey', label: 'รหัสฟิลด์', sortable: true },
    { key: 'displayLabel', label: 'ชื่อแสดงผล', sortable: true },
    { key: 'dataType', label: 'ชนิดข้อมูล', sortable: true },
    { key: 'isRequiredLabel', label: 'บังคับกรอก', sortable: false },
    { key: 'statusLabel', label: 'สถานะ', sortable: true },
  ];

  readonly customFieldTableRows = computed(() =>
    this.filteredCustomFields().map((item) => ({
      ...item,
      isRequiredLabel: item.isRequired ? 'บังคับ' : 'ไม่บังคับ',
      statusLabel: item.isActive ? 'เปิดใช้งาน' : 'ปิดใช้งาน',
      statusTone: item.isActive ? 'success' : 'neutral',
    })),
  );

  readonly webhookColumns: readonly DataTableColumn[] = [
    { key: 'name', label: 'ชื่อ Webhook', sortable: true },
    { key: 'targetUrl', label: 'Target URL', sortable: false },
    { key: 'eventTypesCsv', label: 'เหตุการณ์ที่รับฟัง', sortable: false },
    { key: 'lastTriggeredDisplay', label: 'ส่งล่าสุด', sortable: true },
    { key: 'statusLabel', label: 'สถานะ', sortable: true },
  ];

  readonly webhookTableRows = computed(() =>
    this.webhooks().map((item) => ({
      ...item,
      lastTriggeredDisplay: formatThaiDateTime(item.lastTriggeredAtUtc),
      statusLabel: item.isActive ? 'เปิดใช้งาน' : 'ปิดใช้งาน',
      statusTone: item.isActive ? 'success' : 'neutral',
    })),
  );

  readonly logColumns: readonly DataTableColumn[] = [
    { key: 'attemptedDisplay', label: 'เวลาที่ส่ง', sortable: true },
    { key: 'webhookName', label: 'Webhook', sortable: true },
    { key: 'eventType', label: 'Event Type', sortable: true },
    { key: 'httpStatusCode', label: 'HTTP Status', isNumeric: true, align: 'right', sortable: true },
    { key: 'statusLabel', label: 'ผลลัพธ์', sortable: true },
  ];

  readonly logTableRows = computed(() =>
    this.deliveryLogs().map((item) => ({
      ...item,
      attemptedDisplay: formatThaiDateTime(item.attemptedAtUtc),
      statusLabel: item.isSuccess ? 'สำเร็จ' : 'ล้มเหลว',
      statusTone: item.isSuccess ? 'success' : 'danger',
    })),
  );

  readonly customFieldForm = this.formBuilder.nonNullable.group({
    entityName: ['EMPLOYEE', [Validators.required]],
    fieldKey: ['', [Validators.required, Validators.maxLength(80)]],
    displayLabel: ['', [Validators.required, Validators.maxLength(120)]],
    dataType: ['TEXT', [Validators.required]],
    validationSchemaJson: ['{}', [Validators.required]],
    isRequired: [false],
    isActive: [true],
    sortOrder: [10, [Validators.required, Validators.min(0)]],
  });

  readonly webhookForm = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(120)]],
    targetUrl: ['', [Validators.required, Validators.maxLength(500)]],
    eventTypesCsv: ['employee.created,leave.approved', [Validators.required, Validators.maxLength(500)]],
    secret: [''],
    isActive: [true],
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      customFields: this.customizationService.getCustomFields(),
      webhooks: this.customizationService.getWebhooks(),
      logs: this.customizationService.getWebhookDeliveryLogs(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.customFields.set(res.customFields);
          this.webhooks.set(res.webhooks);
          this.deliveryLogs.set(res.logs);
          this.isLoading.set(false);
        },
        error: (err) => {
          this.customFields.set([]);
          this.webhooks.set([]);
          this.deliveryLogs.set([]);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลฟิลด์เสริมและ Webhooks ได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  openCustomFieldDrawer(): void {
    this.formError.set(null);
    this.customFieldForm.reset({
      entityName: this.selectedEntityFilter() || 'EMPLOYEE',
      fieldKey: '',
      displayLabel: '',
      dataType: 'TEXT',
      validationSchemaJson: '{}',
      isRequired: false,
      isActive: true,
      sortOrder: 10,
    });
    this.isCustomFieldDrawerOpen.set(true);
  }

  submitCustomField(): void {
    if (this.customFieldForm.invalid) {
      this.customFieldForm.markAllAsTouched();
      return;
    }

    const raw = this.customFieldForm.getRawValue();
    try {
      JSON.parse(raw.validationSchemaJson);
    } catch {
      this.formError.set('Validation Schema ต้องเป็น JSON ที่ถูกต้อง (เช่น {"maxLength": 100})');
      return;
    }

    this.isSubmitting.set(true);
    this.formError.set(null);

    this.customizationService
      .createCustomField({
        entityName: raw.entityName,
        fieldKey: raw.fieldKey.trim(),
        displayLabel: raw.displayLabel.trim(),
        dataType: raw.dataType,
        validationSchemaJson: raw.validationSchemaJson.trim(),
        isRequired: raw.isRequired,
        isActive: raw.isActive,
        sortOrder: Number(raw.sortOrder),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isCustomFieldDrawerOpen.set(false);
          this.feedbackMessage.set('สร้างฟิลด์เสริมเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถสร้างฟิลด์เสริมได้'),
          );
        },
      });
  }

  toggleCustomField(item: CustomFieldDefinitionDto): void {
    this.customizationService
      .toggleCustomFieldActive(item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.feedbackMessage.set(
            updated.isActive
              ? `เปิดใช้งานฟิลด์ "${updated.displayLabel}" แล้ว`
              : `ปิดใช้งานฟิลด์ "${updated.displayLabel}" แล้ว`,
          );
          this.loadData();
        },
        error: (err) => {
          this.feedbackMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถเปลี่ยนสถานะฟิลด์เสริมได้'),
          );
        },
      });
  }

  deleteCustomField(item: CustomFieldDefinitionDto): void {
    this.customizationService
      .deleteCustomField(item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`ลบฟิลด์ "${item.displayLabel}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.feedbackMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถลบฟิลด์เสริมได้'),
          );
        },
      });
  }

  openWebhookDrawer(): void {
    this.formError.set(null);
    this.webhookForm.reset({
      name: '',
      targetUrl: '',
      eventTypesCsv: 'employee.created,leave.approved',
      secret: '',
      isActive: true,
    });
    this.isWebhookDrawerOpen.set(true);
  }

  submitWebhook(): void {
    if (this.webhookForm.invalid) {
      this.webhookForm.markAllAsTouched();
      return;
    }

    const raw = this.webhookForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.customizationService
      .createWebhook({
        name: raw.name.trim(),
        targetUrl: raw.targetUrl.trim(),
        eventTypesCsv: raw.eventTypesCsv.trim(),
        secret: raw.secret.trim() || null,
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.isWebhookDrawerOpen.set(false);
          this.feedbackMessage.set('เพิ่ม Webhook เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถเพิ่ม Webhook ได้'));
        },
      });
  }

  toggleWebhook(item: TenantWebhookDto): void {
    this.customizationService
      .toggleWebhookActive(item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.feedbackMessage.set(
            updated.isActive
              ? `เปิดใช้งาน Webhook "${updated.name}" แล้ว`
              : `ปิดใช้งาน Webhook "${updated.name}" แล้ว`,
          );
          this.loadData();
        },
        error: (err) => {
          this.feedbackMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถเปลี่ยนสถานะ Webhook ได้'),
          );
        },
      });
  }

  testTriggerWebhook(item: TenantWebhookDto): void {
    this.testingWebhookId.set(item.id);
    this.customizationService
      .testTriggerWebhook(item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (log) => {
          this.testingWebhookId.set(null);
          this.feedbackMessage.set(
            `ทดสอบส่ง Webhook "${item.name}" สำเร็จ (HTTP ${log.httpStatusCode})`,
          );
          this.loadData();
        },
        error: (err) => {
          this.testingWebhookId.set(null);
          this.feedbackMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถทดสอบส่ง Webhook ได้'),
          );
        },
      });
  }

  formatDateTime(value: string | null | undefined): string {
    return formatThaiDateTime(value);
  }

  getActiveTone(isActive: boolean): StatusTone {
    return isActive ? 'success' : 'neutral';
  }

  getActiveLabel(isActive: boolean): string {
    return isActive ? 'เปิดใช้งาน' : 'ปิดใช้งาน';
  }

  getDeliveryTone(isSuccess: boolean): StatusTone {
    return isSuccess ? 'success' : 'danger';
  }

  getDeliveryLabel(isSuccess: boolean): string {
    return isSuccess ? 'สำเร็จ' : 'ล้มเหลว';
  }
}
