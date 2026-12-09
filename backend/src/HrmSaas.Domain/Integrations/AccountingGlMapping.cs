using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Integrations;

public static class AccountingTargetSystem
{
    public const string Sap = "SAP";
    public const string Xero = "XERO";
    public const string FlowAccount = "FLOWACCOUNT";
}

public static class GlEntrySide
{
    public const string Debit = "DEBIT";
    public const string Credit = "CREDIT";
}

public sealed class AccountingGlMapping : TenantCompanyEntity
{
    private AccountingGlMapping()
    {
    }

    public string TargetSystem { get; private set; } = AccountingTargetSystem.FlowAccount;
    public string PayrollComponentCode { get; private set; } = string.Empty;
    public string GlAccountCode { get; private set; } = string.Empty;
    public string GlAccountName { get; private set; } = string.Empty;
    public string EntrySide { get; private set; } = GlEntrySide.Debit;
    public string? CostCenterCode { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static AccountingGlMapping Create(
        Guid tenantId,
        Guid companyId,
        string targetSystem,
        string payrollComponentCode,
        string glAccountCode,
        string glAccountName,
        string entrySide,
        string? costCenterCode = null,
        bool isActive = true,
        Guid? id = null)
    {
        string normalizedSystem = targetSystem.Trim().ToUpperInvariant();
        if (normalizedSystem != AccountingTargetSystem.Sap &&
            normalizedSystem != AccountingTargetSystem.Xero &&
            normalizedSystem != AccountingTargetSystem.FlowAccount)
        {
            throw new ArgumentException("Invalid accounting target system.", nameof(targetSystem));
        }

        string normalizedSide = entrySide.Trim().ToUpperInvariant();
        if (normalizedSide != GlEntrySide.Debit && normalizedSide != GlEntrySide.Credit)
        {
            throw new ArgumentException("Entry side must be DEBIT or CREDIT.", nameof(entrySide));
        }

        if (string.IsNullOrWhiteSpace(payrollComponentCode))
        {
            throw new ArgumentException("Payroll component code is required.", nameof(payrollComponentCode));
        }

        if (string.IsNullOrWhiteSpace(glAccountCode))
        {
            throw new ArgumentException("GL account code is required.", nameof(glAccountCode));
        }

        if (string.IsNullOrWhiteSpace(glAccountName))
        {
            throw new ArgumentException("GL account name is required.", nameof(glAccountName));
        }

        var entity = new AccountingGlMapping
        {
            TenantId = tenantId,
            CompanyId = companyId,
            TargetSystem = normalizedSystem,
            PayrollComponentCode = payrollComponentCode.Trim().ToUpperInvariant(),
            GlAccountCode = glAccountCode.Trim(),
            GlAccountName = glAccountName.Trim(),
            EntrySide = normalizedSide,
            CostCenterCode = string.IsNullOrWhiteSpace(costCenterCode) ? null : costCenterCode.Trim(),
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Update(
        string glAccountCode,
        string glAccountName,
        string entrySide,
        string? costCenterCode,
        bool isActive,
        DateTimeOffset utcNow)
    {
        string normalizedSide = entrySide.Trim().ToUpperInvariant();
        if (normalizedSide != GlEntrySide.Debit && normalizedSide != GlEntrySide.Credit)
        {
            throw new ArgumentException("Entry side must be DEBIT or CREDIT.", nameof(entrySide));
        }

        if (string.IsNullOrWhiteSpace(glAccountCode))
        {
            throw new ArgumentException("GL account code is required.", nameof(glAccountCode));
        }

        if (string.IsNullOrWhiteSpace(glAccountName))
        {
            throw new ArgumentException("GL account name is required.", nameof(glAccountName));
        }

        GlAccountCode = glAccountCode.Trim();
        GlAccountName = glAccountName.Trim();
        EntrySide = normalizedSide;
        CostCenterCode = string.IsNullOrWhiteSpace(costCenterCode) ? null : costCenterCode.Trim();
        IsActive = isActive;
        UpdatedAt = utcNow;
    }
}
