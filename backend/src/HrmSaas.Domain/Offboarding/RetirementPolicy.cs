using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Offboarding;

public sealed class RetirementPolicy : TenantCompanyEntity
{
    private RetirementPolicy()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int RetirementAgeYears { get; private set; }
    public int NoticeLeadDays { get; private set; }
    public bool SeveranceEligible { get; private set; }
    public string PvdSettlementRule { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public static RetirementPolicy Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        int retirementAgeYears,
        int noticeLeadDays,
        bool severanceEligible,
        string pvdSettlementRule,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Policy code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Policy name is required.", nameof(name));
        }

        if (retirementAgeYears < 45 || retirementAgeYears > 75)
        {
            throw new ArgumentException("Retirement age must be between 45 and 75.", nameof(retirementAgeYears));
        }

        var entity = new RetirementPolicy
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            RetirementAgeYears = retirementAgeYears,
            NoticeLeadDays = Math.Max(0, noticeLeadDays),
            SeveranceEligible = severanceEligible,
            PvdSettlementRule = pvdSettlementRule.Trim(),
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
