using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Integrations;

public static class BiometricVendor
{
    public const string ZkTeco = "ZKTECO";
    public const string Hip = "HIP";
    public const string Other = "OTHER";
}

public sealed class BiometricDevice : TenantCompanyEntity
{
    private BiometricDevice()
    {
    }

    public string DeviceCode { get; private set; } = string.Empty;
    public string DeviceName { get; private set; } = string.Empty;
    public string Vendor { get; private set; } = BiometricVendor.ZkTeco;
    public Guid? BranchId { get; private set; }
    public string? IpAddress { get; private set; }
    public string WebhookSecretHash { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset? LastSyncAtUtc { get; private set; }

    public static BiometricDevice Create(
        Guid tenantId,
        Guid companyId,
        string deviceCode,
        string deviceName,
        string vendor,
        Guid? branchId,
        string? ipAddress,
        string webhookSecretHash,
        bool isActive = true,
        DateTimeOffset? lastSyncAtUtc = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(deviceCode))
        {
            throw new ArgumentException("Device code is required.", nameof(deviceCode));
        }

        if (string.IsNullOrWhiteSpace(deviceName))
        {
            throw new ArgumentException("Device name is required.", nameof(deviceName));
        }

        string normalizedVendor = vendor.Trim().ToUpperInvariant();
        if (normalizedVendor != BiometricVendor.ZkTeco &&
            normalizedVendor != BiometricVendor.Hip &&
            normalizedVendor != BiometricVendor.Other)
        {
            throw new ArgumentException("Invalid biometric vendor.", nameof(vendor));
        }

        if (string.IsNullOrWhiteSpace(webhookSecretHash))
        {
            throw new ArgumentException("Webhook secret hash is required.", nameof(webhookSecretHash));
        }

        var entity = new BiometricDevice
        {
            TenantId = tenantId,
            CompanyId = companyId,
            DeviceCode = deviceCode.Trim().ToUpperInvariant(),
            DeviceName = deviceName.Trim(),
            Vendor = normalizedVendor,
            BranchId = branchId,
            IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim(),
            WebhookSecretHash = webhookSecretHash.Trim(),
            IsActive = isActive,
            LastSyncAtUtc = lastSyncAtUtc
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Update(
        string deviceName,
        string vendor,
        Guid? branchId,
        string? ipAddress,
        bool isActive,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
        {
            throw new ArgumentException("Device name is required.", nameof(deviceName));
        }

        string normalizedVendor = vendor.Trim().ToUpperInvariant();
        if (normalizedVendor != BiometricVendor.ZkTeco &&
            normalizedVendor != BiometricVendor.Hip &&
            normalizedVendor != BiometricVendor.Other)
        {
            throw new ArgumentException("Invalid biometric vendor.", nameof(vendor));
        }

        DeviceName = deviceName.Trim();
        Vendor = normalizedVendor;
        BranchId = branchId;
        IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();
        IsActive = isActive;
        UpdatedAt = utcNow;
    }

    public void MarkSynced(DateTimeOffset utcNow)
    {
        LastSyncAtUtc = utcNow;
        UpdatedAt = utcNow;
    }

    public void SetActive(bool isActive, DateTimeOffset utcNow)
    {
        IsActive = isActive;
        UpdatedAt = utcNow;
    }
}
