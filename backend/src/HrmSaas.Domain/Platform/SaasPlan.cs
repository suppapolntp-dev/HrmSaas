using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Platform;

public static class SaasPlanCode
{
    public const string Starter = "STARTER";
    public const string Growth = "GROWTH";
    public const string Enterprise = "ENTERPRISE";
}

public sealed class SaasPlan : AuditableEntity
{
    private SaasPlan()
    {
    }

    public string Code { get; private set; } = SaasPlanCode.Starter;
    public string Name { get; private set; } = string.Empty;
    public decimal MonthlyPricePerSeat { get; private set; }
    public decimal BaseMonthlyFee { get; private set; }
    public string Currency { get; private set; } = "THB";
    public int MaxEmployees { get; private set; }
    public string IncludedModulesCsv { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    public static SaasPlan Create(
        string code,
        string name,
        decimal monthlyPricePerSeat,
        decimal baseMonthlyFee,
        string currency,
        int maxEmployees,
        string includedModulesCsv,
        bool isActive = true,
        Guid? id = null)
    {
        string normalizedCode = code.Trim().ToUpperInvariant();
        if (normalizedCode != SaasPlanCode.Starter &&
            normalizedCode != SaasPlanCode.Growth &&
            normalizedCode != SaasPlanCode.Enterprise)
        {
            throw new ArgumentException("Invalid SaaS plan code.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Plan name is required.", nameof(name));
        }

        if (monthlyPricePerSeat < 0m || baseMonthlyFee < 0m || maxEmployees <= 0)
        {
            throw new ArgumentException("Pricing must be non-negative and max employees must be positive.");
        }

        var entity = new SaasPlan
        {
            Code = normalizedCode,
            Name = name.Trim(),
            MonthlyPricePerSeat = monthlyPricePerSeat,
            BaseMonthlyFee = baseMonthlyFee,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            MaxEmployees = maxEmployees,
            IncludedModulesCsv = includedModulesCsv?.Trim() ?? string.Empty,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Update(
        string name,
        decimal monthlyPricePerSeat,
        decimal baseMonthlyFee,
        int maxEmployees,
        string includedModulesCsv,
        bool isActive,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Plan name is required.", nameof(name));
        }

        if (monthlyPricePerSeat < 0m || baseMonthlyFee < 0m || maxEmployees <= 0)
        {
            throw new ArgumentException("Pricing must be non-negative and max employees must be positive.");
        }

        Name = name.Trim();
        MonthlyPricePerSeat = monthlyPricePerSeat;
        BaseMonthlyFee = baseMonthlyFee;
        MaxEmployees = maxEmployees;
        IncludedModulesCsv = includedModulesCsv?.Trim() ?? string.Empty;
        IsActive = isActive;
        UpdatedAt = utcNow;
    }
}
