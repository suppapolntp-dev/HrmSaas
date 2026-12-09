using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compliance;

public static class PdpaPurposeCategory
{
    public const string Employment = "EMPLOYMENT";
    public const string Recruitment = "RECRUITMENT";
    public const string PayrollTax = "PAYROLL_TAX";
    public const string HealthInsurance = "HEALTH_INSURANCE";
    public const string Marketing = "MARKETING";
}

public sealed class PdpaConsentVersion : TenantCompanyEntity
{
    private PdpaConsentVersion()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string VersionNumber { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string ContentMarkdown { get; private set; } = string.Empty;
    public string PurposeCategory { get; private set; } = PdpaPurposeCategory.Employment;
    public DateOnly EffectiveFrom { get; private set; }
    public bool IsActive { get; private set; }

    public static PdpaConsentVersion Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string versionNumber,
        string title,
        string contentMarkdown,
        string purposeCategory,
        DateOnly effectiveFrom,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var entity = new PdpaConsentVersion
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            VersionNumber = versionNumber.Trim(),
            Title = title.Trim(),
            ContentMarkdown = contentMarkdown.Trim(),
            PurposeCategory = purposeCategory.Trim().ToUpperInvariant(),
            EffectiveFrom = effectiveFrom,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
