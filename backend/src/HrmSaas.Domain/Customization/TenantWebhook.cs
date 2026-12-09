using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Customization;

public sealed class TenantWebhook : TenantCompanyEntity
{
    private TenantWebhook()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string TargetUrl { get; private set; } = string.Empty;
    public string EventTypesCsv { get; private set; } = string.Empty;
    public string SecretHash { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset? LastTriggeredAtUtc { get; private set; }

    public static TenantWebhook Create(
        Guid tenantId,
        Guid companyId,
        string name,
        string targetUrl,
        string eventTypesCsv,
        string secretHash,
        bool isActive = true,
        DateTimeOffset? lastTriggeredAtUtc = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Webhook name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(targetUrl))
        {
            throw new ArgumentException("Target URL is required.", nameof(targetUrl));
        }

        if (string.IsNullOrWhiteSpace(eventTypesCsv))
        {
            throw new ArgumentException("Event types CSV is required.", nameof(eventTypesCsv));
        }

        if (string.IsNullOrWhiteSpace(secretHash))
        {
            throw new ArgumentException("Secret hash is required.", nameof(secretHash));
        }

        var entity = new TenantWebhook
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Name = name.Trim(),
            TargetUrl = targetUrl.Trim(),
            EventTypesCsv = eventTypesCsv.Trim(),
            SecretHash = secretHash.Trim(),
            IsActive = isActive,
            LastTriggeredAtUtc = lastTriggeredAtUtc
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Update(
        string name,
        string targetUrl,
        string eventTypesCsv,
        bool isActive,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Webhook name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(targetUrl))
        {
            throw new ArgumentException("Target URL is required.", nameof(targetUrl));
        }

        if (string.IsNullOrWhiteSpace(eventTypesCsv))
        {
            throw new ArgumentException("Event types CSV is required.", nameof(eventTypesCsv));
        }

        Name = name.Trim();
        TargetUrl = targetUrl.Trim();
        EventTypesCsv = eventTypesCsv.Trim();
        IsActive = isActive;
        UpdatedAt = utcNow;
    }

    public void MarkTriggered(DateTimeOffset utcNow)
    {
        LastTriggeredAtUtc = utcNow;
        UpdatedAt = utcNow;
    }
}
