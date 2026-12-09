using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Contingent;

public static class ProjectTimesheetStatus
{
    public const string Submitted = "SUBMITTED";
    public const string Approved = "APPROVED";
    public const string Invoiced = "INVOICED";
    public const string Rejected = "REJECTED";
}

public sealed class ProjectTimesheet : TenantCompanyEntity
{
    private ProjectTimesheet()
    {
    }

    public Guid ContractorContractId { get; private set; }
    public string ProjectCode { get; private set; } = string.Empty;
    public string ProjectName { get; private set; } = string.Empty;
    public DateOnly WorkDate { get; private set; }
    public decimal HoursWorked { get; private set; }
    public decimal BillableAmount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string Status { get; private set; } = ProjectTimesheetStatus.Submitted;
    public DateTimeOffset? ApprovedAt { get; private set; }

    public static ProjectTimesheet Create(
        Guid tenantId,
        Guid companyId,
        Guid contractorContractId,
        string projectCode,
        string projectName,
        DateOnly workDate,
        decimal hoursWorked,
        decimal billableAmount,
        string description,
        Guid? id = null)
    {
        if (hoursWorked <= 0m || billableAmount < 0m)
        {
            throw new ArgumentException("Hours worked must be positive and billable amount cannot be negative.");
        }

        var entity = new ProjectTimesheet
        {
            TenantId = tenantId,
            CompanyId = companyId,
            ContractorContractId = contractorContractId,
            ProjectCode = projectCode.Trim().ToUpperInvariant(),
            ProjectName = projectName.Trim(),
            WorkDate = workDate,
            HoursWorked = hoursWorked,
            BillableAmount = billableAmount,
            Description = description.Trim(),
            Status = ProjectTimesheetStatus.Submitted
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Approve(DateTimeOffset utcNow)
    {
        Status = ProjectTimesheetStatus.Approved;
        ApprovedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
