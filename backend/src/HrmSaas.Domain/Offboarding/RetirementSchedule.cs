using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Offboarding;

public static class RetirementScheduleStatus
{
    public const string Upcoming = "UPCOMING";
    public const string Notified = "NOTIFIED";
    public const string InTransition = "IN_TRANSITION";
    public const string Retired = "RETIRED";
}

public sealed class RetirementSchedule : TenantCompanyEntity
{
    private RetirementSchedule()
    {
    }

    public Guid EmployeeId { get; private set; }
    public Guid RetirementPolicyId { get; private set; }
    public DateOnly ScheduledRetirementDate { get; private set; }
    public decimal EstimatedSeveranceAmount { get; private set; }
    public decimal PvdBalanceSnapshot { get; private set; }
    public Guid? SuccessorEmployeeId { get; private set; }
    public string Status { get; private set; } = RetirementScheduleStatus.Upcoming;
    public DateTimeOffset? NotifiedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public static RetirementSchedule Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        Guid retirementPolicyId,
        DateOnly scheduledRetirementDate,
        decimal estimatedSeveranceAmount,
        decimal pvdBalanceSnapshot,
        Guid? successorEmployeeId = null,
        Guid? id = null)
    {
        if (estimatedSeveranceAmount < 0m || pvdBalanceSnapshot < 0m)
        {
            throw new ArgumentException("Severance and PVD amounts cannot be negative.");
        }

        var entity = new RetirementSchedule
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            RetirementPolicyId = retirementPolicyId,
            ScheduledRetirementDate = scheduledRetirementDate,
            EstimatedSeveranceAmount = estimatedSeveranceAmount,
            PvdBalanceSnapshot = pvdBalanceSnapshot,
            SuccessorEmployeeId = successorEmployeeId,
            Status = RetirementScheduleStatus.Upcoming
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void MarkNotified(DateTimeOffset utcNow)
    {
        Status = RetirementScheduleStatus.Notified;
        NotifiedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public void StartTransition(Guid? successorEmployeeId, DateTimeOffset utcNow)
    {
        Status = RetirementScheduleStatus.InTransition;
        SuccessorEmployeeId = successorEmployeeId ?? SuccessorEmployeeId;
        UpdatedAt = utcNow;
    }

    public void MarkRetired(DateTimeOffset utcNow)
    {
        Status = RetirementScheduleStatus.Retired;
        CompletedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
