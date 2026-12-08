import { ChangeDetectionStrategy, Component, computed, effect, input, output, signal, untracked } from '@angular/core';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { DepartmentDto } from '../../../organization/models/organization.models';
import { formatTimeOnly } from '../../../portal/models/portal-dashboard.models';
import { RosterItemDto, ShiftDefinitionDto } from '../../models/attendance.models';

interface ShiftSegment {
  leftPercent: number;
  widthPercent: number;
  isWrappedPart: boolean;
}

interface BreakOverlay {
  leftPercent: number;
  widthPercent: number;
  label: string;
}

export interface DailyShiftBarModel {
  shift: ShiftDefinitionDto;
  timeWindow: string;
  segments: ShiftSegment[];
  breaks: BreakOverlay[];
  members: EmployeeListItemDto[];
  isDefaultPattern: boolean;
}

export interface DailyDepartmentRow {
  department: DepartmentDto;
  depth: number;
  headcount: number;
  hasChildren: boolean;
  shiftBars: DailyShiftBarModel[];
  totalAssignedCount: number;
}

export interface DailyMemberInspection {
  departmentName: string;
  shift: ShiftDefinitionDto;
  timeWindow: string;
  members: EmployeeListItemDto[];
}

const MINUTES_PER_DAY = 1440;

