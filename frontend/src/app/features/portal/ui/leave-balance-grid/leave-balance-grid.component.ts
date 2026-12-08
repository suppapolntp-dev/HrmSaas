import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MyLeaveBalanceDto } from '../../models/portal-dashboard.models';

export interface DashboardMiniKpiCard {
  id: string;
  title: string;
  period: string;
  value: string;
  subtitle: string;
  route: string;
  iconType: 'ATTENDANCE' | 'LEAVE' | 'PAYSLIP' | 'APPROVAL';
}

interface LeaveDonutRow {
  id: string;
  name: string;
  remainingText: string;
  totalText: string;
  pendingDays: number;
  colorVar: string;
}

const LEAVE_DONUT_COLORS = [
  'var(--action-primary-bg)',
  'var(--status-info-fg)',
  'var(--status-success-fg)',
  'var(--status-warning-fg)',
  'var(--status-neutral-fg)',
];

@Component({
  selector: 'app-leave-balance-grid',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './leave-balance-grid.component.html',
  styleUrl: './leave-balance-grid.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LeaveBalanceGridComponent {
  private readonly destroyRef = inject(DestroyRef);

  readonly balances = input.required<readonly MyLeaveBalanceDto[]>();
  readonly kpiCards = input<readonly DashboardMiniKpiCard[]>([]);

  readonly activeTab = signal<'KPI_SUMMARY' | 'LEAVE_DONUT'>('KPI_SUMMARY');
  readonly isAutoRotatePaused = signal<boolean>(false);
  readonly cycleProgress = signal<number>(0);

  protected readonly hasKpiTabs = computed(() => this.kpiCards().length > 0);
  protected readonly ringDashOffset = computed(() => 62.83 - (62.83 * this.cycleProgress()) / 100);

  constructor() {
    const rotateTimer = setInterval(() => {
      if (this.isAutoRotatePaused() || !this.hasKpiTabs()) {
        return;
      }
      const next = this.cycleProgress() + 1.25;
      if (next >= 100) {
        this.cycleProgress.set(0);
        this.activeTab.update((tab) => (tab === 'KPI_SUMMARY' ? 'LEAVE_DONUT' : 'KPI_SUMMARY'));
      } else {
        this.cycleProgress.set(next);
      }
    }, 100);

    this.destroyRef.onDestroy(() => {
      clearInterval(rotateTimer);
    });
  }

  protected setActiveTab(tab: 'KPI_SUMMARY' | 'LEAVE_DONUT'): void {
    this.activeTab.set(tab);
    this.cycleProgress.set(0);
  }

  protected toggleAutoRotate(): void {
    this.isAutoRotatePaused.update((paused) => !paused);
  }

  protected readonly totalRemainingText = computed(() => {
    let total = 0;
    for (const item of this.balances()) {
      total += item.remainingDays;
    }
    return this.formatDays(total);
  });

  protected readonly legendRows = computed<LeaveDonutRow[]>(() => {
    const items = this.balances();
    const rows: LeaveDonutRow[] = [];
    for (let i = 0; i < items.length; i++) {
      const item = items[i];
      const total = item.carriedOverDays + item.entitledDays;
      rows.push({
        id: item.id,
        name: item.leaveTypeName,
        remainingText: this.formatDays(item.remainingDays),
        totalText: this.formatDays(total),
        pendingDays: item.pendingDays,
        colorVar: LEAVE_DONUT_COLORS[i % LEAVE_DONUT_COLORS.length],
      });
    }
    return rows;
  });

  protected readonly donutGradient = computed(() => {
    const items = this.balances();
    let totalRemaining = 0;
    for (const item of items) {
      if (item.remainingDays > 0) {
        totalRemaining += item.remainingDays;
      }
    }

    if (totalRemaining <= 0) {
      return 'conic-gradient(var(--surface-subtle) 0deg 360deg)';
    }

    const segments: string[] = [];
    let currentDeg = 0;

    for (let i = 0; i < items.length; i++) {
      const remaining = items[i].remainingDays;
      if (remaining <= 0) {
        continue;
      }
      const sliceDeg = (remaining / totalRemaining) * 360;
      const endDeg = i === items.length - 1 ? 360 : currentDeg + sliceDeg;
      const color = LEAVE_DONUT_COLORS[i % LEAVE_DONUT_COLORS.length];
      segments.push(`${color} ${currentDeg.toFixed(2)}deg ${endDeg.toFixed(2)}deg`);
      currentDeg = endDeg;
    }

    if (segments.length === 0) {
      return 'conic-gradient(var(--surface-subtle) 0deg 360deg)';
    }
    return `conic-gradient(${segments.join(', ')})`;
  });

  protected formatDays(days: number): string {
    if (Number.isInteger(days)) {
      return String(days);
    }
    return days.toFixed(1);
  }
}
