using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Helpdesk;

public static class HrLetterType
{
    public const string SalaryCertificate = "SALARY_CERTIFICATE";
    public const string EmploymentVerification = "EMPLOYMENT_VERIFICATION";
    public const string ExperienceCertificate = "EXPERIENCE_CERTIFICATE";
    public const string VisaSupport = "VISA_SUPPORT";
}

public static class HrLetterStatus
{
    public const string Draft = "DRAFT";
    public const string Issued = "ISSUED";
    public const string Signed = "SIGNED";
    public const string Revoked = "REVOKED";
}

public sealed class GeneratedHrLetter : TenantCompanyEntity
{
    private GeneratedHrLetter()
    {
    }

    public string LetterNumber { get; private set; } = string.Empty;
    public Guid EmployeeId { get; private set; }
    public string LetterType { get; private set; } = HrLetterType.EmploymentVerification;
    public string Purpose { get; private set; } = string.Empty;
    public string LanguageCode { get; private set; } = "TH";
    public string Status { get; private set; } = HrLetterStatus.Draft;
    public Guid? IssuedByEmployeeId { get; private set; }
    public DateTimeOffset? IssuedAt { get; private set; }
    public string? SignatureHash { get; private set; }

    public static GeneratedHrLetter Create(
        Guid tenantId,
        Guid companyId,
        string letterNumber,
        Guid employeeId,
        string letterType,
        string purpose,
        string languageCode = "TH",
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(letterNumber))
        {
            throw new ArgumentException("Letter number is required.", nameof(letterNumber));
        }

        var entity = new GeneratedHrLetter
        {
            TenantId = tenantId,
            CompanyId = companyId,
            LetterNumber = letterNumber.Trim().ToUpperInvariant(),
            EmployeeId = employeeId,
            LetterType = letterType.Trim().ToUpperInvariant(),
            Purpose = purpose.Trim(),
            LanguageCode = string.IsNullOrWhiteSpace(languageCode) ? "TH" : languageCode.Trim().ToUpperInvariant(),
            Status = HrLetterStatus.Draft
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Issue(Guid issuedByEmployeeId, string? signatureHash, DateTimeOffset utcNow)
    {
        IssuedByEmployeeId = issuedByEmployeeId;
        IssuedAt = utcNow;
        SignatureHash = string.IsNullOrWhiteSpace(signatureHash) ? null : signatureHash.Trim();
        Status = string.IsNullOrWhiteSpace(signatureHash) ? HrLetterStatus.Issued : HrLetterStatus.Signed;
        UpdatedAt = utcNow;
    }

    public void Revoke(DateTimeOffset utcNow)
    {
        Status = HrLetterStatus.Revoked;
        UpdatedAt = utcNow;
    }
}
