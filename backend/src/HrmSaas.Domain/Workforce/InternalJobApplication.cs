using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Workforce;

public static class InternalApplicationStatus
{
    public const string Submitted = "SUBMITTED";
    public const string Shortlisted = "SHORTLISTED";
    public const string Interviewing = "INTERVIEWING";
    public const string Selected = "SELECTED";
    public const string Withdrawn = "WITHDRAWN";
    public const string Rejected = "REJECTED";
}

public sealed class InternalJobApplication : TenantCompanyEntity
{
    private InternalJobApplication()
    {
    }

    public Guid JobPostingId { get; private set; }
    public Guid ApplicantEmployeeId { get; private set; }
    public string? CoverNote { get; private set; }
    public string Status { get; private set; } = InternalApplicationStatus.Submitted;
    public DateTimeOffset AppliedAt { get; private set; }
    public DateTimeOffset? ReviewedAt { get; private set; }

    public static InternalJobApplication Create(
        Guid tenantId,
        Guid companyId,
        Guid jobPostingId,
        Guid applicantEmployeeId,
        string? coverNote,
        DateTimeOffset appliedAt,
        Guid? id = null)
    {
        var entity = new InternalJobApplication
        {
            TenantId = tenantId,
            CompanyId = companyId,
            JobPostingId = jobPostingId,
            ApplicantEmployeeId = applicantEmployeeId,
            CoverNote = string.IsNullOrWhiteSpace(coverNote) ? null : coverNote.Trim(),
            Status = InternalApplicationStatus.Submitted,
            AppliedAt = appliedAt
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void UpdateStatus(string status, DateTimeOffset utcNow)
    {
        Status = status.Trim().ToUpperInvariant();
        ReviewedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
