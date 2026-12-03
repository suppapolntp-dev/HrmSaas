using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Expenses;

public static class ExpenseClaimStatus
{
    public const string Pending = "PENDING";
    public const string Approved = "APPROVED";
    public const string Rejected = "REJECTED";
    public const string Reimbursed = "REIMBURSED";
    public const string Cancelled = "CANCELLED";
}

public sealed class ExpenseClaim : TenantCompanyEntity
{
    private ExpenseClaim()
    {
    }

    public Guid EmployeeId { get; private set; }
    public Guid ExpenseCategoryId { get; private set; }
    public string ClaimNumber { get; private set; } = string.Empty;
    public DateOnly ExpenseDate { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "THB";
    public string Description { get; private set; } = string.Empty;
    public string? ReceiptReference { get; private set; }
    public string Status { get; private set; } = ExpenseClaimStatus.Pending;
    public Guid? ApprovalRequestId { get; private set; }
    public DateTimeOffset? ReimbursedAt { get; private set; }
    public Guid? ReimbursedByEmployeeId { get; private set; }
    public uint RowVersion { get; private set; }

    public static ExpenseClaim Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        Guid expenseCategoryId,
        string claimNumber,
        DateOnly expenseDate,
        decimal amount,
        string currency,
        string description,
        string? receiptReference,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(claimNumber))
        {
            throw new ArgumentException("Claim number is required.", nameof(claimNumber));
        }

        if (amount <= 0m)
        {
            throw new ArgumentException("Expense amount must be greater than zero.", nameof(amount));
        }

        var claim = new ExpenseClaim
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            ExpenseCategoryId = expenseCategoryId,
            ClaimNumber = claimNumber.Trim().ToUpperInvariant(),
            ExpenseDate = expenseDate,
            Amount = amount,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            Description = description?.Trim() ?? string.Empty,
            ReceiptReference = string.IsNullOrWhiteSpace(receiptReference) ? null : receiptReference.Trim(),
            Status = ExpenseClaimStatus.Pending
        };

        if (id.HasValue)
        {
            claim.Id = id.Value;
        }

        return claim;
    }

    public void AttachApprovalRequest(Guid approvalRequestId)
    {
        ApprovalRequestId = approvalRequestId;
    }

    public Result Approve(DateTimeOffset utcNow)
    {
        if (Status != ExpenseClaimStatus.Pending)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidClaimTransition);
        }

        Status = ExpenseClaimStatus.Approved;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Reject(DateTimeOffset utcNow)
    {
        if (Status != ExpenseClaimStatus.Pending)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidClaimTransition);
        }

        Status = ExpenseClaimStatus.Rejected;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Cancel(DateTimeOffset utcNow)
    {
        if (Status != ExpenseClaimStatus.Pending)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidClaimTransition);
        }

        Status = ExpenseClaimStatus.Cancelled;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result MarkReimbursed(Guid actorEmployeeId, DateTimeOffset utcNow)
    {
        if (Status != ExpenseClaimStatus.Approved)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidClaimTransition);
        }

        Status = ExpenseClaimStatus.Reimbursed;
        ReimbursedByEmployeeId = actorEmployeeId;
        ReimbursedAt = utcNow;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
