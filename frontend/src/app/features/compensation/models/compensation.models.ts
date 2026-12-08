export interface SalaryStructureDto {
  id: string;
  jobGradeId: string;
  jobGradeCode: string;
  jobGradeName: string;
  code: string;
  name: string;
  currency: string;
  minSalary: number;
  midSalary: number;
  maxSalary: number;
  effectiveFrom: string;
  effectiveTo: string | null;
  isActive: boolean;
}

export interface WelfarePolicyDto {
  id: string;
  code: string;
  name: string;
  category: string;
  annualLimitAmount: number;
  jobGradeId: string | null;
  jobGradeName: string | null;
  minTenureMonths: number;
  requiresReceipt: boolean;
  isActive: boolean;
}

export interface CreateWelfarePolicyRequest {
  code: string;
  name: string;
  category: string;
  annualLimitAmount: number;
  jobGradeId: string | null;
  minTenureMonths: number;
  requiresReceipt: boolean;
  isActive: boolean;
}

export interface WelfareClaimDto {
  id: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  welfarePolicyId: string;
  policyCode: string;
  policyName: string;
  claimDate: string;
  amount: number;
  description: string;
  receiptUrl: string | null;
  status: string;
  approvedAt: string | null;
  paidAt: string | null;
  rejectionReason: string | null;
}

export interface SubmitWelfareClaimRequest {
  welfarePolicyId: string;
  claimDate: string;
  amount: number;
  description: string;
  receiptUrl: string | null;
}

export interface GroupInsurancePolicyDto {
  id: string;
  policyNumber: string;
  providerName: string;
  planName: string;
  coverageStartDate: string;
  coverageEndDate: string;
  employerPremiumMonthly: number;
  isActive: boolean;
}

export interface EmployeeLoanDto {
  id: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  loanType: string;
  principalAmount: number;
  interestRatePercent: number;
  installmentMonths: number;
  monthlyDeductionAmount: number;
  remainingBalance: number;
  startPeriodCode: string;
  status: string;
  approvedAt: string | null;
  rejectionReason: string | null;
}

export interface RequestEmployeeLoanRequest {
  loanType: string;
  principalAmount: number;
  interestRatePercent: number;
  installmentMonths: number;
  startPeriodCode: string;
}
