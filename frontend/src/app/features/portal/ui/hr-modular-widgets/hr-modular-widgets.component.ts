import { ChangeDetectionStrategy, Component, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  StatusIndicatorComponent,
  StatusTone,
} from '../../../../shared/ui/status-indicator/status-indicator.component';
import {
  OnboardingEmployeeItemDto,
  PlannedAbsenceItemDto,
  formatDateOnlyThai,
  formatUtcDateTime,
  parseApprovalPayloadSummary,
} from '../../models/portal-dashboard.models';

@Component({
  selector: 'app-hr-modular-widgets',
  standalone: true,
  imports: [RouterLink, StatusIndicatorComponent],
  templateUrl: './hr-modular-widgets.component.html',
  styleUrl: './hr-modular-widgets.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HrModularWidgetsComponent {
  readonly plannedAbsences = input<PlannedAbsenceItemDto[]>([]);
  readonly onboardingEmployees = input<OnboardingEmployeeItemDto[]>([]);
  readonly pendingApprovalsCount = input<number>(0);

  readonly activeTab = signal<'ABSENCES' | 'ONBOARDING'>('ABSENCES');

  protected setTab(tab: 'ABSENCES' | 'ONBOARDING'): void {
    this.activeTab.set(tab);
  }

  protected getAbsenceStatusLabel(status: string): string {
    if (status === 'APPROVED') {
      return 'อนุมัติแล้ว';
    }
    if (status === 'PENDING') {
      return 'รออนุมัติ';
    }
    return status;
  }

  protected getAbsenceStatusTone(status: string): StatusTone {
    if (status === 'APPROVED') {
      return 'info';
    }
    if (status === 'PENDING') {
      return 'warning';
    }
    return 'neutral';
  }

  protected getEmploymentStatusLabel(status: string): string {
    if (status === 'PROBATION') {
      return 'ทดลองงาน';
    }
    if (status === 'ACTIVE') {
      return 'พนักงานประจำ';
    }
    return status;
  }

  protected getEmploymentStatusTone(status: string): StatusTone {
    if (status === 'PROBATION') {
      return 'warning';
    }
    if (status === 'ACTIVE') {
      return 'success';
    }
    return 'neutral';
  }

  protected getOnboardingProgressPercent(daysSinceHire: number): number {
    const probationDays = 119;
    return Math.min(100, Math.max(8, Math.round((daysSinceHire / probationDays) * 100)));
  }

  protected getRequestSummary(payloadSummary: string): string {
    return parseApprovalPayloadSummary(payloadSummary);
  }

  protected formatSubmittedAt(isoText: string): string {
    return formatUtcDateTime(isoText);
  }

  protected formatDate(dateText: string | null | undefined): string {
    return formatDateOnlyThai(dateText ?? null);
  }
}
