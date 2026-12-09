import { StatusTone } from '../ui/status-indicator/status-indicator.component';

export function mapEmploymentStatusLabel(status: string): string {
  switch (status.toUpperCase()) {
    case 'ACTIVE':
      return 'ปฏิบัติงาน';
    case 'PROBATION':
      return 'ทดลองงาน';
    case 'RESIGNED':
      return 'ลาออก';
    case 'TERMINATED':
      return 'พ้นสภาพ';
    case 'SUSPENDED':
      return 'พักงาน';
    default:
      return status;
  }
}

export function mapEmploymentStatusTone(status: string): StatusTone {
  switch (status.toUpperCase()) {
    case 'ACTIVE':
      return 'success';
    case 'PROBATION':
      return 'info';
    case 'SUSPENDED':
      return 'warning';
    case 'RESIGNED':
    case 'TERMINATED':
      return 'danger';
    default:
      return 'neutral';
  }
}
