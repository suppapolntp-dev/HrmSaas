using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Engagement;

public static class AnnouncementCategory
{
    public const string General = "GENERAL";
    public const string Policy = "POLICY";
    public const string Event = "EVENT";
    public const string Urgent = "URGENT";
    public const string HrUpdate = "HR_UPDATE";
}

public sealed class CompanyAnnouncement : TenantCompanyEntity
{
    private CompanyAnnouncement()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Category { get; private set; } = AnnouncementCategory.General;
    public string ContentMarkdown { get; private set; } = string.Empty;
    public bool IsPinned { get; private set; }
    public bool RequiresAcknowledgement { get; private set; }
    public Guid? TargetBranchId { get; private set; }
    public Guid PublishedByEmployeeId { get; private set; }
    public DateTimeOffset PublishedAt { get; private set; }
    public DateTimeOffset? ExpiresAt { get; private set; }

    public static CompanyAnnouncement Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string title,
        string category,
        string contentMarkdown,
        bool isPinned,
        bool requiresAcknowledgement,
        Guid? targetBranchId,
        Guid publishedByEmployeeId,
        DateTimeOffset publishedAt,
        DateTimeOffset? expiresAt = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var entity = new CompanyAnnouncement
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            Category = category.Trim().ToUpperInvariant(),
            ContentMarkdown = contentMarkdown.Trim(),
            IsPinned = isPinned,
            RequiresAcknowledgement = requiresAcknowledgement,
            TargetBranchId = targetBranchId,
            PublishedByEmployeeId = publishedByEmployeeId,
            PublishedAt = publishedAt,
            ExpiresAt = expiresAt
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
