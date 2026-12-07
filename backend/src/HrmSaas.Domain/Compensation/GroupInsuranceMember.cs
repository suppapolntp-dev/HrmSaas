using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compensation;

public static class InsuranceMemberType
{
    public const string Employee = "EMPLOYEE";
    public const string Spouse = "SPOUSE";
    public const string Child = "CHILD";
}

public static class InsuranceMemberStatus
{
    public const string Active = "ACTIVE";
    public const string Terminated = "TERMINATED";
}

public sealed class GroupInsuranceMember : TenantCompanyEntity
{
    private GroupInsuranceMember()
    {
    }

    public Guid PolicyId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public string MemberType { get; private set; } = InsuranceMemberType.Employee;
    public string MemberName { get; private set; } = string.Empty;
    public string? NationalIdLast4 { get; private set; }
    public DateOnly EnrolledDate { get; private set; }
    public DateOnly? TerminatedDate { get; private set; }
    public string Status { get; private set; } = InsuranceMemberStatus.Active;

    public static GroupInsuranceMember Create(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        Guid employeeId,
        string memberType,
        string memberName,
        string? nationalIdLast4,
        DateOnly enrolledDate,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(memberName))
        {
            throw new ArgumentException("Member name is required.", nameof(memberName));
        }

        var member = new GroupInsuranceMember
        {
            TenantId = tenantId,
            CompanyId = companyId,
            PolicyId = policyId,
            EmployeeId = employeeId,
            MemberType = string.IsNullOrWhiteSpace(memberType)
                ? InsuranceMemberType.Employee
                : memberType.Trim().ToUpperInvariant(),
            MemberName = memberName.Trim(),
            NationalIdLast4 = string.IsNullOrWhiteSpace(nationalIdLast4) ? null : nationalIdLast4.Trim(),
            EnrolledDate = enrolledDate,
            Status = InsuranceMemberStatus.Active
        };

        if (id.HasValue)
        {
            member.Id = id.Value;
        }

        return member;
    }

    public Result Terminate(DateOnly terminatedDate, DateTimeOffset utcNow)
    {
        if (Status == InsuranceMemberStatus.Terminated)
        {
            return Result.Failure(DomainErrors.Compensation.InvalidInsuranceMemberTransition);
        }

        Status = InsuranceMemberStatus.Terminated;
        TerminatedDate = terminatedDate;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
