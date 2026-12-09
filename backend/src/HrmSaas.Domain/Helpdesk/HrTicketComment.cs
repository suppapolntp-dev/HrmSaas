using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Helpdesk;

public sealed class HrTicketComment : TenantCompanyEntity
{
    private HrTicketComment()
    {
    }

    public Guid TicketId { get; private set; }
    public Guid AuthorEmployeeId { get; private set; }
    public string CommentText { get; private set; } = string.Empty;
    public bool IsInternalNote { get; private set; }
    public DateTimeOffset PostedAt { get; private set; }

    public static HrTicketComment Create(
        Guid tenantId,
        Guid companyId,
        Guid ticketId,
        Guid authorEmployeeId,
        string commentText,
        bool isInternalNote,
        DateTimeOffset postedAt,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(commentText))
        {
            throw new ArgumentException("Comment text is required.", nameof(commentText));
        }

        var entity = new HrTicketComment
        {
            TenantId = tenantId,
            CompanyId = companyId,
            TicketId = ticketId,
            AuthorEmployeeId = authorEmployeeId,
            CommentText = commentText.Trim(),
            IsInternalNote = isInternalNote,
            PostedAt = postedAt
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
