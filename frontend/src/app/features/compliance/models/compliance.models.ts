export interface PdpaConsentVersionDto {
  id: string;
  code: string;
  versionNumber: string;
  title: string;
  contentMarkdown: string;
  purposeCategory: string;
  effectiveFrom: string;
  isActive: boolean;
}

export interface CreatePdpaConsentVersionRequest {
  code: string;
  versionNumber: string;
  title: string;
  contentMarkdown: string;
  purposeCategory: string;
  effectiveFrom: string;
  isActive: boolean;
}

export interface PdpaConsentRecordDto {
  id: string;
  consentVersionId: string;
  versionCode: string;
  versionNumber: string;
  versionTitle: string;
  employeeId: string | null;
  employeeCode: string | null;
  employeeName: string | null;
  subjectEmail: string;
  subjectName: string;
  status: string;
  consentedAt: string;
  withdrawnAt: string | null;
  ipAddress: string | null;
}

export interface RecordPdpaConsentRequest {
  consentVersionId: string;
  employeeId: string | null;
  subjectEmail: string;
  subjectName: string;
}

export interface DataRetentionPolicyDto {
  id: string;
  code: string;
  dataCategory: string;
  retentionDays: number;
  actionOnExpiry: string;
  legalBasis: string;
  isActive: boolean;
  lastExecutedAt: string | null;
}

export interface CreateDataRetentionPolicyRequest {
  code: string;
  dataCategory: string;
  retentionDays: number;
  actionOnExpiry: string;
  legalBasis: string;
  isActive: boolean;
}

export interface OhsIncidentDto {
  id: string;
  incidentNumber: string;
  affectedEmployeeId: string | null;
  affectedEmployeeCode: string | null;
  affectedEmployeeName: string | null;
  branchId: string | null;
  incidentDateTime: string;
  location: string;
  severity: string;
  description: string;
  rootCause: string | null;
  correctiveAction: string | null;
  workDaysLost: number;
  compensationFundClaimed: boolean;
  status: string;
}

export interface ReportOhsIncidentRequest {
  affectedEmployeeId: string | null;
  branchId: string | null;
  incidentDateTime: string;
  location: string;
  severity: string;
  description: string;
  workDaysLost: number;
  compensationFundClaimed: boolean;
}

export interface UpdateOhsIncidentRequest {
  rootCause: string | null;
  correctiveAction: string | null;
  status: string;
}
