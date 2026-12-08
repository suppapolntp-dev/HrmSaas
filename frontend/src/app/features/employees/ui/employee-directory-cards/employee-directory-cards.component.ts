import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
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
  imports: [StatusIndicatorComponent, SelectDropdownComponent],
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

  readonly isFilterOpen = signal(false);

  protected readonly activeFilterCount = computed(() => {
    let count = 0;
    if (this.branchFilter().length > 0) count += 1;
    if (this.departmentFilter().length > 0) count += 1;
    if (this.statusFilter().length > 0) count += 1;
    return count;
  });

  protected toggleFilterMenu(): void {
    this.isFilterOpen.update((open) => !open);
  }

  protected closeFilterMenu(): void {
    this.isFilterOpen.set(false);
  }

  protected resetCardFilters(): void {
    this.branchChange.emit('');
    this.departmentChange.emit('');
    this.statusChange.emit('');
    this.closeFilterMenu();
  }

  readonly isAutocompleteOpen = signal(false);
  readonly highlightedIndex = signal(-1);

  readonly statusOptions: readonly SelectDropdownOption[] = [
    { value: '', label: 'ทุกสถานะ' },
    { value: 'ACTIVE', label: 'ปฏิบัติงาน' },
    { value: 'PROBATION', label: 'ทดลองงาน' },
    { value: 'SUSPENDED', label: 'พักงาน' },
    { value: 'RESIGNED', label: 'ลาออก' },
    { value: 'TERMINATED', label: 'พ้นสภาพ' },
  ];

  readonly branchOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ทุกสาขา' },
    ...this.branches().map((b) => ({ value: b.id, label: b.name })),
  ]);

  readonly departmentOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ทุกแผนก' },
    ...this.departments().map((d) => ({ value: d.id, label: d.name })),
  ]);

  readonly autocompleteSuggestions = computed<EmployeeListItemDto[]>(() => {
    const query = this.searchQuery().trim().toLowerCase();
    if (query.length === 0) {
      return [];
    }

    const scored: Array<{ employee: EmployeeListItemDto; score: number }> = [];
    for (const emp of this.employees()) {
      const score = this.scoreEmployeeMatch(emp, query);
      if (score > 0) {
        scored.push({ employee: emp, score });
      }
    }

    scored.sort((a, b) => {
      if (b.score !== a.score) {
        return b.score - a.score;
      }
      return a.employee.employeeCode.localeCompare(b.employee.employeeCode);
    });

    const top: EmployeeListItemDto[] = [];
    const limit = Math.min(scored.length, 6);
    for (let i = 0; i < limit; i++) {
      top.push(scored[i].employee);
    }
    return top;
  });

  onSearchInput(value: string): void {
    this.highlightedIndex.set(-1);
    this.isAutocompleteOpen.set(value.trim().length > 0);
    this.searchChange.emit(value);
  }

  onSearchFocus(): void {
    if (this.searchQuery().trim().length > 0) {
      this.isAutocompleteOpen.set(true);
    }
  }

  onSearchBlur(): void {
    this.isAutocompleteOpen.set(false);
    this.highlightedIndex.set(-1);
  }

  onSearchKeydown(event: KeyboardEvent): void {
    const suggestions = this.autocompleteSuggestions();
    if (!this.isAutocompleteOpen() || suggestions.length === 0) {
      return;
    }

    if (event.key === 'ArrowDown') {
      event.preventDefault();
      const next = this.highlightedIndex() + 1;
      this.highlightedIndex.set(next >= suggestions.length ? 0 : next);
      return;
    }

    if (event.key === 'ArrowUp') {
      event.preventDefault();
      const prev = this.highlightedIndex() - 1;
      this.highlightedIndex.set(prev < 0 ? suggestions.length - 1 : prev);
      return;
    }

    if (event.key === 'Enter') {
      const idx = this.highlightedIndex();
      if (idx >= 0 && idx < suggestions.length) {
        event.preventDefault();
        this.pickSuggestion(suggestions[idx]);
      }
      return;
    }

    if (event.key === 'Escape') {
      this.isAutocompleteOpen.set(false);
      this.highlightedIndex.set(-1);
    }
  }

  pickSuggestion(emp: EmployeeListItemDto): void {
    this.isAutocompleteOpen.set(false);
    this.highlightedIndex.set(-1);
    this.selectEmployee.emit(emp);
  }

  private scoreEmployeeMatch(emp: EmployeeListItemDto, query: string): number {
    const code = emp.employeeCode.toLowerCase();
    const first = emp.firstName.toLowerCase();
    const last = emp.lastName.toLowerCase();
    const fullName = `${first} ${last}`.trim();
    const dept = emp.departmentName.toLowerCase();
    const pos = emp.positionTitle.toLowerCase();

    if (code.startsWith(query) || first.startsWith(query) || fullName.startsWith(query)) {
      return 100;
    }
    if (last.startsWith(query) || dept.startsWith(query) || pos.startsWith(query)) {
      return 75;
    }
    if (
      code.includes(query) ||
      fullName.includes(query) ||
      dept.includes(query) ||
      pos.includes(query)
    ) {
      return 50;
    }
    if (this.isSubsequence(query, code) || this.isSubsequence(query, fullName)) {
      return 25;
    }
    return 0;
  }

  private isSubsequence(query: string, target: string): boolean {
    if (query.length === 0 || query.length > target.length) {
      return false;
    }
    let qi = 0;
    for (let ti = 0; ti < target.length && qi < query.length; ti++) {
      if (target[ti] === query[qi]) {
        qi++;
      }
    }
    return qi === query.length;
  }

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
