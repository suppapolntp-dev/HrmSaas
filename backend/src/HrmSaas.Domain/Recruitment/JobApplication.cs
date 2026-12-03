using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Recruitment;

public static class ApplicationStage
{
    public const string Applied = "APPLIED";
    public const string Screening = "SCREENING";
    public const string Interview = "INTERVIEW";
    public const string Offered = "OFFERED";
    public const string Hired = "HIRED";
    public const string Rejected = "REJECTED";
}

public sealed class JobApplication : TenantCompanyEntity
{
    private JobApplication()
    {
    }

    public Guid JobPostingId { get; private set; }
    public string CandidateFullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string? ResumeUrl { get; private set; }
    public decimal? ExpectedSalary { get; private set; }
    public string Stage { get; private set; } = ApplicationStage.Applied;
    public DateTimeOffset? InterviewAt { get; private set; }
    public Guid? InterviewerEmployeeId { get; private set; }
    public decimal? EvaluationScore { get; private set; }
    public string? EvaluationNotes { get; private set; }
    public DateTimeOffset AppliedAt { get; private set; }
    public Guid? HiredEmployeeId { get; private set; }
    public uint RowVersion { get; private set; }

    public static JobApplication Create(
        Guid tenantId,
        Guid companyId,
        Guid jobPostingId,
        string candidateFullName,
        string email,
        string phone,
        string? resumeUrl,
        decimal? expectedSalary,
        DateTimeOffset appliedAt,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(candidateFullName))
        {
            throw new ArgumentException("Candidate full name is required.", nameof(candidateFullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Candidate email is required.", nameof(email));
        }

        var application = new JobApplication
        {
            TenantId = tenantId,
            CompanyId = companyId,
            JobPostingId = jobPostingId,
            CandidateFullName = candidateFullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Phone = phone?.Trim() ?? string.Empty,
            ResumeUrl = string.IsNullOrWhiteSpace(resumeUrl) ? null : resumeUrl.Trim(),
            ExpectedSalary = expectedSalary,
            Stage = ApplicationStage.Applied,
            AppliedAt = appliedAt
        };

        if (id.HasValue)
        {
            application.Id = id.Value;
        }

        return application;
    }

    public Result UpdateStage(
        string nextStage,
        DateTimeOffset? interviewAt,
        Guid? interviewerEmployeeId,
        decimal? evaluationScore,
        string? evaluationNotes,
        Guid? hiredEmployeeId,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(nextStage))
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidStageTransition);
        }

        string normalized = nextStage.Trim().ToUpperInvariant();

        if (Stage == ApplicationStage.Hired && normalized != ApplicationStage.Hired)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidStageTransition);
        }

        Stage = normalized;
        InterviewAt = interviewAt;
        InterviewerEmployeeId = interviewerEmployeeId;
        EvaluationScore = evaluationScore;
        EvaluationNotes = string.IsNullOrWhiteSpace(evaluationNotes) ? null : evaluationNotes.Trim();
        if (hiredEmployeeId.HasValue)
        {
            HiredEmployeeId = hiredEmployeeId;
        }

        UpdatedAt = utcNow;
        return Result.Success();
    }
}
