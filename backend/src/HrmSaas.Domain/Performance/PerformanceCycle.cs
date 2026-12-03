using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Performance;

public static class PerformanceCycleStatus
{
    public const string Draft = "DRAFT";
    public const string Open = "OPEN";
    public const string Calibration = "CALIBRATION";
    public const string Closed = "CLOSED";
}

public sealed class PerformanceCycle : TenantCompanyEntity
{
    private PerformanceCycle()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public DateOnly PeriodStart { get; private set; }
    public DateOnly PeriodEnd { get; private set; }
    public DateOnly SelfReviewDueDate { get; private set; }
    public DateOnly ManagerReviewDueDate { get; private set; }
    public string Status { get; private set; } = PerformanceCycleStatus.Draft;

    public static PerformanceCycle Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        DateOnly periodStart,
        DateOnly periodEnd,
        DateOnly selfReviewDueDate,
        DateOnly managerReviewDueDate,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Cycle code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Cycle name is required.", nameof(name));
        }

        if (periodStart > periodEnd)
        {
            throw new ArgumentException("Period start date cannot be after end date.", nameof(periodStart));
        }

        var cycle = new PerformanceCycle
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            PeriodStart = periodStart,
            PeriodEnd = periodEnd,
            SelfReviewDueDate = selfReviewDueDate,
            ManagerReviewDueDate = managerReviewDueDate,
            Status = PerformanceCycleStatus.Draft
        };

        if (id.HasValue)
        {
            cycle.Id = id.Value;
        }

        return cycle;
    }

    public Result ChangeStatus(string nextStatus, DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(nextStatus))
        {
            return Result.Failure(DomainErrors.Performance.InvalidCycleTransition);
        }

        string normalized = nextStatus.Trim().ToUpperInvariant();
        if (normalized != PerformanceCycleStatus.Draft &&
            normalized != PerformanceCycleStatus.Open &&
            normalized != PerformanceCycleStatus.Calibration &&
            normalized != PerformanceCycleStatus.Closed)
        {
            return Result.Failure(DomainErrors.Performance.InvalidCycleTransition);
        }

        if (Status == PerformanceCycleStatus.Closed && normalized != PerformanceCycleStatus.Closed)
        {
            return Result.Failure(DomainErrors.Performance.InvalidCycleTransition);
        }

        Status = normalized;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
