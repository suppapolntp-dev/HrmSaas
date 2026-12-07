using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Expenses;

public sealed class CashAdvanceSettlement : TenantCompanyEntity
{
    private CashAdvanceSettlement()
    {
    }

    public Guid CashAdvanceId { get; private set; }
    public decimal TotalSpentAmount { get; private set; }
    public decimal RefundedToCompanyAmount { get; private set; }
    public decimal ReimbursedToEmployeeAmount { get; private set; }
    public DateTimeOffset SettledAtUtc { get; private set; }
    public string? Notes { get; private set; }

    public static CashAdvanceSettlement Create(
        Guid tenantId,
        Guid companyId,
        Guid cashAdvanceId,
        decimal requestedAmount,
        decimal totalSpentAmount,
        DateTimeOffset settledAtUtc,
        string? notes,
        Guid? id = null)
    {
        if (totalSpentAmount < 0m)
        {
            throw new ArgumentException("Total spent amount cannot be negative.", nameof(totalSpentAmount));
        }

        decimal refundedToCompany = 0m;
        decimal reimbursedToEmployee = 0m;

        if (totalSpentAmount < requestedAmount)
        {
            refundedToCompany = requestedAmount - totalSpentAmount;
        }
        else if (totalSpentAmount > requestedAmount)
        {
            reimbursedToEmployee = totalSpentAmount - requestedAmount;
        }

        var settlement = new CashAdvanceSettlement
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CashAdvanceId = cashAdvanceId,
            TotalSpentAmount = totalSpentAmount,
            RefundedToCompanyAmount = refundedToCompany,
            ReimbursedToEmployeeAmount = reimbursedToEmployee,
            SettledAtUtc = settledAtUtc,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            settlement.Id = id.Value;
        }

        return settlement;
    }
}
