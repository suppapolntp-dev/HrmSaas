import { ChangeDetectionStrategy, Component, computed, effect, input, output, signal, untracked } from '@angular/core';
import { SelectDropdownComponent, SelectDropdownOption } from '../../../../shared/ui/select-dropdown/select-dropdown.component';

export interface CalendarModalRange {
  startDate: string;
  endDate: string;
}

interface MiniCalendarCell {
  isoDate: string;
  dayNumber: number;
  monthOffset: -1 | 0 | 1;
  isToday: boolean;
  colIndex: number;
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

function formatIso(date: Date): string {
  const y = date.getFullYear();
  const m = String(date.getMonth() + 1).padStart(2, '0');
  const d = String(date.getDate()).padStart(2, '0');
  return `${y}-${m}-${d}`;
}

function parseIso(iso: string): Date | null {
  const parts = iso.split('-');
  if (parts.length !== 3) {
    return null;
  }
  const y = Number(parts[0]);
  const m = Number(parts[1]);
  const d = Number(parts[2]);
  if (Number.isNaN(y) || Number.isNaN(m) || Number.isNaN(d)) {
    return null;
  }
  return new Date(y, m - 1, d);
}

@Component({
  selector: 'app-calendar-event-modal',
  standalone: true,
  imports: [SelectDropdownComponent],
  templateUrl: './calendar-event-modal.component.html',
  styleUrl: './calendar-event-modal.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(document:mouseup)': 'onGlobalMouseUp()' },
})
export class CalendarEventModalComponent {
  readonly isOpen = input.required<boolean>();
  readonly title = input.required<string>();
  readonly subtitle = input<string | null>(null);
  readonly selectedDateIso = input<string>('');
  readonly selectedEndDateIso = input<string>('');

  readonly closed = output<void>();
  readonly datePicked = output<string>();
  readonly rangePicked = output<CalendarModalRange>();

  readonly weekdays = ['จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.', 'อา.'];
  readonly months = THAI_MONTHS;
  readonly todayIso = formatIso(new Date());

  readonly pickerYear = signal<number>(new Date().getFullYear());
  readonly pickerMonth = signal<number>(new Date().getMonth() + 1);
  readonly selectedStart = signal<string>(this.todayIso);
  readonly selectedEnd = signal<string>(this.todayIso);
  readonly pickingStart = signal<string | null>(null);
  readonly hoverDate = signal<string | null>(null);
  readonly isDragging = signal<boolean>(false);
  readonly activePreset = signal<'today' | 'days3' | 'week' | null>(null);

  readonly yearOptions = computed(() => {
    const base = new Date().getFullYear();
    const list: number[] = [];
    for (let y = base - 2; y <= base + 3; y++) {
      list.push(y);
    }
    return list;
  });

  readonly monthDropdownOptions: readonly SelectDropdownOption[] = THAI_MONTHS.map((label, idx) => ({
    value: idx + 1,
    label,
  }));

