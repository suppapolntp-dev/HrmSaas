import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import {
  CompanyCalendarEventDto,
  formatCalendarDateRange,
  mapCalendarEventTypeLabel,
} from '../../models/portal-calendar.models';

@Component({
  selector: 'app-calendar-insights-panel',
  standalone: true,
  templateUrl: './calendar-insights-panel.component.html',
  styleUrl: './calendar-insights-panel.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CalendarInsightsPanelComponent {
  readonly monthLabel = input.required<string>();
  readonly totalDays = input.required<number>();
  readonly workingDays = input.required<number>();
  readonly publicHolidays = input.required<number>();
  readonly companyEventDays = input.required<number>();
  readonly weeklyOffDays = input.required<number>();
  readonly donutGradient = input.required<string>();
  readonly notifications = input.required<readonly CompanyCalendarEventDto[]>();

  readonly selectDate = output<string>();

  protected formatDateRange(start: string, end: string): string {
    return formatCalendarDateRange(start, end);
  }

  protected getTypeLabel(eventType: string): string {
    return mapCalendarEventTypeLabel(eventType);
  }

  protected onSelectNotification(isoDate: string): void {
    this.selectDate.emit(isoDate);
  }
}
