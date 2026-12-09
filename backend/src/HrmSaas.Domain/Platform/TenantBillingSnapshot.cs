using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Platform;

public static class BillingSnapshotStatus
{
    public const string Draft = "DRAFT";
    public const string Issued = "ISSUED";
    public const string Paid = "PAID";
}

public sealed class TenantBillingSnapshot : AuditableEntity
{
    private TenantBillingSnapshot()
    {
    }

    public Guid TenantId { get; private set; }
    public Guid SaasPlanId { get; private set; }
    public string BillingMonth { get; private set; } = string.Empty;
    public int ActiveEmployeeCount { get; private set; }
    public decimal PricePerSeat { get; private set; }
    public decimal BaseFee { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; } = "THB";
    public string Status { get; private set; } = BillingSnapshotStatus.Draft;
    public DateTimeOffset GeneratedAtUtc { get; private set; }

    public static TenantBillingSnapshot Create(
        Guid tenantId,
        Guid saasPlanId,
        string billingMonth,
        int activeEmployeeCount,
        decimal pricePerSeat,
        decimal baseFee,
        string currency,
        string status,
        DateTimeOffset generatedAtUtc,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(billingMonth) || billingMonth.Trim().Length != 7)
        {
            throw new ArgumentException("Billing month must be in YYYY-MM format.", nameof(billingMonth));
        }

        if (activeEmployeeCount < 0 || pricePerSeat < 0m || baseFee < 0m)
        {
            throw new ArgumentException("Employee count and fee amounts cannot be negative.");
        }

        string normalizedStatus = status.Trim().ToUpperInvariant();
        if (normalizedStatus != BillingSnapshotStatus.Draft &&
            normalizedStatus != BillingSnapshotStatus.Issued &&
            normalizedStatus != BillingSnapshotStatus.Paid)
        {
            throw new ArgumentException("Invalid billing snapshot status.", nameof(status));
        }

        decimal totalAmount = baseFee + (activeEmployeeCount * pricePerSeat);

        var entity = new TenantBillingSnapshot
        {
            TenantId = tenantId,
            SaasPlanId = saasPlanId,
            BillingMonth = billingMonth.Trim(),
            ActiveEmployeeCount = activeEmployeeCount,
            PricePerSeat = pricePerSeat,
            BaseFee = baseFee,
            TotalAmount = totalAmount,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            Status = normalizedStatus,
            GeneratedAtUtc = generatedAtUtc
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void MarkIssued(DateTimeOffset utcNow)
    {
        Status = BillingSnapshotStatus.Issued;
        UpdatedAt = utcNow;
    }

    public void MarkPaid(DateTimeOffset utcNow)
    {
        Status = BillingSnapshotStatus.Paid;
        UpdatedAt = utcNow;
    }
}
