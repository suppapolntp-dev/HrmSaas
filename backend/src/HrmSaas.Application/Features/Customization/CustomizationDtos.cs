namespace HrmSaas.Application.Features.Customization;

public sealed record CustomFieldDefinitionDto(
    Guid Id,
    string EntityName,
    string FieldKey,
    string DisplayLabel,
    string DataType,
    string ValidationSchemaJson,
    bool IsRequired,
    bool IsActive,
    int SortOrder,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateCustomFieldRequest(
    string EntityName,
    string FieldKey,
    string DisplayLabel,
    string DataType,
    string? ValidationSchemaJson,
    bool IsRequired,
    bool IsActive,
    int SortOrder);

public sealed record TenantWebhookDto(
    Guid Id,
    string Name,
    string TargetUrl,
    string EventTypesCsv,
    bool IsActive,
    DateTimeOffset? LastTriggeredAtUtc,
    DateTimeOffset CreatedAt);

public sealed record CreateTenantWebhookRequest(
    string Name,
    string TargetUrl,
    string EventTypesCsv,
    string? Secret,
    bool IsActive);

public sealed record TestTriggerWebhookRequest(
    string? EventType,
    string? PayloadJson);

public sealed record WebhookDeliveryLogDto(
    Guid Id,
    Guid WebhookId,
    string WebhookName,
    string EventType,
    string PayloadJson,
    int HttpStatusCode,
    string? ResponseBody,
    bool IsSuccess,
    DateTimeOffset AttemptedAtUtc);
