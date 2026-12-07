import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';

export interface AttendanceBreakdownStats {
  totalDays: number;
  presentCount: number;
  lateCount: number;
  earlyOutCount: number;
  exceptionCount: number;
  onLeaveCount: number;
  punctualRate: number;
  lateOrEarlyCount?: number;
  totalLateMinutes?: number;
  totalWorkedText?: string;
  totalOtText?: string;
}

interface DonutSliceVm {
  id: string;
  label: string;
  count: number;
  strokeDasharray: string;
  strokeDashoffset: number;
}

interface BreakdownBarVm {
  id: string;
  label: string;
  count: number;
  total: number;
  percent: number;
  barClass: string;
}

@Component({
  selector: 'app-attendance-breakdown-card',
  standalone: true,
  templateUrl: './attendance-breakdown-card.component.html',
  styleUrl: './attendance-breakdown-card.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AttendanceBreakdownCardComponent {
  readonly stats = input.required<AttendanceBreakdownStats>();
  readonly periodLabel = input<string>('30 วันล่าสุด');
  readonly showAdjustmentAction = input<boolean>(true);
  readonly requestAdjustment = output<void>();

  readonly activeTab = signal<'DONUT' | 'SUMMARY'>('DONUT');

  protected setTab(tab: 'DONUT' | 'SUMMARY'): void {
    this.activeTab.set(tab);
  }

  private readonly donutRadius = 56;
  private readonly donutCircumference = 2 * Math.PI * this.donutRadius;
  private readonly sliceGapPx = 3;

  protected readonly showDonutTrack = computed(() => {
    const s = this.stats();
    const sum = s.presentCount + s.lateCount + s.earlyOutCount + s.exceptionCount + s.onLeaveCount;
    return sum <= 0 || s.totalDays > sum;
  });

  protected readonly donutSegments = computed<DonutSliceVm[]>(() => {
    const s = this.stats();
    const rawSlices = [
      { id: 'present', label: 'มาตรงเวลา (ปกติ)', count: s.presentCount },
      { id: 'late', label: 'มาสาย', count: s.lateCount },
      { id: 'early-out', label: 'ออกก่อน', count: s.earlyOutCount },
      { id: 'exception', label: 'ลืมลงเวลา / ขาดงาน', count: s.exceptionCount },
      { id: 'leave', label: 'วันลา', count: s.onLeaveCount },
    ];

    const activeSlices = rawSlices.filter((slice) => slice.count > 0);
    const totalCount = activeSlices.reduce((acc, slice) => acc + slice.count, 0);
    if (totalCount <= 0) {
      return [];
    }

    const gapPx = activeSlices.length > 1 ? this.sliceGapPx : 0;
    const segments: DonutSliceVm[] = [];
    let cumulativeLength = 0;

    for (const slice of activeSlices) {
      const rawLength = (slice.count / totalCount) * this.donutCircumference;
      const visibleLength = Math.max(0, rawLength - gapPx);
      segments.push({
        id: slice.id,
        label: slice.label,
        count: slice.count,
        strokeDasharray: `${visibleLength.toFixed(2)} ${this.donutCircumference.toFixed(2)}`,
        strokeDashoffset: -cumulativeLength,
      });
      cumulativeLength += rawLength;
    }

    return segments;
  });

  protected readonly breakdownBars = computed<BreakdownBarVm[]>(() => {
    const s = this.stats();
    const denominator = Math.max(1, s.totalDays);

    const rows = [
      { id: 'present', label: 'มาตรงเวลา (ปกติ)', count: s.presentCount, barClass: 'bar-series-1' },
      { id: 'late', label: 'มาสาย', count: s.lateCount, barClass: 'bar-series-2' },
      { id: 'early-out', label: 'ออกก่อน', count: s.earlyOutCount, barClass: 'bar-series-4' },
      {
        id: 'exception',
        label: 'ลืมลงเวลา / ขาดงาน',
        count: s.exceptionCount,
        barClass: 'bar-series-3',
      },
      { id: 'leave', label: 'วันลา', count: s.onLeaveCount, barClass: 'bar-series-5' },
    ];

    return rows.map((row) => ({
      id: row.id,
      label: row.label,
      count: row.count,
      total: s.totalDays,
      percent: Math.min(100, Math.round((row.count / denominator) * 100)),
      barClass: row.barClass,
    }));
  });

  onRequestAdjustmentClick(): void {
    this.requestAdjustment.emit();
  }
}
