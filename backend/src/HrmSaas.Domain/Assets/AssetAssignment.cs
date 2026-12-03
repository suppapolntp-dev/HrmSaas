using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Assets;

public sealed class AssetAssignment : TenantCompanyEntity
{
    private AssetAssignment()
    {
    }

    public Guid AssetId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public Guid AssignedByEmployeeId { get; private set; }
    public DateTimeOffset AssignedAt { get; private set; }
    public DateOnly? ExpectedReturnDate { get; private set; }
    public DateTimeOffset? ReturnedAt { get; private set; }
    public string ConditionOnAssign { get; private set; } = "GOOD";
    public string? ConditionOnReturn { get; private set; }
    public string? Notes { get; private set; }

    public static AssetAssignment Create(
        Guid tenantId,
        Guid companyId,
        Guid assetId,
        Guid employeeId,
        Guid assignedByEmployeeId,
        DateTimeOffset assignedAt,
        DateOnly? expectedReturnDate,
        string conditionOnAssign,
        string? notes,
        Guid? id = null)
    {
        var assignment = new AssetAssignment
        {
            TenantId = tenantId,
            CompanyId = companyId,
            AssetId = assetId,
            EmployeeId = employeeId,
            AssignedByEmployeeId = assignedByEmployeeId,
            AssignedAt = assignedAt,
            ExpectedReturnDate = expectedReturnDate,
            ConditionOnAssign = string.IsNullOrWhiteSpace(conditionOnAssign)
                ? "GOOD"
                : conditionOnAssign.Trim().ToUpperInvariant(),
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            assignment.Id = id.Value;
        }

        return assignment;
    }

    public Result RecordReturn(string conditionOnReturn, string? notes, DateTimeOffset utcNow)
    {
        if (ReturnedAt.HasValue)
        {
            return Result.Failure(DomainErrors.Assets.AssignmentAlreadyReturned);
        }

        ReturnedAt = utcNow;
        ConditionOnReturn = string.IsNullOrWhiteSpace(conditionOnReturn)
            ? "GOOD"
            : conditionOnReturn.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(notes))
        {
            Notes = notes.Trim();
        }

        UpdatedAt = utcNow;
        return Result.Success();
    }
}
