export interface OffboardingEmployeeOptionDto {
  id: string;
  employeeCode: string;
  fullName: string;
}

export interface OffboardingClearanceItemDto {
  id: string;
  offboardingCaseId: string;
  departmentCode: string;
  itemTitle: string;
  assetAssignmentId: string | null;
  assignedToEmployeeId: string | null;
  assignedToEmployeeName: string | null;
  status: string;
  clearedByEmployeeId: string | null;
  clearedByEmployeeName: string | null;
  clearedAt: string | null;
  remarks: string | null;
}

export interface OffboardingCaseDto {
  id: string;
  caseNumber: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  departmentName: string;
  offboardingType: string;
  noticeDate: string;
  lastWorkingDate: string;
  effectiveDate: string;
  reason: string;
  status: string;
  exitInterviewNotes: string | null;
  finalSettlementAmount: number | null;
  accessRevokedAt: string | null;
  completedAt: string | null;
  totalClearanceItems: number;
  clearedItemsCount: number;
  clearanceItems: OffboardingClearanceItemDto[];
}

export interface CreateOffboardingCaseRequest {
  employeeId: string;
  offboardingType: string;
  noticeDate: string;
  lastWorkingDate: string;
  effectiveDate: string;
  reason: string;
  exitInterviewNotes: string | null;
}

export interface RetirementPolicyDto {
  id: string;
  code: string;
  name: string;
  retirementAgeYears: number;
  noticeLeadDays: number;
  severanceEligible: boolean;
  pvdSettlementRule: string;
  isActive: boolean;
}

export interface CreateRetirementPolicyRequest {
  code: string;
  name: string;
  retirementAgeYears: number;
  noticeLeadDays: number;
  severanceEligible: boolean;
  pvdSettlementRule: string;
  isActive: boolean;
}

export interface RetirementScheduleDto {
  id: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  retirementPolicyId: string;
  policyCode: string;
  policyName: string;
  scheduledRetirementDate: string;
  estimatedSeveranceAmount: number;
  pvdBalanceSnapshot: number;
  successorEmployeeId: string | null;
  successorEmployeeName: string | null;
  status: string;
  notifiedAt: string | null;
  completedAt: string | null;
}

export interface CreateRetirementScheduleRequest {
  employeeId: string;
  retirementPolicyId: string;
  scheduledRetirementDate: string;
  pvdBalanceSnapshot: number | null;
  successorEmployeeId: string | null;
}

export interface RetirementSeveranceEstimateDto {
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  policyId: string;
  policyName: string;
  severanceEligible: boolean;
  tenureDays: number;
  baseSalary: number;
  dailyWage: number;
  severanceDaysPay: number;
  estimatedSeveranceAmount: number;
  matchedRuleCode: string | null;
  matchedRuleDescription: string | null;
}
