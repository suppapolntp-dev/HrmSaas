using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compensation;

public static class WelfareClaimStatus
{
    public const string Submitted = "SUBMITTED";
    public const string Approved = "APPROVED";
    public const string Rejected = "REJECTED";
    public const string Paid = "PAID";
}

public sealed class WelfareClaim : TenantCompanyEntity
{
    private WelfareClaim()
    {
    }

    public Guid EmployeeId { get; private set; }
    public Guid WelfarePolicyId { get; private set; }
    public DateOnly ClaimDate { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string? ReceiptUrl { get; private set; }
    public string Status { get; private set; } = WelfareClaimStatus.Submitted;
    public Guid? ApprovedByEmployeeId { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public DateTimeOffset? PaidAt { get; private set; }
    public string? RejectionReason { get; private set; }
    public uint RowVersion { get; private set; }

    public static WelfareClaim Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        Guid welfarePolicyId,
        DateOnly claimDate,
        decimal amount,
        string description,
        string? receiptUrl,
        Guid? id = null)
    {
        if (amount <= 0m)
        {
            throw new ArgumentException("Claim amount must be greater than zero.", nameof(amount));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description is required.", nameof(description));
        }

        var claim = new WelfareClaim
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            WelfarePolicyId = welfarePolicyId,
            ClaimDate = claimDate,
            Amount = amount,
            Description = description.Trim(),
            ReceiptUrl = string.IsNullOrWhiteSpace(receiptUrl) ? null : receiptUrl.Trim(),
            Status = WelfareClaimStatus.Submitted
        };

        if (id.HasValue)
        {
            claim.Id = id.Value;
        }

        return claim;
    }

    public Result Approve(Guid approverEmployeeId, DateTimeOffset utcNow)
    {
        if (Status != WelfareClaimStatus.Submitted)
        {
            return Result.Failure(DomainErrors.Compensation.InvalidWelfareClaimTransition);
        }

        Status = WelfareClaimStatus.Approved;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAt = utcNow;
        RejectionReason = null;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Reject(Guid approverEmployeeId, string? reason, DateTimeOffset utcNow)
    {
        if (Status != WelfareClaimStatus.Submitted)
        {
            return Result.Failure(DomainErrors.Compensation.InvalidWelfareClaimTransition);
        }

        Status = WelfareClaimStatus.Rejected;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAt = utcNow;
        RejectionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result MarkPaid(DateTimeOffset utcNow)
    {
        if (Status != WelfareClaimStatus.Approved)
        {
            return Result.Failure(DomainErrors.Compensation.InvalidWelfareClaimTransition);
        }

        Status = WelfareClaimStatus.Paid;
        PaidAt = utcNow;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
