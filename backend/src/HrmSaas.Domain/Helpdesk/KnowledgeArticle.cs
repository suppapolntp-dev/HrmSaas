using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Helpdesk;

public sealed class KnowledgeArticle : TenantCompanyEntity
{
    private KnowledgeArticle()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
    public string ContentMarkdown { get; private set; } = string.Empty;
    public bool IsPublished { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public int ViewCount { get; private set; }

    public static KnowledgeArticle Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string category,
        string title,
        string summary,
        string contentMarkdown,
        bool isPublished = true,
        DateTimeOffset? publishedAt = null,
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

        var entity = new KnowledgeArticle
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Category = category.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            Summary = summary.Trim(),
            ContentMarkdown = contentMarkdown.Trim(),
            IsPublished = isPublished,
            PublishedAt = isPublished ? (publishedAt ?? DateTimeOffset.UtcNow) : null,
            ViewCount = 0
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Publish(DateTimeOffset utcNow)
    {
        IsPublished = true;
        PublishedAt ??= utcNow;
        UpdatedAt = utcNow;
    }

    public void IncrementViews()
    {
        ViewCount++;
    }
}
