import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import {
  ApprovalRequestDto,
  formatDateOnlyThai,
  formatTimeOnly,
  formatUtcDateTime,
  mapApprovalStatusLabel,
  mapApprovalStatusTone,
  parseApprovalPayloadSummary,
} from '../../models/portal-dashboard.models';

export interface ParsedOtDetails {
  dateLabel: string;
  timeRangeLabel: string;
  hoursLabel: string;
  reasonLabel: string;
}

@Component({
  selector: 'app-overtime-approval-board',
  standalone: true,
  imports: [StatusIndicatorComponent, SelectDropdownComponent],
  templateUrl: './overtime-approval-board.component.html',
  styleUrl: './overtime-approval-board.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OvertimeApprovalBoardComponent {
  readonly pendingRequests = input.required<ApprovalRequestDto[]>();
  readonly historyRequests = input.required<ApprovalRequestDto[]>();

  readonly reviewRequest = output<ApprovalRequestDto>();
  readonly quickDecide = output<{ request: ApprovalRequestDto; action: 'APPROVE' | 'REJECT' }>();

  readonly searchQuery = signal('');
  readonly scopeFilter = signal<'PENDING' | 'HISTORY' | 'ALL'>('PENDING');
  readonly sortOrder = signal<'newest' | 'oldest'>('newest');
  readonly viewMode = signal<'GRID' | 'LIST'>('GRID');

  readonly scopeOptions = computed<SelectDropdownOption[]>(() => [
    { value: 'PENDING', label: `รออนุมัติ (${this.pendingRequests().length})` },
    { value: 'HISTORY', label: `ประวัติการพิจารณา (${this.historyRequests().length})` },
    { value: 'ALL', label: 'ทั้งหมด' },
  ]);

  readonly sortOptions: readonly SelectDropdownOption[] = [
    { value: 'newest', label: 'ล่าสุดก่อน' },
    { value: 'oldest', label: 'เก่าสุดก่อน' },
  ];

  readonly combinedRequests = computed(() => {
    const scope = this.scopeFilter();
    const pending = this.pendingRequests();
    const history = this.historyRequests();

    if (scope === 'PENDING') {
      return pending;
    }
    if (scope === 'HISTORY') {
      return history;
    }

    const merged: ApprovalRequestDto[] = [];
    const seenIds = new Set<string>();
    for (const item of pending) {
      seenIds.add(item.id);
      merged.push(item);
    }
    for (const item of history) {
      if (!seenIds.has(item.id)) {
        merged.push(item);
      }
    }
    return merged;
  });

  readonly filteredRequests = computed(() => {
    const query = this.searchQuery().trim().toLowerCase();
    const sort = this.sortOrder();
    const source = this.combinedRequests();

    const matched: ApprovalRequestDto[] = [];
    for (const req of source) {
      if (query.length > 0) {
        const name = req.requesterFullName.toLowerCase();
        const code = req.requesterEmployeeCode.toLowerCase();
        const details = parseApprovalPayloadSummary(req.payloadSummary).toLowerCase();
        if (!name.includes(query) && !code.includes(query) && !details.includes(query)) {
          continue;
        }
      }
      matched.push(req);
    }

    matched.sort((a, b) => {
      if (sort === 'oldest') {
        return a.submittedAt.localeCompare(b.submittedAt);
      }
      return b.submittedAt.localeCompare(a.submittedAt);
    });

    return matched;
  });

  onSearchInput(event: Event): void {
    const inputEl = event.target as HTMLInputElement;
    this.searchQuery.set(inputEl.value);
  }

  onScopeValueChange(val: string): void {
    if (val === 'HISTORY' || val === 'ALL') {
      this.scopeFilter.set(val);
    } else {
      this.scopeFilter.set('PENDING');
    }
  }

  onSortValueChange(val: string): void {
    this.sortOrder.set(val === 'oldest' ? 'oldest' : 'newest');
  }

  onScopeChange(event: Event): void {
    const selectEl = event.target as HTMLSelectElement;
    const val = selectEl.value;
    if (val === 'HISTORY' || val === 'ALL') {
      this.scopeFilter.set(val);
    } else {
      this.scopeFilter.set('PENDING');
    }
  }

  onSortChange(event: Event): void {
    const selectEl = event.target as HTMLSelectElement;
    this.sortOrder.set(selectEl.value === 'oldest' ? 'oldest' : 'newest');
  }

  getInitials(fullName: string): string {
    const parts = fullName.trim().split(/\s+/);
    if (parts.length >= 2) {
      return `${parts[0].charAt(0)}${parts[1].charAt(0)}`.toUpperCase();
    }
    return fullName.slice(0, 2).toUpperCase();
  }

  parseOtDetails(payloadSummary: string): ParsedOtDetails {
    if (payloadSummary && payloadSummary.trim().length > 0) {
      try {
        const parsed = JSON.parse(payloadSummary) as Record<string, unknown>;
        const workDate = typeof parsed['workDate'] === 'string' ? parsed['workDate'] : null;
        const startTime = typeof parsed['startTime'] === 'string' ? parsed['startTime'] : null;
        const endTime = typeof parsed['endTime'] === 'string' ? parsed['endTime'] : null;
        const hours = typeof parsed['hours'] === 'number' ? parsed['hours'] : null;
        const reason = typeof parsed['reason'] === 'string' ? parsed['reason'] : null;

        let timeRange = '—';
        if (startTime && endTime) {
          timeRange = `${formatTimeOnly(startTime)} - ${formatTimeOnly(endTime)}`;
        }

        return {
          dateLabel: workDate ? formatDateOnlyThai(workDate) : '—',
          timeRangeLabel: timeRange,
          hoursLabel: hours !== null ? `${hours} ชม.` : '—',
          reasonLabel: reason && reason.trim().length > 0 ? reason : '—',
        };
      } catch {
        // Fallback to plain summary
      }
    }

    return {
      dateLabel: '—',
      timeRangeLabel: '—',
      hoursLabel: '—',
      reasonLabel: parseApprovalPayloadSummary(payloadSummary),
    };
  }

  formatSubmitted(iso: string): string {
    return formatUtcDateTime(iso);
  }

  getStatusLabel(status: string): string {
    return mapApprovalStatusLabel(status);
  }

  getStatusTone(status: string) {
    return mapApprovalStatusTone(status);
  }
}
