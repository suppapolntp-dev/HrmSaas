using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Helpdesk;

public static class HrTicketStatus
{
    public const string Open = "OPEN";
    public const string InProgress = "IN_PROGRESS";
    public const string WaitingEmployee = "WAITING_EMPLOYEE";
    public const string Resolved = "RESOLVED";
    public const string Closed = "CLOSED";
}

public sealed class HrTicket : TenantCompanyEntity
{
    private HrTicket()
    {
    }

    public string TicketNumber { get; private set; } = string.Empty;
    public Guid RequesterEmployeeId { get; private set; }
    public Guid? AssignedToEmployeeId { get; private set; }
    public Guid? SlaPolicyId { get; private set; }
    public string Category { get; private set; } = HelpdeskCategory.General;
    public string Priority { get; private set; } = HelpdeskPriority.Normal;
    public string Subject { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Status { get; private set; } = HrTicketStatus.Open;
    public DateTimeOffset? SlaDueAt { get; private set; }
    public DateTimeOffset? FirstRespondedAt { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    public uint RowVersion { get; private set; }

    public static HrTicket Create(
        Guid tenantId,
        Guid companyId,
        string ticketNumber,
        Guid requesterEmployeeId,
        string category,
        string priority,
        string subject,
        string description,
        Guid? slaPolicyId = null,
        DateTimeOffset? slaDueAt = null,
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

        var entity = new HrTicket
        {
            TenantId = tenantId,
            CompanyId = companyId,
            TicketNumber = ticketNumber.Trim().ToUpperInvariant(),
            RequesterEmployeeId = requesterEmployeeId,
            SlaPolicyId = slaPolicyId,
            Category = category.Trim().ToUpperInvariant(),
            Priority = priority.Trim().ToUpperInvariant(),
            Subject = subject.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? subject.Trim() : description.Trim(),
            Status = HrTicketStatus.Open,
            SlaDueAt = slaDueAt
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Assign(Guid assigneeEmployeeId, DateTimeOffset utcNow)
    {
        AssignedToEmployeeId = assigneeEmployeeId;
        if (Status == HrTicketStatus.Open)
        {
            Status = HrTicketStatus.InProgress;
        }

        if (!FirstRespondedAt.HasValue)
        {
            FirstRespondedAt = utcNow;
        }

        UpdatedAt = utcNow;
    }

    public void Resolve(DateTimeOffset utcNow)
    {
        Status = HrTicketStatus.Resolved;
        ResolvedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public void Close(DateTimeOffset utcNow)
    {
        Status = HrTicketStatus.Closed;
        UpdatedAt = utcNow;
    }
}
