using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compensation;

public sealed class SalaryStructure : TenantCompanyEntity
{
    private SalaryStructure()
    {
    }

    public Guid JobGradeId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Currency { get; private set; } = "THB";
    public decimal MinSalary { get; private set; }
    public decimal MidSalary { get; private set; }
    public decimal MaxSalary { get; private set; }
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; }

    public static SalaryStructure Create(
        Guid tenantId,
        Guid companyId,
        Guid jobGradeId,
        string code,
        string name,
        string currency,
        decimal minSalary,
        decimal midSalary,
        decimal maxSalary,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Salary structure code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Salary structure name is required.", nameof(name));
        }

        if (minSalary < 0m || midSalary < minSalary || maxSalary < midSalary)
        {
            throw new ArgumentException("Salary band must satisfy 0 <= Min <= Mid <= Max.");
        }

        if (effectiveTo.HasValue && effectiveTo.Value < effectiveFrom)
        {
            throw new ArgumentException("EffectiveTo cannot be earlier than EffectiveFrom.");
        }

        var entity = new SalaryStructure
        {
            TenantId = tenantId,
            CompanyId = companyId,
            JobGradeId = jobGradeId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            MinSalary = minSalary,
            MidSalary = midSalary,
            MaxSalary = maxSalary,
            EffectiveFrom = effectiveFrom,
            EffectiveTo = effectiveTo,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
