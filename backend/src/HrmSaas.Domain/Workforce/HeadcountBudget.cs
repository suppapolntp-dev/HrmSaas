using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Workforce;

public static class HeadcountBudgetStatus
{
    public const string Draft = "DRAFT";
    public const string Approved = "APPROVED";
    public const string Locked = "LOCKED";
}

public sealed class HeadcountBudget : TenantCompanyEntity
{
    private HeadcountBudget()
    {
    }

    public int FiscalYear { get; private set; }
    public Guid DepartmentId { get; private set; }
    public Guid? PositionId { get; private set; }
    public int PlannedHeadcount { get; private set; }
    public int FilledHeadcount { get; private set; }
    public decimal AnnualPayrollBudget { get; private set; }
    public string Currency { get; private set; } = "THB";
    public string Status { get; private set; } = HeadcountBudgetStatus.Draft;
    public string? Notes { get; private set; }

    public static HeadcountBudget Create(
        Guid tenantId,
        Guid companyId,
        int fiscalYear,
        Guid departmentId,
        Guid? positionId,
        int plannedHeadcount,
        int filledHeadcount,
        decimal annualPayrollBudget,
        string currency = "THB",
        string? notes = null,
        Guid? id = null)
    {
        if (plannedHeadcount < 0 || filledHeadcount < 0 || annualPayrollBudget < 0m)
        {
            throw new ArgumentException("Headcount and budget values cannot be negative.");
        }

        var entity = new HeadcountBudget
        {
            TenantId = tenantId,
            CompanyId = companyId,
            FiscalYear = fiscalYear,
            DepartmentId = departmentId,
            PositionId = positionId,
            PlannedHeadcount = plannedHeadcount,
            FilledHeadcount = filledHeadcount,
            AnnualPayrollBudget = annualPayrollBudget,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            Status = HeadcountBudgetStatus.Draft,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Approve(DateTimeOffset utcNow)
    {
        Status = HeadcountBudgetStatus.Approved;
        UpdatedAt = utcNow;
    }
}
