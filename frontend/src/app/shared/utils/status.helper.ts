import { StatusTone } from '../ui/status-indicator/status-indicator.component';

export interface StatusSelectOption {
  readonly value: string;
  readonly label: string;
}

export const EMPLOYMENT_STATUS_OPTIONS: readonly StatusSelectOption[] = [
  { value: 'ACTIVE', label: 'ปฏิบัติงาน' },
  { value: 'ON_LEAVE', label: 'ลา' },
  { value: 'PROBATION', label: 'ทดลองงาน' },
  { value: 'INTERN', label: 'ฝึกงาน' },
  { value: 'FAILED_PROBATION', label: 'ไม่ผ่านโปร' },
  { value: 'RESIGNED', label: 'ลาออก' },
  { value: 'RETIRED', label: 'เกษียณ' },
  { value: 'SUSPENDED', label: 'พักงาน' },
  { value: 'TERMINATED', label: 'พ้นสภาพ' },
];

export const EMPLOYMENT_STATUS_FILTER_OPTIONS: readonly StatusSelectOption[] = [
  { value: '', label: 'ทุกสถานะ' },
  ...EMPLOYMENT_STATUS_OPTIONS,
];

export function mapEmploymentStatusLabel(status: string): string {
  switch (status.toUpperCase()) {
    case 'ACTIVE':
      return 'ปฏิบัติงาน';
    case 'ON_LEAVE':
      return 'ลา';
    case 'PROBATION':
      return 'ทดลองงาน';
    case 'INTERN':
      return 'ฝึกงาน';
    case 'FAILED_PROBATION':
      return 'ไม่ผ่านโปร';
    case 'RESIGNED':
      return 'ลาออก';
    case 'RETIRED':
      return 'เกษียณ';
    case 'SUSPENDED':
      return 'พักงาน';
    case 'TERMINATED':
      return 'พ้นสภาพ';
    default:
      return status;
  }
}

export function mapEmploymentStatusTone(status: string): StatusTone {
  switch (status.toUpperCase()) {
    case 'ACTIVE':
      return 'success';
    case 'ON_LEAVE':
    case 'SUSPENDED':
      return 'warning';
    case 'PROBATION':
    case 'INTERN':
      return 'info';
    case 'FAILED_PROBATION':
    case 'RESIGNED':
    case 'TERMINATED':
      return 'danger';
    case 'RETIRED':
      return 'neutral';
    default:
      return 'neutral';
  }
}