@Component({
  selector: 'app-daily-shift-timeline',
  standalone: true,
  templateUrl: './daily-shift-timeline.component.html',
  styleUrl: './daily-shift-timeline.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DailyShiftTimelineComponent {
  readonly departments = input.required<DepartmentDto[]>();
  readonly shifts = input.required<ShiftDefinitionDto[]>();
  readonly rosters = input.required<RosterItemDto[]>();
  readonly employees = input.required<EmployeeListItemDto[]>();
  readonly selectedDate = input.required<string>();
  readonly canManageRosters = input<boolean>(true);
  readonly isFilterOpen = signal(false);

  toggleFilterMenu(): void {
    this.isFilterOpen.update((open) => !open);
  }

  closeFilterMenu(): void {
    this.isFilterOpen.set(false);
  }

  readonly dateChange = output<string>();
  readonly editShift = output<ShiftDefinitionDto>();
  readonly assignDepartmentShift = output<DepartmentDto>();
  readonly inspectMembers = output<DailyMemberInspection>();

  readonly searchQuery = signal('');
  readonly expandedDeptIds = signal<Set<string>>(new Set());
  readonly hours = Array.from({ length: 24 }, (_, i) => i);

  private hasAutoExpanded = false;

  constructor() {
    effect(() => {
      const depts = this.departments();
      if (depts.length > 0 && !this.hasAutoExpanded) {
        this.hasAutoExpanded = true;
        untracked(() => this.expandAll());
      }
    });
  }

  readonly isViewingToday = computed(() => this.selectedDate() === this.toIsoDate(new Date()));

  readonly currentTimeLeftPercent = computed(() => {
    const now = new Date();
    const mins = now.getHours() * 60 + now.getMinutes();
    return Number(((mins / MINUTES_PER_DAY) * 100).toFixed(2));
  });

  readonly currentTimeLabel = computed(() => {
    const now = new Date();
    const hh = String(now.getHours()).padStart(2, '0');
    const mm = String(now.getMinutes()).padStart(2, '0');
    return `${hh}:${mm}`;
  });

  readonly rows = computed<DailyDepartmentRow[]>(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const targetDate = this.selectedDate().slice(0, 10);

    const empById = new Map<string, EmployeeListItemDto>();
    const deptHeadcount = new Map<string, number>();
    for (const emp of this.employees()) {
      empById.set(emp.id, emp);
      deptHeadcount.set(emp.departmentId, (deptHeadcount.get(emp.departmentId) ?? 0) + 1);
    }

    const shiftMap = new Map<string, ShiftDefinitionDto>();
    for (const shift of this.shifts()) {
      shiftMap.set(shift.id, shift);
    }

    // Group assigned employees on targetDate by departmentId -> shiftId -> EmployeeListItemDto[]
    const deptShiftMembers = new Map<string, Map<string, EmployeeListItemDto[]>>();
    for (const item of this.rosters()) {
      if (!item.shiftDefinitionId || item.workDate.slice(0, 10) !== targetDate) {
        continue;
      }
      const emp = empById.get(item.employeeId);
      if (!emp) {
        continue;
      }
      let shiftMapForDept = deptShiftMembers.get(emp.departmentId);
      if (!shiftMapForDept) {
        shiftMapForDept = new Map();
        deptShiftMembers.set(emp.departmentId, shiftMapForDept);
      }
      const list = shiftMapForDept.get(item.shiftDefinitionId) ?? [];
      if (!list.some((e) => e.id === emp.id)) {
        list.push(emp);
      }
      shiftMapForDept.set(item.shiftDefinitionId, list);
    }

    // Build parent-child hierarchy from departments()
    const allDepts = this.departments();
    const childrenMap = new Map<string, DepartmentDto[]>();
    const roots: DepartmentDto[] = [];
    for (const dept of allDepts) {
      if (dept.parentDepartmentId && allDepts.some((d) => d.id === dept.parentDepartmentId)) {
        const children = childrenMap.get(dept.parentDepartmentId) ?? [];
        children.push(dept);
        childrenMap.set(dept.parentDepartmentId, children);
      } else {
        roots.push(dept);
      }
    }

    const flatRows: DailyDepartmentRow[] = [];
    const visit = (dept: DepartmentDto, depth: number): void => {
      const children = childrenMap.get(dept.id) ?? [];
      const matchesQuery =
        q.length === 0 || dept.name.toLowerCase().includes(q) || dept.code.toLowerCase().includes(q);

      const shiftMembersMap = deptShiftMembers.get(dept.id);
      const shiftBars: DailyShiftBarModel[] = [];
      let totalAssigned = 0;

      if (shiftMembersMap) {
        for (const [shiftId, members] of shiftMembersMap.entries()) {
          const shift = shiftMap.get(shiftId);
          if (!shift) continue;
          totalAssigned += members.length;
          shiftBars.push(this.buildShiftBar(shift, members, false));
        }
      } else if (this.shifts().length > 0) {
        shiftBars.push(this.buildShiftBar(this.shifts()[0], [], true));
      }

      if (matchesQuery || children.length > 0) {
        flatRows.push({
          department: dept,
          depth,
          headcount: deptHeadcount.get(dept.id) ?? 0,
          hasChildren: children.length > 0 || shiftBars.length > 1,
          shiftBars,
          totalAssignedCount: totalAssigned,
        });
      }

      if (q.length > 0 || this.isExpanded(dept.id)) {
        for (const child of children) {
          visit(child, depth + 1);
        }
      }
    };

    for (const root of roots) {
      visit(root, 0);
    }

    return flatRows;
  });

  isExpanded(deptId: string): boolean {
    return this.expandedDeptIds().has(deptId);
  }

  toggleExpand(deptId: string): void {
    const next = new Set(this.expandedDeptIds());
    if (next.has(deptId)) {
      next.delete(deptId);
    } else {
      next.add(deptId);
    }
    this.expandedDeptIds.set(next);
  }

  expandAll(): void {
    const next = new Set<string>();
    for (const dept of this.departments()) {
      next.add(dept.id);
    }
    this.expandedDeptIds.set(next);
  }

  collapseAll(): void {
    this.expandedDeptIds.set(new Set());
  }

  stepDate(daysDelta: number): void {
    const [y, m, d] = this.selectedDate().split('-').map((n) => Number(n));
    const date = new Date(y, (m || 1) - 1, d || 1);
    date.setDate(date.getDate() + daysDelta);
    this.dateChange.emit(this.toIsoDate(date));
  }

  goToday(): void {
    this.dateChange.emit(this.toIsoDate(new Date()));
  }

  formatHourLabel(hour: number): string {
    return `${String(hour).padStart(2, '0')}:00`;
  }

  isOffPeakHour(hour: number): boolean {
    return hour < 6 || hour >= 22;
  }

  isCurrentHour(hour: number): boolean {
    return this.isViewingToday() && hour === new Date().getHours();
  }

  onInspectBar(dept: DepartmentDto, bar: DailyShiftBarModel): void {
    if (bar.isDefaultPattern) {
      if (this.canManageRosters()) {
        this.assignDepartmentShift.emit(dept);
      } else {
        this.editShift.emit(bar.shift);
      }
      return;
    }
    this.inspectMembers.emit({
      departmentName: dept.name,
      shift: bar.shift,
      timeWindow: bar.timeWindow,
      members: bar.members,
    });
  }

  private buildShiftBar(
    shift: ShiftDefinitionDto,
    members: EmployeeListItemDto[],
    isDefaultPattern: boolean,
  ): DailyShiftBarModel {
    const startMin = this.toMinutes(shift.startTime);
    const endMin = this.toMinutes(shift.endTime);
    const segments: ShiftSegment[] = [];

    if (shift.isOvernight || endMin <= startMin) {
      segments.push({
        leftPercent: (startMin / MINUTES_PER_DAY) * 100,
        widthPercent: ((MINUTES_PER_DAY - startMin) / MINUTES_PER_DAY) * 100,
        isWrappedPart: false,
      });
      if (endMin > 0) {
        segments.push({
          leftPercent: 0,
          widthPercent: (endMin / MINUTES_PER_DAY) * 100,
          isWrappedPart: true,
        });
      }
    } else {
      segments.push({
        leftPercent: (startMin / MINUTES_PER_DAY) * 100,
        widthPercent: ((endMin - startMin) / MINUTES_PER_DAY) * 100,
        isWrappedPart: false,
      });
    }

    const breaks: BreakOverlay[] = [];
    for (const br of shift.breakRules) {
      const bStart = this.toMinutes(br.breakStart);
      const bEnd = this.toMinutes(br.breakEnd);
      if (bEnd > bStart) {
        breaks.push({
          leftPercent: (bStart / MINUTES_PER_DAY) * 100,
          widthPercent: ((bEnd - bStart) / MINUTES_PER_DAY) * 100,
          label: `พัก ${formatTimeOnly(br.breakStart)}–${formatTimeOnly(br.breakEnd)}`,
        });
      }
    }

    return {
      shift,
      timeWindow: `${formatTimeOnly(shift.startTime)}–${formatTimeOnly(shift.endTime)}`,
      segments,
      breaks,
      members,
      isDefaultPattern,
    };
  }

  private toMinutes(timeText: string): number {
    const parts = timeText.split(':').map((n) => Number(n));
    const h = parts[0] || 0;
    const m = parts[1] || 0;
    return Math.min(MINUTES_PER_DAY, Math.max(0, h * 60 + m));
  }

  private toIsoDate(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
