using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compliance;

public static class PdpaConsentStatus
{
    public const string Granted = "GRANTED";
    public const string Withdrawn = "WITHDRAWN";
    public const string Expired = "EXPIRED";
}

public sealed class PdpaConsentRecord : TenantCompanyEntity
{
    private PdpaConsentRecord()
    {
    }

    public Guid ConsentVersionId { get; private set; }
    public Guid? EmployeeId { get; private set; }
    public string SubjectEmail { get; private set; } = string.Empty;
    public string SubjectName { get; private set; } = string.Empty;
    public string Status { get; private set; } = PdpaConsentStatus.Granted;
    public DateTimeOffset ConsentedAt { get; private set; }
    public DateTimeOffset? WithdrawnAt { get; private set; }
    public string? IpAddress { get; private set; }

    public static PdpaConsentRecord Create(
        Guid tenantId,
        Guid companyId,
        Guid consentVersionId,
        Guid? employeeId,
        string subjectEmail,
        string subjectName,
        DateTimeOffset consentedAt,
        string? ipAddress = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(subjectEmail))
        {
            throw new ArgumentException("Subject email is required.", nameof(subjectEmail));
        }

        var entity = new PdpaConsentRecord
        {
            TenantId = tenantId,
            CompanyId = companyId,
            ConsentVersionId = consentVersionId,
            EmployeeId = employeeId,
            SubjectEmail = subjectEmail.Trim().ToLowerInvariant(),
            SubjectName = subjectName.Trim(),
            Status = PdpaConsentStatus.Granted,
            ConsentedAt = consentedAt,
            IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim()
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Withdraw(DateTimeOffset utcNow)
    {
        Status = PdpaConsentStatus.Withdrawn;
        WithdrawnAt = utcNow;
        UpdatedAt = utcNow;
    }
}
