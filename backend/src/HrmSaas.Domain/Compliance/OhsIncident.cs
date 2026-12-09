using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compliance;

public static class OhsSeverity
{
    public const string NearMiss = "NEAR_MISS";
    public const string Minor = "MINOR";
    public const string MedicalTreatment = "MEDICAL_TREATMENT";
    public const string LostTime = "LOST_TIME";
    public const string Fatality = "FATALITY";
}

public static class OhsIncidentStatus
{
    public const string Reported = "REPORTED";
    public const string Investigating = "INVESTIGATING";
    public const string ActionPlanned = "ACTION_PLANNED";
    public const string Closed = "CLOSED";
}

public sealed class OhsIncident : TenantCompanyEntity
{
    private OhsIncident()
    {
    }

    public string IncidentNumber { get; private set; } = string.Empty;
    public Guid? AffectedEmployeeId { get; private set; }
    public Guid? BranchId { get; private set; }
    public DateTimeOffset IncidentDateTime { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string Severity { get; private set; } = OhsSeverity.Minor;
    public string Description { get; private set; } = string.Empty;
    public string? RootCause { get; private set; }
    public string? CorrectiveAction { get; private set; }
    public int WorkDaysLost { get; private set; }
    public bool CompensationFundClaimed { get; private set; }
    public string Status { get; private set; } = OhsIncidentStatus.Reported;

    public static OhsIncident Create(
        Guid tenantId,
        Guid companyId,
        string incidentNumber,
        Guid? affectedEmployeeId,
        Guid? branchId,
        DateTimeOffset incidentDateTime,
        string location,
        string severity,
        string description,
        int workDaysLost = 0,
        bool compensationFundClaimed = false,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(incidentNumber))
        {
            throw new ArgumentException("Incident number is required.", nameof(incidentNumber));
        }

        if (workDaysLost < 0)
        {
            throw new ArgumentException("Work days lost cannot be negative.", nameof(workDaysLost));
        }

        var entity = new OhsIncident
        {
            TenantId = tenantId,
            CompanyId = companyId,
            IncidentNumber = incidentNumber.Trim().ToUpperInvariant(),
            AffectedEmployeeId = affectedEmployeeId,
            BranchId = branchId,
            IncidentDateTime = incidentDateTime,
            Location = location.Trim(),
            Severity = severity.Trim().ToUpperInvariant(),
            Description = description.Trim(),
            WorkDaysLost = workDaysLost,
            CompensationFundClaimed = compensationFundClaimed,
            Status = OhsIncidentStatus.Reported
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void UpdateInvestigation(string? rootCause, string? correctiveAction, string status, DateTimeOffset utcNow)
    {
        RootCause = string.IsNullOrWhiteSpace(rootCause) ? RootCause : rootCause.Trim();
        CorrectiveAction = string.IsNullOrWhiteSpace(correctiveAction) ? CorrectiveAction : correctiveAction.Trim();
        Status = status.Trim().ToUpperInvariant();
        UpdatedAt = utcNow;
    }
}
