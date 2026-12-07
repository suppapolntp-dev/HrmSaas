using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compensation;

public static class WelfareCategory
{
    public const string MedicalOpd = "MEDICAL_OPD";
    public const string MedicalIpd = "MEDICAL_IPD";
    public const string Dental = "DENTAL";
    public const string Optical = "OPTICAL";
    public const string Maternity = "MATERNITY";
    public const string Other = "OTHER";
}

public sealed class WelfarePolicy : TenantCompanyEntity
{
    private WelfarePolicy()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = WelfareCategory.MedicalOpd;
    public decimal AnnualLimitAmount { get; private set; }
    public Guid? JobGradeId { get; private set; }
    public int MinTenureMonths { get; private set; }
    public bool RequiresReceipt { get; private set; }
    public bool IsActive { get; private set; }

    public static WelfarePolicy Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        string category,
        decimal annualLimitAmount,
        Guid? jobGradeId,
        int minTenureMonths,
        bool requiresReceipt,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Welfare policy code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Welfare policy name is required.", nameof(name));
        }

        if (annualLimitAmount <= 0m)
        {
            throw new ArgumentException("Annual limit must be greater than zero.", nameof(annualLimitAmount));
        }

        if (minTenureMonths < 0)
        {
            throw new ArgumentException("Minimum tenure months cannot be negative.", nameof(minTenureMonths));
        }

        var policy = new WelfarePolicy
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Category = string.IsNullOrWhiteSpace(category)
                ? WelfareCategory.Other
                : category.Trim().ToUpperInvariant(),
            AnnualLimitAmount = annualLimitAmount,
            JobGradeId = jobGradeId,
            MinTenureMonths = minTenureMonths,
            RequiresReceipt = requiresReceipt,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            policy.Id = id.Value;
        }

        return policy;
    }
}
