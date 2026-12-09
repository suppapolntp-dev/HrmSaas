using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Integrations;

public static class SsoProviderType
{
    public const string Oidc = "OIDC";
    public const string Saml = "SAML";
}

public sealed class SsoProviderConfig : TenantCompanyEntity
{
    private SsoProviderConfig()
    {
    }

    public string ProviderType { get; private set; } = SsoProviderType.Oidc;
    public string DisplayName { get; private set; } = string.Empty;
    public string IssuerUrl { get; private set; } = string.Empty;
    public string ClientId { get; private set; } = string.Empty;
    public string? MetadataUrl { get; private set; }
    public bool IsEnabled { get; private set; }
    public bool AutoProvisionUsers { get; private set; }

    public static SsoProviderConfig Create(
        Guid tenantId,
        Guid companyId,
        string providerType,
        string displayName,
        string issuerUrl,
        string clientId,
        string? metadataUrl = null,
        bool isEnabled = false,
        bool autoProvisionUsers = false,
        Guid? id = null)
    {
        string normalizedType = providerType.Trim().ToUpperInvariant();
        if (normalizedType != SsoProviderType.Oidc && normalizedType != SsoProviderType.Saml)
        {
            throw new ArgumentException("Invalid SSO provider type.", nameof(providerType));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        if (string.IsNullOrWhiteSpace(issuerUrl))
        {
            throw new ArgumentException("Issuer URL is required.", nameof(issuerUrl));
        }

        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentException("Client ID is required.", nameof(clientId));
        }

        var entity = new SsoProviderConfig
        {
            TenantId = tenantId,
            CompanyId = companyId,
            ProviderType = normalizedType,
            DisplayName = displayName.Trim(),
            IssuerUrl = issuerUrl.Trim(),
            ClientId = clientId.Trim(),
            MetadataUrl = string.IsNullOrWhiteSpace(metadataUrl) ? null : metadataUrl.Trim(),
            IsEnabled = isEnabled,
            AutoProvisionUsers = autoProvisionUsers
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Update(
        string displayName,
        string issuerUrl,
        string clientId,
        string? metadataUrl,
        bool isEnabled,
        bool autoProvisionUsers,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        if (string.IsNullOrWhiteSpace(issuerUrl))
        {
            throw new ArgumentException("Issuer URL is required.", nameof(issuerUrl));
        }

        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentException("Client ID is required.", nameof(clientId));
        }

        DisplayName = displayName.Trim();
        IssuerUrl = issuerUrl.Trim();
        ClientId = clientId.Trim();
        MetadataUrl = string.IsNullOrWhiteSpace(metadataUrl) ? null : metadataUrl.Trim();
        IsEnabled = isEnabled;
        AutoProvisionUsers = autoProvisionUsers;
        UpdatedAt = utcNow;
    }

    public void SetEnabled(bool isEnabled, DateTimeOffset utcNow)
    {
        IsEnabled = isEnabled;
        UpdatedAt = utcNow;
    }
}
