using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Engagement;

public sealed class RecognitionBadge : TenantCompanyEntity
{
    private RecognitionBadge()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string CoreValue { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int PointsReward { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static RecognitionBadge Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        string coreValue,
        string description,
        int pointsReward,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Badge code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Badge name is required.", nameof(name));
        }

        if (pointsReward < 0)
        {
            throw new ArgumentException("Points reward cannot be negative.", nameof(pointsReward));
        }

        var badge = new RecognitionBadge
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            CoreValue = coreValue?.Trim() ?? string.Empty,
            Description = description?.Trim() ?? string.Empty,
            PointsReward = pointsReward,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            badge.Id = id.Value;
        }

        return badge;
    }

    public void Update(
        string name,
        string coreValue,
        string description,
        int pointsReward,
        bool isActive,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Badge name is required.", nameof(name));
        }

        if (pointsReward < 0)
        {
            throw new ArgumentException("Points reward cannot be negative.", nameof(pointsReward));
        }

        Name = name.Trim();
        CoreValue = coreValue?.Trim() ?? string.Empty;
        Description = description?.Trim() ?? string.Empty;
        PointsReward = pointsReward;
        IsActive = isActive;
        UpdatedAt = utcNow;
    }
}
