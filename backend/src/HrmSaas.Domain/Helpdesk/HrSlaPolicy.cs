using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Helpdesk;

public static class HelpdeskCategory
{
    public const string Payroll = "PAYROLL";
    public const string Benefits = "BENEFITS";
    public const string Leave = "LEAVE";
    public const string ItAccess = "IT_ACCESS";
    public const string DocumentRequest = "DOCUMENT_REQUEST";
    public const string General = "GENERAL";
}

public static class HelpdeskPriority
{
    public const string Low = "LOW";
    public const string Normal = "NORMAL";
    public const string High = "HIGH";
    public const string Urgent = "URGENT";
}

public sealed class HrSlaPolicy : TenantCompanyEntity
{
    private HrSlaPolicy()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = HelpdeskCategory.General;
    public string Priority { get; private set; } = HelpdeskPriority.Normal;
    public int FirstResponseHours { get; private set; }
    public int ResolutionHours { get; private set; }
    public bool IsActive { get; private set; }

    public static HrSlaPolicy Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        string category,
        string priority,
        int firstResponseHours,
        int resolutionHours,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code is required.", nameof(code));
        }

        if (firstResponseHours <= 0 || resolutionHours < firstResponseHours)
        {
            throw new ArgumentException("Invalid SLA hour targets.");
        }

        var entity = new HrSlaPolicy
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Category = category.Trim().ToUpperInvariant(),
            Priority = priority.Trim().ToUpperInvariant(),
            FirstResponseHours = firstResponseHours,
            ResolutionHours = resolutionHours,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
