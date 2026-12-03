import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { DepartmentDto, PositionDto } from '../../models/organization.models';

export interface HeadcountCardViewModel {
  id: string;
  code: string;
  title: string;
  totalEmployees: number;
  activeCount: number;
  probationCount: number;
  otherCount: number;
  activePercent: number;
  probationPercent: number;
  otherPercent: number;
  activeDash: string;
  probationDash: string;
  probationOffset: number;
  otherDash: string;
  otherOffset: number;
  sparklinePoints: string;
  sparklineAreaPoints: string;
  growthLabel: string;
}

const DONUT_CIRCUMFERENCE = 2 * Math.PI * 36; // r=36 -> ~226.19

@Component({
  selector: 'app-role-headcount-cards',
  standalone: true,
  templateUrl: './role-headcount-cards.component.html',
  styleUrl: './role-headcount-cards.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RoleHeadcountCardsComponent {
  readonly departments = input.required<DepartmentDto[]>();
  readonly positions = input.required<PositionDto[]>();
  readonly employees = input.required<EmployeeListItemDto[]>();
  readonly searchQuery = input<string>('');

  readonly searchChange = output<string>();
  readonly editPosition = output<PositionDto>();
  readonly editDepartment = output<DepartmentDto>();

  readonly groupBy = signal<'POSITION' | 'DEPARTMENT'>('POSITION');

  readonly cards = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const allEmployees = this.employees();

    if (this.groupBy() === 'POSITION') {
      const result: HeadcountCardViewModel[] = [];
      for (const pos of this.positions()) {
        const matchesQuery =
          q.length === 0 || pos.code.toLowerCase().includes(q) || pos.title.toLowerCase().includes(q);
        if (!matchesQuery) {
          continue;
        }
        const matchedEmployees = allEmployees.filter((e) => e.positionId === pos.id);
        result.push(this.buildCard(pos.id, pos.code, pos.title, matchedEmployees));
      }
      return result;
    }

    const result: HeadcountCardViewModel[] = [];
    for (const dept of this.departments()) {
      const matchesQuery =
        q.length === 0 || dept.code.toLowerCase().includes(q) || dept.name.toLowerCase().includes(q);
      if (!matchesQuery) {
        continue;
      }
      const matchedEmployees = allEmployees.filter((e) => e.departmentId === dept.id);
      result.push(this.buildCard(dept.id, dept.code, dept.name, matchedEmployees));
    }
    return result;
  });

  onEditCard(cardId: string): void {
    if (this.groupBy() === 'POSITION') {
      const pos = this.positions().find((p) => p.id === cardId);
      if (pos) {
        this.editPosition.emit(pos);
      }
      return;
    }

    const dept = this.departments().find((d) => d.id === cardId);
    if (dept) {
      this.editDepartment.emit(dept);
    }
  }

  private buildCard(
    id: string,
    code: string,
    title: string,
    groupEmployees: EmployeeListItemDto[],
  ): HeadcountCardViewModel {
    const total = groupEmployees.length;
    let activeCount = 0;
    let probationCount = 0;
    let otherCount = 0;

    for (const emp of groupEmployees) {
      const status = emp.employmentStatus.toUpperCase();
      if (status === 'ACTIVE') {
        activeCount += 1;
      } else if (status === 'PROBATION') {
        probationCount += 1;
      } else {
        otherCount += 1;
      }
    }

    const activePercent = total > 0 ? Math.round((activeCount / total) * 100) : 0;
    const probationPercent = total > 0 ? Math.round((probationCount / total) * 100) : 0;
    const otherPercent = total > 0 ? Math.max(0, 100 - activePercent - probationPercent) : 0;

    const activeLen = total > 0 ? (activeCount / total) * DONUT_CIRCUMFERENCE : 0;
    const probationLen = total > 0 ? (probationCount / total) * DONUT_CIRCUMFERENCE : 0;
    const otherLen = total > 0 ? (otherCount / total) * DONUT_CIRCUMFERENCE : 0;

    const sparkline = this.buildGrowthSparkline(groupEmployees);

    return {
      id,
      code,
      title,
      totalEmployees: total,
      activeCount,
      probationCount,
      otherCount,
      activePercent,
      probationPercent,
      otherPercent,
      activeDash: `${activeLen} ${DONUT_CIRCUMFERENCE}`,
      probationDash: `${probationLen} ${DONUT_CIRCUMFERENCE}`,
      probationOffset: -activeLen,
      otherDash: `${otherLen} ${DONUT_CIRCUMFERENCE}`,
      otherOffset: -(activeLen + probationLen),
      sparklinePoints: sparkline.points,
      sparklineAreaPoints: sparkline.areaPoints,
      growthLabel: sparkline.label,
    };
  }

  private buildGrowthSparkline(groupEmployees: EmployeeListItemDto[]): {
    points: string;
    areaPoints: string;
    label: string;
  } {
    if (groupEmployees.length === 0) {
      return {
        points: '',
        areaPoints: '',
        label: 'ยังไม่มีข้อมูลการเติบโต',
      };
    }

    const sorted = [...groupEmployees].sort((a, b) => a.hireDate.localeCompare(b.hireDate));
    const width = 220;
    const height = 44;
    const total = sorted.length;

    if (total === 1) {
      const y = height * 0.5;
      return {
        points: `0,${y} ${width},${y}`,
        areaPoints: `0,${height} 0,${y} ${width},${y} ${width},${height}`,
        label: `เริ่มรับเข้าล่าสุด ${sorted[0].hireDate.slice(0, 10)}`,
      };
    }

    const coords: string[] = [];
    for (let i = 0; i < total; i++) {
      const x = Math.round((i / (total - 1)) * width);
      const y = Math.round(height - ((i + 1) / total) * (height - 8) - 4);
      coords.push(`${x},${y}`);
    }

    const points = coords.join(' ');
    const areaPoints = `0,${height} ${points} ${width},${height}`;
    const latestHire = sorted[sorted.length - 1].hireDate.slice(0, 10);

    return {
      points,
      areaPoints,
      label: `อัปเดตล่าสุด ${latestHire}`,
    };
  }
}
