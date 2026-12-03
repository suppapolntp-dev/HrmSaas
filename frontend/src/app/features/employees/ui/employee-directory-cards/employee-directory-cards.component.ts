import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import { BranchDto, DepartmentDto } from '../../../organization/models/organization.models';
import { formatDateOnlyThai } from '../../../portal/models/portal-dashboard.models';
import {
  EmployeeListItemDto,
  mapEmploymentStatusLabel,
  mapEmploymentStatusTone,
} from '../../models/employee.models';

@Component({
  selector: 'app-employee-directory-cards',
  standalone: true,
  imports: [StatusIndicatorComponent],
  templateUrl: './employee-directory-cards.component.html',
  styleUrl: './employee-directory-cards.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmployeeDirectoryCardsComponent {
  readonly employees = input.required<EmployeeListItemDto[]>();
  readonly branches = input.required<BranchDto[]>();
  readonly departments = input.required<DepartmentDto[]>();
  readonly branchFilter = input<string>('');
  readonly departmentFilter = input<string>('');
  readonly statusFilter = input<string>('');
  readonly searchQuery = input<string>('');
  readonly page = input<number>(1);
  readonly pageSize = input<number>(20);
  readonly totalCount = input<number>(0);

  readonly searchChange = output<string>();
  readonly branchChange = output<string>();
  readonly departmentChange = output<string>();
  readonly statusChange = output<string>();
  readonly pageChange = output<number>();
  readonly selectEmployee = output<EmployeeListItemDto>();

  readonly totalPages = computed(() => {
    const size = this.pageSize();
    const total = this.totalCount();
    if (size <= 0 || total <= 0) {
      return 1;
    }
    return Math.ceil(total / size);
  });

  getInitials(firstName: string, lastName: string): string {
    const f = firstName.trim().charAt(0).toUpperCase();
    const l = lastName.trim().charAt(0).toUpperCase();
    return `${f}${l}` || 'EM';
  }

  getStatusLabel(status: string): string {
    return mapEmploymentStatusLabel(status);
  }

  getStatusTone(status: string) {
    return mapEmploymentStatusTone(status);
  }

  formatDate(isoDate: string): string {
    return formatDateOnlyThai(isoDate);
  }
}
