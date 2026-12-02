import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  StatusIndicatorComponent,
  StatusTone,
} from '../../../../../shared/ui/status-indicator/status-indicator.component';
import {
  HrOverviewDto,
  TeamPulseDto,
  mapEmploymentTypeLabel,
} from '../../../models/portal-dashboard.models';

interface BreakdownRow {
  key: string;
  label: string;
  count: number;
  percent: number;
  toneClass: string;
  tone: StatusTone;
}

@Component({
  selector: 'app-workforce-charts-band',
  standalone: true,
  imports: [RouterLink, StatusIndicatorComponent],
  templateUrl: './workforce-charts-band.component.html',
  styleUrl: './workforce-charts-band.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkforceChartsBandComponent {
  readonly teamPulse = input<TeamPulseDto | null>(null);
  readonly hrOverview = input<HrOverviewDto | null>(null);

  private readonly donutCircumference = 2 * Math.PI * 42;

  protected readonly totalScheduled = computed(() => {
    const pulse = this.teamPulse();
    return pulse ? Math.max(0, pulse.totalScheduledCount) : 0;
  });

  protected readonly attendedCount = computed(() => {
    const pulse = this.teamPulse();
    if (!pulse) {
      return 0;
    }
    return pulse.presentCount + pulse.lateCount;
  });

  protected readonly attendanceRatePercent = computed(() => {
    const total = this.totalScheduled();
    if (total <= 0) {
      return 0;
    }
    return Math.min(100, Math.round((this.attendedCount() / total) * 100));
  });

  protected readonly issueOrLeaveCount = computed(() => {
    const pulse = this.teamPulse();
    if (!pulse) {
      return 0;
    }
    return pulse.absentCount + pulse.missingPunchCount + pulse.onLeaveCount;
  });

  protected readonly donutSegments = computed(() => {
    const pulse = this.teamPulse();
    const c = this.donutCircumference;
    if (!pulse || pulse.totalScheduledCount <= 0) {
      return {
        onTimeDash: `0 ${c}`,
        onTimeOffset: 0,
        lateDash: `0 ${c}`,
        lateOffset: 0,
        issueDash: `0 ${c}`,
        issueOffset: 0,
        onTimePct: 0,
        latePct: 0,
        issuePct: 0,
      };
    }

    const total = Math.max(
      pulse.totalScheduledCount,
      pulse.presentCount + pulse.lateCount + this.issueOrLeaveCount(),
    );
    const onTimeLen = (pulse.presentCount / total) * c;
    const lateLen = (pulse.lateCount / total) * c;
    const issueLen = (this.issueOrLeaveCount() / total) * c;

    return {
      onTimeDash: `${onTimeLen.toFixed(2)} ${c.toFixed(2)}`,
      onTimeOffset: 0,
      lateDash: `${lateLen.toFixed(2)} ${c.toFixed(2)}`,
      lateOffset: -onTimeLen,
      issueDash: `${issueLen.toFixed(2)} ${c.toFixed(2)}`,
      issueOffset: -(onTimeLen + lateLen),
      onTimePct: Math.round((pulse.presentCount / total) * 100),
      latePct: Math.round((pulse.lateCount / total) * 100),
      issuePct: Math.round((this.issueOrLeaveCount() / total) * 100),
    };
  });

  protected readonly totalHeadcount = computed(() => {
    const hr = this.hrOverview();
    if (!hr) {
      return 0;
    }
    return hr.activeCount + hr.probationCount;
  });

  protected readonly structureRows = computed<BreakdownRow[]>(() => {
    const hr = this.hrOverview();
    if (!hr) {
      return [];
    }

    const palette: Array<{ toneClass: string; tone: StatusTone }> = [
      { toneClass: 'seg-brand', tone: 'warning' },
      { toneClass: 'seg-info', tone: 'info' },
      { toneClass: 'seg-success', tone: 'success' },
      { toneClass: 'seg-danger', tone: 'danger' },
      { toneClass: 'seg-neutral', tone: 'neutral' },
    ];

    const empTypes = hr.employmentTypeBreakdown ?? [];
    if (empTypes.length > 0) {
      const total = Math.max(
        1,
        empTypes.reduce((sum, item) => sum + item.count, 0),
      );
      return empTypes.map((item, idx) => {
        const style = palette[idx % palette.length];
        return {
          key: item.employmentType,
          label: mapEmploymentTypeLabel(item.employmentType),
          count: item.count,
          percent: Math.round((item.count / total) * 100),
          toneClass: style.toneClass,
          tone: style.tone,
        };
      });
    }

    const depts = hr.departmentBreakdown ?? [];
    if (depts.length === 0) {
      return [];
    }

    const total = Math.max(1, this.totalHeadcount());
    return depts.slice(0, 5).map((dept, idx) => {
      const count = dept.activeCount + dept.probationCount;
      const style = palette[idx % palette.length];
      return {
        key: dept.departmentId,
        label: dept.departmentName,
        count,
        percent: Math.round((count / total) * 100),
        toneClass: style.toneClass,
        tone: style.tone,
      };
    });
  });
}
