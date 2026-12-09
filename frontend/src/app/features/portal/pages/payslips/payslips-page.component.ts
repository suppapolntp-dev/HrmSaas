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
import { RouterLink } from '@angular/router';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { DataTableComponent } from '../../../../shared/ui/data-table/data-table.component';
import {
  DataTableAction,
  DataTableColumn,
  DataTableSortEvent,
} from '../../../../shared/ui/data-table/data-table.models';
import { SlideDrawerComponent } from '../../../../shared/ui/slide-drawer/slide-drawer.component';
import { SelectDropdownOption } from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { SortDirection } from '../../../../shared/utils/pagination.helper';
import { PortalPayslipsService } from '../../data-access/portal-payslips.service';
import { formatCurrencyThb } from '../../models/portal-dashboard.models';
import { PayslipDto } from '../../models/portal-ess.models';

@Component({
  selector: 'app-payslips-page',
  standalone: true,
  imports: [
    RouterLink,
    StateContainerComponent,
    StatusIndicatorComponent,
    SlideDrawerComponent,
    DataTableComponent,
  ],
  templateUrl: './payslips-page.component.html',
  styleUrl: './payslips-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PayslipsPageComponent implements OnInit {
  private readonly portalPayslipsService = inject(PortalPayslipsService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);

  readonly payslips = signal<PayslipDto[]>([]);
  readonly activePayslipId = signal<string | null>(null);
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly searchQuery = signal('');
  readonly sortOption = signal<string>('periodCode:desc');
  readonly sortOptions: readonly SelectDropdownOption[] = [
    { value: 'periodCode:desc', label: 'เรียง: งวดล่าสุด' },
    { value: 'periodCode:asc', label: 'เรียง: งวดเก่าสุด' },
    { value: 'netPay:desc', label: 'เรียง: เงินสุทธิมาก-น้อย' },
    { value: 'grossIncome:desc', label: 'เรียง: รายได้รวมมาก-น้อย' },
  ];
  readonly sortBy = signal<string | null>('periodCode');
  readonly sortDirection = signal<SortDirection | null>('desc');
  readonly isSortMenuOpen = signal(false);
  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');

  readonly selectedPayslip = signal<PayslipDto | null>(null);

  readonly tableColumns: readonly DataTableColumn[] = [
    { key: 'periodCode', label: 'งวดเงินเดือน', sortable: true, isMono: true },
    { key: 'grossIncome', label: 'รายได้รวม', align: 'right', isNumeric: true, sortable: true },
    { key: 'totalDeductions', label: 'รายการหัก', align: 'right', isNumeric: true },
    { key: 'ssoEmployeeAmount', label: 'ประกันสังคม', align: 'right', isNumeric: true },
    { key: 'withholdingTaxAmount', label: 'ภาษี ณ ที่จ่าย', align: 'right', isNumeric: true },
    { key: 'netPay', label: 'เงินรับสุทธิ', align: 'right', isNumeric: true, sortable: true },
    { key: 'isLocked', label: 'สถานะงวด' },
  ];

  readonly tableActions: readonly DataTableAction<PayslipDto>[] = [
    {
      key: 'view',
      label: 'ดูสลิป',
      onClick: (row) => this.selectedPayslip.set(row),
    },
  ];

  onTableSortChange(event: DataTableSortEvent): void {
    this.sortBy.set(event.sortBy);
    this.sortDirection.set(event.sortDirection);
    this.page.set(1);
  }

  readonly filteredPayslips = computed(() => {
    const query = this.searchQuery().trim().toLowerCase();
    if (query.length === 0) {
      return this.payslips();
    }
    return this.payslips().filter(
      (p) =>
        p.periodCode.toLowerCase().includes(query) || p.employeeName.toLowerCase().includes(query),
    );
  });

  readonly sortedPayslips = computed(() => {
    const list = [...this.filteredPayslips()];
    const activeSort = this.sortBy();
    const dir = this.sortDirection();
    if (!activeSort || !dir) {
      return list;
    }
    const factor = dir === 'asc' ? 1 : -1;
    list.sort((a, b) => {
      switch (activeSort) {
        case 'periodCode':
          return a.periodCode.localeCompare(b.periodCode) * factor;
        case 'grossIncome':
          return (a.grossIncome - b.grossIncome) * factor;
        case 'netPay':
          return (a.netPay - b.netPay) * factor;
        default:
          return 0;
      }
    });
    return list;
  });

  readonly totalPages = computed(() => {
    const total = this.sortedPayslips().length;
    const size = Math.max(1, this.pageSize());
    return Math.max(1, Math.ceil(total / size));
  });

  readonly pagedPayslips = computed(() => {
    const start = (this.page() - 1) * Math.max(1, this.pageSize());
    return this.sortedPayslips().slice(start, start + Math.max(1, this.pageSize()));
  });

  readonly activePayslip = computed<PayslipDto | null>(() => {
    const list = this.sortedPayslips();
    if (list.length === 0) {
      return null;
    }
    const selectedId = this.activePayslipId();
    if (selectedId) {
      for (const item of list) {
        if (item.id === selectedId) {
          return item;
        }
      }
    }
    return list[0];
  });

  readonly activeSegments = computed(() => {
    const slip = this.activePayslip();
    if (!slip || slip.grossIncome <= 0) {
      return { netPercent: 100, ssoPercent: 0, taxAndOtherPercent: 0 };
    }
    const gross = slip.grossIncome;
    const netPercent = Math.max(10, Math.round((slip.netPay / gross) * 100));
    const ssoPercent = Math.max(0, Math.round((slip.ssoEmployeeAmount / gross) * 100));
    const taxAndOtherPercent = Math.max(0, 100 - netPercent - ssoPercent);
    return { netPercent, ssoPercent, taxAndOtherPercent };
  });

  readonly ytdStats = computed(() => {
    const list = this.payslips();
    let totalGross = 0;
    let totalNet = 0;
    let totalSso = 0;
    let totalTax = 0;

    for (const item of list) {
      totalGross += item.grossIncome;
      totalNet += item.netPay;
      totalSso += item.ssoEmployeeAmount;
      totalTax += item.withholdingTaxAmount;
    }

    const base = Math.max(1, totalGross);
    return {
      periodCount: list.length,
      totalGross,
      totalNet,
      totalSso,
      totalTax,
      netPercent: Math.min(100, Math.round((totalNet / base) * 100)),
      ssoPercent: Math.min(100, Math.round((totalSso / base) * 100)),
      taxPercent: Math.min(100, Math.round((totalTax / base) * 100)),
    };
  });

  readonly activeBranchName = computed(() => {
    const companyId = this.authSessionStore.activeCompanyId();
    const companies = this.authSessionStore.companies();
    for (const company of companies) {
      if (company.companyId === companyId) {
        return company.legalName;
      }
    }
    return '';
  });

  onSortValueChange(val: string): void {
    this.sortOption.set(val);
    const parts = val.split(':');
    if (parts.length === 2) {
      this.sortBy.set(parts[0]);
      this.sortDirection.set(parts[1] === 'asc' ? 'asc' : 'desc');
    }
    this.page.set(1);
  }

  ngOnInit(): void {
    this.loadPayslips();
  }

  loadPayslips(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.portalPayslipsService
      .getMyPayslips()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.payslips.set(data);
          this.activePayslipId.set(data.length > 0 ? data[0].id : null);
          this.page.set(1);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.payslips.set([]);
          this.activePayslipId.set(null);
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถโหลดสลิปเงินเดือนได้'));
          this.isLoading.set(false);
        },
      });
  }

  selectPeriodCard(slip: PayslipDto): void {
    this.activePayslipId.set(slip.id);
  }

  getInitials(name: string): string {
    const parts = name.trim().split(/\s+/);
    if (parts.length >= 2) {
      return `${parts[0].charAt(0)}${parts[1].charAt(0)}`.toUpperCase();
    }
    return name.slice(0, 2).toUpperCase();
  }

  getNetRatio(slip: PayslipDto): number {
    if (slip.grossIncome <= 0) {
      return 100;
    }
    return Math.min(100, Math.max(0, Math.round((slip.netPay / slip.grossIncome) * 100)));
  }

  onSearchInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.searchQuery.set(input.value);
    this.page.set(1);
  }

  onSortOptionChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    const value = select.value;
    this.sortOption.set(value);

    switch (value) {
      case 'periodCode:asc':
        this.sortBy.set('periodCode');
        this.sortDirection.set('asc');
        break;
      case 'netPay:desc':
        this.sortBy.set('netPay');
        this.sortDirection.set('desc');
        break;
      case 'grossIncome:desc':
        this.sortBy.set('grossIncome');
        this.sortDirection.set('desc');
        break;
      default:
        this.sortBy.set('periodCode');
        this.sortDirection.set('desc');
        break;
    }

    this.page.set(1);
  }

  goToPrevPage(): void {
    const current = this.page();
    if (current > 1) {
      this.page.set(current - 1);
    }
  }

  goToNextPage(): void {
    const current = this.page();
    if (current < this.totalPages()) {
      this.page.set(current + 1);
    }
  }

  formatMoney(amount: number): string {
    return formatCurrencyThb(amount);
  }

  printPayslip(): void {
    window.print();
  }
}
