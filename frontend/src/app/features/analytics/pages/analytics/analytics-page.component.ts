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
import { forkJoin } from 'rxjs';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { DataTableComponent } from '../../../../shared/ui/data-table/data-table.component';
import { DataTableColumn } from '../../../../shared/ui/data-table/data-table.models';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { formatCurrencyAmount, formatPercentValue } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { AnalyticsService } from '../../data-access/analytics.service';
import {
  AbsenteeismAnalyticsDto,
  ExecutiveAnalyticsSummaryDto,
  PayrollForecastDto,
  TurnoverAnalyticsDto,
} from '../../models/analytics.models';

type AnalyticsTab = 'people' | 'finance' | 'workforce_cost';

@Component({
  selector: 'app-analytics-page',
  standalone: true,
  imports: [DataTableComponent, StateContainerComponent],
  templateUrl: './analytics-page.component.html',
  styleUrl: './analytics-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AnalyticsPageComponent implements OnInit {
  private readonly analyticsService = inject(AnalyticsService);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);

  readonly summary = signal<ExecutiveAnalyticsSummaryDto | null>(null);
  readonly turnover = signal<TurnoverAnalyticsDto | null>(null);
  readonly absenteeism = signal<AbsenteeismAnalyticsDto | null>(null);
  readonly payrollForecast = signal<PayrollForecastDto | null>(null);
  readonly activeTab = signal<AnalyticsTab>('people');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly page = signal(1);
  readonly pageSize = signal(this.appConfig.defaultPageSize);

  readonly departmentColumns: DataTableColumn[] = [
    { key: 'departmentName', label: 'แผนก' },
    { key: 'headcount', label: 'จำนวนพนักงาน', align: 'right', isNumeric: true },
    { key: 'averageGoalAchievementPercent', label: 'ค่าเฉลี่ยผลสำเร็จ KPI/OKR', align: 'right', isNumeric: true },
  ];

  readonly financeColumns: DataTableColumn[] = [
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'metric', label: 'รายการ' },
    { key: 'value', label: 'มูลค่า / จำนวน', align: 'right', isNumeric: true },
    { key: 'detail', label: 'รายละเอียดเพิ่มเติม' },
  ];

  readonly turnoverColumns: DataTableColumn[] = [
    { key: 'departmentName', label: 'แผนก' },
    { key: 'activeHeadcount', label: 'พนักงานปัจจุบัน', align: 'right', isNumeric: true },
    { key: 'hiresCount', label: 'รับใหม่ (12 เดือน)', align: 'right', isNumeric: true },
    { key: 'separationsCount', label: 'ลาออก (12 เดือน)', align: 'right', isNumeric: true },
    { key: 'turnoverRatePercent', label: 'อัตราลาออก (%)', align: 'right', isNumeric: true },
  ];

  readonly attendanceTrendColumns: DataTableColumn[] = [
    { key: 'monthLabel', label: 'เดือน' },
    { key: 'totalRecords', label: 'รายการทั้งหมด', align: 'right', isNumeric: true },
    { key: 'lateCount', label: 'มาสาย', align: 'right', isNumeric: true },
    { key: 'earlyOutCount', label: 'ออกก่อน', align: 'right', isNumeric: true },
    { key: 'absentCount', label: 'ขาดงาน', align: 'right', isNumeric: true },
    { key: 'missingPunchCount', label: 'ลืมลงเวลา', align: 'right', isNumeric: true },
    { key: 'otHours', label: 'ชั่วโมง OT', align: 'right', isNumeric: true },
  ];

  readonly payrollForecastColumns: DataTableColumn[] = [
    { key: 'departmentName', label: 'แผนก' },
    { key: 'activeHeadcount', label: 'พนักงาน', align: 'right', isNumeric: true },
    { key: 'monthlyBasePayroll', label: 'เงินเดือนฐาน/เดือน', align: 'right', isNumeric: true },
    { key: 'monthlyBudgetShare', label: 'งบประมาณ/เดือน', align: 'right', isNumeric: true },
    { key: 'annualHeadcountBudget', label: 'งบประมาณทั้งปี', align: 'right', isNumeric: true },
  ];

  readonly financeRows = computed(() => {
    const s = this.summary();
    if (!s) {
      return [];
    }
    return [
      {
        category: 'Payroll',
        metric: 'เงินเดือนงวดล่าสุด (Gross)',
        value: this.formatMoney(s.latestPayrollGrossTotal),
        detail: `สุทธิ (Net) ${this.formatMoney(s.latestPayrollNetTotal)}`,
      },
      {
        category: 'Expenses',
        metric: 'ค่าใช้จ่ายรออนุมัติ',
        value: this.formatMoney(s.pendingExpensesTotal),
        detail: `จ่ายคืนแล้ว ${this.formatMoney(s.reimbursedExpensesTotal)}`,
      },
      {
        category: 'Assets',
        metric: 'อัตราถือครองทรัพย์สิน',
        value: `${s.assignedAssetsCount} / ${s.totalAssetsCount}`,
        detail: 'มอบหมายแล้ว / ทรัพย์สินทั้งหมด',
      },
      {
        category: 'Culture',
        metric: 'คำชื่นชมในองค์กรทั้งหมด',
        value: `${s.totalRecognitionsCount}`,
        detail: 'ครั้งที่มีการส่งต่อค่านิยม',
      },
    ];
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      summary: this.analyticsService.getExecutiveSummary(),
      turnover: this.analyticsService.getTurnover(),
      absenteeism: this.analyticsService.getAbsenteeism(),
      payrollForecast: this.analyticsService.getPayrollForecast(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.summary.set(res.summary);
          this.turnover.set(res.turnover);
          this.absenteeism.set(res.absenteeism);
          this.payrollForecast.set(res.payrollForecast);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.summary.set(null);
          this.turnover.set(null);
          this.absenteeism.set(null);
          this.payrollForecast.set(null);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลวิเคราะห์ผู้บริหารได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  selectTab(tab: AnalyticsTab): void {
    this.activeTab.set(tab);
  }

  formatMoney(value: number): string {
    return formatCurrencyAmount(value);
  }

  formatPercent(value: number): string {
    return formatPercentValue(value);
  }

  clampPercent(value: number): number {
    if (value < 0) return 0;
    if (value > 100) return 100;
    return Math.round(value);
  }

  getAssetUtilizationPercent(assigned: number, total: number): number {
    if (total <= 0) return 0;
    return this.clampPercent((assigned / total) * 100);
  }
}
