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
import { formatThaiDate } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { ComplianceService } from '../../data-access/compliance.service';
import {
  DataRetentionPolicyDto,
  OhsIncidentDto,
  PdpaConsentRecordDto,
  PdpaConsentVersionDto,
} from '../../models/compliance.models';

type ComplianceTab = 'versions' | 'records' | 'retention' | 'ohs';

@Component({
  selector: 'app-compliance-page',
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
  templateUrl: './compliance-page.component.html',
  styleUrl: './compliance-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CompliancePageComponent implements OnInit {
  private readonly complianceService = inject(ComplianceService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<ComplianceTab>('versions');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly consentVersions = signal<PdpaConsentVersionDto[]>([]);
  readonly consentRecords = signal<PdpaConsentRecordDto[]>([]);
  readonly retentionPolicies = signal<DataRetentionPolicyDto[]>([]);
  readonly ohsIncidents = signal<OhsIncidentDto[]>([]);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly versionPage = signal(1);
  readonly recordPage = signal(1);
  readonly retentionPage = signal(1);
  readonly ohsPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('compliance.manage'));

  readonly activeVersionsCount = computed(() => {
    let count = 0;
    for (const v of this.consentVersions()) {
      if (v.isActive) count += 1;
    }
    return count;
  });

  readonly grantedConsentsCount = computed(() => {
    let count = 0;
    for (const r of this.consentRecords()) {
      if (r.status.toUpperCase() === 'GRANTED') count += 1;
    }
    return count;
  });

  readonly openOhsCount = computed(() => {
    let count = 0;
    for (const i of this.ohsIncidents()) {
      if (i.status.toUpperCase() !== 'CLOSED') count += 1;
    }
    return count;
  });

  readonly isEmpty = computed(() => {
    const tab = this.activeTab();
    if (tab === 'versions') return this.consentVersions().length === 0;
    if (tab === 'records') return this.consentRecords().length === 0;
    if (tab === 'retention') return this.retentionPolicies().length === 0;
    return this.ohsIncidents().length === 0;
  });

  readonly consentVersionOptions = computed<SelectDropdownOption[]>(() =>
    this.consentVersions().map((v) => ({
      value: v.id,
      label: `${v.code} v${v.versionNumber} — ${v.title}`,
    })),
  );

  readonly purposeCategoryOptions: readonly SelectDropdownOption[] = [
    { value: 'EMPLOYMENT', label: 'การจ้างงานและบริหารบุคคล' },
    { value: 'RECRUITMENT', label: 'การสรรหาและคัดเลือกบุคลากร' },
    { value: 'PAYROLL_TAX', label: 'เงินเดือน ภาษี และประกันสังคม' },
    { value: 'HEALTH_INSURANCE', label: 'ประกันสุขภาพและสวัสดิการ' },
    { value: 'MARKETING', label: 'การสื่อสารองค์กร' },
  ];

  readonly dataCategoryOptions: readonly SelectDropdownOption[] = [
    { value: 'CANDIDATE_PROFILE', label: 'ข้อมูลผู้สมัครงาน' },
    { value: 'EMPLOYEE_RECORD', label: 'ทะเบียนประวัติพนักงาน' },
    { value: 'PAYSLIP_TAX', label: 'สลิปเงินเดือนและเอกสารภาษี' },
    { value: 'ATTENDANCE_LOG', label: 'บันทึกเวลาเข้า-ออกงาน' },
    { value: 'CCTV_ACCESS', label: 'บันทึกกล้องวงจรปิดและการเข้าออก' },
    { value: 'GRIEVANCE_CASE', label: 'บันทึกข้อร้องเรียน' },
  ];

  readonly retentionActionOptions: readonly SelectDropdownOption[] = [
    { value: 'ANONYMIZE', label: 'ทำให้ไม่สามารถระบุตัวตนได้ (Anonymize)' },
    { value: 'ARCHIVE', label: 'จัดเก็บถาวร (Archive)' },
    { value: 'HARD_DELETE', label: 'ลบถาวร (Hard Delete)' },
  ];

  readonly ohsSeverityOptions: readonly SelectDropdownOption[] = [
    { value: 'NEAR_MISS', label: 'เกือบเกิดอุบัติเหตุ (Near Miss)' },
    { value: 'MINOR', label: 'บาดเจ็บเล็กน้อย (Minor)' },
    { value: 'MEDICAL_TREATMENT', label: 'ต้องพบแพทย์ (Medical Treatment)' },
    { value: 'LOST_TIME', label: 'ต้องหยุดงาน (Lost Time)' },
    { value: 'FATALITY', label: 'เสียชีวิต (Fatality)' },
  ];

  readonly ohsStatusOptions: readonly SelectDropdownOption[] = [
    { value: 'REPORTED', label: 'รับแจ้งเหตุแล้ว' },
    { value: 'INVESTIGATING', label: 'กำลังสอบสวนหาสาเหตุ' },
    { value: 'ACTION_PLANNED', label: 'วางแผนแก้ไขแล้ว' },
    { value: 'CLOSED', label: 'ปิดเคสแล้ว' },
  ];

  readonly versionColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัส', isMono: true },
    { key: 'versionNumber', label: 'เวอร์ชัน', isMono: true },
    { key: 'title', label: 'หัวข้อประกาศ PDPA' },
    { key: 'purposeCategory', label: 'วัตถุประสงค์' },
    { key: 'effectiveFrom', label: 'มีผลตั้งแต่' },
  ];

  readonly recordColumns: DataTableColumn[] = [
    { key: 'subjectName', label: 'ชื่อเจ้าของข้อมูล' },
    { key: 'subjectEmail', label: 'อีเมล' },
    { key: 'versionCode', label: 'รหัสประกาศ', isMono: true },
    { key: 'consentedAt', label: 'วันที่ให้ความยินยอม' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly retentionColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสนโยบาย', isMono: true },
    { key: 'dataCategory', label: 'หมวดหมู่ข้อมูล' },
    { key: 'retentionDays', label: 'ระยะเวลา (วัน)', align: 'right', isNumeric: true },
    { key: 'actionOnExpiry', label: 'เมื่อครบกำหนด' },
    { key: 'legalBasis', label: 'ฐานทางกฎหมาย' },
  ];

  readonly ohsColumns: DataTableColumn[] = [
    { key: 'incidentNumber', label: 'เลขที่เหตุการณ์', isMono: true },
    { key: 'location', label: 'สถานที่เกิดเหตุ' },
    { key: 'severity', label: 'ระดับความรุนแรง' },
    { key: 'workDaysLost', label: 'วันหยุดงาน', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  // Drawers & Forms
  readonly isVersionDrawerOpen = signal(false);
  readonly isRecordDrawerOpen = signal(false);
  readonly isRetentionDrawerOpen = signal(false);
  readonly isOhsReportDrawerOpen = signal(false);
  readonly isOhsUpdateDrawerOpen = signal(false);
  readonly selectedIncident = signal<OhsIncidentDto | null>(null);

  readonly isSaving = signal(false);
  readonly drawerError = signal<string | null>(null);

  readonly versionForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    versionNumber: ['1.0', [Validators.required, Validators.maxLength(20)]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    purposeCategory: ['EMPLOYMENT', [Validators.required]],
    effectiveFrom: [new Date().toISOString().slice(0, 10), [Validators.required]],
    contentMarkdown: ['', [Validators.required]],
    isActive: [true],
  });

  readonly recordForm = this.formBuilder.nonNullable.group({
    consentVersionId: ['', [Validators.required]],
    subjectName: ['', [Validators.required, Validators.maxLength(160)]],
    subjectEmail: ['', [Validators.required, Validators.email]],
  });

  readonly retentionForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    dataCategory: ['CANDIDATE_PROFILE', [Validators.required]],
    retentionDays: [365, [Validators.required, Validators.min(1)]],
    actionOnExpiry: ['ANONYMIZE', [Validators.required]],
    legalBasis: ['', [Validators.required, Validators.maxLength(200)]],
    isActive: [true],
  });

  readonly ohsReportForm = this.formBuilder.nonNullable.group({
    incidentDateTime: [new Date().toISOString().slice(0, 16), [Validators.required]],
    location: ['', [Validators.required, Validators.maxLength(200)]],
    severity: ['MINOR', [Validators.required]],
    description: ['', [Validators.required]],
    workDaysLost: [0, [Validators.required, Validators.min(0)]],
    compensationFundClaimed: [false],
  });

  readonly ohsUpdateForm = this.formBuilder.nonNullable.group({
    status: ['INVESTIGATING', [Validators.required]],
    rootCause: [''],
    correctiveAction: [''],
  });

  ngOnInit(): void {
    this.loadData();
  }

  selectTab(tab: ComplianceTab): void {
    this.activeTab.set(tab);
  }

  formatDate(value: unknown): string {
    return formatThaiDate(String(value ?? ''));
  }

  getStatusTone(status: string): StatusTone {
    const normalized = status.toUpperCase();
    if (normalized === 'GRANTED' || normalized === 'CLOSED' || normalized === 'ACTIVE') {
      return 'success';
    }
    if (normalized === 'WITHDRAWN' || normalized === 'FATALITY' || normalized === 'LOST_TIME') {
      return 'danger';
    }
    if (normalized === 'INVESTIGATING' || normalized === 'ACTION_PLANNED' || normalized === 'REPORTED') {
      return 'warning';
    }
    return 'neutral';
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      versions: this.complianceService.getConsentVersions(true),
      records: this.complianceService.getConsentRecords(),
      retention: this.complianceService.getRetentionPolicies(true),
      incidents: this.complianceService.getOhsIncidents(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.consentVersions.set(res.versions);
          this.consentRecords.set(res.records);
          this.retentionPolicies.set(res.retention);
          this.ohsIncidents.set(res.incidents);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.isLoading.set(false);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูล PDPA และความปลอดภัยได้'),
          );
        },
      });
  }

  openVersionDrawer(): void {
    this.drawerError.set(null);
    this.versionForm.reset({
      code: '',
      versionNumber: '1.0',
      title: '',
      purposeCategory: 'EMPLOYMENT',
      effectiveFrom: new Date().toISOString().slice(0, 10),
      contentMarkdown: '',
      isActive: true,
    });
    this.isVersionDrawerOpen.set(true);
  }

  submitVersionForm(): void {
    if (this.versionForm.invalid) {
      this.versionForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลประกาศความยินยอมให้ครบถ้วน');
      return;
    }

    const raw = this.versionForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.complianceService
      .createConsentVersion({
        code: raw.code.trim(),
        versionNumber: raw.versionNumber.trim(),
        title: raw.title.trim(),
        purposeCategory: raw.purposeCategory,
        effectiveFrom: raw.effectiveFrom,
        contentMarkdown: raw.contentMarkdown.trim(),
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isVersionDrawerOpen.set(false);
          this.feedbackSuccess.set(`สร้างประกาศ PDPA "${created.title}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกประกาศ PDPA ได้'));
        },
      });
  }

  openRecordDrawer(): void {
    this.drawerError.set(null);
    const defaultVersionId = this.consentVersions()[0]?.id ?? '';
    this.recordForm.reset({
      consentVersionId: defaultVersionId,
      subjectName: '',
      subjectEmail: '',
    });
    this.isRecordDrawerOpen.set(true);
  }

  submitRecordForm(): void {
    if (this.recordForm.invalid) {
      this.recordForm.markAllAsTouched();
      this.drawerError.set('กรุณาเลือกเวอร์ชันประกาศและกรอกชื่อ-อีเมลให้ถูกต้อง');
      return;
    }

    const raw = this.recordForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.complianceService
      .recordConsent({
        consentVersionId: raw.consentVersionId,
        employeeId: null,
        subjectEmail: raw.subjectEmail.trim(),
        subjectName: raw.subjectName.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isRecordDrawerOpen.set(false);
          this.feedbackSuccess.set(`บันทึกความยินยอมของ "${created.subjectName}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกความยินยอมได้'));
        },
      });
  }

  withdrawConsent(record: PdpaConsentRecordDto): void {
    this.complianceService
      .withdrawConsent(record.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`ถอนความยินยอมของ "${record.subjectName}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถถอนความยินยอมได้'));
        },
      });
  }

  openRetentionDrawer(): void {
    this.drawerError.set(null);
    this.retentionForm.reset({
      code: '',
      dataCategory: 'CANDIDATE_PROFILE',
      retentionDays: 365,
      actionOnExpiry: 'ANONYMIZE',
      legalBasis: '',
      isActive: true,
    });
    this.isRetentionDrawerOpen.set(true);
  }

  submitRetentionForm(): void {
    if (this.retentionForm.invalid) {
      this.retentionForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลนโยบายเก็บรักษาข้อมูลให้ครบถ้วน');
      return;
    }

    const raw = this.retentionForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.complianceService
      .createRetentionPolicy({
        code: raw.code.trim(),
        dataCategory: raw.dataCategory,
        retentionDays: Number(raw.retentionDays),
        actionOnExpiry: raw.actionOnExpiry,
        legalBasis: raw.legalBasis.trim(),
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isRetentionDrawerOpen.set(false);
          this.feedbackSuccess.set(`เพิ่มนโยบายเก็บรักษา "${created.code}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกนโยบายเก็บรักษาข้อมูลได้'));
        },
      });
  }

  executeRetention(policy: DataRetentionPolicyDto): void {
    this.complianceService
      .executeRetentionPolicy(policy.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`รันนโยบายเก็บรักษา "${policy.code}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถรันนโยบายเก็บรักษาข้อมูลได้'));
        },
      });
  }

  openOhsReportDrawer(): void {
    this.drawerError.set(null);
    this.ohsReportForm.reset({
      incidentDateTime: new Date().toISOString().slice(0, 16),
      location: '',
      severity: 'MINOR',
      description: '',
      workDaysLost: 0,
      compensationFundClaimed: false,
    });
    this.isOhsReportDrawerOpen.set(true);
  }

  submitOhsReportForm(): void {
    if (this.ohsReportForm.invalid) {
      this.ohsReportForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกรายละเอียดอุบัติเหตุให้ครบถ้วน');
      return;
    }

    const raw = this.ohsReportForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.complianceService
      .reportOhsIncident({
        affectedEmployeeId: null,
        branchId: null,
        incidentDateTime: new Date(raw.incidentDateTime).toISOString(),
        location: raw.location.trim(),
        severity: raw.severity,
        description: raw.description.trim(),
        workDaysLost: Number(raw.workDaysLost),
        compensationFundClaimed: raw.compensationFundClaimed,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isOhsReportDrawerOpen.set(false);
          this.feedbackSuccess.set(`บันทึกเหตุการณ์ "${created.incidentNumber}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกเหตุการณ์ความปลอดภัยได้'));
        },
      });
  }

  openOhsUpdateDrawer(incident: OhsIncidentDto): void {
    this.selectedIncident.set(incident);
    this.drawerError.set(null);
    this.ohsUpdateForm.reset({
      status: incident.status,
      rootCause: incident.rootCause ?? '',
      correctiveAction: incident.correctiveAction ?? '',
    });
    this.isOhsUpdateDrawerOpen.set(true);
  }

  submitOhsUpdateForm(): void {
    const target = this.selectedIncident();
    if (!target || this.ohsUpdateForm.invalid) {
      return;
    }

    const raw = this.ohsUpdateForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.complianceService
      .updateOhsIncident(target.id, {
        status: raw.status,
        rootCause: raw.rootCause.trim() || null,
        correctiveAction: raw.correctiveAction.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.isSaving.set(false);
          this.isOhsUpdateDrawerOpen.set(false);
          this.feedbackSuccess.set(`อัปเดตผลสอบสวน "${updated.incidentNumber}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตเหตุการณ์ความปลอดภัยได้'));
        },
      });
  }
}
