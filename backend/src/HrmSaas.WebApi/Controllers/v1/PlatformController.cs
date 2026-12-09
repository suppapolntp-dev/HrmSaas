using HrmSaas.Application.Features.Platform;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/platform")]
[Authorize]
[RequirePermission("platform.manage")]
public sealed class PlatformController : ControllerBase
{
    private readonly IPlatformService _platformService;

    public PlatformController(IPlatformService platformService)
    {
        _platformService = platformService;
    }

    [HttpGet("plans")]
    public async Task<ActionResult<IReadOnlyList<SaasPlanDto>>> GetPlans(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.GetPlansAsync(cancellationToken));
    }

    [HttpPost("plans")]
    public async Task<ActionResult<SaasPlanDto>> CreatePlan(
        [FromBody] CreateSaasPlanRequest request,
        CancellationToken cancellationToken = default)
    {
        SaasPlanDto created = await _platformService.CreatePlanAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetPlans), new { id = created.Id }, created);
    }

    [HttpPut("plans/{id:guid}")]
    public async Task<ActionResult<SaasPlanDto>> UpdatePlan(
        Guid id,
        [FromBody] UpdateSaasPlanRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.UpdatePlanAsync(id, request, cancellationToken));
    }

    [HttpGet("tenant-subscriptions")]
    public async Task<ActionResult<IReadOnlyList<TenantSubscriptionDto>>> GetTenantSubscriptions(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.GetTenantSubscriptionsAsync(cancellationToken));
    }

    [HttpPost("tenants/provision")]
    public async Task<ActionResult<TenantSubscriptionDto>> ProvisionTenant(
        [FromBody] ProvisionTenantRequest request,
        CancellationToken cancellationToken = default)
    {
        TenantSubscriptionDto created = await _platformService.ProvisionTenantAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetTenantSubscriptions), new { id = created.Id }, created);
    }

    [HttpPut("tenant-subscriptions/{id:guid}")]
    public async Task<ActionResult<TenantSubscriptionDto>> UpdateTenantSubscription(
        Guid id,
        [FromBody] UpdateTenantSubscriptionRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.UpdateTenantSubscriptionAsync(id, request, cancellationToken));
    }

    [HttpGet("feature-flags")]
    public async Task<ActionResult<IReadOnlyList<TenantFeatureFlagDto>>> GetFeatureFlags(
        [FromQuery] Guid? tenantId,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.GetFeatureFlagsAsync(tenantId, cancellationToken));
    }

    [HttpPost("feature-flags")]
    public async Task<ActionResult<TenantFeatureFlagDto>> UpsertFeatureFlag(
        [FromBody] UpsertTenantFeatureFlagRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.UpsertFeatureFlagAsync(request, cancellationToken));
    }

    [HttpGet("billing-snapshots")]
    public async Task<ActionResult<IReadOnlyList<TenantBillingSnapshotDto>>> GetBillingSnapshots(
        [FromQuery] Guid? tenantId,
        [FromQuery] string? billingMonth,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.GetBillingSnapshotsAsync(tenantId, billingMonth, cancellationToken));
    }

    [HttpPost("billing-snapshots/generate")]
    public async Task<ActionResult<TenantBillingSnapshotDto>> GenerateBillingSnapshot(
        [FromBody] GenerateBillingSnapshotRequest request,
        CancellationToken cancellationToken = default)
    {
        TenantBillingSnapshotDto created = await _platformService.GenerateBillingSnapshotAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBillingSnapshots), new { id = created.Id }, created);
    }

    [HttpPost("billing-snapshots/{id:guid}/status")]
    public async Task<ActionResult<TenantBillingSnapshotDto>> UpdateBillingSnapshotStatus(
        Guid id,
        [FromBody] UpdateBillingSnapshotStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _platformService.UpdateBillingSnapshotStatusAsync(id, request, cancellationToken));
    }
}
