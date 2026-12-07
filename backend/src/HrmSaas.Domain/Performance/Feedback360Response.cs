using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Performance;

public sealed class Feedback360Response : TenantCompanyEntity
{
    private Feedback360Response()
    {
    }

    public Guid RequestId { get; private set; }
    public string Strengths { get; private set; } = string.Empty;
    public string AreasForImprovement { get; private set; } = string.Empty;
    public int CollaborationRating { get; private set; }
    public int ExecutionRating { get; private set; }
    public int LeadershipRating { get; private set; }
    public DateTimeOffset SubmittedAtUtc { get; private set; }

    public static Feedback360Response Create(
        Guid tenantId,
        Guid companyId,
        Guid requestId,
        string strengths,
        string areasForImprovement,
        int collaborationRating,
        int executionRating,
        int leadershipRating,
        DateTimeOffset submittedAtUtc,
        Guid? id = null)
    {
        if (collaborationRating is < 1 or > 5 ||
            executionRating is < 1 or > 5 ||
            leadershipRating is < 1 or > 5)
        {
            throw new ArgumentException("Ratings must be between 1 and 5.");
        }

        var response = new Feedback360Response
        {
            TenantId = tenantId,
            CompanyId = companyId,
            RequestId = requestId,
            Strengths = string.IsNullOrWhiteSpace(strengths) ? string.Empty : strengths.Trim(),
            AreasForImprovement = string.IsNullOrWhiteSpace(areasForImprovement) ? string.Empty : areasForImprovement.Trim(),
            CollaborationRating = collaborationRating,
            ExecutionRating = executionRating,
            LeadershipRating = leadershipRating,
            SubmittedAtUtc = submittedAtUtc
        };

        if (id.HasValue)
        {
            response.Id = id.Value;
        }

        return response;
    }
}
