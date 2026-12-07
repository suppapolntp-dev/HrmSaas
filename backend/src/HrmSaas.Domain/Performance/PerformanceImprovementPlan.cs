using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Performance;

public static class PipStatus
{
    public const string Active = "ACTIVE";
    public const string Extended = "EXTENDED";
    public const string CompletedSuccess = "COMPLETED_SUCCESS";
    public const string CompletedFailed = "COMPLETED_FAILED";
}

public sealed class PerformanceImprovementPlan : TenantCompanyEntity
{
    private PerformanceImprovementPlan()
    {
    }

    public Guid EmployeeId { get; private set; }
    public Guid ManagerEmployeeId { get; private set; }
    public Guid? CycleId { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string FocusAreas { get; private set; } = string.Empty;
    public string SuccessCriteria { get; private set; } = string.Empty;
    public string Status { get; private set; } = PipStatus.Active;
    public string? OutcomeNotes { get; private set; }
    public uint RowVersion { get; private set; }

    public static PerformanceImprovementPlan Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        Guid managerEmployeeId,
        Guid? cycleId,
        DateOnly startDate,
        DateOnly endDate,
        string focusAreas,
        string successCriteria,
        Guid? id = null)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("End date cannot be earlier than start date.");
        }

        if (string.IsNullOrWhiteSpace(focusAreas))
        {
            throw new ArgumentException("Focus areas are required.", nameof(focusAreas));
        }

        if (string.IsNullOrWhiteSpace(successCriteria))
        {
            throw new ArgumentException("Success criteria are required.", nameof(successCriteria));
        }

        var pip = new PerformanceImprovementPlan
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            ManagerEmployeeId = managerEmployeeId,
            CycleId = cycleId,
            StartDate = startDate,
            EndDate = endDate,
            FocusAreas = focusAreas.Trim(),
            SuccessCriteria = successCriteria.Trim(),
            Status = PipStatus.Active
        };

        if (id.HasValue)
        {
            pip.Id = id.Value;
        }

        return pip;
    }

    public Result Complete(bool isSuccess, string? outcomeNotes, DateTimeOffset utcNow)
    {
        if (Status != PipStatus.Active && Status != PipStatus.Extended)
        {
            return Result.Failure(DomainErrors.Performance.InvalidPipTransition);
        }

        Status = isSuccess ? PipStatus.CompletedSuccess : PipStatus.CompletedFailed;
        OutcomeNotes = string.IsNullOrWhiteSpace(outcomeNotes) ? null : outcomeNotes.Trim();
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
