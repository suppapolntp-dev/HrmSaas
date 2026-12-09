namespace HrmSaas.Application.Features.Workforce;

public sealed record WorkforceDepartmentOptionDto(
    Guid Id,
    string Code,
    string Name);

public sealed record WorkforcePositionOptionDto(
    Guid Id,
    string Code,
    string Title);

public sealed record WorkforceEmployeeOptionDto(
    Guid Id,
    string EmployeeCode,
    string FullName);

public sealed record WorkforceJobPostingOptionDto(
    Guid Id,
    string Code,
    string Title,
    string DepartmentName,
    string Status);

public sealed record WorkforceOptionsDto(
    IReadOnlyList<WorkforceDepartmentOptionDto> Departments,
    IReadOnlyList<WorkforcePositionOptionDto> Positions,
    IReadOnlyList<WorkforceEmployeeOptionDto> Employees,
    IReadOnlyList<WorkforceJobPostingOptionDto> JobPostings);

public sealed record HeadcountBudgetDto(
    Guid Id,
    int FiscalYear,
    Guid DepartmentId,
    string DepartmentName,
    Guid? PositionId,
    string? PositionTitle,
    int PlannedHeadcount,
    int FilledHeadcount,
    int OpenHeadcount,
    decimal AnnualPayrollBudget,
    string Currency,
    string Status,
    string? Notes);

public sealed record CreateHeadcountBudgetRequest(
    int FiscalYear,
    Guid DepartmentId,
    Guid? PositionId,
    int PlannedHeadcount,
    int FilledHeadcount,
    decimal AnnualPayrollBudget,
    string Currency,
    string? Notes);

public sealed record KeyPositionDto(
    Guid Id,
    string Code,
    Guid PositionId,
    string PositionTitle,
    Guid DepartmentId,
    string DepartmentName,
    Guid? IncumbentEmployeeId,
    string? IncumbentEmployeeName,
    string CriticalityLevel,
    string VacancyRisk,
    bool IsActive,
    int CandidateCount);

public sealed record CreateKeyPositionRequest(
    string Code,
    Guid PositionId,
    Guid DepartmentId,
    Guid? IncumbentEmployeeId,
    string CriticalityLevel,
    string VacancyRisk,
    bool IsActive);

public sealed record SuccessionCandidateDto(
    Guid Id,
    Guid KeyPositionId,
    string KeyPositionCode,
    string PositionTitle,
    Guid CandidateEmployeeId,
    string CandidateEmployeeCode,
    string CandidateEmployeeName,
    string ReadinessLevel,
    int RankingOrder,
    string? DevelopmentNotes,
    string Status);

public sealed record CreateSuccessionCandidateRequest(
    Guid KeyPositionId,
    Guid CandidateEmployeeId,
    string ReadinessLevel,
    int RankingOrder,
    string? DevelopmentNotes);

public sealed record UpdateSuccessionCandidateReadinessRequest(
    string ReadinessLevel,
    string Status,
    string? DevelopmentNotes);

public sealed record TalentNineBoxAssessmentDto(
    Guid Id,
    string CycleCode,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string DepartmentName,
    decimal PerformanceScore,
    decimal PotentialScore,
    string PerformanceTier,
    string PotentialTier,
    string BoxLabel,
    Guid? AssessedByEmployeeId,
    string? AssessedByEmployeeName,
    DateTimeOffset AssessedAt,
    string? Notes);

public sealed record CreateTalentNineBoxAssessmentRequest(
    string CycleCode,
    Guid EmployeeId,
    decimal PerformanceScore,
    decimal PotentialScore,
    string PerformanceTier,
    string PotentialTier,
    string? BoxLabel,
    Guid? AssessedByEmployeeId,
    string? Notes);

public sealed record InternalJobApplicationDto(
    Guid Id,
    Guid JobPostingId,
    string JobPostingCode,
    string JobPostingTitle,
    string DepartmentName,
    Guid ApplicantEmployeeId,
    string ApplicantEmployeeCode,
    string ApplicantEmployeeName,
    string? CoverNote,
    string Status,
    DateTimeOffset AppliedAt,
    DateTimeOffset? ReviewedAt);

public sealed record CreateInternalJobApplicationRequest(
    Guid JobPostingId,
    Guid ApplicantEmployeeId,
    string? CoverNote);

public sealed record UpdateInternalJobApplicationStatusRequest(
    string Status);
