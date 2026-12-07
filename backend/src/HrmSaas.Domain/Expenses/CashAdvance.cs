using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Expenses;

public static class CashAdvanceStatus
{
    public const string Pending = "PENDING";
    public const string Approved = "APPROVED";
    public const string Disbursed = "DISBURSED";
    public const string Settled = "SETTLED";
    public const string Rejected = "REJECTED";
}

public sealed class CashAdvance : TenantCompanyEntity
{
    private CashAdvance()
    {
    }

    public Guid EmployeeId { get; private set; }
    public string AdvanceNumber { get; private set; } = string.Empty;
    public string Purpose { get; private set; } = string.Empty;
    public decimal RequestedAmount { get; private set; }
    public string Currency { get; private set; } = "THB";
    public DateOnly NeededByDate { get; private set; }
    public string Status { get; private set; } = CashAdvanceStatus.Pending;
    public Guid? ApprovedByEmployeeId { get; private set; }
    public DateTimeOffset? ApprovedAtUtc { get; private set; }
    public DateTimeOffset? DisbursedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }
    public uint RowVersion { get; private set; }

    public static CashAdvance Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        string advanceNumber,
        string purpose,
        decimal requestedAmount,
        string currency,
        DateOnly neededByDate,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(advanceNumber))
        {
            throw new ArgumentException("Advance number is required.", nameof(advanceNumber));
        }

        if (string.IsNullOrWhiteSpace(purpose))
        {
            throw new ArgumentException("Purpose is required.", nameof(purpose));
        }

        if (requestedAmount <= 0m)
        {
            throw new ArgumentException("Requested amount must be greater than zero.", nameof(requestedAmount));
        }

        var advance = new CashAdvance
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            AdvanceNumber = advanceNumber.Trim().ToUpperInvariant(),
            Purpose = purpose.Trim(),
            RequestedAmount = requestedAmount,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            NeededByDate = neededByDate,
            Status = CashAdvanceStatus.Pending
        };

        if (id.HasValue)
        {
            advance.Id = id.Value;
        }

        return advance;
    }

    public Result Approve(Guid approverEmployeeId, DateTimeOffset utcNow)
    {
        if (Status != CashAdvanceStatus.Pending)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidAdvanceTransition);
        }

        Status = CashAdvanceStatus.Approved;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAtUtc = utcNow;
        RejectionReason = null;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Reject(Guid approverEmployeeId, string? reason, DateTimeOffset utcNow)
    {
        if (Status != CashAdvanceStatus.Pending)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidAdvanceTransition);
        }

        Status = CashAdvanceStatus.Rejected;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAtUtc = utcNow;
        RejectionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Disburse(DateTimeOffset utcNow)
    {
        if (Status != CashAdvanceStatus.Approved)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidAdvanceTransition);
        }

        Status = CashAdvanceStatus.Disbursed;
        DisbursedAtUtc = utcNow;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result MarkSettled(DateTimeOffset utcNow)
    {
        if (Status != CashAdvanceStatus.Disbursed)
        {
            return Result.Failure(DomainErrors.Expenses.InvalidAdvanceTransition);
        }

        Status = CashAdvanceStatus.Settled;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
