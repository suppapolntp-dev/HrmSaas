using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Engagement;

public sealed class EmployeeRecognition : TenantCompanyEntity
{
    private EmployeeRecognition()
    {
    }

    public Guid SenderEmployeeId { get; private set; }
    public Guid RecipientEmployeeId { get; private set; }
    public Guid BadgeId { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public int PointsAwarded { get; private set; }
    public bool IsPublic { get; private set; } = true;
    public DateTimeOffset SentAt { get; private set; }

    public static EmployeeRecognition Create(
        Guid tenantId,
        Guid companyId,
        Guid senderEmployeeId,
        Guid recipientEmployeeId,
        Guid badgeId,
        string message,
        int pointsAwarded,
        bool isPublic,
        DateTimeOffset sentAt,
        Guid? id = null)
    {
        if (senderEmployeeId == recipientEmployeeId)
        {
            throw new ArgumentException("Sender and recipient cannot be the same employee.", nameof(recipientEmployeeId));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Recognition message is required.", nameof(message));
        }

        var recognition = new EmployeeRecognition
        {
            TenantId = tenantId,
            CompanyId = companyId,
            SenderEmployeeId = senderEmployeeId,
            RecipientEmployeeId = recipientEmployeeId,
            BadgeId = badgeId,
            Message = message.Trim(),
            PointsAwarded = Math.Max(0, pointsAwarded),
            IsPublic = isPublic,
            SentAt = sentAt
        };

        if (id.HasValue)
        {
            recognition.Id = id.Value;
        }

        return recognition;
    }
}
