using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Expenses;

public sealed class ExpenseCategory : TenantCompanyEntity
{
    private ExpenseCategory()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal? MaxAmountPerClaim { get; private set; }
    public bool RequiresReceipt { get; private set; } = true;
    public bool IsActive { get; private set; } = true;

    public static ExpenseCategory Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        decimal? maxAmountPerClaim,
        bool requiresReceipt,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Expense category code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Expense category name is required.", nameof(name));
        }

        if (maxAmountPerClaim.HasValue && maxAmountPerClaim.Value <= 0m)
        {
            throw new ArgumentException("Max amount per claim must be greater than zero.", nameof(maxAmountPerClaim));
        }

        var category = new ExpenseCategory
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            MaxAmountPerClaim = maxAmountPerClaim,
            RequiresReceipt = requiresReceipt,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            category.Id = id.Value;
        }

        return category;
    }

    public void Update(
        string name,
        decimal? maxAmountPerClaim,
        bool requiresReceipt,
        bool isActive,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Expense category name is required.", nameof(name));
        }

        if (maxAmountPerClaim.HasValue && maxAmountPerClaim.Value <= 0m)
        {
            throw new ArgumentException("Max amount per claim must be greater than zero.", nameof(maxAmountPerClaim));
        }

        Name = name.Trim();
        MaxAmountPerClaim = maxAmountPerClaim;
        RequiresReceipt = requiresReceipt;
        IsActive = isActive;
        UpdatedAt = utcNow;
    }
}
