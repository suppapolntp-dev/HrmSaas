import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';

interface MiniCalendarCell {
  isoDate: string;
  dayNumber: number;
  isCurrentMonth: boolean;
  isToday: boolean;
}

const THAI_MONTHS: readonly string[] = [
  'มกราคม',
  'กุมภาพันธ์',
  'มีนาคม',
  'เมษายน',
  'พฤษภาคม',
  'มิถุนายน',
  'กรกฎาคม',
  'สิงหาคม',
  'กันยายน',
  'ตุลาคม',
  'พฤศจิกายน',
  'ธันวาคม',
];

@Component({
  selector: 'app-calendar-event-modal',
  standalone: true,
  templateUrl: './calendar-event-modal.component.html',
  styleUrl: './calendar-event-modal.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CalendarEventModalComponent {
  readonly isOpen = input.required<boolean>();
  readonly title = input.required<string>();
  readonly subtitle = input<string | null>(null);
  readonly selectedDateIso = input<string>('');

  readonly closed = output<void>();
  readonly datePicked = output<string>();

  readonly weekdays = ['อา', 'จ', 'อ', 'พ', 'พฤ', 'ศ', 'ส'];
  readonly pickerYear = signal<number>(new Date().getFullYear());
  readonly pickerMonth = signal<number>(new Date().getMonth() + 1);

  readonly monthLabel = computed(() => {
    const name = THAI_MONTHS[this.pickerMonth() - 1] ?? '';
    return `${name} ${this.pickerYear() + 543}`;
  });

  readonly miniCells = computed<MiniCalendarCell[]>(() => {
    const year = this.pickerYear();
    const month = this.pickerMonth();
    const first = new Date(year, month - 1, 1);
    const startOffset = first.getDay();
    const start = new Date(year, month - 1, 1 - startOffset);
    const todayIso = this.formatIso(new Date());
    const cells: MiniCalendarCell[] = [];

    for (let i = 0; i < 35; i++) {
      const d = new Date(start.getFullYear(), start.getMonth(), start.getDate() + i);
      const iso = this.formatIso(d);
      cells.push({
        isoDate: iso,
        dayNumber: d.getDate(),
        isCurrentMonth: d.getMonth() + 1 === month,
        isToday: iso === todayIso,
      });
    }
    return cells;
  });

  prevMonth(): void {
    const m = this.pickerMonth();
    if (m === 1) {
      this.pickerYear.set(this.pickerYear() - 1);
      this.pickerMonth.set(12);
    } else {
      this.pickerMonth.set(m - 1);
    }
  }

  nextMonth(): void {
    const m = this.pickerMonth();
    if (m === 12) {
      this.pickerYear.set(this.pickerYear() + 1);
      this.pickerMonth.set(1);
    } else {
      this.pickerMonth.set(m + 1);
    }
  }

  onPickDay(isoDate: string): void {
    this.datePicked.emit(isoDate);
  }

  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closed.emit();
    }
  }

  private formatIso(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
