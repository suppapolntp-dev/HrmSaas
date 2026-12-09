using HrmSaas.Application.Features.Customization;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/settings")]
[Authorize]
[RequirePermission("settings.customization.manage")]
public sealed class CustomizationController : ControllerBase
{
    private readonly ICustomizationService _customizationService;

    public CustomizationController(ICustomizationService customizationService)
    {
        _customizationService = customizationService;
    }

    [HttpGet("custom-fields")]
    public async Task<ActionResult<IReadOnlyList<CustomFieldDefinitionDto>>> GetCustomFields(
        [FromQuery] string? entityName,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _customizationService.GetCustomFieldsAsync(entityName, cancellationToken));
    }

    [HttpPost("custom-fields")]
    public async Task<ActionResult<CustomFieldDefinitionDto>> CreateCustomField(
        [FromBody] CreateCustomFieldRequest request,
        CancellationToken cancellationToken = default)
    {
        CustomFieldDefinitionDto created = await _customizationService.CreateCustomFieldAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCustomFields), new { id = created.Id }, created);
    }

    [HttpPost("custom-fields/{id:guid}/toggle")]
    public async Task<ActionResult<CustomFieldDefinitionDto>> ToggleCustomFieldActive(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _customizationService.ToggleCustomFieldActiveAsync(id, cancellationToken));
    }

    [HttpDelete("custom-fields/{id:guid}")]
    public async Task<IActionResult> DeleteCustomField(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await _customizationService.DeleteCustomFieldAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("webhooks")]
    public async Task<ActionResult<IReadOnlyList<TenantWebhookDto>>> GetWebhooks(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _customizationService.GetWebhooksAsync(cancellationToken));
    }

    [HttpPost("webhooks")]
    public async Task<ActionResult<TenantWebhookDto>> CreateWebhook(
        [FromBody] CreateTenantWebhookRequest request,
        CancellationToken cancellationToken = default)
    {
        TenantWebhookDto created = await _customizationService.CreateWebhookAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetWebhooks), new { id = created.Id }, created);
    }

    [HttpPost("webhooks/{id:guid}/toggle")]
    public async Task<ActionResult<TenantWebhookDto>> ToggleWebhookActive(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _customizationService.ToggleWebhookActiveAsync(id, cancellationToken));
    }

    [HttpPost("webhooks/{id:guid}/test")]
    public async Task<ActionResult<WebhookDeliveryLogDto>> TestTriggerWebhook(
        Guid id,
        [FromBody] TestTriggerWebhookRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _customizationService.TestTriggerWebhookAsync(id, request, cancellationToken));
    }

    [HttpGet("webhooks/logs")]
    public async Task<ActionResult<IReadOnlyList<WebhookDeliveryLogDto>>> GetWebhookDeliveryLogs(
        [FromQuery] Guid? webhookId,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _customizationService.GetWebhookDeliveryLogsAsync(webhookId, cancellationToken));
    }
}
