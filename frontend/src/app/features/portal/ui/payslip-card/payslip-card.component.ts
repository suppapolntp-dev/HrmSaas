import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import {
  LatestPayslipSnapshotDto,
  formatCurrencyThb,
  formatDateOnlyThai,
} from '../../models/portal-dashboard.models';

@Component({
  selector: 'app-payslip-card',
  standalone: true,
  imports: [RouterLink, StatusIndicatorComponent],
  templateUrl: './payslip-card.component.html',
  styleUrl: './payslip-card.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PayslipCardComponent {
  readonly payslip = input.required<LatestPayslipSnapshotDto>();
  readonly isRevealed = signal<boolean>(false);

  protected readonly netRatioPercent = computed<number>(() => {
    const data = this.payslip();
    if (data.grossIncome <= 0) {
      return 0;
    }
    return this.clampPercent((data.netPay / data.grossIncome) * 100);
  });

  protected readonly deductionRatioPercent = computed<number>(() => {
    const data = this.payslip();
    if (data.grossIncome <= 0) {
      return 0;
    }
    return this.clampPercent((data.totalDeductions / data.grossIncome) * 100);
  });

  protected toggleReveal(): void {
    this.isRevealed.set(!this.isRevealed());
  }

  protected formatPayDate(dateText: string): string {
    return formatDateOnlyThai(dateText);
  }

  protected formatAmount(amount: number): string {
    if (!this.isRevealed()) {
      return '••••••';
    }
    return `${formatCurrencyThb(amount)} ฿`;
  }

  protected formatPercent(value: number): string {
    if (!this.isRevealed()) {
      return '••%';
    }
    return `${value.toFixed(1)}%`;
  }

  protected buildSparklinePoints(ratioPercent: number): string {
    if (!this.isRevealed()) {
      return 'M 2 34 L 94 34';
    }
    const peakY = Math.round(30 - (ratioPercent / 100) * 20);
    const endY = Math.min(34, peakY + 4);
    const midY = Math.round((32 + peakY) / 2);
    return `M 2 32 C 18 34, 24 ${midY + 4}, 38 ${midY} C 50 ${midY - 3}, 56 ${peakY}, 68 ${peakY} C 78 ${peakY}, 84 ${endY + 2}, 94 ${endY}`;
  }

  protected buildSparklineArea(ratioPercent: number): string {
    const line = this.buildSparklinePoints(ratioPercent);
    return `${line} L 94 38 L 2 38 Z`;
  }

  protected getSparklinePeakY(ratioPercent: number): number {
    if (!this.isRevealed()) {
      return 34;
    }
    return Math.round(30 - (ratioPercent / 100) * 20);
  }

  private clampPercent(value: number): number {
    if (value < 0) {
      return 0;
    }
    if (value > 100) {
      return 100;
    }
    return value;
  }
}
