using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Learning;

public sealed class TrainingBudget : TenantCompanyEntity
{
    private TrainingBudget()
    {
    }

    public int FiscalYear { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal AllocatedAmount { get; private set; }
    public decimal CommittedAmount { get; private set; }
    public decimal SpentAmount { get; private set; }
    public string Currency { get; private set; } = "THB";
    public bool IsActive { get; private set; }

    public static TrainingBudget Create(
        Guid tenantId,
        Guid companyId,
        int fiscalYear,
        Guid? departmentId,
        string code,
        string name,
        decimal allocatedAmount,
        decimal committedAmount = 0m,
        decimal spentAmount = 0m,
        string currency = "THB",
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Budget code is required.", nameof(code));
        }

        if (allocatedAmount < 0m || committedAmount < 0m || spentAmount < 0m)
        {
            throw new ArgumentException("Budget amounts cannot be negative.");
        }

        var entity = new TrainingBudget
        {
            TenantId = tenantId,
            CompanyId = companyId,
            FiscalYear = fiscalYear,
            DepartmentId = departmentId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            AllocatedAmount = allocatedAmount,
            CommittedAmount = committedAmount,
            SpentAmount = spentAmount,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void RecordSpend(decimal amount, DateTimeOffset utcNow)
    {
        if (amount <= 0m)
        {
            throw new ArgumentException("Spend amount must be positive.", nameof(amount));
        }

        SpentAmount += amount;
        UpdatedAt = utcNow;
    }
}
