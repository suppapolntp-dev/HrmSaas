import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import {
  StatusIndicatorComponent,
  StatusTone,
} from '../../../../shared/ui/status-indicator/status-indicator.component';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { DepartmentDto } from '../../models/organization.models';

export interface EmployeeCardViewModel {
  id: string;
  employeeCode: string;
  fullName: string;
  initials: string;
  departmentName: string;
  branchName: string;
  positionTitle: string;
  jobGradeName: string;
  hireDateText: string;
  tenureText: string;
  statusLabel: string;
  statusTone: StatusTone;
  sparklinePoints: string;
  sparklineAreaPoints: string;
}

@Component({
  selector: 'app-employee-growth-cards',
  standalone: true,
  imports: [StatusIndicatorComponent, SelectDropdownComponent],
  templateUrl: './employee-growth-cards.component.html',
  styleUrl: './employee-growth-cards.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmployeeGrowthCardsComponent {
  readonly employees = input.required<EmployeeListItemDto[]>();
  readonly departments = input.required<DepartmentDto[]>();
  readonly searchQuery = input<string>('');
  readonly selectedDepartmentId = input<string>('');

  readonly searchChange = output<string>();
  readonly departmentFilterChange = output<string>();
  readonly openEmployee = output<string>();

  readonly departmentOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: `ทุกแผนก (${this.departments().length})` },
    ...this.departments().map((d) => ({ value: d.id, label: `${d.code} · ${d.name}` })),
  ]);

  readonly cards = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const deptFilter = this.selectedDepartmentId().trim();
    const result: EmployeeCardViewModel[] = [];

    for (const emp of this.employees()) {
      if (deptFilter.length > 0 && emp.departmentId !== deptFilter) {
        continue;
      }

      const fullName = `${emp.firstName} ${emp.lastName}`.trim();
      const matchesQuery =
        q.length === 0 ||
        fullName.toLowerCase().includes(q) ||
        emp.employeeCode.toLowerCase().includes(q) ||
        emp.positionTitle.toLowerCase().includes(q) ||
        emp.departmentName.toLowerCase().includes(q);

      if (!matchesQuery) {
        continue;
      }

      result.push(this.toCardModel(emp, fullName));
    }

    return result;
  });

  private toCardModel(emp: EmployeeListItemDto, fullName: string): EmployeeCardViewModel {
    const first = emp.firstName.trim().charAt(0).toUpperCase();
    const last = emp.lastName.trim().charAt(0).toUpperCase();
    const initials = `${first}${last}` || 'EM';
    const hireDateText = emp.hireDate.slice(0, 10);
    const months = this.calculateMonthsSinceHire(hireDateText);

    return {
      id: emp.id,
      employeeCode: emp.employeeCode,
      fullName,
      initials,
      departmentName: emp.departmentName,
      branchName: emp.branchName,
      positionTitle: emp.positionTitle,
      jobGradeName: emp.jobGradeName,
      hireDateText,
      tenureText: this.formatTenure(months),
      statusLabel: this.getStatusLabel(emp.employmentStatus),
      statusTone: this.getStatusTone(emp.employmentStatus),
      sparklinePoints: this.buildTenureCurve(months).points,
      sparklineAreaPoints: this.buildTenureCurve(months).areaPoints,
    };
  }

  private calculateMonthsSinceHire(hireDateIso: string): number {
    const hireTime = Date.parse(hireDateIso);
    if (Number.isNaN(hireTime)) {
      return 0;
    }
    const now = new Date();
    const hire = new Date(hireTime);
    const yearDiff = now.getFullYear() - hire.getFullYear();
    const monthDiff = now.getMonth() - hire.getMonth();
    return Math.max(0, yearDiff * 12 + monthDiff);
  }

  private formatTenure(totalMonths: number): string {
    if (totalMonths < 1) {
      return 'น้อยกว่า 1 เดือน';
    }
    const years = Math.floor(totalMonths / 12);
    const months = totalMonths % 12;
    if (years === 0) {
      return `${months} เดือน`;
    }
    if (months === 0) {
      return `${years} ปี`;
    }
    return `${years} ปี ${months} เดือน`;
  }

  private getStatusLabel(status: string): string {
    const upper = status.toUpperCase();
    if (upper === 'ACTIVE') {
      return 'พนักงานประจำ';
    }
    if (upper === 'PROBATION') {
      return 'ทดลองงาน';
    }
    if (upper === 'RESIGNED') {
      return 'ลาออก';
    }
    if (upper === 'TERMINATED') {
      return 'พ้นสภาพ';
    }
    return status;
  }

  private getStatusTone(status: string): StatusTone {
    const upper = status.toUpperCase();
    if (upper === 'ACTIVE') {
      return 'success';
    }
    if (upper === 'PROBATION') {
      return 'warning';
    }
    if (upper === 'RESIGNED' || upper === 'TERMINATED') {
      return 'danger';
    }
    return 'neutral';
  }

  private buildTenureCurve(months: number): { points: string; areaPoints: string } {
    const width = 240;
    const height = 40;
    const cappedRatio = Math.min(1, Math.max(0.15, months / 36));
    const steps = 6;
    const coords: string[] = [];

    for (let i = 0; i < steps; i++) {
      const x = Math.round((i / (steps - 1)) * width);
      const progress = i / (steps - 1);
      const y = Math.round(height - progress * cappedRatio * (height - 10) - 4);
      coords.push(`${x},${y}`);
    }

    const points = coords.join(' ');
    const areaPoints = `0,${height} ${points} ${width},${height}`;
    return { points, areaPoints };
  }
}
