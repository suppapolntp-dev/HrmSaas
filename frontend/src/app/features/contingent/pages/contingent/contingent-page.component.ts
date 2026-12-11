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
import { ContingentService } from '../../data-access/contingent.service';
import {
  ContingentLookupItemDto,
  ContractorContractDto,
  ForeignWorkPermitDto,
  ProjectTimesheetDto,
  WithholdingTaxCertificateDto,
} from '../../models/contingent.models';

type ContingentTab = 'contracts' | 'wht' | 'permits' | 'timesheets';

@Component({
  selector: 'app-contingent-page',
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
  templateUrl: './contingent-page.component.html',
  styleUrl: './contingent-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ContingentPageComponent implements OnInit {
  private readonly contingentService = inject(ContingentService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<ContingentTab>('contracts');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly searchQuery = signal('');
  readonly statusFilter = signal('ALL');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly contracts = signal<ContractorContractDto[]>([]);
  readonly whtCertificates = signal<WithholdingTaxCertificateDto[]>([]);
  readonly workPermits = signal<ForeignWorkPermitDto[]>([]);
  readonly timesheets = signal<ProjectTimesheetDto[]>([]);
  readonly employees = signal<ContingentLookupItemDto[]>([]);
  readonly departments = signal<ContingentLookupItemDto[]>([]);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly contractPage = signal(1);
  readonly whtPage = signal(1);
  readonly permitPage = signal(1);
  readonly timesheetPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('contingent.manage'));

  readonly activeContractsCount = computed(() => {
    let count = 0;
    for (const c of this.contracts()) {
      if (c.status.toUpperCase() === 'ACTIVE') count += 1;
    }
    return count;
  });

  readonly issuedWhtTotal = computed(() => {
    let total = 0;
    for (const w of this.whtCertificates()) {
      if (w.status.toUpperCase() === 'ISSUED') total += w.taxWithheldAmount;
    }
    return total;
  });

  readonly permitAlertsCount = computed(() => {
    let count = 0;
    for (const p of this.workPermits()) {
      if (p.hasExpiryAlert || p.hasNinetyDayReportAlert) count += 1;
    }
    return count;
  });

  readonly pendingTimesheetsCount = computed(() => {
    let count = 0;
    for (const t of this.timesheets()) {
      if (t.status.toUpperCase() === 'SUBMITTED') count += 1;
    }
    return count;
  });

  readonly isEmpty = computed(() => {
    const tab = this.activeTab();
    if (tab === 'contracts') return this.contracts().length === 0;
    if (tab === 'wht') return this.whtCertificates().length === 0;
    if (tab === 'permits') return this.workPermits().length === 0;
    return this.timesheets().length === 0;
  });

  readonly filteredContracts = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.contracts().filter((c) => {
      if (st !== 'ALL' && c.status !== st) return false;
      if (!q) return true;
      return (
        c.contractNumber.toLowerCase().includes(q) ||
        c.contractorName.toLowerCase().includes(q) ||
        c.email.toLowerCase().includes(q)
      );
    });
  });

  readonly filteredWht = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.whtCertificates().filter((w) => {
      if (st !== 'ALL' && w.status !== st) return false;
      if (!q) return true;
      return (
        w.certificateNumber.toLowerCase().includes(q) ||
        w.contractorName.toLowerCase().includes(q) ||
        w.contractNumber.toLowerCase().includes(q)
      );
    });
  });

  readonly filteredPermits = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.workPermits().filter((p) => {
      if (st === 'ALERT' && !p.hasExpiryAlert && !p.hasNinetyDayReportAlert) return false;
      if (st !== 'ALL' && st !== 'ALERT' && p.status !== st) return false;
      if (!q) return true;
      return (
        p.employeeName.toLowerCase().includes(q) ||
        p.workPermitNumber.toLowerCase().includes(q) ||
        p.nationality.toLowerCase().includes(q)
      );
    });
  });

  readonly filteredTimesheets = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const st = this.statusFilter();
    return this.timesheets().filter((t) => {
      if (st !== 'ALL' && t.status !== st) return false;
      if (!q) return true;
      return (
        t.projectCode.toLowerCase().includes(q) ||
        t.projectName.toLowerCase().includes(q) ||
        t.contractorName.toLowerCase().includes(q)
      );
    });
  });

  readonly contractOptions = computed<SelectDropdownOption[]>(() =>
    this.contracts().map((c) => ({
      value: c.id,
      label: `${c.contractNumber} — ${c.contractorName}`,
    })),
  );

  readonly employeeOptions = computed<SelectDropdownOption[]>(() =>
    this.employees().map((e) => ({
      value: e.id,
      label: `${e.code} — ${e.name}`,
    })),
  );

  readonly departmentOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ไม่ระบุแผนก' },
    ...this.departments().map((d) => ({
      value: d.id,
      label: `${d.code} — ${d.name}`,
    })),
  ]);

  readonly contractorTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'FREELANCE', label: 'ฟรีแลนซ์ (Freelance)' },
    { value: 'OUTSOURCE', label: 'เอาท์ซอร์ส (Outsource)' },
    { value: 'CONSULTANT', label: 'ที่ปรึกษา (Consultant)' },
  ];

  readonly rateUnitOptions: readonly SelectDropdownOption[] = [
    { value: 'HOURLY', label: 'รายชั่วโมง (Hourly)' },
    { value: 'DAILY', label: 'รายวัน (Daily)' },
    { value: 'MONTHLY', label: 'รายเดือน (Monthly)' },
    { value: 'FIXED', label: 'เหมาจ่าย (Fixed)' },
  ];

  readonly taxFormOptions: readonly SelectDropdownOption[] = [
    { value: 'PND3', label: 'ภ.ง.ด.3 (บุคคลธรรมดา)' },
    { value: 'PND53', label: 'ภ.ง.ด.53 (นิติบุคคล)' },
    { value: 'FIFTY_TAWI', label: 'หนังสือรับรอง 50 ทวิ' },
  ];

  readonly visaTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'NON_IMMIGRANT_B', label: 'Non-Immigrant B (ทำงาน)' },
    { value: 'SMART_VISA', label: 'SMART Visa' },
    { value: 'LTR_VISA', label: 'LTR Visa' },
    { value: 'BOI_ONE_STOP', label: 'BOI One Stop' },
  ];

  readonly contractColumns: DataTableColumn[] = [
    { key: 'contractNumber', label: 'เลขที่สัญญา', isMono: true },
    { key: 'contractorName', label: 'ผู้รับจ้าง / ที่ปรึกษา' },
    { key: 'contractorType', label: 'ประเภท' },
    { key: 'billingRate', label: 'อัตราค่าจ้าง', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly whtColumns: DataTableColumn[] = [
    { key: 'certificateNumber', label: 'เลขที่หนังสือรับรอง', isMono: true },
    { key: 'contractorName', label: 'ผู้ถูกหัก ณ ที่จ่าย' },
    { key: 'taxFormType', label: 'แบบภาษี' },
    { key: 'grossAmount', label: 'ยอดจ่าย (บาท)', align: 'right', isNumeric: true },
    { key: 'taxWithheldAmount', label: 'ภาษีที่หัก (บาท)', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly permitColumns: DataTableColumn[] = [
    { key: 'employeeName', label: 'พนักงานต่างชาติ' },
    { key: 'workPermitNumber', label: 'เลขที่ใบอนุญาตทำงาน', isMono: true },
    { key: 'visaType', label: 'ประเภทวีซ่า' },
    { key: 'daysUntilWorkPermitExpiry', label: 'คงเหลือใบอนุญาต (วัน)', align: 'right', isNumeric: true },
    { key: 'daysUntilNinetyDayReport', label: 'ครบกำหนด 90 วัน (วัน)', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly timesheetColumns: DataTableColumn[] = [
    { key: 'projectCode', label: 'รหัสโปรเจกต์', isMono: true },
    { key: 'contractorName', label: 'ผู้รับจ้าง' },
    { key: 'projectName', label: 'ชื่อโปรเจกต์' },
    { key: 'hoursWorked', label: 'ชั่วโมง', align: 'right', isNumeric: true },
    { key: 'billableAmount', label: 'ยอดเบิกจ่าย (บาท)', align: 'right', isNumeric: true },
    { key: 'status', label: 'สถานะ' },
  ];

  // Drawers & Forms
  readonly isContractDrawerOpen = signal(false);
  readonly isWhtDrawerOpen = signal(false);
  readonly isPermitDrawerOpen = signal(false);
  readonly isNinetyDayDrawerOpen = signal(false);
  readonly isTimesheetDrawerOpen = signal(false);
  readonly selectedPermit = signal<ForeignWorkPermitDto | null>(null);

  readonly isSaving = signal(false);
  readonly drawerError = signal<string | null>(null);

  readonly contractForm = this.formBuilder.nonNullable.group({
    contractNumber: ['', [Validators.required, Validators.maxLength(40)]],
    contractorName: ['', [Validators.required, Validators.maxLength(160)]],
    contractorType: ['FREELANCE', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    taxId: [''],
    departmentId: [''],
    startDate: [new Date().toISOString().slice(0, 10), [Validators.required]],
    endDate: [new Date(Date.now() + 180 * 86400000).toISOString().slice(0, 10), [Validators.required]],
    billingRate: [1000, [Validators.required, Validators.min(0)]],
    rateUnit: ['HOURLY', [Validators.required]],
    currency: ['THB', [Validators.required, Validators.maxLength(8)]],
    withholdingTaxRatePercent: [3, [Validators.required, Validators.min(0), Validators.max(35)]],
  });

  readonly whtForm = this.formBuilder.nonNullable.group({
    certificateNumber: ['', [Validators.required, Validators.maxLength(40)]],
    contractorContractId: ['', [Validators.required]],
    taxFormType: ['PND3', [Validators.required]],
    taxYear: [new Date().getFullYear(), [Validators.required, Validators.min(2000)]],
    paymentDate: [new Date().toISOString().slice(0, 10), [Validators.required]],
    grossAmount: [0, [Validators.required, Validators.min(1)]],
    taxWithheldAmount: [0, [Validators.required, Validators.min(0)]],
    issueImmediately: [true],
  });

  readonly permitForm = this.formBuilder.nonNullable.group({
    employeeId: ['', [Validators.required]],
    passportNumber: ['', [Validators.required, Validators.maxLength(32)]],
    nationality: ['', [Validators.required, Validators.maxLength(64)]],
    visaType: ['NON_IMMIGRANT_B', [Validators.required]],
    visaNumber: ['', [Validators.required, Validators.maxLength(40)]],
    visaExpiryDate: [new Date(Date.now() + 365 * 86400000).toISOString().slice(0, 10), [Validators.required]],
    workPermitNumber: ['', [Validators.required, Validators.maxLength(40)]],
    workPermitExpiryDate: [new Date(Date.now() + 365 * 86400000).toISOString().slice(0, 10), [Validators.required]],
    ninetyDayReportDueDate: [new Date(Date.now() + 90 * 86400000).toISOString().slice(0, 10), [Validators.required]],
  });

  readonly ninetyDayForm = this.formBuilder.nonNullable.group({
    reportedDate: [new Date().toISOString().slice(0, 10), [Validators.required]],
  });

  readonly timesheetForm = this.formBuilder.nonNullable.group({
    contractorContractId: ['', [Validators.required]],
    projectCode: ['', [Validators.required, Validators.maxLength(40)]],
    projectName: ['', [Validators.required, Validators.maxLength(160)]],
    workDate: [new Date().toISOString().slice(0, 10), [Validators.required]],
    hoursWorked: [8, [Validators.required, Validators.min(0.5)]],
    billableAmount: [0, [Validators.required, Validators.min(0)]],
    description: ['', [Validators.required, Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.loadData();
  }

  selectTab(tab: ContingentTab): void {
    this.activeTab.set(tab);
    this.searchQuery.set('');
    this.statusFilter.set('ALL');
  }

  getStatusLabel(status: string): string {
    switch (status.toUpperCase()) {
      case 'ACTIVE': return 'มีผลบังคับใช้';
      case 'DRAFT': return 'ฉบับร่าง';
      case 'ISSUED': return 'ออกหนังสือแล้ว';
      case 'SUBMITTED': return 'รออนุมัติ';
      case 'APPROVED': return 'อนุมัติแล้ว';
      case 'INVOICED': return 'วางบิลแล้ว';
      case 'EXPIRING_SOON': return 'ใกล้หมดอายุ';
      case 'EXPIRED': return 'หมดอายุ';
      case 'TERMINATED': return 'ยกเลิกสัญญา';
      case 'REJECTED': return 'ไม่อนุมัติ';
      default: return status;
    }
  }

  getContractorTypeLabel(type: string): string {
    return this.contractorTypeOptions.find((o) => o.value === type)?.label ?? type;
  }

  getRateUnitLabel(unit: string): string {
    switch (unit) {
      case 'HOURLY': return 'ชม.';
      case 'DAILY': return 'วัน';
      case 'MONTHLY': return 'เดือน';
      case 'FIXED': return 'เหมาจ่าย';
      default: return unit;
    }
  }

  getCountdownToneClass(days: number): string {
    if (days <= 30) return 'is-danger';
    if (days <= 60) return 'is-warning';
    return 'is-ok';
  }

  formatDate(value: unknown): string {
    return formatThaiDate(String(value ?? ''));
  }

  formatCurrency(amount: number, currency = 'THB'): string {
    return formatCurrencyAmount(amount, currency);
  }

  getStatusTone(status: string): StatusTone {
    const normalized = status.toUpperCase();
    if (normalized === 'ACTIVE' || normalized === 'ISSUED' || normalized === 'APPROVED' || normalized === 'INVOICED') {
      return 'success';
    }
    if (normalized === 'EXPIRED' || normalized === 'TERMINATED' || normalized === 'CANCELLED' || normalized === 'REJECTED') {
      return 'danger';
    }
    if (normalized === 'EXPIRING_SOON' || normalized === 'RENEWING' || normalized === 'SUBMITTED' || normalized === 'DRAFT') {
      return 'warning';
    }
    return 'neutral';
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      contracts: this.contingentService.getContracts(),
      wht: this.contingentService.getWhtCertificates(),
      permits: this.contingentService.getWorkPermits(),
      timesheets: this.contingentService.getTimesheets(),
      lookups: this.contingentService.getLookups(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.contracts.set(res.contracts);
          this.whtCertificates.set(res.wht);
          this.workPermits.set(res.permits);
          this.timesheets.set(res.timesheets);
          this.employees.set(res.lookups.employees);
          this.departments.set(res.lookups.departments);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.isLoading.set(false);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลแรงงานสัญญาจ้างและต่างชาติได้'),
          );
        },
      });
  }

  openContractDrawer(): void {
    this.drawerError.set(null);
    this.contractForm.reset({
      contractNumber: '',
      contractorName: '',
      contractorType: 'FREELANCE',
      email: '',
      taxId: '',
      departmentId: '',
      startDate: new Date().toISOString().slice(0, 10),
      endDate: new Date(Date.now() + 180 * 86400000).toISOString().slice(0, 10),
      billingRate: 1000,
      rateUnit: 'HOURLY',
      currency: 'THB',
      withholdingTaxRatePercent: 3,
    });
    this.isContractDrawerOpen.set(true);
  }

  submitContractForm(): void {
    if (this.contractForm.invalid) {
      this.contractForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลสัญญาจ้างให้ครบถ้วน');
      return;
    }

    const raw = this.contractForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.contingentService
      .createContract({
        contractNumber: raw.contractNumber,
        contractorName: raw.contractorName,
        contractorType: raw.contractorType,
        email: raw.email,
        taxId: raw.taxId.trim().length > 0 ? raw.taxId.trim() : null,
        departmentId: raw.departmentId.trim().length > 0 ? raw.departmentId.trim() : null,
        startDate: raw.startDate,
        endDate: raw.endDate,
        billingRate: Number(raw.billingRate),
        rateUnit: raw.rateUnit,
        currency: raw.currency,
        withholdingTaxRatePercent: Number(raw.withholdingTaxRatePercent),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving.set(false);
          this.isContractDrawerOpen.set(false);
          this.feedbackSuccess.set('สร้างสัญญาจ้างแรงงานภายนอกเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถสร้างสัญญาจ้างได้'));
        },
      });
  }

  openWhtDrawer(): void {
    this.drawerError.set(null);
    const firstContract = this.contracts()[0];
    this.whtForm.reset({
      certificateNumber: '',
      contractorContractId: firstContract ? firstContract.id : '',
      taxFormType: 'PND3',
      taxYear: new Date().getFullYear(),
      paymentDate: new Date().toISOString().slice(0, 10),
      grossAmount: 10000,
      taxWithheldAmount: 300,
      issueImmediately: true,
    });
    this.isWhtDrawerOpen.set(true);
  }

  submitWhtForm(): void {
    if (this.whtForm.invalid) {
      this.whtForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลหนังสือรับรองภาษีหัก ณ ที่จ่ายให้ครบถ้วน');
      return;
    }

    const raw = this.whtForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.contingentService
      .createWhtCertificate({
        certificateNumber: raw.certificateNumber,
        contractorContractId: raw.contractorContractId,
        taxFormType: raw.taxFormType,
        taxYear: Number(raw.taxYear),
        paymentDate: raw.paymentDate,
        grossAmount: Number(raw.grossAmount),
        taxWithheldAmount: Number(raw.taxWithheldAmount),
        issueImmediately: raw.issueImmediately,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving.set(false);
          this.isWhtDrawerOpen.set(false);
          this.feedbackSuccess.set('บันทึกหนังสือรับรองภาษีหัก ณ ที่จ่ายเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถออกหนังสือรับรองภาษีได้'));
        },
      });
  }

  issueWhtCertificate(cert: WithholdingTaxCertificateDto): void {
    this.contingentService
      .issueWhtCertificate(cert.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`ออกหนังสือรับรอง ${cert.certificateNumber} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถออกหนังสือรับรองภาษีได้'));
        },
      });
  }

  openPermitDrawer(): void {
    this.drawerError.set(null);
    const firstEmp = this.employees()[0];
    this.permitForm.reset({
      employeeId: firstEmp ? firstEmp.id : '',
      passportNumber: '',
      nationality: '',
      visaType: 'NON_IMMIGRANT_B',
      visaNumber: '',
      visaExpiryDate: new Date(Date.now() + 365 * 86400000).toISOString().slice(0, 10),
      workPermitNumber: '',
      workPermitExpiryDate: new Date(Date.now() + 365 * 86400000).toISOString().slice(0, 10),
      ninetyDayReportDueDate: new Date(Date.now() + 90 * 86400000).toISOString().slice(0, 10),
    });
    this.isPermitDrawerOpen.set(true);
  }

  submitPermitForm(): void {
    if (this.permitForm.invalid) {
      this.permitForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลวีซ่าและใบอนุญาตทำงานให้ครบถ้วน');
      return;
    }

    const raw = this.permitForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.contingentService
      .createWorkPermit(raw)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving.set(false);
          this.isPermitDrawerOpen.set(false);
          this.feedbackSuccess.set('บันทึกข้อมูลวีซ่าและใบอนุญาตทำงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกข้อมูลใบอนุญาตทำงานได้'));
        },
      });
  }

  openNinetyDayDrawer(permit: ForeignWorkPermitDto): void {
    this.selectedPermit.set(permit);
    this.drawerError.set(null);
    this.ninetyDayForm.reset({
      reportedDate: new Date().toISOString().slice(0, 10),
    });
    this.isNinetyDayDrawerOpen.set(true);
  }

  submitNinetyDayForm(): void {
    const permit = this.selectedPermit();
    if (!permit || this.ninetyDayForm.invalid) {
      this.ninetyDayForm.markAllAsTouched();
      return;
    }

    const raw = this.ninetyDayForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.contingentService
      .recordNinetyDayReport(permit.id, { reportedDate: raw.reportedDate })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving.set(false);
          this.isNinetyDayDrawerOpen.set(false);
          this.feedbackSuccess.set(`บันทึกการรายงานตัว 90 วันของ ${permit.employeeName} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกการรายงานตัว 90 วันได้'));
        },
      });
  }

  openTimesheetDrawer(): void {
    this.drawerError.set(null);
    const firstContract = this.contracts()[0];
    this.timesheetForm.reset({
      contractorContractId: firstContract ? firstContract.id : '',
      projectCode: '',
      projectName: '',
      workDate: new Date().toISOString().slice(0, 10),
      hoursWorked: 8,
      billableAmount: firstContract ? firstContract.billingRate * 8 : 0,
      description: '',
    });
    this.isTimesheetDrawerOpen.set(true);
  }

  submitTimesheetForm(): void {
    if (this.timesheetForm.invalid) {
      this.timesheetForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลใบบันทึกเวลาทำงานโปรเจกต์ให้ครบถ้วน');
      return;
    }

    const raw = this.timesheetForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.contingentService
      .logTimesheet({
        contractorContractId: raw.contractorContractId,
        projectCode: raw.projectCode,
        projectName: raw.projectName,
        workDate: raw.workDate,
        hoursWorked: Number(raw.hoursWorked),
        billableAmount: Number(raw.billableAmount),
        description: raw.description,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving.set(false);
          this.isTimesheetDrawerOpen.set(false);
          this.feedbackSuccess.set('บันทึกเวลาทำงานโปรเจกต์เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกเวลาทำงานได้'));
        },
      });
  }

  approveTimesheet(ts: ProjectTimesheetDto): void {
    this.contingentService
      .approveTimesheet(ts.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`อนุมัติใบลงเวลาโปรเจกต์ ${ts.projectCode} เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอนุมัติใบลงเวลาได้'));
        },
      });
  }
}
