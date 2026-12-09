using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Integrations;

public static class AccountingExportStatus
{
    public const string Generated = "GENERATED";
    public const string Exported = "EXPORTED";
    public const string Failed = "FAILED";
}

public sealed class AccountingExportLog : TenantCompanyEntity
{
    private AccountingExportLog()
    {
    }

    public Guid? PayrollPeriodId { get; private set; }
    public string TargetSystem { get; private set; } = AccountingTargetSystem.FlowAccount;
    public string PeriodCode { get; private set; } = string.Empty;
    public decimal TotalDebit { get; private set; }
    public decimal TotalCredit { get; private set; }
    public int EntryCount { get; private set; }
    public string Status { get; private set; } = AccountingExportStatus.Generated;
    public DateTimeOffset ExportedAtUtc { get; private set; }
    public Guid? ExportedByUserId { get; private set; }

    public static AccountingExportLog Create(
        Guid tenantId,
        Guid companyId,
        Guid? payrollPeriodId,
        string targetSystem,
        string periodCode,
        decimal totalDebit,
        decimal totalCredit,
        int entryCount,
        string status,
        DateTimeOffset exportedAtUtc,
        Guid? exportedByUserId = null,
        Guid? id = null)
    {
        string normalizedSystem = targetSystem.Trim().ToUpperInvariant();
        if (normalizedSystem != AccountingTargetSystem.Sap &&
            normalizedSystem != AccountingTargetSystem.Xero &&
            normalizedSystem != AccountingTargetSystem.FlowAccount)
        {
            throw new ArgumentException("Invalid accounting target system.", nameof(targetSystem));
        }

        if (string.IsNullOrWhiteSpace(periodCode))
        {
            throw new ArgumentException("Period code is required.", nameof(periodCode));
        }

        if (totalDebit < 0m || totalCredit < 0m || entryCount < 0)
        {
            throw new ArgumentException("Totals and entry count cannot be negative.");
        }

        string normalizedStatus = status.Trim().ToUpperInvariant();
        if (normalizedStatus != AccountingExportStatus.Generated &&
            normalizedStatus != AccountingExportStatus.Exported &&
            normalizedStatus != AccountingExportStatus.Failed)
        {
            throw new ArgumentException("Invalid accounting export status.", nameof(status));
        }

        var entity = new AccountingExportLog
        {
            TenantId = tenantId,
            CompanyId = companyId,
            PayrollPeriodId = payrollPeriodId,
            TargetSystem = normalizedSystem,
            PeriodCode = periodCode.Trim().ToUpperInvariant(),
            TotalDebit = totalDebit,
            TotalCredit = totalCredit,
            EntryCount = entryCount,
            Status = normalizedStatus,
            ExportedAtUtc = exportedAtUtc,
            ExportedByUserId = exportedByUserId
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
