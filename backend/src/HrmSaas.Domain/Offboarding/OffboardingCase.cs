using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Offboarding;

public static class OffboardingType
{
    public const string Resignation = "RESIGNATION";
    public const string Retirement = "RETIREMENT";
    public const string Termination = "TERMINATION";
    public const string ContractEnd = "CONTRACT_END";
}

public static class OffboardingCaseStatus
{
    public const string Initiated = "INITIATED";
    public const string ClearanceInProgress = "CLEARANCE_IN_PROGRESS";
    public const string ReadyForSettlement = "READY_FOR_SETTLEMENT";
    public const string Completed = "COMPLETED";
    public const string Cancelled = "CANCELLED";
}

public sealed class OffboardingCase : TenantCompanyEntity
{
    private OffboardingCase()
    {
    }

    public string CaseNumber { get; private set; } = string.Empty;
    public Guid EmployeeId { get; private set; }
    public string OffboardingType { get; private set; } = Offboarding.OffboardingType.Resignation;
    public DateOnly NoticeDate { get; private set; }
    public DateOnly LastWorkingDate { get; private set; }
    public DateOnly EffectiveDate { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public string Status { get; private set; } = OffboardingCaseStatus.Initiated;
    public string? ExitInterviewNotes { get; private set; }
    public decimal? FinalSettlementAmount { get; private set; }
    public DateTimeOffset? AccessRevokedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public uint RowVersion { get; private set; }

    public static OffboardingCase Create(
        Guid tenantId,
        Guid companyId,
        string caseNumber,
        Guid employeeId,
        string offboardingType,
        DateOnly noticeDate,
        DateOnly lastWorkingDate,
        DateOnly effectiveDate,
        string reason,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(caseNumber))
        {
            throw new ArgumentException("Case number is required.", nameof(caseNumber));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Reason is required.", nameof(reason));
        }

        if (lastWorkingDate < noticeDate)
        {
            throw new ArgumentException("Last working date cannot be earlier than notice date.");
        }

        var entity = new OffboardingCase
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CaseNumber = caseNumber.Trim().ToUpperInvariant(),
            EmployeeId = employeeId,
            OffboardingType = offboardingType.Trim().ToUpperInvariant(),
            NoticeDate = noticeDate,
            LastWorkingDate = lastWorkingDate,
            EffectiveDate = effectiveDate,
            Reason = reason.Trim(),
            Status = OffboardingCaseStatus.Initiated
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public Result StartClearance(DateTimeOffset utcNow)
    {
        if (Status != OffboardingCaseStatus.Initiated)
        {
            return Result.Failure(DomainErrors.Offboarding.InvalidCaseTransition);
        }

        Status = OffboardingCaseStatus.ClearanceInProgress;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result MarkReadyForSettlement(string? exitInterviewNotes, DateTimeOffset utcNow)
    {
        if (Status != OffboardingCaseStatus.ClearanceInProgress && Status != OffboardingCaseStatus.Initiated)
        {
            return Result.Failure(DomainErrors.Offboarding.InvalidCaseTransition);
        }

        Status = OffboardingCaseStatus.ReadyForSettlement;
        ExitInterviewNotes = string.IsNullOrWhiteSpace(exitInterviewNotes) ? ExitInterviewNotes : exitInterviewNotes.Trim();
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Complete(decimal? finalSettlementAmount, DateTimeOffset utcNow)
    {
        if (Status != OffboardingCaseStatus.ReadyForSettlement && Status != OffboardingCaseStatus.ClearanceInProgress)
        {
            return Result.Failure(DomainErrors.Offboarding.InvalidCaseTransition);
        }

        Status = OffboardingCaseStatus.Completed;
        FinalSettlementAmount = finalSettlementAmount;
        CompletedAt = utcNow;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public void MarkAccessRevoked(DateTimeOffset utcNow)
    {
        AccessRevokedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public Result Cancel(DateTimeOffset utcNow)
    {
        if (Status == OffboardingCaseStatus.Completed || Status == OffboardingCaseStatus.Cancelled)
        {
            return Result.Failure(DomainErrors.Offboarding.InvalidCaseTransition);
        }

        Status = OffboardingCaseStatus.Cancelled;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
