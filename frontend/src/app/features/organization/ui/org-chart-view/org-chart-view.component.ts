import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { DepartmentTreeNodeDto } from '../../models/organization.models';

@Component({
  selector: 'app-org-chart-view',
  standalone: true,
  imports: [NgTemplateOutlet],
  templateUrl: './org-chart-view.component.html',
  styleUrl: './org-chart-view.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrgChartViewComponent {
  readonly organizationName = input<string>('โครงสร้างองค์กร');
  readonly departmentTree = input.required<DepartmentTreeNodeDto[]>();
  readonly employees = input.required<EmployeeListItemDto[]>();
  readonly searchQuery = input<string>('');

  readonly searchChange = output<string>();
  readonly editDepartment = output<DepartmentTreeNodeDto>();
  readonly addChildDepartment = output<DepartmentTreeNodeDto>();
  readonly deleteDepartment = output<DepartmentTreeNodeDto>();
  readonly viewEmployee = output<string>();

  readonly zoomPercent = signal(100);
  readonly expandedNodeIds = signal<Set<string>>(new Set());

  readonly totalDepartmentsCount = computed(() => {
    let count = 0;
    const countNodes = (nodes: DepartmentTreeNodeDto[]): void => {
      for (const node of nodes) {
        count += 1;
        if (node.children.length > 0) {
          countNodes(node.children);
        }
      }
    };
    countNodes(this.departmentTree());
    return count;
  });

  readonly employeesByDepartmentMap = computed(() => {
    const map = new Map<string, EmployeeListItemDto[]>();
    for (const emp of this.employees()) {
      const list = map.get(emp.departmentId);
      if (list) {
        list.push(emp);
      } else {
        map.set(emp.departmentId, [emp]);
      }
    }
    return map;
  });

  readonly employeeByIdMap = computed(() => {
    const map = new Map<string, EmployeeListItemDto>();
    for (const emp of this.employees()) {
      map.set(emp.id, emp);
    }
    return map;
  });

  readonly filteredTree = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (q.length === 0) {
      return this.departmentTree();
    }
    return this.filterNodes(this.departmentTree(), q);
  });

  getHeadEmployee(headEmployeeId: string | null): EmployeeListItemDto | null {
    if (!headEmployeeId) {
      return null;
    }
    return this.employeeByIdMap().get(headEmployeeId) ?? null;
  }

  getDirectEmployees(departmentId: string): EmployeeListItemDto[] {
    return this.employeesByDepartmentMap().get(departmentId) ?? [];
  }

  getInitials(firstName: string, lastName: string): string {
    const first = firstName.trim().charAt(0).toUpperCase();
    const last = lastName.trim().charAt(0).toUpperCase();
    return `${first}${last}` || 'EM';
  }

  isExpanded(nodeId: string): boolean {
    if (this.searchQuery().trim().length > 0) {
      return true;
    }
    return this.expandedNodeIds().has(nodeId);
  }

  toggleNode(nodeId: string): void {
    const next = new Set(this.expandedNodeIds());
    if (next.has(nodeId)) {
      next.delete(nodeId);
    } else {
      next.add(nodeId);
    }
    this.expandedNodeIds.set(next);
  }

  expandAll(): void {
    const next = new Set<string>();
    const collect = (nodes: DepartmentTreeNodeDto[]): void => {
      for (const node of nodes) {
        next.add(node.id);
        if (node.children.length > 0) {
          collect(node.children);
        }
      }
    };
    collect(this.departmentTree());
    this.expandedNodeIds.set(next);
  }

  collapseAll(): void {
    this.expandedNodeIds.set(new Set());
  }

  zoomOut(): void {
    const current = this.zoomPercent();
    if (current > 70) {
      this.zoomPercent.set(current - 10);
    }
  }

  zoomIn(): void {
    const current = this.zoomPercent();
    if (current < 120) {
      this.zoomPercent.set(current + 10);
    }
  }

  resetZoom(): void {
    this.zoomPercent.set(100);
  }

  private filterNodes(nodes: DepartmentTreeNodeDto[], query: string): DepartmentTreeNodeDto[] {
    const result: DepartmentTreeNodeDto[] = [];
    for (const node of nodes) {
      const head = this.getHeadEmployee(node.headEmployeeId);
      const headName = head ? `${head.firstName} ${head.lastName}`.toLowerCase() : '';
      const selfMatches =
        node.name.toLowerCase().includes(query) ||
        node.code.toLowerCase().includes(query) ||
        headName.includes(query);

      const matchingChildren = this.filterNodes(node.children, query);
      if (selfMatches || matchingChildren.length > 0) {
        result.push({
          ...node,
          children: matchingChildren,
        });
      }
    }
    return result;
  }
}
