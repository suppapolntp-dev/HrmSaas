using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Performance;

public static class ReviewType
{
    public const string Self = "SELF";
    public const string Manager = "MANAGER";
    public const string Peer360 = "PEER_360";
}

public static class PerformanceReviewStatus
{
    public const string Pending = "PENDING";
    public const string Submitted = "SUBMITTED";
    public const string Acknowledged = "ACKNOWLEDGED";
}

public sealed class PerformanceReview : TenantCompanyEntity
{
    private PerformanceReview()
    {
    }

    public Guid CycleId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public Guid ReviewerEmployeeId { get; private set; }
    public string ReviewType { get; private set; } = Performance.ReviewType.Manager;
    public decimal? OverallScore { get; private set; }
    public string? Strengths { get; private set; }
    public string? Improvements { get; private set; }
    public string Status { get; private set; } = PerformanceReviewStatus.Pending;
    public DateTimeOffset? SubmittedAt { get; private set; }
    public DateTimeOffset? AcknowledgedAt { get; private set; }
    public uint RowVersion { get; private set; }

    public static PerformanceReview Create(
        Guid tenantId,
        Guid companyId,
        Guid cycleId,
        Guid employeeId,
        Guid reviewerEmployeeId,
        string reviewType,
        Guid? id = null)
    {
        var review = new PerformanceReview
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CycleId = cycleId,
            EmployeeId = employeeId,
            ReviewerEmployeeId = reviewerEmployeeId,
            ReviewType = string.IsNullOrWhiteSpace(reviewType)
                ? Performance.ReviewType.Manager
                : reviewType.Trim().ToUpperInvariant(),
            Status = PerformanceReviewStatus.Pending
        };

        if (id.HasValue)
        {
            review.Id = id.Value;
        }

        return review;
    }

    public Result Submit(decimal overallScore, string? strengths, string? improvements, DateTimeOffset utcNow)
    {
        if (Status != PerformanceReviewStatus.Pending)
        {
            return Result.Failure(DomainErrors.Performance.InvalidReviewTransition);
        }

        if (overallScore < 1m || overallScore > 5m)
        {
            return Result.Failure(DomainErrors.Performance.InvalidReviewTransition);
        }

        OverallScore = overallScore;
        Strengths = string.IsNullOrWhiteSpace(strengths) ? null : strengths.Trim();
        Improvements = string.IsNullOrWhiteSpace(improvements) ? null : improvements.Trim();
        Status = PerformanceReviewStatus.Submitted;
        SubmittedAt = utcNow;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Acknowledge(DateTimeOffset utcNow)
    {
        if (Status != PerformanceReviewStatus.Submitted)
        {
            return Result.Failure(DomainErrors.Performance.InvalidReviewTransition);
        }

        Status = PerformanceReviewStatus.Acknowledged;
        AcknowledgedAt = utcNow;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
