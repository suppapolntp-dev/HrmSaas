using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Performance;

public static class GoalFrameworkType
{
    public const string Kpi = "KPI";
    public const string Okr = "OKR";
}

public static class GoalStatus
{
    public const string OnTrack = "ON_TRACK";
    public const string AtRisk = "AT_RISK";
    public const string Completed = "COMPLETED";
    public const string Cancelled = "CANCELLED";
}

public sealed class EmployeeGoal : TenantCompanyEntity
{
    private EmployeeGoal()
    {
    }

    public Guid CycleId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public string FrameworkType { get; private set; } = GoalFrameworkType.Kpi;
    public string Title { get; private set; } = string.Empty;
    public string MetricUnit { get; private set; } = "%";
    public decimal TargetValue { get; private set; }
    public decimal CurrentValue { get; private set; }
    public decimal WeightPercent { get; private set; }
    public string Status { get; private set; } = GoalStatus.OnTrack;
    public DateOnly DueDate { get; private set; }

    public decimal AchievementPercent
    {
        get
        {
            if (TargetValue <= 0m)
            {
                return 0m;
            }

            decimal raw = Math.Round((CurrentValue / TargetValue) * 100m, 2);
            return Math.Min(100m, Math.Max(0m, raw));
        }
    }

    public static EmployeeGoal Create(
        Guid tenantId,
        Guid companyId,
        Guid cycleId,
        Guid employeeId,
        string frameworkType,
        string title,
        string metricUnit,
        decimal targetValue,
        decimal currentValue,
        decimal weightPercent,
        DateOnly dueDate,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Goal title is required.", nameof(title));
        }

        if (targetValue <= 0m)
        {
            throw new ArgumentException("Target value must be greater than zero.", nameof(targetValue));
        }

        if (weightPercent <= 0m || weightPercent > 100m)
        {
            throw new ArgumentException("Weight percent must be between 0 and 100.", nameof(weightPercent));
        }

        var goal = new EmployeeGoal
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CycleId = cycleId,
            EmployeeId = employeeId,
            FrameworkType = string.IsNullOrWhiteSpace(frameworkType)
                ? GoalFrameworkType.Kpi
                : frameworkType.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            MetricUnit = string.IsNullOrWhiteSpace(metricUnit) ? "%" : metricUnit.Trim(),
            TargetValue = targetValue,
            CurrentValue = Math.Max(0m, currentValue),
            WeightPercent = weightPercent,
            Status = currentValue >= targetValue ? GoalStatus.Completed : GoalStatus.OnTrack,
            DueDate = dueDate
        };

        if (id.HasValue)
        {
            goal.Id = id.Value;
        }

        return goal;
    }

    public Result UpdateProgress(decimal currentValue, string status, DateTimeOffset utcNow)
    {
        if (Status == GoalStatus.Cancelled)
        {
            return Result.Failure(DomainErrors.Performance.InvalidGoalUpdate);
        }

        if (currentValue < 0m)
        {
            return Result.Failure(DomainErrors.Performance.InvalidGoalUpdate);
        }

        string normalizedStatus = string.IsNullOrWhiteSpace(status)
            ? GoalStatus.OnTrack
            : status.Trim().ToUpperInvariant();

        CurrentValue = currentValue;
        Status = normalizedStatus;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
