using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Performance;

public static class Feedback360Relationship
{
    public const string Manager = "MANAGER";
    public const string Peer = "PEER";
    public const string DirectReport = "DIRECT_REPORT";
    public const string Self = "SELF";
}

public static class Feedback360Status
{
    public const string Pending = "PENDING";
    public const string Submitted = "SUBMITTED";
    public const string Expired = "EXPIRED";
}

public sealed class Feedback360Request : TenantCompanyEntity
{
    private Feedback360Request()
    {
    }

    public Guid CycleId { get; private set; }
    public Guid SubjectEmployeeId { get; private set; }
    public Guid ReviewerEmployeeId { get; private set; }
    public string Relationship { get; private set; } = Feedback360Relationship.Peer;
    public DateOnly DueDate { get; private set; }
    public string Status { get; private set; } = Feedback360Status.Pending;

    public static Feedback360Request Create(
        Guid tenantId,
        Guid companyId,
        Guid cycleId,
        Guid subjectEmployeeId,
        Guid reviewerEmployeeId,
        string relationship,
        DateOnly dueDate,
        Guid? id = null)
    {
        var request = new Feedback360Request
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CycleId = cycleId,
            SubjectEmployeeId = subjectEmployeeId,
            ReviewerEmployeeId = reviewerEmployeeId,
            Relationship = string.IsNullOrWhiteSpace(relationship)
                ? Feedback360Relationship.Peer
                : relationship.Trim().ToUpperInvariant(),
            DueDate = dueDate,
            Status = Feedback360Status.Pending
        };

        if (id.HasValue)
        {
            request.Id = id.Value;
        }

        return request;
    }

    public Result MarkSubmitted(DateTimeOffset utcNow)
    {
        if (Status != Feedback360Status.Pending)
        {
            return Result.Failure(DomainErrors.Performance.InvalidFeedbackTransition);
        }

        Status = Feedback360Status.Submitted;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
