using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Platform;

public static class SubscriptionStatus
{
    public const string Trial = "TRIAL";
    public const string Active = "ACTIVE";
    public const string PastDue = "PAST_DUE";
    public const string Suspended = "SUSPENDED";
}

public static class BillingCycleType
{
    public const string Monthly = "MONTHLY";
    public const string Annual = "ANNUAL";
}

public sealed class TenantSubscription : AuditableEntity
{
    private TenantSubscription()
    {
    }

    public Guid TenantId { get; private set; }
    public Guid SaasPlanId { get; private set; }
    public string Status { get; private set; } = SubscriptionStatus.Active;
    public string BillingCycle { get; private set; } = BillingCycleType.Monthly;
    public DateOnly StartDate { get; private set; }
    public DateOnly NextBillingDate { get; private set; }
    public int ActiveSeatLimit { get; private set; }

    public static TenantSubscription Create(
        Guid tenantId,
        Guid saasPlanId,
        string status,
        string billingCycle,
        DateOnly startDate,
        DateOnly nextBillingDate,
        int activeSeatLimit,
        Guid? id = null)
    {
        string normalizedStatus = status.Trim().ToUpperInvariant();
        if (normalizedStatus != SubscriptionStatus.Trial &&
            normalizedStatus != SubscriptionStatus.Active &&
            normalizedStatus != SubscriptionStatus.PastDue &&
            normalizedStatus != SubscriptionStatus.Suspended)
        {
            throw new ArgumentException("Invalid subscription status.", nameof(status));
        }

        string normalizedCycle = billingCycle.Trim().ToUpperInvariant();
        if (normalizedCycle != BillingCycleType.Monthly &&
            normalizedCycle != BillingCycleType.Annual)
        {
            throw new ArgumentException("Invalid billing cycle.", nameof(billingCycle));
        }

        if (activeSeatLimit <= 0)
        {
            throw new ArgumentException("Active seat limit must be positive.", nameof(activeSeatLimit));
        }

        var entity = new TenantSubscription
        {
            TenantId = tenantId,
            SaasPlanId = saasPlanId,
            Status = normalizedStatus,
            BillingCycle = normalizedCycle,
            StartDate = startDate,
            NextBillingDate = nextBillingDate,
            ActiveSeatLimit = activeSeatLimit
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void ChangePlan(Guid saasPlanId, int activeSeatLimit, string billingCycle, DateTimeOffset utcNow)
    {
        string normalizedCycle = billingCycle.Trim().ToUpperInvariant();
        if (normalizedCycle != BillingCycleType.Monthly &&
            normalizedCycle != BillingCycleType.Annual)
        {
            throw new ArgumentException("Invalid billing cycle.", nameof(billingCycle));
        }

        if (activeSeatLimit <= 0)
        {
            throw new ArgumentException("Active seat limit must be positive.", nameof(activeSeatLimit));
        }

        SaasPlanId = saasPlanId;
        ActiveSeatLimit = activeSeatLimit;
        BillingCycle = normalizedCycle;
        UpdatedAt = utcNow;
    }

    public void ChangeStatus(string status, DateTimeOffset utcNow)
    {
        string normalizedStatus = status.Trim().ToUpperInvariant();
        if (normalizedStatus != SubscriptionStatus.Trial &&
            normalizedStatus != SubscriptionStatus.Active &&
            normalizedStatus != SubscriptionStatus.PastDue &&
            normalizedStatus != SubscriptionStatus.Suspended)
        {
            throw new ArgumentException("Invalid subscription status.", nameof(status));
        }

        Status = normalizedStatus;
        UpdatedAt = utcNow;
    }
}
