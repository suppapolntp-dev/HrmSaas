import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { DepartmentDto } from '../../../organization/models/organization.models';
import { CompanyCalendarEventDto } from '../../../portal/models/portal-calendar.models';
import { formatTimeOnly } from '../../../portal/models/portal-dashboard.models';
import { RosterItemDto, ShiftDefinitionDto } from '../../models/attendance.models';

interface TimelineDayColumn {
  isoDate: string;
  dayShort: string;
  dayNumber: number;
  isWeekend: boolean;
  isToday: boolean;
}

interface DepartmentShiftBar {
  shiftId: string;
  shiftCode: string;
  shiftName: string;
  timeWindow: string;
  shiftType: string;
  startCol: number; // 1-based grid column within day columns
  spanCols: number;
  employeeCount: number;
}

interface TimelineEventBar {
  id: string;
  title: string;
  eventType: string;
  code: string;
  startCol: number;
  spanCols: number;
  trackRow: number;
}

interface DepartmentTimelineRow {
  department: DepartmentDto;
  headcount: number;
  bars: DepartmentShiftBar[];
}

const THAI_SHORT_DAYS = ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'];

@Component({
  selector: 'app-department-shift-timeline',
  standalone: true,
  templateUrl: './department-shift-timeline.component.html',
  styleUrl: './department-shift-timeline.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DepartmentShiftTimelineComponent {
  readonly departments = input.required<DepartmentDto[]>();
  readonly shifts = input.required<ShiftDefinitionDto[]>();
  readonly rosters = input.required<RosterItemDto[]>();
  readonly employees = input.required<EmployeeListItemDto[]>();
  readonly calendarEvents = input<CompanyCalendarEventDto[]>([]);
  readonly startDate = input.required<string>();
  readonly daysCount = input<number>(14);

  readonly previousWindow = output<void>();
  readonly nextWindow = output<void>();
  readonly todayWindow = output<void>();
  readonly editShift = output<ShiftDefinitionDto>();
  readonly assignDepartmentShift = output<DepartmentDto>();

  readonly searchQuery = signal('');

  readonly dayColumns = computed<TimelineDayColumn[]>(() => {
    const start = this.parseIsoDate(this.startDate());
    const count = this.daysCount();
    const todayIso = this.toIsoDate(new Date());
    const cols: TimelineDayColumn[] = [];

    for (let i = 0; i < count; i++) {
      const current = new Date(start);
      current.setDate(start.getDate() + i);
      const isoDate = this.toIsoDate(current);
      const dayOfWeek = current.getDay();
      cols.push({
        isoDate,
        dayShort: THAI_SHORT_DAYS[dayOfWeek] ?? '',
        dayNumber: current.getDate(),
        isWeekend: dayOfWeek === 0 || dayOfWeek === 6,
        isToday: isoDate === todayIso,
      });
    }
    return cols;
  });

  readonly windowLabel = computed(() => {
    const cols = this.dayColumns();
    if (cols.length === 0) {
      return '';
    }
    return `${cols[0].isoDate} — ${cols[cols.length - 1].isoDate}`;
  });

  readonly rows = computed<DepartmentTimelineRow[]>(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const cols = this.dayColumns();
    const dateIndexMap = new Map<string, number>();
    for (let i = 0; i < cols.length; i++) {
      dateIndexMap.set(cols[i].isoDate, i);
    }

    const empDeptMap = new Map<string, string>();
    const deptHeadcountMap = new Map<string, number>();
    for (const emp of this.employees()) {
      empDeptMap.set(emp.id, emp.departmentId);
      deptHeadcountMap.set(emp.departmentId, (deptHeadcountMap.get(emp.departmentId) ?? 0) + 1);
    }

    const shiftMap = new Map<string, ShiftDefinitionDto>();
    for (const shift of this.shifts()) {
      shiftMap.set(shift.id, shift);
    }

    // Group rosters by departmentId -> dayIndex -> shiftId -> Set<employeeId>
    const deptDayShifts = new Map<string, Map<number, Map<string, Set<string>>>>();
    for (const item of this.rosters()) {
      if (!item.shiftDefinitionId) {
        continue;
      }
      const deptId = empDeptMap.get(item.employeeId);
      if (!deptId) {
        continue;
      }
      const dayIdx = dateIndexMap.get(item.workDate.slice(0, 10));
      if (dayIdx === undefined) {
        continue;
      }

      let dayMap = deptDayShifts.get(deptId);
      if (!dayMap) {
        dayMap = new Map();
        deptDayShifts.set(deptId, dayMap);
      }
      let shiftEmpMap = dayMap.get(dayIdx);
      if (!shiftEmpMap) {
        shiftEmpMap = new Map();
        dayMap.set(dayIdx, shiftEmpMap);
      }
      let empSet = shiftEmpMap.get(item.shiftDefinitionId);
      if (!empSet) {
        empSet = new Set();
        shiftEmpMap.set(item.shiftDefinitionId, empSet);
      }
      empSet.add(item.employeeId);
    }

    const result: DepartmentTimelineRow[] = [];
    for (const dept of this.departments()) {
      if (q.length > 0 && !dept.name.toLowerCase().includes(q) && !dept.code.toLowerCase().includes(q)) {
        continue;
      }

      const dayMap = deptDayShifts.get(dept.id);
      const bars = dayMap ? this.buildBarsForDepartment(dayMap, cols.length, shiftMap) : [];
      result.push({
        department: dept,
        headcount: deptHeadcountMap.get(dept.id) ?? 0,
        bars,
      });
    }
    return result;
  });

  readonly timelineEvents = computed<TimelineEventBar[]>(() => {
    const cols = this.dayColumns();
    if (cols.length === 0) {
      return [];
    }
    const windowStart = cols[0].isoDate;
    const windowEnd = cols[cols.length - 1].isoDate;
    const list: TimelineEventBar[] = [];
    const trackEndCols: number[] = [];

    for (const ev of this.calendarEvents()) {
      const evStart = ev.eventDate.slice(0, 10);
      const evEnd = (ev.endDate || ev.eventDate).slice(0, 10);
      if (evEnd < windowStart || evStart > windowEnd) {
        continue;
      }
      const clampedStart = evStart < windowStart ? windowStart : evStart;
      const clampedEnd = evEnd > windowEnd ? windowEnd : evEnd;
      const startIdx = cols.findIndex((c) => c.isoDate === clampedStart);
      const endIdx = cols.findIndex((c) => c.isoDate === clampedEnd);
      if (startIdx >= 0 && endIdx >= startIdx) {
        const startCol = startIdx + 1;
        const spanCols = endIdx - startIdx + 1;
        const endCol = startCol + spanCols - 1;
        let trackRow = 1;
        let placed = false;
        for (let r = 0; r < trackEndCols.length; r++) {
          if (trackEndCols[r] < startCol) {
            trackEndCols[r] = endCol;
            trackRow = r + 1;
            placed = true;
            break;
          }
        }
        if (!placed) {
          trackEndCols.push(endCol);
          trackRow = trackEndCols.length;
        }
        list.push({
          id: ev.id,
          title: ev.title,
          eventType: ev.eventType,
          code: ev.code,
          startCol,
          spanCols,
          trackRow,
        });
      }
    }
    return list;
  });

  readonly eventTrackCount = computed(() =>
    Math.max(1, ...this.timelineEvents().map((e) => e.trackRow)),
  );

  onBarClick(shiftId: string): void {
    const shift = this.shifts().find((s) => s.id === shiftId);
    if (shift) {
      this.editShift.emit(shift);
    }
  }

  private buildBarsForDepartment(
    dayMap: Map<number, Map<string, Set<string>>>,
    totalDays: number,
    shiftMap: Map<string, ShiftDefinitionDto>,
  ): DepartmentShiftBar[] {
    // Pick dominant shift per day and merge contiguous days with same shiftId
    const bars: DepartmentShiftBar[] = [];
    let currentBar: DepartmentShiftBar | null = null;

    for (let dayIdx = 0; dayIdx < totalDays; dayIdx++) {
      const shiftEmpMap = dayMap.get(dayIdx);
      if (!shiftEmpMap || shiftEmpMap.size === 0) {
        if (currentBar) {
          bars.push(currentBar);
          currentBar = null;
        }
        continue;
      }

      let topShiftId = '';
      let topCount = 0;
      for (const [shiftId, empSet] of shiftEmpMap.entries()) {
        if (empSet.size > topCount) {
          topCount = empSet.size;
          topShiftId = shiftId;
        }
      }

      const shift = shiftMap.get(topShiftId);
      if (!shift) {
        continue;
      }

      if (currentBar && currentBar.shiftId === topShiftId) {
        currentBar.spanCols += 1;
        currentBar.employeeCount = Math.max(currentBar.employeeCount, topCount);
      } else {
        if (currentBar) {
          bars.push(currentBar);
        }
        currentBar = {
          shiftId: shift.id,
          shiftCode: shift.code,
          shiftName: shift.name,
          timeWindow: `${formatTimeOnly(shift.startTime)}–${formatTimeOnly(shift.endTime)}`,
          shiftType: shift.shiftType,
          startCol: dayIdx + 1,
          spanCols: 1,
          employeeCount: topCount,
        };
      }
    }

    if (currentBar) {
      bars.push(currentBar);
    }
    return bars;
  }

  private parseIsoDate(iso: string): Date {
    const [y, m, d] = iso.split('-').map((n) => Number(n));
    return new Date(y, (m || 1) - 1, d || 1);
  }

  private toIsoDate(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
