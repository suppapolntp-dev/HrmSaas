import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StatusIndicatorComponent } from '../../../../../shared/ui/status-indicator/status-indicator.component';
import { DailyAttendanceTrendPointDto } from '../../../models/portal-dashboard.models';

interface TrendBarVm {
  workDate: string;
  shortDate: string;
  x: number;
  barWidth: number;
  presentY: number;
  presentH: number;
  lateY: number;
  lateH: number;
  issueY: number;
  issueH: number;
  presentCount: number;
  lateCount: number;
  issueOrLeaveCount: number;
  totalCount: number;
}

@Component({
  selector: 'app-attendance-trend-chart',
  standalone: true,
  imports: [RouterLink, StatusIndicatorComponent],
  templateUrl: './attendance-trend-chart.component.html',
  styleUrl: './attendance-trend-chart.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AttendanceTrendChartComponent {
  readonly trendPoints = input<DailyAttendanceTrendPointDto[]>([]);

  protected readonly svgWidth = 700;
  protected readonly svgHeight = 190;
  private readonly plotTop = 16;
  private readonly plotBottom = 154;
  private readonly plotLeft = 36;
  private readonly plotRight = 684;

  protected readonly maxCount = computed(() => {
    const points = this.trendPoints();
    let maxVal = 0;
    for (const p of points) {
      const sum = Math.max(p.totalCount, p.presentCount + p.lateCount + p.issueOrLeaveCount);
      if (sum > maxVal) {
        maxVal = sum;
      }
    }
    return Math.max(4, Math.ceil(maxVal / 4) * 4);
  });

  protected readonly yTicks = computed(() => {
    const maxVal = this.maxCount();
    const plotH = this.plotBottom - this.plotTop;
    const steps = [0, 0.5, 1];
    return steps.map((ratio) => ({
      value: Math.round(maxVal * ratio),
      y: this.plotBottom - plotH * ratio,
    }));
  });

  protected readonly bars = computed<TrendBarVm[]>(() => {
    const points = this.trendPoints();
    if (points.length === 0) {
      return [];
    }

    const plotW = this.plotRight - this.plotLeft;
    const plotH = this.plotBottom - this.plotTop;
    const slotW = plotW / points.length;
    const barW = Math.min(26, Math.max(10, slotW * 0.56));
    const maxVal = this.maxCount();

    return points.map((p, idx) => {
      const presentH = (p.presentCount / maxVal) * plotH;
      const lateH = (p.lateCount / maxVal) * plotH;
      const issueH = (p.issueOrLeaveCount / maxVal) * plotH;

      const presentY = this.plotBottom - presentH;
      const lateY = presentY - lateH;
      const issueY = lateY - issueH;
      const x = this.plotLeft + idx * slotW + (slotW - barW) / 2;

      return {
        workDate: p.workDate,
        shortDate: this.formatShortDate(p.workDate),
        x,
        barWidth: barW,
        presentY,
        presentH,
        lateY,
        lateH,
        issueY,
        issueH,
        presentCount: p.presentCount,
        lateCount: p.lateCount,
        issueOrLeaveCount: p.issueOrLeaveCount,
        totalCount: p.totalCount,
      };
    });
  });

  private formatShortDate(dateText: string): string {
    const parts = dateText.split('-');
    if (parts.length === 3) {
      return `${parts[2]}/${parts[1]}`;
    }
    return dateText;
  }
}
