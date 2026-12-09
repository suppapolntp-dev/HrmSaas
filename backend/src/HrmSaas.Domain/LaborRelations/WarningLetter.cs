using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.LaborRelations;

public static class WarningLevel
{
    public const string VerbalRecord = "VERBAL_RECORD";
    public const string WrittenFirst = "WRITTEN_FIRST";
    public const string WrittenFinal = "WRITTEN_FINAL";
    public const string SuspensionNotice = "SUSPENSION_NOTICE";
}

public static class WarningLetterStatus
{
    public const string Issued = "ISSUED";
    public const string Acknowledged = "ACKNOWLEDGED";
    public const string Expired = "EXPIRED";
    public const string Revoked = "REVOKED";
}

public sealed class WarningLetter : TenantCompanyEntity
{
    private WarningLetter()
    {
    }

    public Guid DisciplinaryCaseId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public Guid IssuedByEmployeeId { get; private set; }
    public string LetterNumber { get; private set; } = string.Empty;
    public string WarningLevel { get; private set; } = LaborRelations.WarningLevel.WrittenFirst;
    public DateOnly IssuedDate { get; private set; }
    public DateOnly ExpiresOnDate { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public bool AcknowledgedByEmployee { get; private set; }
    public DateTimeOffset? AcknowledgedAt { get; private set; }
    public string Status { get; private set; } = WarningLetterStatus.Issued;

    public static WarningLetter Create(
        Guid tenantId,
        Guid companyId,
        Guid disciplinaryCaseId,
        Guid employeeId,
        Guid issuedByEmployeeId,
        string letterNumber,
        string warningLevel,
        DateOnly issuedDate,
        DateOnly expiresOnDate,
        string subject,
        string content,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(letterNumber))
        {
            throw new ArgumentException("Letter number is required.", nameof(letterNumber));
        }

        if (expiresOnDate < issuedDate)
        {
            throw new ArgumentException("Expiry date cannot be earlier than issued date.");
        }

        var entity = new WarningLetter
        {
            TenantId = tenantId,
            CompanyId = companyId,
            DisciplinaryCaseId = disciplinaryCaseId,
            EmployeeId = employeeId,
            IssuedByEmployeeId = issuedByEmployeeId,
            LetterNumber = letterNumber.Trim().ToUpperInvariant(),
            WarningLevel = warningLevel.Trim().ToUpperInvariant(),
            IssuedDate = issuedDate,
            ExpiresOnDate = expiresOnDate,
            Subject = subject.Trim(),
            Content = content.Trim(),
            AcknowledgedByEmployee = false,
            Status = WarningLetterStatus.Issued
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Acknowledge(DateTimeOffset utcNow)
    {
        AcknowledgedByEmployee = true;
        AcknowledgedAt = utcNow;
        Status = WarningLetterStatus.Acknowledged;
        UpdatedAt = utcNow;
    }

    public void Revoke(DateTimeOffset utcNow)
    {
        Status = WarningLetterStatus.Revoked;
        UpdatedAt = utcNow;
    }
}
