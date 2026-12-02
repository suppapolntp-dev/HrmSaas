import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  EmployeeCareAttendanceDto,
  formatMinutesToDuration,
} from '../../../models/portal-dashboard.models';

export type AttendanceDonutTab = 'OVERVIEW' | 'HOURS';

interface RawDonutSlice {
  id: string;
  label: string;
  count: number;
}

interface DonutSegmentVm {
  id: string;
  label: string;
  count: number;
  strokeDasharray: string;
  strokeDashoffset: number;
}

interface DonutLegendRowVm {
  id: string;
  label: string;
  valueText: string;
  swatchClass: string;
}

@Component({
  selector: 'app-attendance-donut-card',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './attendance-donut-card.component.html',
  styleUrl: './attendance-donut-card.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AttendanceDonutCardComponent {
  readonly attendance = input.required<EmployeeCareAttendanceDto>();
  readonly employeeId = input<string | null>(null);

  readonly activeTab = signal<AttendanceDonutTab>('OVERVIEW');

  private readonly donutRadius = 62;
  private readonly donutCircumference = 2 * Math.PI * this.donutRadius;
  private readonly sliceGapPx = 3;

  protected readonly attendanceRatePercent = computed(() => {
    const att = this.attendance();
    if (att.totalDays30d <= 0) {
      return 0;
    }
    const rawPercent = Math.round((att.onTimeCount / att.totalDays30d) * 100);
    if (rawPercent < 0) {
      return 0;
    }
    if (rawPercent > 100) {
      return 100;
    }
    return rawPercent;
  });

  protected readonly workedDaysCount = computed(() => {
    const att = this.attendance();
    return att.onTimeCount + att.lateCount;
  });

  protected readonly workedDurationText = computed(() => {
    return formatMinutesToDuration(this.attendance().totalWorkedMinutes30d);
  });

  protected readonly workedHoursCompactText = computed(() => {
    const totalMinutes = this.attendance().totalWorkedMinutes30d;
    if (totalMinutes <= 0) {
      return '0.0 ชม.';
    }
    const hours = totalMinutes / 60;
    return `${hours.toFixed(1)} ชม.`;
  });

  protected readonly averageDailyHoursText = computed(() => {
    const workedDays = this.workedDaysCount();
    const totalMinutes = this.attendance().totalWorkedMinutes30d;
    if (workedDays <= 0 || totalMinutes <= 0) {
      return '0.0 ชม./วัน';
    }
    const averageHours = totalMinutes / workedDays / 60;
    return `${averageHours.toFixed(1)} ชม./วัน`;
  });

  protected readonly showDonutTrack = computed(() => {
    const att = this.attendance();
    const sumCounts = att.onTimeCount + att.lateCount + att.leaveOrAbsentCount;
    return sumCounts <= 0 || att.totalDays30d > sumCounts;
  });

  protected readonly donutSegments = computed<DonutSegmentVm[]>(() => {
    const att = this.attendance();
    const sumCounts = att.onTimeCount + att.lateCount + att.leaveOrAbsentCount;
    const total = Math.max(att.totalDays30d, sumCounts);

    if (total <= 0 || sumCounts <= 0) {
      return [];
    }

    const rawSlices: RawDonutSlice[] = [
      { id: 'on-time', label: 'ตรงเวลา', count: att.onTimeCount },
      { id: 'late', label: 'มาสาย', count: att.lateCount },
      { id: 'leave-absent', label: 'ลา / ขาดงาน', count: att.leaveOrAbsentCount },
    ];

    const activeSlices: RawDonutSlice[] = [];
    for (const slice of rawSlices) {
      if (slice.count > 0) {
        activeSlices.push(slice);
      }
    }

    const hasMultipleSlices = activeSlices.length > 1;
    const circumference = this.donutCircumference;
    const segments: DonutSegmentVm[] = [];
    let accumulatedLength = 0;

    for (const slice of activeSlices) {
      const rawLength = (slice.count / total) * circumference;
      let visibleLength = rawLength;
      let gapHalfOffset = 0;

      if (hasMultipleSlices && rawLength > this.sliceGapPx + 1) {
        visibleLength = rawLength - this.sliceGapPx;
        gapHalfOffset = this.sliceGapPx / 2;
      }

      const remainingLength = Math.max(0, circumference - visibleLength);
      const dashOffset = -(accumulatedLength + gapHalfOffset);

      segments.push({
        id: slice.id,
        label: slice.label,
        count: slice.count,
        strokeDasharray: `${visibleLength.toFixed(2)} ${remainingLength.toFixed(2)}`,
        strokeDashoffset: Number(dashOffset.toFixed(2)),
      });

      accumulatedLength += rawLength;
    }

    return segments;
  });

  protected readonly legendRows = computed<DonutLegendRowVm[]>(() => {
    const att = this.attendance();
    const tab = this.activeTab();

    if (tab === 'HOURS') {
      return [
        {
          id: 'hours-total',
          label: 'ชั่วโมงทำงานรวม (30 วัน)',
          valueText: this.workedDurationText(),
          swatchClass: 'swatch-4',
        },
        {
          id: 'hours-avg',
          label: 'เฉลี่ยต่อวันทำงาน',
          valueText: this.averageDailyHoursText(),
          swatchClass: 'swatch-5',
        },
        {
          id: 'hours-worked-days',
          label: 'วันมาทำงานทั้งหมด',
          valueText: `${this.workedDaysCount()} วัน`,
          swatchClass: 'swatch-1',
        },
        {
          id: 'hours-total-days',
          label: 'วันบันทึกทั้งหมด',
          valueText: `${att.totalDays30d} วัน`,
          swatchClass: 'swatch-2',
        },
        {
          id: 'hours-leave-absent',
          label: 'วันลา / ขาดงาน',
          valueText: `${att.leaveOrAbsentCount} วัน`,
          swatchClass: 'swatch-3',
        },
      ];
    }

    return [
      {
        id: 'overview-ontime',
        label: 'ตรงเวลา',
        valueText: `${att.onTimeCount} วัน`,
        swatchClass: 'swatch-1',
      },
      {
        id: 'overview-late',
        label: 'มาสาย',
        valueText: `${att.lateCount} วัน`,
        swatchClass: 'swatch-2',
      },
      {
        id: 'overview-issue',
        label: 'ลา / ขาดงาน',
        valueText: `${att.leaveOrAbsentCount} วัน`,
        swatchClass: 'swatch-3',
      },
      {
        id: 'overview-hours',
        label: 'ชั่วโมงทำงาน 30 วัน',
        valueText: this.workedDurationText(),
        swatchClass: 'swatch-4',
      },
      {
        id: 'overview-avg',
        label: 'เฉลี่ยต่อวันทำงาน',
        valueText: this.averageDailyHoursText(),
        swatchClass: 'swatch-5',
      },
    ];
  });

  protected readonly fallbackToggleLabel = computed(() => {
    if (this.activeTab() === 'OVERVIEW') {
      return 'ดูชั่วโมงทำงาน';
    }
    return 'ดูรูปแบบเข้างาน';
  });

  protected setActiveTab(tab: AttendanceDonutTab): void {
    this.activeTab.set(tab);
  }

  protected toggleActiveTab(): void {
    if (this.activeTab() === 'OVERVIEW') {
      this.activeTab.set('HOURS');
      return;
    }
    this.activeTab.set('OVERVIEW');
  }
}
