using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Engagement;

public static class PulseSurveyType
{
    public const string Enps = "ENPS";
    public const string Pulse = "PULSE";
    public const string Onboarding = "ONBOARDING";
    public const string Exit = "EXIT";
}

public static class PulseSurveyStatus
{
    public const string Draft = "DRAFT";
    public const string Active = "ACTIVE";
    public const string Closed = "CLOSED";
}

public sealed class PulseSurvey : TenantCompanyEntity
{
    private PulseSurvey()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string QuestionPrompt { get; private set; } = string.Empty;
    public string SurveyType { get; private set; } = PulseSurveyType.Enps;
    public bool IsAnonymous { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string Status { get; private set; } = PulseSurveyStatus.Draft;

    public static PulseSurvey Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string title,
        string description,
        string questionPrompt,
        string surveyType,
        bool isAnonymous,
        DateOnly startDate,
        DateOnly endDate,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code is required.", nameof(code));
        }

        if (endDate < startDate)
        {
            throw new ArgumentException("EndDate cannot be earlier than StartDate.");
        }

        var entity = new PulseSurvey
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            Description = description.Trim(),
            QuestionPrompt = questionPrompt.Trim(),
            SurveyType = surveyType.Trim().ToUpperInvariant(),
            IsAnonymous = isAnonymous,
            StartDate = startDate,
            EndDate = endDate,
            Status = PulseSurveyStatus.Draft
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Activate(DateTimeOffset utcNow)
    {
        Status = PulseSurveyStatus.Active;
        UpdatedAt = utcNow;
    }

    public void Close(DateTimeOffset utcNow)
    {
        Status = PulseSurveyStatus.Closed;
        UpdatedAt = utcNow;
    }
}
