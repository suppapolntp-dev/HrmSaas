using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Engagement;

public sealed class AnnouncementReadReceipt : TenantCompanyEntity
{
    private AnnouncementReadReceipt()
    {
    }

    public Guid AnnouncementId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public DateTimeOffset ReadAt { get; private set; }
    public DateTimeOffset? AcknowledgedAt { get; private set; }

    public static AnnouncementReadReceipt Create(
        Guid tenantId,
        Guid companyId,
        Guid announcementId,
        Guid employeeId,
        DateTimeOffset readAt,
        DateTimeOffset? acknowledgedAt = null,
        Guid? id = null)
    {
        var entity = new AnnouncementReadReceipt
        {
            TenantId = tenantId,
            CompanyId = companyId,
            AnnouncementId = announcementId,
            EmployeeId = employeeId,
            ReadAt = readAt,
            AcknowledgedAt = acknowledgedAt
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Acknowledge(DateTimeOffset utcNow)
    {
        AcknowledgedAt ??= utcNow;
        UpdatedAt = utcNow;
    }
}
