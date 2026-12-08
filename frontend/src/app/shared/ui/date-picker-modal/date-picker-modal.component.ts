import { ChangeDetectionStrategy, Component, computed, effect, input, output, signal, untracked } from '@angular/core';
import { SelectDropdownComponent, SelectDropdownOption } from '../select-dropdown/select-dropdown.component';

export interface DatePickerPreset {
  id: string;
  label: string;
  mode: 'single' | 'range';
  startOffsetDays: number;
  endOffsetDays: number;
  useMonthEnd?: boolean;
}

export interface DateSelectionRange {
  startDate: string;
  endDate: string;
}

interface CalendarCell {
  day: number;
  monthOffset: -1 | 0 | 1;
  isoDate: string;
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

const DEFAULT_PRESETS: readonly DatePickerPreset[] = [
  { id: 'today', label: 'วันนี้', mode: 'single', startOffsetDays: 0, endOffsetDays: 0 },
  { id: 'next7', label: '7 วัน', mode: 'range', startOffsetDays: 0, endOffsetDays: 6 },
  { id: 'month', label: 'เดือนนี้', mode: 'range', startOffsetDays: 0, endOffsetDays: 0, useMonthEnd: true },
];

function toIsoDate(date: Date): string {
  const y = date.getFullYear();
  const m = String(date.getMonth() + 1).padStart(2, '0');
  const d = String(date.getDate()).padStart(2, '0');
  return `${y}-${m}-${d}`;
}

function parseIsoDate(iso: string): Date | null {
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
  selector: 'app-date-picker-modal',
  standalone: true,
  imports: [SelectDropdownComponent],
  templateUrl: './date-picker-modal.component.html',
  styleUrl: './date-picker-modal.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(document:mouseup)': 'onGlobalMouseUp()' },
})
export class DatePickerModalComponent {
  readonly isOpen = input.required<boolean>();
  readonly title = input<string>('เลือกวันที่');
  readonly allowRange = input<boolean>(true);
  readonly initialStartDate = input<string>('');
  readonly initialEndDate = input<string>('');
  readonly presets = input<readonly DatePickerPreset[]>(DEFAULT_PRESETS);

  readonly closed = output<void>();
  readonly applied = output<DateSelectionRange>();
  readonly cleared = output<void>();

  readonly dayLabels = ['จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.', 'อา.'];
  readonly months = THAI_MONTHS;

  readonly todayIso = toIsoDate(new Date());
  readonly viewYear = signal<number>(new Date().getFullYear());
  readonly viewMonth = signal<number>(new Date().getMonth());
  readonly selectedStart = signal<string>(this.todayIso);
  readonly selectedEnd = signal<string>(this.todayIso);
  readonly pickingStart = signal<string | null>(null);
  readonly hoverDate = signal<string | null>(null);
  readonly isDragging = signal<boolean>(false);
  readonly activePresetId = signal<string | null>(null);

  readonly yearOptions = computed(() => {
    const base = new Date().getFullYear();
    const years: number[] = [];
    for (let y = base - 4; y <= base + 4; y++) {
      years.push(y);
    }
    return years;
  });

  readonly monthDropdownOptions: readonly SelectDropdownOption[] = THAI_MONTHS.map((label, idx) => ({
    value: idx,
    label,
  }));

  readonly yearDropdownOptions = computed<SelectDropdownOption[]>(() =>
    this.yearOptions().map((y) => ({ value: y, label: String(y + 543) })),
  );

  readonly activeRange = computed(() => {
    const pick = this.pickingStart();
    const hover = this.hoverDate();
    if (this.allowRange() && pick && hover) {
      return pick <= hover ? { start: pick, end: hover } : { start: hover, end: pick };
    }
    const s = this.selectedStart();
    const e = this.allowRange() ? this.selectedEnd() : s;
    if (!s) {
      return { start: this.todayIso, end: this.todayIso };
    }
    if (!e) {
      return { start: s, end: s };
    }
    return s <= e ? { start: s, end: e } : { start: e, end: s };
  });

  readonly activeDayIndices = computed(() => {
    const set = new Set<number>();
    const range = this.activeRange();
    const start = parseIsoDate(range.start);
    const end = parseIsoDate(range.end);
    if (!start || !end) {
      return set;
    }
    const cursor = new Date(start.getTime());
    let guard = 0;
    while (cursor <= end && guard < 7) {
      set.add((cursor.getDay() + 6) % 7);
      cursor.setDate(cursor.getDate() + 1);
      guard++;
    }
    return set;
  });

