using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Assets;

public static class AssetCategory
{
    public const string ItEquipment = "IT_EQUIPMENT";
    public const string Vehicle = "VEHICLE";
    public const string AccessCard = "ACCESS_CARD";
    public const string OfficeGear = "OFFICE_GEAR";
    public const string Uniform = "UNIFORM";
}

public static class AssetStatus
{
    public const string Available = "AVAILABLE";
    public const string Assigned = "ASSIGNED";
    public const string Maintenance = "MAINTENANCE";
    public const string Retired = "RETIRED";
}

public sealed class CompanyAsset : TenantCompanyEntity
{
    private CompanyAsset()
    {
    }

    public string AssetTag { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = AssetCategory.ItEquipment;
    public string? SerialNumber { get; private set; }
    public DateOnly? PurchaseDate { get; private set; }
    public decimal? PurchaseCost { get; private set; }
    public string Status { get; private set; } = AssetStatus.Available;
    public Guid? CurrentHolderEmployeeId { get; private set; }
    public uint RowVersion { get; private set; }

    public static CompanyAsset Create(
        Guid tenantId,
        Guid companyId,
        string assetTag,
        string name,
        string category,
        string? serialNumber,
        DateOnly? purchaseDate,
        decimal? purchaseCost,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(assetTag))
        {
            throw new ArgumentException("Asset tag is required.", nameof(assetTag));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Asset name is required.", nameof(name));
        }

        var asset = new CompanyAsset
        {
            TenantId = tenantId,
            CompanyId = companyId,
            AssetTag = assetTag.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Category = string.IsNullOrWhiteSpace(category)
                ? AssetCategory.ItEquipment
                : category.Trim().ToUpperInvariant(),
            SerialNumber = string.IsNullOrWhiteSpace(serialNumber) ? null : serialNumber.Trim(),
            PurchaseDate = purchaseDate,
            PurchaseCost = purchaseCost,
            Status = AssetStatus.Available
        };

        if (id.HasValue)
        {
            asset.Id = id.Value;
        }

        return asset;
    }

    public Result AssignTo(Guid employeeId, DateTimeOffset utcNow)
    {
        if (Status != AssetStatus.Available)
        {
            return Result.Failure(DomainErrors.Assets.AssetNotAvailable);
        }

        CurrentHolderEmployeeId = employeeId;
        Status = AssetStatus.Assigned;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result ReturnFromEmployee(bool sendToMaintenance, DateTimeOffset utcNow)
    {
        if (Status != AssetStatus.Assigned)
        {
            return Result.Failure(DomainErrors.Assets.AssetNotAssigned);
        }

        CurrentHolderEmployeeId = null;
        Status = sendToMaintenance ? AssetStatus.Maintenance : AssetStatus.Available;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
