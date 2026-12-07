using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Expenses;

public static class ExpenseRateType
{
    public const string MileagePerKm = "MILEAGE_PER_KM";
    public const string PerDiemDomestic = "PER_DIEM_DOMESTIC";
    public const string PerDiemInternational = "PER_DIEM_INTERNATIONAL";
}

public sealed class MileagePerDiemRate : TenantCompanyEntity
{
    private MileagePerDiemRate()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string RateType { get; private set; } = ExpenseRateType.MileagePerKm;
    public decimal RateAmount { get; private set; }
    public string Currency { get; private set; } = "THB";
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; }

    public static MileagePerDiemRate Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        string rateType,
        decimal rateAmount,
        string currency,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Rate code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Rate name is required.", nameof(name));
        }

        if (rateAmount <= 0m)
        {
            throw new ArgumentException("Rate amount must be greater than zero.", nameof(rateAmount));
        }

        var rate = new MileagePerDiemRate
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            RateType = string.IsNullOrWhiteSpace(rateType)
                ? ExpenseRateType.MileagePerKm
                : rateType.Trim().ToUpperInvariant(),
            RateAmount = rateAmount,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            EffectiveFrom = effectiveFrom,
            EffectiveTo = effectiveTo,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            rate.Id = id.Value;
        }

        return rate;
    }
}
