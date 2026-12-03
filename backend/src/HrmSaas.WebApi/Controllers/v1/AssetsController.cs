using HrmSaas.Application.Features.Assets;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/assets")]
[Authorize]
public sealed class AssetsController : ControllerBase
{
    private readonly AssetService _assetService;

    public AssetsController(AssetService assetService)
    {
        _assetService = assetService;
    }

    [HttpGet("my-assets")]
    [RequirePermission("portal.asset.read")]
    public async Task<ActionResult<IReadOnlyList<CompanyAssetDto>>> GetMyAssets(CancellationToken cancellationToken)
    {
        return Ok(await _assetService.GetMyAssetsAsync(cancellationToken));
    }

    [HttpGet]
    [RequirePermission("asset.manage")]
    public async Task<ActionResult<IReadOnlyList<CompanyAssetDto>>> GetAssets(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        return Ok(await _assetService.GetAssetsAsync(status, cancellationToken));
    }

    [HttpPost]
    [RequirePermission("asset.manage")]
    public async Task<ActionResult<CompanyAssetDto>> CreateAsset(
        [FromBody] CreateCompanyAssetRequest request,
        CancellationToken cancellationToken)
    {
        CompanyAssetDto created = await _assetService.CreateAssetAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAssets), new { id = created.Id }, created);
    }

    [HttpPost("{id:guid}/assign")]
    [RequirePermission("asset.manage")]
    public async Task<ActionResult<CompanyAssetDto>> AssignAsset(
        Guid id,
        [FromBody] AssignAssetRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _assetService.AssignAssetAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:guid}/return")]
    [RequirePermission("asset.manage")]
    public async Task<ActionResult<CompanyAssetDto>> ReturnAsset(
        Guid id,
        [FromBody] ReturnAssetRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _assetService.ReturnAssetAsync(id, request, cancellationToken));
    }

    [HttpGet("assignments")]
    [RequirePermission("asset.manage")]
    public async Task<ActionResult<IReadOnlyList<AssetAssignmentDto>>> GetAssignments(
        [FromQuery] Guid? assetId,
        CancellationToken cancellationToken)
    {
        return Ok(await _assetService.GetAssignmentHistoryAsync(assetId, cancellationToken));
    }
}
