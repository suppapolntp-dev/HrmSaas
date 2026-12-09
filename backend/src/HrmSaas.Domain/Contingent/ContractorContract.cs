using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Contingent;

public static class ContractorType
{
    public const string Freelance = "FREELANCE";
    public const string Outsource = "OUTSOURCE";
    public const string Consultant = "CONSULTANT";
}

public static class ContractorRateUnit
{
    public const string Hourly = "HOURLY";
    public const string Daily = "DAILY";
    public const string Monthly = "MONTHLY";
    public const string Fixed = "FIXED";
}

public static class ContractorContractStatus
{
    public const string Draft = "DRAFT";
    public const string Active = "ACTIVE";
    public const string Expired = "EXPIRED";
    public const string Terminated = "TERMINATED";
}

public sealed class ContractorContract : TenantCompanyEntity
{
    private ContractorContract()
    {
    }

    public string ContractNumber { get; private set; } = string.Empty;
    public string ContractorName { get; private set; } = string.Empty;
    public string ContractorType { get; private set; } = Contingent.ContractorType.Freelance;
    public string Email { get; private set; } = string.Empty;
    public string? TaxId { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal BillingRate { get; private set; }
    public string RateUnit { get; private set; } = ContractorRateUnit.Hourly;
    public string Currency { get; private set; } = "THB";
    public decimal WithholdingTaxRatePercent { get; private set; }
    public string Status { get; private set; } = ContractorContractStatus.Active;

    public static ContractorContract Create(
        Guid tenantId,
        Guid companyId,
        string contractNumber,
        string contractorName,
        string contractorType,
        string email,
        string? taxId,
        Guid? departmentId,
        DateOnly startDate,
        DateOnly endDate,
        decimal billingRate,
        string rateUnit,
        string currency = "THB",
        decimal withholdingTaxRatePercent = 3.00m,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(contractNumber))
        {
            throw new ArgumentException("Contract number is required.", nameof(contractNumber));
        }

        if (endDate < startDate)
        {
            throw new ArgumentException("EndDate cannot be earlier than StartDate.");
        }

        var entity = new ContractorContract
        {
            TenantId = tenantId,
            CompanyId = companyId,
            ContractNumber = contractNumber.Trim().ToUpperInvariant(),
            ContractorName = contractorName.Trim(),
            ContractorType = contractorType.Trim().ToUpperInvariant(),
            Email = email.Trim().ToLowerInvariant(),
            TaxId = string.IsNullOrWhiteSpace(taxId) ? null : taxId.Trim(),
            DepartmentId = departmentId,
            StartDate = startDate,
            EndDate = endDate,
            BillingRate = billingRate,
            RateUnit = rateUnit.Trim().ToUpperInvariant(),
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            WithholdingTaxRatePercent = withholdingTaxRatePercent,
            Status = ContractorContractStatus.Active
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
