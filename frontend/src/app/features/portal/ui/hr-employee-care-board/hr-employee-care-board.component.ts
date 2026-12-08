import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import {
  StatusIndicatorComponent,
  StatusTone,
} from '../../../../shared/ui/status-indicator/status-indicator.component';
import {
  EmployeeCareDashboardDto,
  formatDateOnlyThai,
  mapEmploymentStatusLabel,
  mapEmploymentStatusTone,
  mapToneHint,
} from '../../models/portal-dashboard.models';
import { AttendanceDonutCardComponent } from './attendance-donut-card/attendance-donut-card.component';
import { SalaryDataCardComponent } from './salary-data-card/salary-data-card.component';

interface CareMilestoneVm {
  title: string;
  subtitle: string;
  statusLabel: string;
  tone: StatusTone;
}

@Component({
  selector: 'app-hr-employee-care-board',
  standalone: true,
  imports: [
    RouterLink,
    StatusIndicatorComponent,
    AttendanceDonutCardComponent,
    SalaryDataCardComponent,
  ],
  templateUrl: './hr-employee-care-board.component.html',
  styleUrl: './hr-employee-care-board.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HrEmployeeCareBoardComponent {
  private readonly authSessionStore = inject(AuthSessionStore);

  readonly dashboard = input<EmployeeCareDashboardDto | null>(null);
  readonly selectedEmployeeId = input<string | null>(null);
  readonly selectEmployee = output<string>();

  readonly activeDetailTab = signal<'ATTENDANCE_ACTIVITY' | 'PAYROLL_GOALS'>('ATTENDANCE_ACTIVITY');
  readonly employeeSearchQuery = signal<string>('');
  readonly isEmployeeDropdownOpen = signal<boolean>(false);

  protected readonly canWriteEmployees = computed(() => {
    this.authSessionStore.permissions();
    return this.authSessionStore.hasPermission('employee.write');
  });

  protected setDetailTab(tab: 'ATTENDANCE_ACTIVITY' | 'PAYROLL_GOALS'): void {
    this.activeDetailTab.set(tab);
  }

  protected toggleEmployeeDropdown(): void {
    this.isEmployeeDropdownOpen.update((open) => !open);
  }

  protected closeEmployeeDropdown(): void {
    this.isEmployeeDropdownOpen.set(false);
  }

  protected selectEmployeeFromDropdown(employeeId: string): void {
    this.closeEmployeeDropdown();
    this.onSelectEmployee(employeeId);
  }

  protected onSearchEmployees(event: Event): void {
    const inputEl = event.target as HTMLInputElement;
    this.employeeSearchQuery.set(inputEl.value);
  }

  protected readonly employees = computed(() => this.dashboard()?.employees ?? []);
  protected readonly visibleAvatarEmployees = computed(() => {
    const list = this.employees();
    if (list.length <= 5) {
      return list;
    }
    const idx = Math.max(0, this.activeEmployeeIndex());
    let start = Math.max(0, idx - 2);
    if (start + 5 > list.length) {
      start = list.length - 5;
    }
    return list.slice(start, start + 5);
  });

  protected readonly filteredEmployees = computed(() => {
    const query = this.employeeSearchQuery().trim().toLowerCase();
    const list = this.employees();
    if (!query) {
      return list;
    }
    return list.filter(
      (item) =>
        item.fullName.toLowerCase().includes(query) ||
        item.employeeCode.toLowerCase().includes(query),
    );
  });
  protected readonly selectedEmployee = computed(() => this.dashboard()?.selectedEmployee ?? null);

  protected readonly activeEmployeeId = computed(
    () => this.selectedEmployeeId() ?? this.selectedEmployee()?.id ?? null,
  );

  protected readonly activeEmployeeIndex = computed(() => {
    const id = this.activeEmployeeId();
    const list = this.employees();
    if (!id || list.length === 0) {
      return -1;
    }
    return list.findIndex((item) => item.id === id);
  });

  protected readonly canSelectPrev = computed(() => this.activeEmployeeIndex() > 0);

  protected readonly canSelectNext = computed(() => {
    const idx = this.activeEmployeeIndex();
    const list = this.employees();
    return idx >= 0 && idx < list.length - 1;
  });

  protected readonly totalLeaveRemaining = computed(() => {
    const balances = this.dashboard()?.leaveBalances ?? [];
    let total = 0;
    for (const item of balances) {
      total += item.remainingDays;
    }
    return Number(total.toFixed(1));
  });

  protected readonly recentActivities = computed(() => {
    return (this.dashboard()?.recentActivities ?? []).slice(0, 6);
  });

  protected readonly attendanceBreakdown = computed(() => {
    return (
      this.dashboard()?.attendanceBreakdown ?? {
        totalDays30d: 0,
        onTimeCount: 0,
        lateCount: 0,
        leaveOrAbsentCount: 0,
        totalWorkedMinutes30d: 0,
      }
    );
  });

  protected readonly salaryHistory = computed(() => {
    return (this.dashboard()?.salaryHistory ?? []).slice(-12);
  });

  protected readonly milestones = computed<CareMilestoneVm[]>(() => {
    const emp = this.selectedEmployee();
    if (!emp) {
      return [];
    }

    const items: CareMilestoneVm[] = [
      {
        title: 'เริ่มปฏิบัติงาน',
        subtitle: `วันที่ ${formatDateOnlyThai(emp.hireDate)}`,
        statusLabel: 'เสร็จสิ้น',
        tone: 'success',
      },
    ];

    const isProbation = emp.employmentStatus.toUpperCase() === 'PROBATION';
    if (isProbation) {
      const subtitle = emp.probationEndDate
        ? `ครบกำหนด ${formatDateOnlyThai(emp.probationEndDate)}`
        : 'อยู่ระหว่างช่วงทดลองงาน';
      items.push({
        title: 'ประเมินผลทดลองงาน',
        subtitle,
        statusLabel: 'กำลังดำเนินการ',
        tone: 'warning',
      });
    } else {
      const subtitle = emp.probationEndDate
        ? `ครบกำหนด ${formatDateOnlyThai(emp.probationEndDate)}`
        : 'สถานะพนักงานประจำ';
      items.push({
        title: 'ผ่านการทดลองงาน',
        subtitle,
        statusLabel: 'ผ่านแล้ว',
        tone: 'success',
      });
    }

    if (emp.daysInCompany >= 365) {
      items.push({
        title: 'อายุงานครบ 1 ปี',
        subtitle: `ปฏิบัติงานแล้ว ${emp.daysInCompany} วัน`,
        statusLabel: 'บรรลุเป้าหมาย',
        tone: 'success',
      });
    } else {
      items.push({
        title: 'เป้าหมายอายุงาน 1 ปี',
        subtitle: `สะสม ${emp.daysInCompany} / 365 วัน`,
        statusLabel: 'กำลังสะสม',
        tone: 'info',
      });
    }

    return items;
  });

  protected onSelectEmployee(employeeId: string): void {
    if (employeeId !== this.activeEmployeeId()) {
      this.selectEmployee.emit(employeeId);
    }
  }

  protected onSelectPrev(): void {
    const idx = this.activeEmployeeIndex();
    const list = this.employees();
    if (idx > 0 && list[idx - 1]) {
      this.selectEmployee.emit(list[idx - 1].id);
    }
  }

  protected onSelectNext(): void {
    const idx = this.activeEmployeeIndex();
    const list = this.employees();
    if (idx >= 0 && idx < list.length - 1 && list[idx + 1]) {
      this.selectEmployee.emit(list[idx + 1].id);
    }
  }

  protected getInitials(fullName: string): string {
    const parts = fullName.trim().split(/\s+/);
    if (parts.length === 0 || parts[0].length === 0) {
      return 'พ';
    }
    if (parts.length === 1) {
      return parts[0].slice(0, 2).toUpperCase();
    }
    return `${parts[0].charAt(0)}${parts[1].charAt(0)}`.toUpperCase();
  }

  protected getStatusLabel(status: string): string {
    return mapEmploymentStatusLabel(status);
  }

  protected getStatusTone(status: string): StatusTone {
    return mapEmploymentStatusTone(status);
  }

  protected getActivityTone(toneHint: string): StatusTone {
    return mapToneHint(toneHint);
  }

  protected getActivityStatusLabel(status: string): string {
    switch (status) {
      case 'PRESENT':
        return 'มาทำงานปกติ';
      case 'LATE':
        return 'มาสาย';
      case 'EARLY_OUT':
        return 'ออกก่อนเวลา';
      case 'MISSING_PUNCH':
        return 'ลืมลงเวลา';
      case 'ABSENT':
        return 'ขาดงาน';
      case 'ON_LEAVE':
        return 'ลางาน';
      case 'APPROVED':
        return 'อนุมัติแล้ว';
      case 'PENDING':
        return 'รออนุมัติ';
      case 'REJECTED':
        return 'ไม่อนุมัติ';
      default:
        return status;
    }
  }

  protected getActivityHeadline(status: string, metricText: string): string {
    if (metricText && metricText !== '-' && metricText !== '—') {
      return metricText;
    }
    return this.getActivityStatusLabel(status);
  }

  protected getActivityBarFillCount(toneHint: string): number {
    const tone = this.getActivityTone(toneHint);
    if (tone === 'success') {
      return 5;
    }
    if (tone === 'info') {
      return 4;
    }
    if (tone === 'warning') {
      return 3;
    }
    if (tone === 'danger') {
      return 2;
    }
    return 1;
  }

  protected getActivityPillClass(level: number, toneHint: string): string {
    if (level <= this.getActivityBarFillCount(toneHint)) {
      return `tone-${this.getActivityTone(toneHint)}`;
    }
    return '';
  }

  protected formatThaiDate(dateText: string | null): string {
    return formatDateOnlyThai(dateText);
  }
}
