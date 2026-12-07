import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import {
  EmployeeGoalDto,
  PerformanceCycleDto,
  PerformanceReviewDto,
} from '../../models/performance.models';

const DONUT_CIRCUMFERENCE = 2 * Math.PI * 36;

@Component({
  selector: 'app-performance-analytics-band',
  standalone: true,
  templateUrl: './performance-analytics-band.component.html',
  styleUrl: './performance-analytics-band.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PerformanceAnalyticsBandComponent {
  readonly goals = input.required<EmployeeGoalDto[]>();
  readonly reviews = input.required<PerformanceReviewDto[]>();
  readonly cycles = input.required<PerformanceCycleDto[]>();
  readonly section = input<'all' | 'kpis' | 'charts'>('all');

  readonly avgAchievementPercent = computed(() => {
    const list = this.goals();
    if (list.length === 0) return 0;
    let sum = 0;
    for (const g of list) sum += g.achievementPercent;
    return Math.round(sum / list.length);
  });

  readonly completedGoalsCount = computed(() => {
    let count = 0;
    for (const g of this.goals()) {
      if (g.status === 'COMPLETED' || g.achievementPercent >= 100) count += 1;
    }
    return count;
  });

  readonly activeCyclesCount = computed(() => {
    let count = 0;
    for (const c of this.cycles()) {
      if (c.status === 'ACTIVE') count += 1;
    }
    return count;
  });

  readonly avgReviewScore = computed(() => {
    const submitted = this.reviews().filter((r) => r.overallScore !== null && r.overallScore !== undefined);
    if (submitted.length === 0) return '—';
    let sum = 0;
    for (const r of submitted) sum += Number(r.overallScore ?? 0);
    return (sum / submitted.length).toFixed(1);
  });

  readonly leaderboardGoals = computed(() => {
    return [...this.goals()]
      .sort((a, b) => b.achievementPercent - a.achievementPercent)
      .slice(0, 5);
  });

  readonly barChartItems = computed(() => {
    return this.goals().slice(0, 7).map((g, idx) => ({
      id: g.id,
      label: g.title.length > 10 ? `${g.title.slice(0, 10)}…` : g.title,
      pct: Math.min(100, Math.max(0, Math.round(g.achievementPercent))),
      x: idx * 52 + 16,
      height: Math.round((Math.min(100, Math.max(0, g.achievementPercent)) / 100) * 100),
    }));
  });

  readonly statusBreakdown = computed(() => {
    const list = this.goals();
    const total = list.length;
    let completed = 0;
    let inProgress = 0;
    let notStarted = 0;

    for (const g of list) {
      if (g.status === 'COMPLETED') completed += 1;
      else if (g.status === 'IN_PROGRESS') inProgress += 1;
      else notStarted += 1;
    }

    const compPct = total > 0 ? Math.round((completed / total) * 100) : 0;
    const progPct = total > 0 ? Math.round((inProgress / total) * 100) : 0;
    const notPct = total > 0 ? Math.max(0, 100 - compPct - progPct) : 0;

    const compLen = total > 0 ? (completed / total) * DONUT_CIRCUMFERENCE : 0;
    const progLen = total > 0 ? (inProgress / total) * DONUT_CIRCUMFERENCE : 0;
    const notLen = total > 0 ? (notStarted / total) * DONUT_CIRCUMFERENCE : 0;

    return {
      total,
      completed,
      inProgress,
      notStarted,
      compPct,
      progPct,
      notPct,
      compDash: `${compLen} ${DONUT_CIRCUMFERENCE}`,
      progDash: `${progLen} ${DONUT_CIRCUMFERENCE}`,
      progOffset: -compLen,
      notDash: `${notLen} ${DONUT_CIRCUMFERENCE}`,
      notOffset: -(compLen + progLen),
    };
  });

  readonly sparklinePoints = computed(() => {
    const list = this.goals().slice(0, 8);
    if (list.length <= 1) return '0,16 80,16';
    return list
      .map((g, i) => {
        const x = Math.round((i / (list.length - 1)) * 80);
        const y = Math.round(28 - (Math.min(100, Math.max(0, g.achievementPercent)) / 100) * 24);
        return `${x},${y}`;
      })
      .join(' ');
  });
}
