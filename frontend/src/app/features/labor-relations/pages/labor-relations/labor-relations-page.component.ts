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
import { LaborRelationsService } from '../../data-access/labor-relations.service';
import {
  DisciplinaryCaseDto,
  GrievanceReportDto,
  LaborEmployeeOptionDto,
  SeveranceCalculationDto,
  SeveranceRuleConfigDto,
  WarningLetterDto,
} from '../../models/labor-relations.models';

type LaborTab = 'disciplinary' | 'warnings' | 'grievances' | 'severance';

@Component({
  selector: 'app-labor-relations-page',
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
  templateUrl: './labor-relations-page.component.html',
  styleUrl: './labor-relations-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LaborRelationsPageComponent implements OnInit {
  private readonly laborService = inject(LaborRelationsService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<LaborTab>('disciplinary');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly searchQuery = signal('');
  readonly statusFilter = signal('ALL');
  readonly selectedCaseId = signal<string | null>(null);
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackMessage = signal<string | null>(null);

  readonly disciplinaryCases = signal<DisciplinaryCaseDto[]>([]);
  readonly warningLetters = signal<WarningLetterDto[]>([]);
  readonly grievances = signal<GrievanceReportDto[]>([]);
  readonly severanceRules = signal<SeveranceRuleConfigDto[]>([]);
  readonly employeeOptions = signal<LaborEmployeeOptionDto[]>([]);
  readonly severanceEstimate = signal<SeveranceCalculationDto | null>(null);

  readonly isCaseDrawerOpen = signal(false);
  readonly isWarningDrawerOpen = signal(false);
  readonly isGrievanceDrawerOpen = signal(false);
  readonly isCalculatorDrawerOpen = signal(false);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly currentPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('labor_relations.manage'));

  readonly employeeDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.employeeOptions().map((e) => ({
      value: e.id,
      label: `${e.employeeCode} — ${e.fullName}`,
    })),
  );

  readonly caseDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.disciplinaryCases().map((c) => ({
      value: c.id,
      label: `${c.caseNumber} — ${c.employeeName}`,
    })),
  );

  readonly categoryOptions: readonly SelectDropdownOption[] = [
    { value: 'ATTENDANCE', label: 'การลงเวลา / มาสาย' },
    { value: 'CONDUCT', label: 'พฤติกรรมและการปฏิบัติตัว' },
    { value: 'POLICY_VIOLATION', label: 'ฝ่าฝืนระเบียบบริษัท' },
    { value: 'PERFORMANCE', label: 'ประสิทธิภาพการทำงาน' },
    { value: 'SAFETY', label: 'ความปลอดภัยในการทำงาน' },
    { value: 'OTHER', label: 'อื่นๆ' },
  ];

  readonly severityOptions: readonly SelectDropdownOption[] = [
    { value: 'LOW', label: 'ต่ำ (Low)' },
    { value: 'MEDIUM', label: 'ปานกลาง (Medium)' },
    { value: 'HIGH', label: 'สูง (High)' },
    { value: 'CRITICAL', label: 'ร้ายแรง (Critical)' },
  ];

  readonly warningLevelOptions: readonly SelectDropdownOption[] = [
    { value: 'VERBAL_RECORD', label: 'บันทึกตักเตือนด้วยวาจา' },
    { value: 'WRITTEN_FIRST', label: 'หนังสือตักเตือนฉบับที่ 1' },
    { value: 'WRITTEN_FINAL', label: 'หนังสือตักเตือนฉบับสุดท้าย' },
    { value: 'SUSPENSION_NOTICE', label: 'หนังสือพักงาน' },
  ];

  readonly grievanceCategoryOptions: readonly SelectDropdownOption[] = [
    { value: 'HARASSMENT', label: 'การคุกคาม / เลือกปฏิบัติ' },
    { value: 'ETHICS', label: 'จริยธรรม / ทุจริต' },
    { value: 'SAFETY', label: 'ความปลอดภัยและสภาพแวดล้อม' },
    { value: 'COMPENSATION', label: 'ค่าตอบแทนและสวัสดิการ' },
    { value: 'MANAGEMENT', label: 'การบริหารจัดการ' },
    { value: 'OTHER', label: 'อื่นๆ' },
  ];

  readonly countryCodeOptions: readonly SelectDropdownOption[] = [
    { value: 'TH', label: 'ไทย (TH)' },
  ];

  readonly calculatorEmployeeOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'คำนวณแบบกำหนดเอง (ไม่ระบุพนักงาน)' },
    ...this.employeeDropdownOptions(),
  ]);

  readonly openDisciplinaryCount = computed(
    () => this.disciplinaryCases().filter((c) => c.status !== 'CLOSED' && c.status !== 'DISMISSED').length,
  );
  readonly activeWarningsCount = computed(
    () => this.warningLetters().filter((w) => w.status === 'ISSUED' || w.status === 'ACKNOWLEDGED').length,
  );
  readonly openGrievancesCount = computed(
    () => this.grievances().filter((g) => g.status !== 'CLOSED' && g.status !== 'RESOLVED').length,
  );
  readonly activeRulesCount = computed(
    () => this.severanceRules().filter((r) => r.isActive).length,
  );

  readonly filteredCases = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.disciplinaryCases().filter((c) => {
      if (st !== 'ALL' && c.status !== st) return false;
      if (!q) return true;
      return (
        c.caseNumber.toLowerCase().includes(q) ||
        c.employeeName.toLowerCase().includes(q) ||
        c.summary.toLowerCase().includes(q) ||
        this.getCategoryLabel(c.category).toLowerCase().includes(q)
      );
    });
  });

  readonly selectedCase = computed<DisciplinaryCaseDto | null>(() => {
    const list = this.filteredCases();
    if (list.length === 0) return null;
    const id = this.selectedCaseId();
    return list.find((c) => c.id === id) ?? list[0];
  });

  readonly filteredWarnings = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.warningLetters().filter((w) => {
      if (st !== 'ALL' && w.status !== st) return false;
      if (!q) return true;
      return (
        w.letterNumber.toLowerCase().includes(q) ||
        w.employeeName.toLowerCase().includes(q) ||
        w.subject.toLowerCase().includes(q)
      );
    });
  });

  readonly filteredGrievances = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.grievances().filter((g) => {
      if (st !== 'ALL' && g.status !== st) return false;
      if (!q) return true;
      return (
        g.ticketNumber.toLowerCase().includes(q) ||
        g.subject.toLowerCase().includes(q) ||
        g.reporterDisplayName.toLowerCase().includes(q)
      );
    });
  });

  readonly filteredRules = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.severanceRules();
    return this.severanceRules().filter(
      (r) =>
        r.code.toLowerCase().includes(q) ||
        r.description.toLowerCase().includes(q) ||
        r.countryCode.toLowerCase().includes(q),
    );
  });

  readonly isEmptyCurrentTab = computed(() => {
    const tab = this.activeTab();
    if (tab === 'disciplinary') {
      return this.disciplinaryCases().length === 0;
    }
    if (tab === 'warnings') {
      return this.warningLetters().length === 0;
    }
    if (tab === 'grievances') {
      return this.grievances().length === 0;
    }
    return this.severanceRules().length === 0;
  });

  readonly disciplinaryColumns: DataTableColumn[] = [
    { key: 'caseNumber', label: 'เลขที่เคส', isMono: true },
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'severity', label: 'ความรุนแรง' },
    { key: 'incidentDate', label: 'วันที่เกิดเหตุ' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly warningColumns: DataTableColumn[] = [
    { key: 'letterNumber', label: 'เลขที่หนังสือ', isMono: true },
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'warningLevel', label: 'ระดับการเตือน' },
    { key: 'issuedDate', label: 'วันที่ออก' },
    { key: 'expiresOnDate', label: 'วันหมดอายุ' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly grievanceColumns: DataTableColumn[] = [
    { key: 'ticketNumber', label: 'เลขที่เรื่อง', isMono: true },
    { key: 'reporterDisplayName', label: 'ผู้แจ้ง' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'subject', label: 'หัวข้อร้องเรียน' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly severanceColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัสเกณฑ์', isMono: true },
    { key: 'countryCode', label: 'ประเทศ', isMono: true },
    { key: 'minTenureDays', label: 'อายุงานขั้นต่ำ (วัน)', align: 'right', isNumeric: true },
    { key: 'severanceDaysPay', label: 'ค่าชดเชย (วัน)', align: 'right', isNumeric: true },
    { key: 'advanceNoticeDays', label: 'บอกกล่าวล่วงหน้า (วัน)', align: 'right', isNumeric: true },
    { key: 'description', label: 'คำอธิบายตามกฎหมาย' },
  ];

  readonly caseForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    category: ['CONDUCT', [Validators.required]],
    severity: ['MEDIUM', [Validators.required]],
    incidentDate: ['', [Validators.required]],
    summary: ['', [Validators.required, Validators.maxLength(300)]],
    details: ['', [Validators.required]],
  });

  readonly warningForm = this.formBuilder.nonNullable.group({
    disciplinaryCaseId: ['', [Validators.required]],
    warningLevel: ['WRITTEN_FIRST', [Validators.required]],
    issuedDate: ['', [Validators.required]],
    expiresOnDate: ['', [Validators.required]],
    subject: ['', [Validators.required, Validators.maxLength(200)]],
    content: ['', [Validators.required]],
  });

  readonly grievanceForm = this.formBuilder.nonNullable.group({
    isAnonymous: [true],
    category: ['ETHICS', [Validators.required]],
    subject: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.required]],
  });

  readonly calculatorForm = this.formBuilder.nonNullable.group({
    employeeId: [''],
    tenureDays: [365, [Validators.required, Validators.min(0)]],
    monthlySalary: [45000, [Validators.required, Validators.min(0)]],
    countryCode: ['TH', [Validators.required]],
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      disciplinary: this.laborService.getDisciplinaryCases(),
      warnings: this.laborService.getWarningLetters(),
      grievances: this.laborService.getGrievances(),
      severanceRules: this.laborService.getSeveranceRules(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.disciplinaryCases.set(res.disciplinary);
          this.warningLetters.set(res.warnings);
          this.grievances.set(res.grievances);
          this.severanceRules.set(res.severanceRules);
          this.isLoading.set(false);
        },
        error: (err) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลแรงงานสัมพันธ์ได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  private ensureEmployeeOptionsLoaded(): void {
    if (this.employeeOptions().length > 0) {
      return;
    }
    this.laborService
      .getEmployeeOptions()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (list) => this.employeeOptions.set(list),
        error: () => {},
      });
  }

  openCaseDrawer(): void {
    this.ensureEmployeeOptionsLoaded();
    this.formError.set(null);
    const today = new Date().toISOString().slice(0, 10);
    this.caseForm.reset({
      employeeId: '',
      category: 'CONDUCT',
      severity: 'MEDIUM',
      incidentDate: today,
      summary: '',
      details: '',
    });
    this.isCaseDrawerOpen.set(true);
  }

  openWarningDrawer(): void {
    this.formError.set(null);
    const today = new Date().toISOString().slice(0, 10);
    const nextYear = new Date(Date.now() + 365 * 86400000).toISOString().slice(0, 10);
    this.warningForm.reset({
      disciplinaryCaseId: this.disciplinaryCases()[0]?.id ?? '',
      warningLevel: 'WRITTEN_FIRST',
      issuedDate: today,
      expiresOnDate: nextYear,
      subject: '',
      content: '',
    });
    this.isWarningDrawerOpen.set(true);
  }

  openGrievanceDrawer(): void {
    this.formError.set(null);
    this.grievanceForm.reset({
      isAnonymous: true,
      category: 'ETHICS',
      subject: '',
      description: '',
    });
    this.isGrievanceDrawerOpen.set(true);
  }

  openCalculatorDrawer(): void {
    this.ensureEmployeeOptionsLoaded();
    this.formError.set(null);
    this.severanceEstimate.set(null);
    this.calculatorForm.reset({
      employeeId: '',
      tenureDays: 365,
      monthlySalary: 45000,
      countryCode: 'TH',
    });
    this.isCalculatorDrawerOpen.set(true);
  }

  submitDisciplinaryCase(): void {
    if (this.caseForm.invalid || this.isSubmitting()) {
      this.caseForm.markAllAsTouched();
      return;
    }
    const raw = this.caseForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.laborService
      .createDisciplinaryCase({
        employeeId: raw.employeeId,
        category: raw.category,
        severity: raw.severity,
        incidentDate: raw.incidentDate,
        summary: raw.summary.trim(),
        details: raw.details.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSubmitting.set(false);
          this.isCaseDrawerOpen.set(false);
          this.feedbackMessage.set(`บันทึกเคสวินัย ${created.caseNumber} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกเคสวินัยได้'));
        },
      });
  }

  submitWarningLetter(): void {
    if (this.warningForm.invalid || this.isSubmitting()) {
      this.warningForm.markAllAsTouched();
      return;
    }
    const raw = this.warningForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.laborService
      .createWarningLetter({
        disciplinaryCaseId: raw.disciplinaryCaseId,
        warningLevel: raw.warningLevel,
        issuedDate: raw.issuedDate,
        expiresOnDate: raw.expiresOnDate,
        subject: raw.subject.trim(),
        content: raw.content.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSubmitting.set(false);
          this.isWarningDrawerOpen.set(false);
          this.feedbackMessage.set(`ออกหนังสือตักเตือน ${created.letterNumber} แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถออกหนังสือตักเตือนได้'));
        },
      });
  }

  submitGrievance(): void {
    if (this.grievanceForm.invalid || this.isSubmitting()) {
      this.grievanceForm.markAllAsTouched();
      return;
    }
    const raw = this.grievanceForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.laborService
      .createGrievance({
        isAnonymous: raw.isAnonymous,
        category: raw.category,
        subject: raw.subject.trim(),
        description: raw.description.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSubmitting.set(false);
          this.isGrievanceDrawerOpen.set(false);
          this.feedbackMessage.set(`ส่งเรื่องร้องเรียน ${created.ticketNumber} แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถส่งเรื่องร้องเรียนได้'));
        },
      });
  }

  runSeveranceCalculation(): void {
    const raw = this.calculatorForm.getRawValue();
    this.isSubmitting.set(true);
    this.formError.set(null);

    this.laborService
      .calculateSeverance(
        raw.employeeId || null,
        raw.employeeId ? null : Number(raw.tenureDays),
        raw.employeeId ? null : Number(raw.monthlySalary),
        raw.countryCode,
      )
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.isSubmitting.set(false);
          this.severanceEstimate.set(res);
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถคำนวณค่าชดเชยได้'));
        },
      });
  }

  advanceCase(item: DisciplinaryCaseDto, action: string): void {
    this.laborService
      .updateDisciplinaryCase(item.id, action)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`อัปเดตสถานะเคส ${item.caseNumber} แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.feedbackMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตสถานะเคสได้'));
        },
      });
  }

  advanceWarning(item: WarningLetterDto, action: string): void {
    this.laborService
      .updateWarningLetter(item.id, action)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`อัปเดตหนังสือตักเตือน ${item.letterNumber} แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.feedbackMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตหนังสือตักเตือนได้'));
        },
      });
  }

  advanceGrievance(item: GrievanceReportDto, action: string): void {
    this.laborService
      .updateGrievance(item.id, action)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackMessage.set(`อัปเดตเรื่องร้องเรียน ${item.ticketNumber} แล้ว`);
          this.loadData();
        },
        error: (err) => {
          this.feedbackMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตเรื่องร้องเรียนได้'));
        },
      });
  }

  selectTab(tab: LaborTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.statusFilter.set('ALL');
    this.currentPage.set(1);
  }

  selectCase(item: DisciplinaryCaseDto): void {
    this.selectedCaseId.set(item.id);
  }

  openWarningForCase(item: DisciplinaryCaseDto): void {
    this.formError.set(null);
    const today = new Date().toISOString().slice(0, 10);
    const nextYear = new Date(Date.now() + 365 * 86400000).toISOString().slice(0, 10);
    this.warningForm.reset({
      disciplinaryCaseId: item.id,
      warningLevel: 'WRITTEN_FIRST',
      issuedDate: today,
      expiresOnDate: nextYear,
      subject: `หนังสือตักเตือนอ้างอิง ${item.caseNumber}`,
      content: item.summary,
    });
    this.isWarningDrawerOpen.set(true);
  }

  getCategoryLabel(category: string): string {
    return this.categoryOptions.find((o) => o.value === category)?.label ?? category;
  }

  getSeverityLabel(severity: string): string {
    switch (severity) {
      case 'LOW': return 'ต่ำ';
      case 'MEDIUM': return 'ปานกลาง';
      case 'HIGH': return 'สูง';
      case 'CRITICAL': return 'ร้ายแรง';
      default: return severity;
    }
  }

  getSeverityTone(severity: string): StatusTone {
    switch (severity) {
      case 'CRITICAL':
      case 'HIGH':
        return 'danger';
      case 'MEDIUM':
        return 'warning';
      default:
        return 'neutral';
    }
  }

  getWarningLevelLabel(level: string): string {
    return this.warningLevelOptions.find((o) => o.value === level)?.label ?? level;
  }

  getGrievanceCategoryLabel(category: string): string {
    return this.grievanceCategoryOptions.find((o) => o.value === category)?.label ?? category;
  }

  getCaseStepIndex(status: string): number {
    if (status === 'CLOSED' || status === 'DISMISSED') return 3;
    if (status === 'UNDER_INVESTIGATION' || status === 'ACTION_TAKEN') return 2;
    return 1;
  }

  formatDate(value: string | null): string {
    return value ? formatThaiDate(value) : '-';
  }

  formatCurrency(value: unknown): string {
    return formatCurrencyAmount(Number(value ?? 0));
  }

  getStatusTone(status: string): StatusTone {
    switch (status) {
      case 'CLOSED':
      case 'RESOLVED':
      case 'ACKNOWLEDGED':
        return 'success';
      case 'UNDER_INVESTIGATION':
      case 'ACTION_TAKEN':
      case 'REVIEWING':
      case 'INVESTIGATING':
        return 'info';
      case 'DISMISSED':
      case 'REVOKED':
      case 'EXPIRED':
        return 'danger';
      default:
        return 'warning';
    }
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'OPEN':
        return 'เปิดเรื่อง';
      case 'UNDER_INVESTIGATION':
        return 'กำลังสอบสวน';
      case 'ACTION_TAKEN':
        return 'ดำเนินการทางวินัยแล้ว';
      case 'CLOSED':
        return 'ปิดเคส';
      case 'DISMISSED':
        return 'ยกฟ้อง';
      case 'ISSUED':
        return 'ออกหนังสือแล้ว';
      case 'ACKNOWLEDGED':
        return 'พนักงานรับทราบแล้ว';
      case 'REVOKED':
        return 'เพิกถอน';
      case 'SUBMITTED':
        return 'ส่งเรื่องแล้ว';
      case 'REVIEWING':
        return 'HR กำลังตรวจสอบ';
      case 'RESOLVED':
        return 'แก้ไขแล้ว';
      default:
        return status;
    }
  }
}