  readonly yearDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.yearOptions().map((y) => ({ value: y, label: String(y + 543) })),
  );

  readonly activeRange = computed(() => {
    const startVal = this.selectedStart() || this.todayIso;
    const endVal = this.selectedEnd() || startVal;
    const pick = this.pickingStart();
    const hover = this.hoverDate();
    if (pick && hover) {
      return pick <= hover ? { start: pick, end: hover } : { start: hover, end: pick };
    }
    return startVal <= endVal ? { start: startVal, end: endVal } : { start: endVal, end: startVal };
  });

  readonly activeDayIndices = computed(() => {
    const set = new Set<number>();
    const r = this.activeRange();
    const s = parseIso(r.start);
    const e = parseIso(r.end);
    if (!s || !e) {
      return set;
    }
    const cursor = new Date(s.getTime());
    let guard = 0;
    while (cursor <= e && guard < 7) {
      set.add((cursor.getDay() + 6) % 7);
      cursor.setDate(cursor.getDate() + 1);
      guard++;
    }
    return set;
  });

  readonly rangeDaysCount = computed(() => {
    const r = this.activeRange();
    const s = parseIso(r.start);
    const e = parseIso(r.end);
    if (!s || !e) {
      return 1;
    }
    return Math.round(Math.abs(e.getTime() - s.getTime()) / (1000 * 60 * 60 * 24)) + 1;
  });

  readonly miniCells = computed<MiniCalendarCell[]>(() => {
    const year = this.pickerYear();
    const month = this.pickerMonth();
    const first = new Date(year, month - 1, 1);
    const mondayOffset = (first.getDay() + 6) % 7;
    const daysInMonth = new Date(year, month, 0).getDate();
    const daysInPrev = new Date(year, month - 1, 0).getDate();
    const cells: MiniCalendarCell[] = [];

    for (let i = mondayOffset - 1; i >= 0; i--) {
      const d = new Date(year, month - 2, daysInPrev - i);
      cells.push({
        isoDate: formatIso(d),
        dayNumber: d.getDate(),
        monthOffset: -1,
        isToday: formatIso(d) === this.todayIso,
        colIndex: cells.length % 7,
      });
    }

    for (let day = 1; day <= daysInMonth; day++) {
      const d = new Date(year, month - 1, day);
      const iso = formatIso(d);
      cells.push({
        isoDate: iso,
        dayNumber: day,
        monthOffset: 0,
        isToday: iso === this.todayIso,
        colIndex: cells.length % 7,
      });
    }

    const totalTarget = Math.ceil(cells.length / 7) * 7;
    let nextDay = 1;
    while (cells.length < totalTarget) {
      const d = new Date(year, month, nextDay);
      const iso = formatIso(d);
      cells.push({
        isoDate: iso,
        dayNumber: nextDay,
        monthOffset: 1,
        isToday: iso === this.todayIso,
        colIndex: cells.length % 7,
      });
      nextDay++;
    }

    return cells;
  });

  constructor() {
    effect(() => {
      if (!this.isOpen()) {
        return;
      }
      untracked(() => {
        const startIso = this.selectedDateIso() || this.todayIso;
        const endIso = this.selectedEndDateIso() || startIso;
        this.selectedStart.set(startIso);
        this.selectedEnd.set(endIso);
        const parsed = parseIso(startIso);
        if (parsed) {
          this.pickerYear.set(parsed.getFullYear());
          this.pickerMonth.set(parsed.getMonth() + 1);
        }
        this.pickingStart.set(null);
        this.hoverDate.set(null);
        this.isDragging.set(false);
        this.activePreset.set(null);
      });
    });
  }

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

  onMonthChange(val: string | Event): void {
    const raw = typeof val === 'string' ? val : (val.target as HTMLSelectElement).value;
    const m = Number(raw);
    if (!Number.isNaN(m)) {
      this.pickerMonth.set(m);
    }
  }

  onYearChange(val: string | Event): void {
    const raw = typeof val === 'string' ? val : (val.target as HTMLSelectElement).value;
    const y = Number(raw);
    if (!Number.isNaN(y)) {
      this.pickerYear.set(y);
    }
  }

  applyPreset(preset: 'today' | 'days3' | 'week'): void {
    const anchor = parseIso(this.selectedStart()) ?? new Date();
    let startIso = this.todayIso;
    let endIso = this.todayIso;

    if (preset === 'today') {
      const t = new Date();
      startIso = formatIso(t);
      endIso = startIso;
      this.pickerYear.set(t.getFullYear());
      this.pickerMonth.set(t.getMonth() + 1);
    } else if (preset === 'days3') {
      const end = new Date(anchor.getFullYear(), anchor.getMonth(), anchor.getDate() + 2);
      startIso = formatIso(anchor);
      endIso = formatIso(end);
    } else {
      const end = new Date(anchor.getFullYear(), anchor.getMonth(), anchor.getDate() + 6);
      startIso = formatIso(anchor);
      endIso = formatIso(end);
    }

    this.pickingStart.set(null);
    this.hoverDate.set(null);
    this.isDragging.set(false);
    this.activePreset.set(preset);
    this.selectedStart.set(startIso);
    this.selectedEnd.set(endIso);
    this.emitRange(startIso, endIso);
  }

  onCellMouseDown(cell: MiniCalendarCell, event: MouseEvent): void {
    event.preventDefault();
    const iso = cell.isoDate;
    this.activePreset.set(null);
    this.isDragging.set(true);

    const pick = this.pickingStart();
    if (!pick) {
      this.pickingStart.set(iso);
      this.hoverDate.set(iso);
      this.selectedStart.set(iso);
      this.selectedEnd.set(iso);
      this.emitRange(iso, iso);
    } else {
      const s = pick <= iso ? pick : iso;
      const e = pick <= iso ? iso : pick;
      this.pickingStart.set(null);
      this.hoverDate.set(null);
      this.selectedStart.set(s);
      this.selectedEnd.set(e);
      this.emitRange(s, e);
    }
  }

  onCellMouseEnter(cell: MiniCalendarCell): void {
    const pick = this.pickingStart();
    if (!pick) {
      return;
    }
    const iso = cell.isoDate;
    this.hoverDate.set(iso);
    if (this.isDragging()) {
      const s = pick <= iso ? pick : iso;
      const e = pick <= iso ? iso : pick;
      this.selectedStart.set(s);
      this.selectedEnd.set(e);
      this.emitRange(s, e);
    }
  }

  onCellMouseUp(cell: MiniCalendarCell): void {
    const pick = this.pickingStart();
    if (this.isDragging() && pick && cell.isoDate !== pick) {
      const iso = cell.isoDate;
      const s = pick <= iso ? pick : iso;
      const e = pick <= iso ? iso : pick;
      this.pickingStart.set(null);
      this.hoverDate.set(null);
      this.selectedStart.set(s);
      this.selectedEnd.set(e);
      this.emitRange(s, e);
    }
    this.isDragging.set(false);
  }

  onGlobalMouseUp(): void {
    if (!this.isDragging()) {
      return;
    }
    const pick = this.pickingStart();
    const hover = this.hoverDate();
    if (pick && hover && hover !== pick) {
      const s = pick <= hover ? pick : hover;
      const e = pick <= hover ? hover : pick;
      this.pickingStart.set(null);
      this.hoverDate.set(null);
      this.selectedStart.set(s);
      this.selectedEnd.set(e);
      this.emitRange(s, e);
    }
    this.isDragging.set(false);
  }

  resetRange(): void {
    this.pickingStart.set(null);
    this.hoverDate.set(null);
    this.isDragging.set(false);
    this.activePreset.set(null);
    const t = new Date();
    this.pickerYear.set(t.getFullYear());
    this.pickerMonth.set(t.getMonth() + 1);
    this.selectedStart.set(this.todayIso);
    this.selectedEnd.set(this.todayIso);
    this.emitRange(this.todayIso, this.todayIso);
  }

  isSingleCell(cell: MiniCalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate === r.start && cell.isoDate === r.end;
  }

  isStartCell(cell: MiniCalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate === r.start && r.start !== r.end;
  }

  isEndCell(cell: MiniCalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate === r.end && r.start !== r.end;
  }

  isMiddleCell(cell: MiniCalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate > r.start && cell.isoDate < r.end;
  }

  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closed.emit();
    }
  }

  private emitRange(startDate: string, endDate: string): void {
    this.datePicked.emit(startDate);
    this.rangePicked.emit({ startDate, endDate });
  }
}
