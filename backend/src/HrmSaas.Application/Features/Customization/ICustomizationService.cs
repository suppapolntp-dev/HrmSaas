namespace HrmSaas.Application.Features.Customization;

public interface ICustomizationService
{
    Task<IReadOnlyList<CustomFieldDefinitionDto>> GetCustomFieldsAsync(
        string? entityName,
        CancellationToken cancellationToken = default);

    Task<CustomFieldDefinitionDto> CreateCustomFieldAsync(
        CreateCustomFieldRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomFieldDefinitionDto> ToggleCustomFieldActiveAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task DeleteCustomFieldAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TenantWebhookDto>> GetWebhooksAsync(
        CancellationToken cancellationToken = default);

    Task<TenantWebhookDto> CreateWebhookAsync(
        CreateTenantWebhookRequest request,
        CancellationToken cancellationToken = default);

    Task<TenantWebhookDto> ToggleWebhookActiveAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<WebhookDeliveryLogDto> TestTriggerWebhookAsync(
        Guid id,
        TestTriggerWebhookRequest? request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookDeliveryLogDto>> GetWebhookDeliveryLogsAsync(
        Guid? webhookId,
        CancellationToken cancellationToken = default);
}
