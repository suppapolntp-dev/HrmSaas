namespace HrmSaas.Application.Features.Expenses;

public sealed record ExpenseCategoryDto(
    Guid Id,
    string Code,
    string Name,
    decimal? MaxAmountPerClaim,
    bool RequiresReceipt,
    bool IsActive);

public sealed record CreateExpenseCategoryRequest(
    string Code,
    string Name,
    decimal? MaxAmountPerClaim,
    bool RequiresReceipt,
    bool IsActive);

public sealed record ExpenseClaimDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    Guid ExpenseCategoryId,
    string CategoryName,
    string ClaimNumber,
    DateOnly ExpenseDate,
    decimal Amount,
    string Currency,
    string Description,
    string? ReceiptReference,
    string Status,
    Guid? ApprovalRequestId,
    DateTimeOffset? ReimbursedAt);

public sealed record SubmitExpenseClaimRequest(
    Guid ExpenseCategoryId,
    DateOnly ExpenseDate,
    decimal Amount,
    string Currency,
    string Description,
    string? ReceiptReference);