  readonly calendarCells = computed<CalendarCell[]>(() => {
    const year = this.viewYear();
    const month = this.viewMonth();
    const daysInMonth = new Date(year, month + 1, 0).getDate();
    const daysInPrevMonth = new Date(year, month, 0).getDate();
    const firstDay = new Date(year, month, 1).getDay();
    const mondayOffset = (firstDay + 6) % 7;

    const cells: CalendarCell[] = [];
    for (let i = mondayOffset - 1; i >= 0; i--) {
      const day = daysInPrevMonth - i;
      const d = new Date(year, month - 1, day);
      cells.push({ day, monthOffset: -1, isoDate: toIsoDate(d), colIndex: cells.length % 7 });
    }
    for (let day = 1; day <= daysInMonth; day++) {
      const d = new Date(year, month, day);
      cells.push({ day, monthOffset: 0, isoDate: toIsoDate(d), colIndex: cells.length % 7 });
    }
    const targetCells = Math.ceil(cells.length / 7) * 7;
    let nextDay = 1;
    while (cells.length < targetCells) {
      const d = new Date(year, month + 1, nextDay);
      cells.push({ day: nextDay, monthOffset: 1, isoDate: toIsoDate(d), colIndex: cells.length % 7 });
      nextDay++;
    }
    return cells;
  });

  readonly rangeDaysCount = computed(() => {
    const range = this.activeRange();
    const start = parseIsoDate(range.start);
    const end = parseIsoDate(range.end);
    if (!start || !end) {
      return 1;
    }
    return Math.round(Math.abs(end.getTime() - start.getTime()) / (1000 * 60 * 60 * 24)) + 1;
  });

  constructor() {
    effect(() => {
      if (!this.isOpen()) {
        return;
      }
      untracked(() => {
        const startIso = this.initialStartDate() || this.todayIso;
        const endIso = this.allowRange() ? this.initialEndDate() || startIso : startIso;
        this.selectedStart.set(startIso);
        this.selectedEnd.set(endIso);
        this.pickingStart.set(null);
        this.hoverDate.set(null);
        this.isDragging.set(false);
        this.activePresetId.set(null);

        const parsed = parseIsoDate(startIso);
        if (parsed) {
          this.viewYear.set(parsed.getFullYear());
          this.viewMonth.set(parsed.getMonth());
        }
      });
    });
  }

  prevMonth(): void {
    const m = this.viewMonth();
    if (m === 0) {
      this.viewMonth.set(11);
      this.viewYear.set(this.viewYear() - 1);
    } else {
      this.viewMonth.set(m - 1);
    }
  }

  nextMonth(): void {
    const m = this.viewMonth();
    if (m === 11) {
      this.viewMonth.set(0);
      this.viewYear.set(this.viewYear() + 1);
    } else {
      this.viewMonth.set(m + 1);
    }
  }

  onMonthSelect(val: string | Event): void {
    const raw = typeof val === 'string' ? val : (val.target as HTMLSelectElement).value;
    const parsed = Number(raw);
    if (!Number.isNaN(parsed)) {
      this.viewMonth.set(parsed);
    }
  }

  onYearSelect(val: string | Event): void {
    const raw = typeof val === 'string' ? val : (val.target as HTMLSelectElement).value;
    const parsed = Number(raw);
    if (!Number.isNaN(parsed)) {
      this.viewYear.set(parsed);
    }
  }

