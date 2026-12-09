using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.LaborRelations;

public sealed class SeveranceRuleConfig : TenantCompanyEntity
{
    private SeveranceRuleConfig()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string CountryCode { get; private set; } = "TH";
    public int MinTenureDays { get; private set; }
    public int? MaxTenureDays { get; private set; }
    public int SeveranceDaysPay { get; private set; }
    public int AdvanceNoticeDays { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public static SeveranceRuleConfig Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string countryCode,
        int minTenureDays,
        int? maxTenureDays,
        int severanceDaysPay,
        int advanceNoticeDays,
        string description,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code is required.", nameof(code));
        }

        if (minTenureDays < 0 || (maxTenureDays.HasValue && maxTenureDays.Value < minTenureDays))
        {
            throw new ArgumentException("Invalid tenure range.");
        }

        if (severanceDaysPay < 0 || advanceNoticeDays < 0)
        {
            throw new ArgumentException("Severance and notice days cannot be negative.");
        }

        var entity = new SeveranceRuleConfig
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            CountryCode = string.IsNullOrWhiteSpace(countryCode) ? "TH" : countryCode.Trim().ToUpperInvariant(),
            MinTenureDays = minTenureDays,
            MaxTenureDays = maxTenureDays,
            SeveranceDaysPay = severanceDaysPay,
            AdvanceNoticeDays = advanceNoticeDays,
            Description = description.Trim(),
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
