namespace HrmSaas.Application.Features.Platform;

public interface IPlatformService
{
    Task<IReadOnlyList<SaasPlanDto>> GetPlansAsync(CancellationToken cancellationToken = default);
    Task<SaasPlanDto> CreatePlanAsync(CreateSaasPlanRequest request, CancellationToken cancellationToken = default);
    Task<SaasPlanDto> UpdatePlanAsync(Guid id, UpdateSaasPlanRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TenantSubscriptionDto>> GetTenantSubscriptionsAsync(CancellationToken cancellationToken = default);
    Task<TenantSubscriptionDto> ProvisionTenantAsync(ProvisionTenantRequest request, CancellationToken cancellationToken = default);
    Task<TenantSubscriptionDto> UpdateTenantSubscriptionAsync(Guid id, UpdateTenantSubscriptionRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TenantFeatureFlagDto>> GetFeatureFlagsAsync(Guid? tenantId = null, CancellationToken cancellationToken = default);
    Task<TenantFeatureFlagDto> UpsertFeatureFlagAsync(UpsertTenantFeatureFlagRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TenantBillingSnapshotDto>> GetBillingSnapshotsAsync(Guid? tenantId = null, string? billingMonth = null, CancellationToken cancellationToken = default);
    Task<TenantBillingSnapshotDto> GenerateBillingSnapshotAsync(GenerateBillingSnapshotRequest request, CancellationToken cancellationToken = default);
    Task<TenantBillingSnapshotDto> UpdateBillingSnapshotStatusAsync(Guid id, UpdateBillingSnapshotStatusRequest request, CancellationToken cancellationToken = default);
}
