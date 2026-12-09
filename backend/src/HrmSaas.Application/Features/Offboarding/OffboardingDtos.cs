namespace HrmSaas.Application.Features.Offboarding;

public sealed record OffboardingEmployeeOptionDto(
    Guid Id,
    string EmployeeCode,
    string FullName);

public sealed record OffboardingClearanceItemDto(
    Guid Id,
    Guid OffboardingCaseId,
    string DepartmentCode,
    string ItemTitle,
    Guid? AssetAssignmentId,
    Guid? AssignedToEmployeeId,
    string? AssignedToEmployeeName,
    string Status,
    Guid? ClearedByEmployeeId,
    string? ClearedByEmployeeName,
    DateTimeOffset? ClearedAt,
    string? Remarks);

public sealed record OffboardingCaseDto(
    Guid Id,
    string CaseNumber,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string DepartmentName,
    string OffboardingType,
    DateOnly NoticeDate,
    DateOnly LastWorkingDate,
    DateOnly EffectiveDate,
    string Reason,
    string Status,
    string? ExitInterviewNotes,
    decimal? FinalSettlementAmount,
    DateTimeOffset? AccessRevokedAt,
    DateTimeOffset? CompletedAt,
    int TotalClearanceItems,
    int ClearedItemsCount,
    IReadOnlyList<OffboardingClearanceItemDto> ClearanceItems);

public sealed record CreateOffboardingCaseRequest(
    Guid EmployeeId,
    string OffboardingType,
    DateOnly NoticeDate,
    DateOnly LastWorkingDate,
    DateOnly EffectiveDate,
    string Reason,
    string? ExitInterviewNotes);

public sealed record UpdateOffboardingCaseStatusRequest(
    string Action,
    string? ExitInterviewNotes,
    decimal? FinalSettlementAmount);

public sealed record CreateClearanceItemRequest(
    string DepartmentCode,
    string ItemTitle,
    Guid? AssignedToEmployeeId);

public sealed record UpdateClearanceItemRequest(
    string Action,
    string? Remarks);

public sealed record RetirementPolicyDto(
    Guid Id,
    string Code,
    string Name,
    int RetirementAgeYears,
    int NoticeLeadDays,
    bool SeveranceEligible,
    string PvdSettlementRule,
    bool IsActive);

public sealed record CreateRetirementPolicyRequest(
    string Code,
    string Name,
    int RetirementAgeYears,
    int NoticeLeadDays,
    bool SeveranceEligible,
    string PvdSettlementRule,
    bool IsActive);

public sealed record RetirementScheduleDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    Guid RetirementPolicyId,
    string PolicyCode,
    string PolicyName,
    DateOnly ScheduledRetirementDate,
    decimal EstimatedSeveranceAmount,
    decimal PvdBalanceSnapshot,
    Guid? SuccessorEmployeeId,
    string? SuccessorEmployeeName,
    string Status,
    DateTimeOffset? NotifiedAt,
    DateTimeOffset? CompletedAt);

public sealed record CreateRetirementScheduleRequest(
    Guid EmployeeId,
    Guid RetirementPolicyId,
    DateOnly ScheduledRetirementDate,
    decimal? PvdBalanceSnapshot,
    Guid? SuccessorEmployeeId);

public sealed record UpdateRetirementScheduleRequest(
    string Action,
    Guid? SuccessorEmployeeId);

public sealed record RetirementSeveranceEstimateDto(
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    Guid PolicyId,
    string PolicyName,
    bool SeveranceEligible,
    int TenureDays,
    decimal BaseSalary,
    decimal DailyWage,
    int SeveranceDaysPay,
    decimal EstimatedSeveranceAmount,
    string? MatchedRuleCode,
    string? MatchedRuleDescription);
