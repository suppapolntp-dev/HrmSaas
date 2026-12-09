using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Customization;

public sealed class WebhookDeliveryLog : TenantCompanyEntity
{
    private WebhookDeliveryLog()
    {
    }

    public Guid WebhookId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string PayloadJson { get; private set; } = "{}";
    public int HttpStatusCode { get; private set; }
    public string? ResponseBody { get; private set; }
    public bool IsSuccess { get; private set; }
    public DateTimeOffset AttemptedAtUtc { get; private set; }

    public static WebhookDeliveryLog Create(
        Guid tenantId,
        Guid companyId,
        Guid webhookId,
        string eventType,
        string payloadJson,
        int httpStatusCode,
        string? responseBody,
        bool isSuccess,
        DateTimeOffset attemptedAtUtc,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(eventType))
        {
            throw new ArgumentException("Event type is required.", nameof(eventType));
        }

        var entity = new WebhookDeliveryLog
        {
            TenantId = tenantId,
            CompanyId = companyId,
            WebhookId = webhookId,
            EventType = eventType.Trim(),
            PayloadJson = string.IsNullOrWhiteSpace(payloadJson) ? "{}" : payloadJson.Trim(),
            HttpStatusCode = httpStatusCode,
            ResponseBody = string.IsNullOrWhiteSpace(responseBody) ? null : responseBody.Trim(),
            IsSuccess = isSuccess,
            AttemptedAtUtc = attemptedAtUtc
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
