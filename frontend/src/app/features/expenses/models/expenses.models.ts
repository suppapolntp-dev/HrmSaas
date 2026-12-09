export interface ExpenseCategoryDto {
  id: string;
  code: string;
  name: string;
  maxAmountPerClaim: number | null;
  requiresReceipt: boolean;
  isActive: boolean;
}

export interface CreateExpenseCategoryRequest {
  code: string;
  name: string;
  maxAmountPerClaim: number | null;
  requiresReceipt: boolean;
  isActive: boolean;
}

export interface ExpenseClaimDto {
  id: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  expenseCategoryId: string;
  categoryName: string;
  claimNumber: string;
  expenseDate: string;
  amount: number;
  currency: string;
  description: string;
  receiptReference: string | null;
  status: string;
  approvalRequestId: string | null;
  reimbursedAt: string | null;
}

export interface SubmitExpenseClaimRequest {
  expenseCategoryId: string;
  expenseDate: string;
  amount: number;
  currency: string;
  description: string;
  receiptReference: string | null;
}

export interface MileagePerDiemRateDto {
  id: string;
  code: string;
  name: string;
  rateType: string;
  rateAmount: number;
  currency: string;
  effectiveFrom: string;
  effectiveTo: string | null;
  isActive: boolean;
}

export interface CreateMileagePerDiemRateRequest {
  code: string;
  name: string;
  rateType: string;
  rateAmount: number;
  currency: string;
  effectiveFrom: string;
  effectiveTo: string | null;
  isActive: boolean;
}

export interface CashAdvanceSettlementDto {
  id: string;
  totalSpentAmount: number;
  refundedToCompanyAmount: number;
  reimbursedToEmployeeAmount: number;
  settledAtUtc: string;
  notes: string | null;
}

export interface CashAdvanceDto {
  id: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  advanceNumber: string;
  purpose: string;
  requestedAmount: number;
  currency: string;
  neededByDate: string;
  status: string;
  approvedAtUtc: string | null;
  disbursedAtUtc: string | null;
  rejectionReason: string | null;
  settlement: CashAdvanceSettlementDto | null;
}

export interface RequestCashAdvanceRequest {
  purpose: string;
  requestedAmount: number;
  currency: string;
  neededByDate: string;
}

export interface DecideCashAdvanceRequest {
  approve: boolean;
  rejectionReason: string | null;
}

export interface SettleCashAdvanceRequest {
  totalSpentAmount: number;
  notes: string | null;
}
