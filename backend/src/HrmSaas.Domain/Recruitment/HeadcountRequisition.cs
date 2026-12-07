using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Recruitment;

public static class RequisitionStatus
{
    public const string Draft = "DRAFT";
    public const string PendingApproval = "PENDING_APPROVAL";
    public const string Approved = "APPROVED";
    public const string Rejected = "REJECTED";
    public const string Filled = "FILLED";
}

public sealed class HeadcountRequisition : TenantCompanyEntity
{
    private HeadcountRequisition()
    {
    }

    public string RequisitionNumber { get; private set; } = string.Empty;
    public Guid DepartmentId { get; private set; }
    public Guid PositionId { get; private set; }
    public Guid RequestedByEmployeeId { get; private set; }
    public int HeadcountCount { get; private set; }
    public string EmploymentType { get; private set; } = "FULL_TIME";
    public string Justification { get; private set; } = string.Empty;
    public DateOnly TargetStartDate { get; private set; }
    public string Status { get; private set; } = RequisitionStatus.PendingApproval;
    public Guid? ApprovedByEmployeeId { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public string? RejectionReason { get; private set; }
    public uint RowVersion { get; private set; }

    public static HeadcountRequisition Create(
        Guid tenantId,
        Guid companyId,
        string requisitionNumber,
        Guid departmentId,
        Guid positionId,
        Guid requestedByEmployeeId,
        int headcountCount,
        string employmentType,
        string justification,
        DateOnly targetStartDate,
        bool submitImmediately = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(requisitionNumber))
        {
            throw new ArgumentException("Requisition number is required.", nameof(requisitionNumber));
        }

        if (headcountCount <= 0)
        {
            throw new ArgumentException("Headcount count must be greater than zero.", nameof(headcountCount));
        }

        if (string.IsNullOrWhiteSpace(justification))
        {
            throw new ArgumentException("Justification is required.", nameof(justification));
        }

        var entity = new HeadcountRequisition
        {
            TenantId = tenantId,
            CompanyId = companyId,
            RequisitionNumber = requisitionNumber.Trim().ToUpperInvariant(),
            DepartmentId = departmentId,
            PositionId = positionId,
            RequestedByEmployeeId = requestedByEmployeeId,
            HeadcountCount = headcountCount,
            EmploymentType = string.IsNullOrWhiteSpace(employmentType)
                ? "FULL_TIME"
                : employmentType.Trim().ToUpperInvariant(),
            Justification = justification.Trim(),
            TargetStartDate = targetStartDate,
            Status = submitImmediately ? RequisitionStatus.PendingApproval : RequisitionStatus.Draft
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public Result Approve(Guid approverEmployeeId, DateTimeOffset utcNow)
    {
        if (Status != RequisitionStatus.PendingApproval && Status != RequisitionStatus.Draft)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidRequisitionTransition);
        }

        Status = RequisitionStatus.Approved;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAt = utcNow;
        RejectionReason = null;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Reject(Guid approverEmployeeId, string? reason, DateTimeOffset utcNow)
    {
        if (Status != RequisitionStatus.PendingApproval && Status != RequisitionStatus.Draft)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidRequisitionTransition);
        }

        Status = RequisitionStatus.Rejected;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAt = utcNow;
        RejectionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
