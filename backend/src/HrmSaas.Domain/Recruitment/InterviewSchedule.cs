using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Recruitment;

public static class InterviewType
{
    public const string PhoneScreen = "PHONE_SCREEN";
    public const string Technical = "TECHNICAL";
    public const string Cultural = "CULTURAL";
    public const string Final = "FINAL";
}

public static class InterviewStatus
{
    public const string Scheduled = "SCHEDULED";
    public const string Completed = "COMPLETED";
    public const string Cancelled = "CANCELLED";
    public const string NoShow = "NO_SHOW";
}

public sealed class InterviewSchedule : TenantCompanyEntity
{
    private InterviewSchedule()
    {
    }

    public Guid JobApplicationId { get; private set; }
    public int RoundNumber { get; private set; }
    public string Type { get; private set; } = InterviewType.Technical;
    public DateTimeOffset ScheduledAtUtc { get; private set; }
    public int DurationMinutes { get; private set; }
    public string LocationOrLink { get; private set; } = string.Empty;
    public string InterviewerEmployeeIdsJson { get; private set; } = "[]";
    public string Status { get; private set; } = InterviewStatus.Scheduled;
    public string? Notes { get; private set; }

    public static InterviewSchedule Create(
        Guid tenantId,
        Guid companyId,
        Guid jobApplicationId,
        int roundNumber,
        string interviewType,
        DateTimeOffset scheduledAtUtc,
        int durationMinutes,
        string locationOrLink,
        string interviewerEmployeeIdsJson,
        string? notes,
        Guid? id = null)
    {
        if (roundNumber <= 0)
        {
            throw new ArgumentException("Round number must be greater than zero.", nameof(roundNumber));
        }

        if (durationMinutes <= 0)
        {
            throw new ArgumentException("Duration must be greater than zero.", nameof(durationMinutes));
        }

        var schedule = new InterviewSchedule
        {
            TenantId = tenantId,
            CompanyId = companyId,
            JobApplicationId = jobApplicationId,
            RoundNumber = roundNumber,
            Type = string.IsNullOrWhiteSpace(interviewType)
                ? InterviewType.Technical
                : interviewType.Trim().ToUpperInvariant(),
            ScheduledAtUtc = scheduledAtUtc,
            DurationMinutes = durationMinutes,
            LocationOrLink = string.IsNullOrWhiteSpace(locationOrLink) ? "Online Meeting" : locationOrLink.Trim(),
            InterviewerEmployeeIdsJson = string.IsNullOrWhiteSpace(interviewerEmployeeIdsJson)
                ? "[]"
                : interviewerEmployeeIdsJson.Trim(),
            Status = InterviewStatus.Scheduled,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            schedule.Id = id.Value;
        }

        return schedule;
    }

    public void MarkCompleted(DateTimeOffset utcNow)
    {
        Status = InterviewStatus.Completed;
        UpdatedAt = utcNow;
    }
}
