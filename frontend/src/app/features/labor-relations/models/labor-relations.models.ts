export interface LaborEmployeeOptionDto {
  id: string;
  employeeCode: string;
  fullName: string;
}

export interface DisciplinaryCaseDto {
  id: string;
  caseNumber: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  reportedByEmployeeId: string | null;
  reportedByEmployeeName: string | null;
  category: string;
  severity: string;
  incidentDate: string;
  summary: string;
  details: string;
  status: string;
  resolutionNotes: string | null;
  closedAt: string | null;
}

export interface CreateDisciplinaryCaseRequest {
  employeeId: string;
  category: string;
  severity: string;
  incidentDate: string;
  summary: string;
  details: string;
}

export interface WarningLetterDto {
  id: string;
  disciplinaryCaseId: string;
  caseNumber: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  issuedByEmployeeId: string;
  issuedByEmployeeName: string;
  letterNumber: string;
  warningLevel: string;
  issuedDate: string;
  expiresOnDate: string;
  subject: string;
  content: string;
  acknowledgedByEmployee: boolean;
  acknowledgedAt: string | null;
  status: string;
}

export interface CreateWarningLetterRequest {
  disciplinaryCaseId: string;
  warningLevel: string;
  issuedDate: string;
  expiresOnDate: string;
  subject: string;
  content: string;
}

export interface GrievanceReportDto {
  id: string;
  ticketNumber: string;
  reporterEmployeeId: string | null;
  reporterDisplayName: string;
  isAnonymous: boolean;
  category: string;
  subject: string;
  description: string;
  assignedHrEmployeeId: string | null;
  assignedHrEmployeeName: string | null;
  status: string;
  resolutionSummary: string | null;
  resolvedAt: string | null;
}

export interface CreateGrievanceReportRequest {
  isAnonymous: boolean;
  category: string;
  subject: string;
  description: string;
}

export interface SeveranceRuleConfigDto {
  id: string;
  code: string;
  countryCode: string;
  minTenureDays: number;
  maxTenureDays: number | null;
  severanceDaysPay: number;
  advanceNoticeDays: number;
  description: string;
  isActive: boolean;
}

export interface CreateSeveranceRuleConfigRequest {
  code: string;
  countryCode: string;
  minTenureDays: number;
  maxTenureDays: number | null;
  severanceDaysPay: number;
  advanceNoticeDays: number;
  description: string;
  isActive: boolean;
}

export interface SeveranceCalculationDto {
  employeeId: string | null;
  employeeCode: string | null;
  employeeName: string | null;
  tenureDays: number;
  monthlySalary: number;
  countryCode: string;
  dailyWage: number;
  matchedRuleCode: string | null;
  matchedRuleDescription: string | null;
  severanceDaysPay: number;
  advanceNoticeDays: number;
  severanceAmount: number;
  noticePayAmount: number;
  totalStatutoryAmount: number;
}
