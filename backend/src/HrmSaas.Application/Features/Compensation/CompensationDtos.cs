namespace HrmSaas.Application.Features.Compensation;

public sealed record SalaryStructureDto(
    Guid Id,
    Guid JobGradeId,
    string JobGradeCode,
    string JobGradeName,
    string Code,
    string Name,
    string Currency,
    decimal MinSalary,
    decimal MidSalary,
    decimal MaxSalary,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool IsActive);

public sealed record CreateSalaryStructureRequest(
    Guid JobGradeId,
    string Code,
    string Name,
    string Currency,
    decimal MinSalary,
    decimal MidSalary,
    decimal MaxSalary,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool IsActive);

public sealed record WelfarePolicyDto(
    Guid Id,
    string Code,
    string Name,
    string Category,
    decimal AnnualLimitAmount,
    Guid? JobGradeId,
    string? JobGradeName,
    int MinTenureMonths,
    bool RequiresReceipt,
    bool IsActive);

public sealed record CreateWelfarePolicyRequest(
    string Code,
    string Name,
    string Category,
    decimal AnnualLimitAmount,
    Guid? JobGradeId,
    int MinTenureMonths,
    bool RequiresReceipt,
    bool IsActive);

public sealed record WelfareClaimDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    Guid WelfarePolicyId,
    string PolicyCode,
    string PolicyName,
    DateOnly ClaimDate,
    decimal Amount,
    string Description,
    string? ReceiptUrl,
    string Status,
    DateTimeOffset? ApprovedAt,
    DateTimeOffset? PaidAt,
    string? RejectionReason);

public sealed record SubmitWelfareClaimRequest(
    Guid WelfarePolicyId,
    DateOnly ClaimDate,
    decimal Amount,
    string Description,
    string? ReceiptUrl);

public sealed record DecideWelfareClaimRequest(
    bool Approve,
    string? RejectionReason);

public sealed record GroupInsurancePolicyDto(
    Guid Id,
    string PolicyNumber,
    string ProviderName,
    string PlanName,
    DateOnly CoverageStartDate,
    DateOnly CoverageEndDate,
    decimal EmployerPremiumMonthly,
    bool IsActive);

public sealed record CreateGroupInsurancePolicyRequest(
    string PolicyNumber,
    string ProviderName,
    string PlanName,
    DateOnly CoverageStartDate,
    DateOnly CoverageEndDate,
    decimal EmployerPremiumMonthly,
    bool IsActive);

public sealed record GroupInsuranceMemberDto(
    Guid Id,
    Guid PolicyId,
    string PolicyNumber,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string MemberType,
    string MemberName,
    string? NationalIdLast4,
    DateOnly EnrolledDate,
    DateOnly? TerminatedDate,
    string Status);

public sealed record EnrollInsuranceMemberRequest(
    Guid PolicyId,
    Guid EmployeeId,
    string MemberType,
    string MemberName,
    string? NationalIdLast4,
    DateOnly EnrolledDate);

public sealed record TerminateInsuranceMemberRequest(
    DateOnly TerminatedDate);

public sealed record EmployeeLoanDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string LoanType,
    decimal PrincipalAmount,
    decimal InterestRatePercent,
    int InstallmentMonths,
    decimal MonthlyDeductionAmount,
    decimal RemainingBalance,
    string StartPeriodCode,
    string Status,
    DateTimeOffset? ApprovedAt,
    string? RejectionReason);

public sealed record RequestEmployeeLoanRequest(
    string LoanType,
    decimal PrincipalAmount,
    decimal InterestRatePercent,
    int InstallmentMonths,
    string StartPeriodCode);

public sealed record DecideEmployeeLoanRequest(
    bool Approve,
    string? RejectionReason);
