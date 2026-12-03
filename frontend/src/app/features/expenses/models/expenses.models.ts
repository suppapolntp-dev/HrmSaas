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
