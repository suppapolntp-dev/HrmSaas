export interface WorkforceDepartmentOptionDto {
  id: string;
  code: string;
  name: string;
}

export interface WorkforcePositionOptionDto {
  id: string;
  code: string;
  title: string;
}

export interface WorkforceEmployeeOptionDto {
  id: string;
  employeeCode: string;
  fullName: string;
}

export interface WorkforceJobPostingOptionDto {
  id: string;
  code: string;
  title: string;
  departmentName: string;
  status: string;
}

export interface WorkforceOptionsDto {
  departments: WorkforceDepartmentOptionDto[];
  positions: WorkforcePositionOptionDto[];
  employees: WorkforceEmployeeOptionDto[];
  jobPostings: WorkforceJobPostingOptionDto[];
}

export interface HeadcountBudgetDto {
  id: string;
  fiscalYear: number;
  departmentId: string;
  departmentName: string;
  positionId: string | null;
  positionTitle: string | null;
  plannedHeadcount: number;
  filledHeadcount: number;
  openHeadcount: number;
  annualPayrollBudget: number;
  currency: string;
  status: string;
  notes: string | null;
}

export interface CreateHeadcountBudgetRequest {
  fiscalYear: number;
  departmentId: string;
  positionId: string | null;
  plannedHeadcount: number;
  filledHeadcount: number;
  annualPayrollBudget: number;
  currency: string;
  notes: string | null;
}

export interface KeyPositionDto {
  id: string;
  code: string;
  positionId: string;
  positionTitle: string;
  departmentId: string;
  departmentName: string;
  incumbentEmployeeId: string | null;
  incumbentEmployeeName: string | null;
  criticalityLevel: string;
  vacancyRisk: string;
  isActive: boolean;
  candidateCount: number;
}

export interface CreateKeyPositionRequest {
  code: string;
  positionId: string;
  departmentId: string;
  incumbentEmployeeId: string | null;
  criticalityLevel: string;
  vacancyRisk: string;
  isActive: boolean;
}

export interface SuccessionCandidateDto {
  id: string;
  keyPositionId: string;
  keyPositionCode: string;
  positionTitle: string;
  candidateEmployeeId: string;
  candidateEmployeeCode: string;
  candidateEmployeeName: string;
  readinessLevel: string;
  rankingOrder: number;
  developmentNotes: string | null;
  status: string;
}

export interface CreateSuccessionCandidateRequest {
  keyPositionId: string;
  candidateEmployeeId: string;
  readinessLevel: string;
  rankingOrder: number;
  developmentNotes: string | null;
}

export interface TalentNineBoxAssessmentDto {
  id: string;
  cycleCode: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  departmentName: string;
  performanceScore: number;
  potentialScore: number;
  performanceTier: string;
  potentialTier: string;
  boxLabel: string;
  assessedByEmployeeId: string | null;
  assessedByEmployeeName: string | null;
  assessedAt: string;
  notes: string | null;
}

export interface CreateTalentNineBoxAssessmentRequest {
  cycleCode: string;
  employeeId: string;
  performanceScore: number;
  potentialScore: number;
  performanceTier: string;
  potentialTier: string;
  boxLabel: string | null;
  assessedByEmployeeId: string | null;
  notes: string | null;
}

export interface InternalJobApplicationDto {
  id: string;
  jobPostingId: string;
  jobPostingCode: string;
  jobPostingTitle: string;
  departmentName: string;
  applicantEmployeeId: string;
  applicantEmployeeCode: string;
  applicantEmployeeName: string;
  coverNote: string | null;
  status: string;
  appliedAt: string;
  reviewedAt: string | null;
}

export interface CreateInternalJobApplicationRequest {
  jobPostingId: string;
  applicantEmployeeId: string;
  coverNote: string | null;
}
