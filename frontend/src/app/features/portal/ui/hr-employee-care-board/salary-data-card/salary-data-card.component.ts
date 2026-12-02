import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import {
  EmployeeCareSalaryPointDto,
  formatCurrencyThb,
} from '../../../models/portal-dashboard.models';

export type SalaryChartMode = 'BAR' | 'LINE';

interface SalaryYAxisTickVm {
  y: number;
  label: string;
}

interface SalaryBarPairVm {
  periodCode: string;
  centerX: number;
  netX: number;
  netY: number;
  netHeight: number;
  grossX: number;
  grossY: number;
  grossHeight: number;
  barWidth: number;
  isLatest: boolean;
  showAxisLabel: boolean;
  netTooltip: string;
  grossTooltip: string;
}

interface SalaryLinePointVm {
  periodCode: string;
  x: number;
  netY: number;
  grossY: number;
  isLatest: boolean;
  showAxisLabel: boolean;
  netTooltip: string;
  grossTooltip: string;
}

interface SalaryLineChartVm {
  netPolyline: string;
  grossPolyline: string;
  points: SalaryLinePointVm[];
}

@Component({
  selector: 'app-salary-data-card',
  standalone: true,
  imports: [],
  templateUrl: './salary-data-card.component.html',
  styleUrl: './salary-data-card.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SalaryDataCardComponent {
  readonly salaryHistory = input<EmployeeCareSalaryPointDto[]>([]);
  readonly employeeId = input<string | null>(null);

  readonly isSalaryRevealed = signal<boolean>(false);
  readonly chartMode = signal<SalaryChartMode>('BAR');

  protected readonly svgWidth = 560;
  protected readonly svgHeight = 200;
  protected readonly plotLeft = 52;
  protected readonly plotRight = 544;
  protected readonly plotTop = 16;
  protected readonly plotBottom = 164;
  protected readonly axisLabelY = 186;

  protected readonly salaryPoints = computed<EmployeeCareSalaryPointDto[]>(() => {
    const items = this.salaryHistory();
    if (!items || items.length === 0) {
      return [];
    }
    return items.slice(-12);
  });

  protected readonly latestSalaryPoint = computed<EmployeeCareSalaryPointDto | null>(() => {
    const points = this.salaryPoints();
    if (points.length === 0) {
      return null;
    }
    return points[points.length - 1];
  });

  protected readonly canToggleChartMode = computed<boolean>(() => {
    return this.salaryPoints().length >= 2;
  });

  protected readonly effectiveChartMode = computed<SalaryChartMode>(() => {
    if (this.chartMode() === 'LINE' && this.canToggleChartMode()) {
      return 'LINE';
    }
    return 'BAR';
  });

  protected readonly subtitleText = computed<string>(() => {
    const latest = this.latestSalaryPoint();
    if (!latest) {
      return 'ยังไม่มีประวัติสลิปเงินเดือน';
    }
    const count = this.salaryPoints().length;
    if (count > 1) {
      return `งวดล่าสุด (${latest.periodCode}) · ${count} งวด`;
    }
    return `งวดล่าสุด (${latest.periodCode})`;
  });

  protected readonly latestNetPayText = computed<string>(() => {
    const latest = this.latestSalaryPoint();
    if (!latest) {
      return '—';
    }
    if (!this.isSalaryRevealed()) {
      return '•••••• บาท';
    }
    return `${formatCurrencyThb(latest.netPay)} บาท`;
  });

  protected readonly latestGrossIncomeText = computed<string>(() => {
    const latest = this.latestSalaryPoint();
    if (!latest) {
      return '—';
    }
    if (!this.isSalaryRevealed()) {
      return '•••••• บาท';
    }
    return `${formatCurrencyThb(latest.grossIncome)} บาท`;
  });

  protected readonly chartScaleMax = computed<number>(() => {
    const points = this.salaryPoints();
    let rawMax = 0;

    for (const point of points) {
      if (point.netPay > rawMax) {
        rawMax = point.netPay;
      }
      if (point.grossIncome > rawMax) {
        rawMax = point.grossIncome;
      }
    }

    if (rawMax <= 0) {
      return 0;
    }

    return this.calculateNiceScaleMax(rawMax);
  });

  protected readonly yAxisTicks = computed<SalaryYAxisTickVm[]>(() => {
    const scaleMax = this.chartScaleMax();
    const revealed = this.isSalaryRevealed();
    const plotHeight = this.plotBottom - this.plotTop;

    if (scaleMax <= 0) {
      return [{ y: this.plotBottom, label: '0' }];
    }

    const step = scaleMax / 3;
    const ticks: SalaryYAxisTickVm[] = [];
    for (let stepIndex = 0; stepIndex <= 3; stepIndex += 1) {
      const ratio = stepIndex / 3;
      const tickValue = step * stepIndex;
      const y = this.plotBottom - ratio * plotHeight;

      let label = '0';
      if (stepIndex > 0) {
        if (revealed) {
          label = this.formatCompactAxisValue(tickValue);
        } else {
          label = '•••';
        }
      }

      ticks.push({ y, label });
    }

    return ticks;
  });

  protected readonly barPairs = computed<SalaryBarPairVm[]>(() => {
    const points = this.salaryPoints();
    if (points.length === 0) {
      return [];
    }

    const scaleMax = this.chartScaleMax();
    const revealed = this.isSalaryRevealed();
    const count = points.length;
    const plotWidth = this.plotRight - this.plotLeft;
    const plotHeight = this.plotBottom - this.plotTop;
    const slotWidth = plotWidth / count;
    const pairGap = 4;

    let barWidth = 14;
    if (count > 9) {
      barWidth = 10;
    } else if (count > 6) {
      barWidth = 12;
    }

    const pairTotalWidth = barWidth * 2 + pairGap;
    const pairs: SalaryBarPairVm[] = [];

    for (let index = 0; index < count; index += 1) {
      const point = points[index];
      const centerX = this.plotLeft + index * slotWidth + slotWidth / 2;
      const netX = centerX - pairTotalWidth / 2;
      const grossX = netX + barWidth + pairGap;

      const netHeight = this.calculateBarHeight(point.netPay, scaleMax, plotHeight);
      const grossHeight = this.calculateBarHeight(point.grossIncome, scaleMax, plotHeight);

      pairs.push({
        periodCode: point.periodCode,
        centerX,
        netX,
        netY: this.plotBottom - netHeight,
        netHeight,
        grossX,
        grossY: this.plotBottom - grossHeight,
        grossHeight,
        barWidth,
        isLatest: index === count - 1,
        showAxisLabel: this.shouldShowPeriodLabel(index, count),
        netTooltip: this.buildTooltip(point.periodCode, 'รับสุทธิ', point.netPay, revealed),
        grossTooltip: this.buildTooltip(point.periodCode, 'รายได้รวม', point.grossIncome, revealed),
      });
    }

    return pairs;
  });

  protected readonly lineChart = computed<SalaryLineChartVm>(() => {
    const points = this.salaryPoints();
    if (points.length < 2) {
      return {
        netPolyline: '',
        grossPolyline: '',
        points: [],
      };
    }

    const scaleMax = this.chartScaleMax();
    const revealed = this.isSalaryRevealed();
    const count = points.length;
    const plotHeight = this.plotBottom - this.plotTop;
    const lineStartX = this.plotLeft + 24;
    const lineEndX = this.plotRight - 24;
    const usableWidth = lineEndX - lineStartX;

    const netCoords: string[] = [];
    const grossCoords: string[] = [];
    const linePoints: SalaryLinePointVm[] = [];

    for (let index = 0; index < count; index += 1) {
      const point = points[index];
      const x = lineStartX + (index / (count - 1)) * usableWidth;
      const netY = this.calculateLineY(point.netPay, scaleMax, plotHeight);
      const grossY = this.calculateLineY(point.grossIncome, scaleMax, plotHeight);

      netCoords.push(`${x.toFixed(1)},${netY.toFixed(1)}`);
      grossCoords.push(`${x.toFixed(1)},${grossY.toFixed(1)}`);

      linePoints.push({
        periodCode: point.periodCode,
        x,
        netY,
        grossY,
        isLatest: index === count - 1,
        showAxisLabel: this.shouldShowPeriodLabel(index, count),
        netTooltip: this.buildTooltip(point.periodCode, 'รับสุทธิ', point.netPay, revealed),
        grossTooltip: this.buildTooltip(point.periodCode, 'รายได้รวม', point.grossIncome, revealed),
      });
    }

    return {
      netPolyline: netCoords.join(' '),
      grossPolyline: grossCoords.join(' '),
      points: linePoints,
    };
  });

  protected toggleSalaryReveal(): void {
    this.isSalaryRevealed.set(!this.isSalaryRevealed());
  }

  protected setChartMode(mode: SalaryChartMode): void {
    if (mode === 'LINE' && !this.canToggleChartMode()) {
      return;
    }
    this.chartMode.set(mode);
  }

  private calculateNiceScaleMax(rawMax: number): number {
    const rawStep = rawMax / 3;
    const magnitude = Math.pow(10, Math.floor(Math.log10(rawStep)));
    const normalized = rawStep / magnitude;

    let multiplier = 10;
    if (normalized <= 1) {
      multiplier = 1;
    } else if (normalized <= 2) {
      multiplier = 2;
    } else if (normalized <= 2.5) {
      multiplier = 2.5;
    } else if (normalized <= 5) {
      multiplier = 5;
    }

    return multiplier * magnitude * 3;
  }

  private formatCompactAxisValue(value: number): string {
    if (value <= 0) {
      return '0';
    }
    if (value >= 1000000) {
      const millions = Math.round((value / 1000000) * 10) / 10;
      if (Number.isInteger(millions)) {
        return `${millions}M`;
      }
      return `${millions.toFixed(1)}M`;
    }
    if (value >= 1000) {
      const thousands = Math.round((value / 1000) * 10) / 10;
      if (Number.isInteger(thousands)) {
        return `${thousands}k`;
      }
      return `${thousands.toFixed(1)}k`;
    }
    return String(Math.round(value));
  }

  private calculateBarHeight(amount: number, scaleMax: number, plotHeight: number): number {
    if (amount <= 0 || scaleMax <= 0) {
      return 0;
    }
    const rawHeight = (amount / scaleMax) * plotHeight;
    if (rawHeight < 6) {
      return 6;
    }
    if (rawHeight > plotHeight) {
      return plotHeight;
    }
    return rawHeight;
  }

  private calculateLineY(amount: number, scaleMax: number, plotHeight: number): number {
    if (amount <= 0 || scaleMax <= 0) {
      return this.plotBottom;
    }
    const clampedRatio = Math.min(1, amount / scaleMax);
    return this.plotBottom - clampedRatio * plotHeight;
  }

  private shouldShowPeriodLabel(index: number, totalCount: number): boolean {
    if (totalCount <= 8) {
      return true;
    }
    const distanceFromLatest = totalCount - 1 - index;
    return distanceFromLatest % 2 === 0;
  }

  private buildTooltip(
    periodCode: string,
    seriesLabel: string,
    amount: number,
    isRevealed: boolean,
  ): string {
    if (!isRevealed) {
      return `${periodCode} · ${seriesLabel} •••••• บาท`;
    }
    return `${periodCode} · ${seriesLabel} ${formatCurrencyThb(amount)} บาท`;
  }
}
