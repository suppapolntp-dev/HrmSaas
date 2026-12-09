using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.LaborRelations;

public static class GrievanceCategory
{
    public const string Harassment = "HARASSMENT";
    public const string Ethics = "ETHICS";
    public const string Safety = "SAFETY";
    public const string Compensation = "COMPENSATION";
    public const string Management = "MANAGEMENT";
    public const string Other = "OTHER";
}

public static class GrievanceStatus
{
    public const string Submitted = "SUBMITTED";
    public const string Reviewing = "REVIEWING";
    public const string Investigating = "INVESTIGATING";
    public const string Resolved = "RESOLVED";
    public const string Closed = "CLOSED";
}

public sealed class GrievanceReport : TenantCompanyEntity
{
    private GrievanceReport()
    {
    }

    public string TicketNumber { get; private set; } = string.Empty;
    public Guid? ReporterEmployeeId { get; private set; }
    public bool IsAnonymous { get; private set; }
    public string Category { get; private set; } = GrievanceCategory.Other;
    public string Subject { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Guid? AssignedHrEmployeeId { get; private set; }
    public string Status { get; private set; } = GrievanceStatus.Submitted;
    public string? ResolutionSummary { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }

    public static GrievanceReport Create(
        Guid tenantId,
        Guid companyId,
        string ticketNumber,
        Guid? reporterEmployeeId,
        bool isAnonymous,
        string category,
        string subject,
        string description,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(ticketNumber))
        {
            throw new ArgumentException("Ticket number is required.", nameof(ticketNumber));
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("Subject is required.", nameof(subject));
        }

        var entity = new GrievanceReport
        {
            TenantId = tenantId,
            CompanyId = companyId,
            TicketNumber = ticketNumber.Trim().ToUpperInvariant(),
            ReporterEmployeeId = isAnonymous ? null : reporterEmployeeId,
            IsAnonymous = isAnonymous,
            Category = category.Trim().ToUpperInvariant(),
            Subject = subject.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? subject.Trim() : description.Trim(),
            Status = GrievanceStatus.Submitted
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void AssignToHr(Guid hrEmployeeId, DateTimeOffset utcNow)
    {
        AssignedHrEmployeeId = hrEmployeeId;
        if (Status == GrievanceStatus.Submitted)
        {
            Status = GrievanceStatus.Reviewing;
        }

        UpdatedAt = utcNow;
    }

    public void Resolve(string resolutionSummary, DateTimeOffset utcNow)
    {
        Status = GrievanceStatus.Resolved;
        ResolutionSummary = resolutionSummary.Trim();
        ResolvedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public void Close(DateTimeOffset utcNow)
    {
        Status = GrievanceStatus.Closed;
        UpdatedAt = utcNow;
    }
}
