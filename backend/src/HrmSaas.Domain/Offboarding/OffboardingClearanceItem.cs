using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Offboarding;

public static class ClearanceDepartmentCode
{
    public const string Hr = "HR";
    public const string It = "IT";
    public const string Finance = "FINANCE";
    public const string Admin = "ADMIN";
    public const string Manager = "MANAGER";
}

public static class ClearanceItemStatus
{
    public const string Pending = "PENDING";
    public const string Cleared = "CLEARED";
    public const string Waived = "WAIVED";
    public const string IssueReported = "ISSUE_REPORTED";
}

public sealed class OffboardingClearanceItem : TenantCompanyEntity
{
    private OffboardingClearanceItem()
    {
    }

    public Guid OffboardingCaseId { get; private set; }
    public string DepartmentCode { get; private set; } = ClearanceDepartmentCode.Hr;
    public string ItemTitle { get; private set; } = string.Empty;
    public Guid? AssetAssignmentId { get; private set; }
    public Guid? AssignedToEmployeeId { get; private set; }
    public string Status { get; private set; } = ClearanceItemStatus.Pending;
    public Guid? ClearedByEmployeeId { get; private set; }
    public DateTimeOffset? ClearedAt { get; private set; }
    public string? Remarks { get; private set; }

    public static OffboardingClearanceItem Create(
        Guid tenantId,
        Guid companyId,
        Guid offboardingCaseId,
        string departmentCode,
        string itemTitle,
        Guid? assetAssignmentId = null,
        Guid? assignedToEmployeeId = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(itemTitle))
        {
            throw new ArgumentException("Item title is required.", nameof(itemTitle));
        }

        var entity = new OffboardingClearanceItem
        {
            TenantId = tenantId,
            CompanyId = companyId,
            OffboardingCaseId = offboardingCaseId,
            DepartmentCode = departmentCode.Trim().ToUpperInvariant(),
            ItemTitle = itemTitle.Trim(),
            AssetAssignmentId = assetAssignmentId,
            AssignedToEmployeeId = assignedToEmployeeId,
            Status = ClearanceItemStatus.Pending
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Clear(Guid clearedByEmployeeId, string? remarks, DateTimeOffset utcNow)
    {
        Status = ClearanceItemStatus.Cleared;
        ClearedByEmployeeId = clearedByEmployeeId;
        ClearedAt = utcNow;
        Remarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim();
        UpdatedAt = utcNow;
    }

    public void Waive(Guid clearedByEmployeeId, string? remarks, DateTimeOffset utcNow)
    {
        Status = ClearanceItemStatus.Waived;
        ClearedByEmployeeId = clearedByEmployeeId;
        ClearedAt = utcNow;
        Remarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim();
        UpdatedAt = utcNow;
    }

    public void ReportIssue(string remarks, DateTimeOffset utcNow)
    {
        Status = ClearanceItemStatus.IssueReported;
        Remarks = string.IsNullOrWhiteSpace(remarks) ? "Issue reported" : remarks.Trim();
        UpdatedAt = utcNow;
    }
}
