using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Contingent;

public static class TaxFormType
{
    public const string Pnd3 = "PND3";
    public const string Pnd53 = "PND53";
    public const string FiftyTawi = "FIFTY_TAWI";
}

public static class WhtCertificateStatus
{
    public const string Draft = "DRAFT";
    public const string Issued = "ISSUED";
    public const string Cancelled = "CANCELLED";
}

public sealed class WithholdingTaxCertificate : TenantCompanyEntity
{
    private WithholdingTaxCertificate()
    {
    }

    public string CertificateNumber { get; private set; } = string.Empty;
    public Guid ContractorContractId { get; private set; }
    public string TaxFormType { get; private set; } = Contingent.TaxFormType.Pnd3;
    public int TaxYear { get; private set; }
    public DateOnly PaymentDate { get; private set; }
    public decimal GrossAmount { get; private set; }
    public decimal TaxWithheldAmount { get; private set; }
    public decimal NetPaidAmount { get; private set; }
    public string Status { get; private set; } = WhtCertificateStatus.Issued;
    public DateTimeOffset? IssuedAt { get; private set; }

    public static WithholdingTaxCertificate Create(
        Guid tenantId,
        Guid companyId,
        string certificateNumber,
        Guid contractorContractId,
        string taxFormType,
        int taxYear,
        DateOnly paymentDate,
        decimal grossAmount,
        decimal taxWithheldAmount,
        DateTimeOffset? issuedAt = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(certificateNumber))
        {
            throw new ArgumentException("Certificate number is required.", nameof(certificateNumber));
        }

        if (grossAmount <= 0m || taxWithheldAmount < 0m || taxWithheldAmount > grossAmount)
        {
            throw new ArgumentException("Invalid gross or tax withheld amounts.");
        }

        var entity = new WithholdingTaxCertificate
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CertificateNumber = certificateNumber.Trim().ToUpperInvariant(),
            ContractorContractId = contractorContractId,
            TaxFormType = taxFormType.Trim().ToUpperInvariant(),
            TaxYear = taxYear,
            PaymentDate = paymentDate,
            GrossAmount = grossAmount,
            TaxWithheldAmount = taxWithheldAmount,
            NetPaidAmount = grossAmount - taxWithheldAmount,
            Status = issuedAt.HasValue ? WhtCertificateStatus.Issued : WhtCertificateStatus.Draft,
            IssuedAt = issuedAt
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Issue(DateTimeOffset utcNow)
    {
        Status = WhtCertificateStatus.Issued;
        IssuedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
