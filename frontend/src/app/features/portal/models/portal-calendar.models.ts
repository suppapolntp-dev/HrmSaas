import { StatusTone } from '../../../shared/ui/status-indicator/status-indicator.component';

export type CalendarEventType =
  | 'PUBLIC_HOLIDAY'
  | 'COMPANY_HOLIDAY'
  | 'COMPANY_EVENT'
  | 'PAYROLL_CUTOFF';

export interface CompanyCalendarEventDto {
  id: string;
  branchId: string | null;
  branchName: string | null;
  code: string;
  title: string;
  eventDate: string;
  endDate: string;
  eventType: string;
  isWorkingDay: boolean;
  description: string | null;
}

export interface CreateCalendarEventRequest {
  branchId: string | null;
  code: string;
  title: string;
  eventDate: string;
  endDate: string;
  eventType: string;
  isWorkingDay: boolean;
  description: string | null;
}

export interface UpdateCalendarEventRequest {
  branchId: string | null;
  title: string;
  eventDate: string;
  endDate: string;
  eventType: string;
  isWorkingDay: boolean;
  description: string | null;
}

export interface CalendarEventTypeOption {
  value: CalendarEventType;
  label: string;
}

export const CALENDAR_EVENT_TYPE_OPTIONS: readonly CalendarEventTypeOption[] = [
  { value: 'PUBLIC_HOLIDAY', label: 'วันหยุดนักขัตฤกษ์' },
  { value: 'COMPANY_HOLIDAY', label: 'วันหยุดบริษัท' },
  { value: 'COMPANY_EVENT', label: 'กิจกรรมบริษัท' },
  { value: 'PAYROLL_CUTOFF', label: 'วันตัดรอบเงินเดือน' },
];

export function mapCalendarEventTypeLabel(eventType: string): string {
  switch (eventType.toUpperCase()) {
    case 'PUBLIC_HOLIDAY':
      return 'วันหยุดนักขัตฤกษ์';
    case 'COMPANY_HOLIDAY':
      return 'วันหยุดบริษัท';
    case 'COMPANY_EVENT':
      return 'กิจกรรมบริษัท';
    case 'PAYROLL_CUTOFF':
      return 'วันตัดรอบเงินเดือน';
    default:
      return eventType;
  }
}

export function mapCalendarEventTypeTone(eventType: string): StatusTone {
  switch (eventType.toUpperCase()) {
    case 'PUBLIC_HOLIDAY':
      return 'danger';
    case 'COMPANY_HOLIDAY':
      return 'warning';
    case 'COMPANY_EVENT':
      return 'info';
    case 'PAYROLL_CUTOFF':
      return 'success';
    default:
      return 'neutral';
  }
}

export function formatCalendarDateRange(startIso: string, endIso: string): string {
  const start = formatThaiDateShort(startIso);
  if (!endIso || endIso === startIso) {
    return start;
  }
  return `${start} – ${formatThaiDateShort(endIso)}`;
}

function formatThaiDateShort(isoDate: string): string {
  const parts = isoDate.split('-');
  if (parts.length !== 3) {
    return isoDate;
  }
  const year = Number(parts[0]);
  const month = Number(parts[1]);
  const day = Number(parts[2]);
  if (Number.isNaN(year) || Number.isNaN(month) || Number.isNaN(day)) {
    return isoDate;
  }
  const date = new Date(year, month - 1, day);
  return date.toLocaleDateString('th-TH', {
    day: 'numeric',
    month: 'short',
    year: 'numeric',
  });
}
