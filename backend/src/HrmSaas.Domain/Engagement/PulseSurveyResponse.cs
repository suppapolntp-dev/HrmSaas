using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Engagement;

public sealed class PulseSurveyResponse : TenantCompanyEntity
{
    private PulseSurveyResponse()
    {
    }

    public Guid PulseSurveyId { get; private set; }
    public Guid? EmployeeId { get; private set; }
    public int Score { get; private set; }
    public string? Comment { get; private set; }
    public DateTimeOffset SubmittedAt { get; private set; }

    public static PulseSurveyResponse Create(
        Guid tenantId,
        Guid companyId,
        Guid pulseSurveyId,
        Guid? employeeId,
        int score,
        string? comment,
        DateTimeOffset submittedAt,
        Guid? id = null)
    {
        if (score < 0 || score > 10)
        {
            throw new ArgumentException("Score must be between 0 and 10.", nameof(score));
        }

        var entity = new PulseSurveyResponse
        {
            TenantId = tenantId,
            CompanyId = companyId,
            PulseSurveyId = pulseSurveyId,
            EmployeeId = employeeId,
            Score = score,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
            SubmittedAt = submittedAt
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