  applyPreset(preset: DatePickerPreset): void {
    const anchor = parseIsoDate(this.selectedStart()) ?? new Date();
    const start = new Date(anchor.getFullYear(), anchor.getMonth(), anchor.getDate());

    if (preset.id === 'today') {
      const today = new Date();
      const iso = toIsoDate(today);
      this.selectedStart.set(iso);
      this.selectedEnd.set(iso);
      this.viewYear.set(today.getFullYear());
      this.viewMonth.set(today.getMonth());
    } else if (preset.useMonthEnd) {
      const monthEnd = new Date(start.getFullYear(), start.getMonth() + 1, 0);
      this.selectedStart.set(toIsoDate(new Date(start.getFullYear(), start.getMonth(), 1)));
      this.selectedEnd.set(toIsoDate(monthEnd));
    } else {
      const s = new Date(start.getFullYear(), start.getMonth(), start.getDate() + preset.startOffsetDays);
      const e = new Date(start.getFullYear(), start.getMonth(), start.getDate() + preset.endOffsetDays);
      this.selectedStart.set(toIsoDate(s));
      this.selectedEnd.set(this.allowRange() ? toIsoDate(e) : toIsoDate(s));
      this.viewYear.set(e.getFullYear());
      this.viewMonth.set(e.getMonth());
    }

    this.pickingStart.set(null);
    this.hoverDate.set(null);
    this.isDragging.set(false);
    this.activePresetId.set(preset.id);
  }

  onCellMouseDown(cell: CalendarCell, event: MouseEvent): void {
    event.preventDefault();
    const iso = cell.isoDate;
    this.activePresetId.set(null);

    if (!this.allowRange()) {
      this.selectedStart.set(iso);
      this.selectedEnd.set(iso);
      this.pickingStart.set(null);
      return;
    }

    this.isDragging.set(true);
    const currentPick = this.pickingStart();
    if (!currentPick) {
      this.pickingStart.set(iso);
      this.hoverDate.set(iso);
      this.selectedStart.set(iso);
      this.selectedEnd.set(iso);
    } else {
      const s = currentPick <= iso ? currentPick : iso;
      const e = currentPick <= iso ? iso : currentPick;
      this.selectedStart.set(s);
      this.selectedEnd.set(e);
      this.pickingStart.set(null);
      this.hoverDate.set(null);
    }
  }

  onCellMouseEnter(cell: CalendarCell): void {
    if (!this.allowRange() || !this.pickingStart()) {
      return;
    }
    const iso = cell.isoDate;
    this.hoverDate.set(iso);
    if (this.isDragging()) {
      const pick = this.pickingStart()!;
      this.selectedStart.set(pick <= iso ? pick : iso);
      this.selectedEnd.set(pick <= iso ? iso : pick);
    }
  }

  onCellMouseUp(cell: CalendarCell): void {
    if (!this.allowRange()) {
      return;
    }
    const pick = this.pickingStart();
    if (this.isDragging() && pick && cell.isoDate !== pick) {
      const iso = cell.isoDate;
      this.selectedStart.set(pick <= iso ? pick : iso);
      this.selectedEnd.set(pick <= iso ? iso : pick);
      this.pickingStart.set(null);
      this.hoverDate.set(null);
    }
    this.isDragging.set(false);
  }

  onGlobalMouseUp(): void {
    if (!this.isDragging()) {
      return;
    }
    const pick = this.pickingStart();
    const hover = this.hoverDate();
    if (this.allowRange() && pick && hover && hover !== pick) {
      this.selectedStart.set(pick <= hover ? pick : hover);
      this.selectedEnd.set(pick <= hover ? hover : pick);
      this.pickingStart.set(null);
      this.hoverDate.set(null);
    }
    this.isDragging.set(false);
  }

  isSingleCell(cell: CalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate === r.start && cell.isoDate === r.end;
  }

  isStartCell(cell: CalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate === r.start && r.start !== r.end;
  }

  isEndCell(cell: CalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate === r.end && r.start !== r.end;
  }

  isMiddleCell(cell: CalendarCell): boolean {
    const r = this.activeRange();
    return cell.isoDate > r.start && cell.isoDate < r.end;
  }

  formatThaiDateLabel(iso: string): string {
    const parsed = parseIsoDate(iso);
    if (!parsed) {
      return iso;
    }
    return `${parsed.getDate()} ${THAI_MONTHS[parsed.getMonth()]} ${parsed.getFullYear() + 543}`;
  }

  onClear(): void {
    this.pickingStart.set(null);
    this.hoverDate.set(null);
    this.isDragging.set(false);
    this.activePresetId.set(null);
    this.cleared.emit();
    this.closed.emit();
  }

  onApply(): void {
    const r = this.activeRange();
    this.applied.emit({ startDate: r.start, endDate: this.allowRange() ? r.end : r.start });
    this.closed.emit();
  }

  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closed.emit();
    }
  }
}
