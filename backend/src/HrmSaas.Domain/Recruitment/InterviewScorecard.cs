using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Recruitment;

public static class InterviewRecommendation
{
    public const string StrongHire = "STRONG_HIRE";
    public const string Hire = "HIRE";
    public const string NoHire = "NO_HIRE";
    public const string StrongNoHire = "STRONG_NO_HIRE";
}

public sealed class InterviewScorecard : TenantCompanyEntity
{
    private InterviewScorecard()
    {
    }

    public Guid InterviewScheduleId { get; private set; }
    public Guid InterviewerEmployeeId { get; private set; }
    public int TechnicalScore { get; private set; }
    public int CommunicationScore { get; private set; }
    public int CultureFitScore { get; private set; }
    public string OverallRecommendation { get; private set; } = InterviewRecommendation.Hire;
    public string Comments { get; private set; } = string.Empty;
    public DateTimeOffset SubmittedAtUtc { get; private set; }

    public static InterviewScorecard Create(
        Guid tenantId,
        Guid companyId,
        Guid interviewScheduleId,
        Guid interviewerEmployeeId,
        int technicalScore,
        int communicationScore,
        int cultureFitScore,
        string overallRecommendation,
        string comments,
        DateTimeOffset submittedAtUtc,
        Guid? id = null)
    {
        if (technicalScore is < 1 or > 5 ||
            communicationScore is < 1 or > 5 ||
            cultureFitScore is < 1 or > 5)
        {
            throw new ArgumentException("Scores must be between 1 and 5.");
        }

        var scorecard = new InterviewScorecard
        {
            TenantId = tenantId,
            CompanyId = companyId,
            InterviewScheduleId = interviewScheduleId,
            InterviewerEmployeeId = interviewerEmployeeId,
            TechnicalScore = technicalScore,
            CommunicationScore = communicationScore,
            CultureFitScore = cultureFitScore,
            OverallRecommendation = string.IsNullOrWhiteSpace(overallRecommendation)
                ? InterviewRecommendation.Hire
                : overallRecommendation.Trim().ToUpperInvariant(),
            Comments = string.IsNullOrWhiteSpace(comments) ? string.Empty : comments.Trim(),
            SubmittedAtUtc = submittedAtUtc
        };

        if (id.HasValue)
        {
            scorecard.Id = id.Value;
        }

        return scorecard;
    }
}
