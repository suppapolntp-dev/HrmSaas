using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.LaborRelations;

public static class DisciplinaryCategory
{
    public const string Attendance = "ATTENDANCE";
    public const string Conduct = "CONDUCT";
    public const string PolicyViolation = "POLICY_VIOLATION";
    public const string Performance = "PERFORMANCE";
    public const string Safety = "SAFETY";
    public const string Other = "OTHER";
}

public static class DisciplinarySeverity
{
    public const string Low = "LOW";
    public const string Medium = "MEDIUM";
    public const string High = "HIGH";
    public const string Critical = "CRITICAL";
}

public static class DisciplinaryCaseStatus
{
    public const string Open = "OPEN";
    public const string UnderInvestigation = "UNDER_INVESTIGATION";
    public const string ActionTaken = "ACTION_TAKEN";
    public const string Closed = "CLOSED";
    public const string Dismissed = "DISMISSED";
}

public sealed class DisciplinaryCase : TenantCompanyEntity
{
    private DisciplinaryCase()
    {
    }

    public string CaseNumber { get; private set; } = string.Empty;
    public Guid EmployeeId { get; private set; }
    public Guid? ReportedByEmployeeId { get; private set; }
    public string Category { get; private set; } = DisciplinaryCategory.Conduct;
    public string Severity { get; private set; } = DisciplinarySeverity.Medium;
    public DateOnly IncidentDate { get; private set; }
    public string Summary { get; private set; } = string.Empty;
    public string Details { get; private set; } = string.Empty;
    public string Status { get; private set; } = DisciplinaryCaseStatus.Open;
    public string? ResolutionNotes { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }

    public static DisciplinaryCase Create(
        Guid tenantId,
        Guid companyId,
        string caseNumber,
        Guid employeeId,
        Guid? reportedByEmployeeId,
        string category,
        string severity,
        DateOnly incidentDate,
        string summary,
        string details,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(caseNumber))
        {
            throw new ArgumentException("Case number is required.", nameof(caseNumber));
        }

        if (string.IsNullOrWhiteSpace(summary))
        {
            throw new ArgumentException("Summary is required.", nameof(summary));
        }

        var entity = new DisciplinaryCase
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CaseNumber = caseNumber.Trim().ToUpperInvariant(),
            EmployeeId = employeeId,
            ReportedByEmployeeId = reportedByEmployeeId,
            Category = category.Trim().ToUpperInvariant(),
            Severity = severity.Trim().ToUpperInvariant(),
            IncidentDate = incidentDate,
            Summary = summary.Trim(),
            Details = string.IsNullOrWhiteSpace(details) ? summary.Trim() : details.Trim(),
            Status = DisciplinaryCaseStatus.Open
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void StartInvestigation(DateTimeOffset utcNow)
    {
        Status = DisciplinaryCaseStatus.UnderInvestigation;
        UpdatedAt = utcNow;
    }

    public void RecordAction(string? notes, DateTimeOffset utcNow)
    {
        Status = DisciplinaryCaseStatus.ActionTaken;
        ResolutionNotes = string.IsNullOrWhiteSpace(notes) ? ResolutionNotes : notes.Trim();
        UpdatedAt = utcNow;
    }

    public void Close(string resolutionNotes, DateTimeOffset utcNow)
    {
        Status = DisciplinaryCaseStatus.Closed;
        ResolutionNotes = resolutionNotes.Trim();
        ClosedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public void Dismiss(string reason, DateTimeOffset utcNow)
    {
        Status = DisciplinaryCaseStatus.Dismissed;
        ResolutionNotes = reason.Trim();
        ClosedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
