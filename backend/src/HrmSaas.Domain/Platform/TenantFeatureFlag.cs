using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Platform;

public sealed class TenantFeatureFlag : AuditableEntity
{
    private TenantFeatureFlag()
    {
    }

    public Guid TenantId { get; private set; }
    public string ModuleKey { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }
    public string? UpdatedReason { get; private set; }

    public static TenantFeatureFlag Create(
        Guid tenantId,
        string moduleKey,
        bool isEnabled,
        string? updatedReason = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(moduleKey))
        {
            throw new ArgumentException("Module key is required.", nameof(moduleKey));
        }

        var entity = new TenantFeatureFlag
        {
            TenantId = tenantId,
            ModuleKey = moduleKey.Trim().ToLowerInvariant(),
            IsEnabled = isEnabled,
            UpdatedReason = string.IsNullOrWhiteSpace(updatedReason) ? null : updatedReason.Trim()
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void SetEnabled(bool isEnabled, string? updatedReason, DateTimeOffset utcNow)
    {
        IsEnabled = isEnabled;
        UpdatedReason = string.IsNullOrWhiteSpace(updatedReason) ? null : updatedReason.Trim();
        UpdatedAt = utcNow;
    }
}
