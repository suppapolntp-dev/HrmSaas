using HrmSaas.Application.Features.Integrations;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/integrations")]
[Authorize]
public sealed class IntegrationsController : ControllerBase
{
    private readonly IIntegrationsService _integrationsService;

    public IntegrationsController(IIntegrationsService integrationsService)
    {
        _integrationsService = integrationsService;
    }

    [HttpGet("options")]
    [RequirePermission("integrations.read")]
    public async Task<ActionResult<IntegrationsOptionsDto>> GetOptions(CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.GetOptionsAsync(cancellationToken));
    }

    [HttpGet("sso")]
    [RequirePermission("integrations.read")]
    public async Task<ActionResult<IReadOnlyList<SsoProviderConfigDto>>> GetSsoConfigs(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.GetSsoConfigsAsync(cancellationToken));
    }

    [HttpPost("sso")]
    [RequirePermission("integrations.manage")]
    public async Task<ActionResult<SsoProviderConfigDto>> UpsertSsoConfig(
        [FromBody] UpsertSsoProviderConfigRequest request,
        CancellationToken cancellationToken = default)
    {
        SsoProviderConfigDto saved = await _integrationsService.UpsertSsoConfigAsync(request, cancellationToken);
        return Ok(saved);
    }

    [HttpPost("sso/{id:guid}/toggle")]
    [RequirePermission("integrations.manage")]
    public async Task<ActionResult<SsoProviderConfigDto>> ToggleSsoConfig(
        Guid id,
        [FromBody] ToggleSsoProviderRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.ToggleSsoConfigAsync(id, request, cancellationToken));
    }

    [HttpGet("biometric-devices")]
    [RequirePermission("integrations.read")]
    public async Task<ActionResult<IReadOnlyList<BiometricDeviceDto>>> GetBiometricDevices(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.GetBiometricDevicesAsync(cancellationToken));
    }

    [HttpPost("biometric-devices")]
    [RequirePermission("integrations.manage")]
    public async Task<ActionResult<BiometricDeviceDto>> CreateBiometricDevice(
        [FromBody] CreateBiometricDeviceRequest request,
        CancellationToken cancellationToken = default)
    {
        BiometricDeviceDto created = await _integrationsService.CreateBiometricDeviceAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBiometricDevices), new { id = created.Id }, created);
    }

    [HttpPost("biometric-devices/{id:guid}/sync")]
    [RequirePermission("integrations.manage")]
    public async Task<ActionResult<BiometricDeviceDto>> SyncBiometricDevice(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.SyncBiometricDeviceAsync(id, cancellationToken));
    }

    [HttpGet("gl-mappings")]
    [RequirePermission("integrations.read")]
    public async Task<ActionResult<IReadOnlyList<AccountingGlMappingDto>>> GetGlMappings(
        [FromQuery] string? targetSystem,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.GetGlMappingsAsync(targetSystem, cancellationToken));
    }

    [HttpPost("gl-mappings")]
    [RequirePermission("integrations.manage")]
    public async Task<ActionResult<AccountingGlMappingDto>> UpsertGlMapping(
        [FromBody] UpsertAccountingGlMappingRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.UpsertGlMappingAsync(request, cancellationToken));
    }

    [HttpDelete("gl-mappings/{id:guid}")]
    [RequirePermission("integrations.manage")]
    public async Task<IActionResult> DeleteGlMapping(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await _integrationsService.DeleteGlMappingAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("export-logs")]
    [RequirePermission("integrations.read")]
    public async Task<ActionResult<IReadOnlyList<AccountingExportLogDto>>> GetExportLogs(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.GetExportLogsAsync(cancellationToken));
    }

    [HttpPost("export-gl")]
    [RequirePermission("integrations.manage")]
    public async Task<ActionResult<AccountingExportLogDto>> RunGlExport(
        [FromBody] RunAccountingExportRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _integrationsService.RunGlExportAsync(request, cancellationToken));
    }
}
