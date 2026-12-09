namespace HrmSaas.Application.Features.Learning;

public sealed record SkillDefinitionDto(
    Guid Id,
    string Code,
    string Name,
    string Category,
    string? Description,
    bool IsActive);

public sealed record CreateSkillDefinitionRequest(
    string Code,
    string Name,
    string Category,
    string? Description,
    bool IsActive);

public sealed record EmployeeSkillDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    Guid SkillDefinitionId,
    string SkillCode,
    string SkillName,
    string Category,
    int ProficiencyLevel,
    int TargetLevel,
    Guid? VerifiedByEmployeeId,
    DateTimeOffset? VerifiedAt,
    string? Notes);

public sealed record UpsertEmployeeSkillRequest(
    Guid EmployeeId,
    Guid SkillDefinitionId,
    int ProficiencyLevel,
    int TargetLevel,
    string? Notes);

public sealed record LearningCourseDto(
    Guid Id,
    string Code,
    string Title,
    string Category,
    Guid? SkillDefinitionId,
    int DurationMinutes,
    bool IsMandatory,
    string? ContentUrl,
    decimal PassingScore,
    string Status);

public sealed record CreateLearningCourseRequest(
    string Code,
    string Title,
    string Category,
    Guid? SkillDefinitionId,
    int DurationMinutes,
    bool IsMandatory,
    string? ContentUrl,
    decimal PassingScore,
    bool PublishImmediately);

public sealed record CourseEnrollmentDto(
    Guid Id,
    Guid CourseId,
    string CourseCode,
    string CourseTitle,
    Guid EmployeeId,
    string EmployeeName,
    decimal ProgressPercent,
    decimal? AssessmentScore,
    string Status,
    DateTimeOffset EnrolledAt,
    DateTimeOffset? CompletedAt);

public sealed record EnrollCourseRequest(Guid CourseId);

public sealed record UpdateEnrollmentProgressRequest(
    decimal ProgressPercent,
    decimal? AssessmentScore);

public sealed record TrainingBudgetDto(
    Guid Id,
    int FiscalYear,
    Guid? DepartmentId,
    string? DepartmentName,
    string Code,
    string Name,
    decimal AllocatedAmount,
    decimal CommittedAmount,
    decimal SpentAmount,
    decimal RemainingAmount,
    string Currency,
    bool IsActive);

public sealed record CreateTrainingBudgetRequest(
    int FiscalYear,
    Guid? DepartmentId,
    string Code,
    string Name,
    decimal AllocatedAmount,
    decimal CommittedAmount,
    decimal SpentAmount,
    string Currency);

public sealed record TrainingComplianceReportDto(
    Guid Id,
    string ReportNumber,
    int ReportingYear,
    int TotalEmployeesCount,
    int TrainedEmployeesCount,
    decimal TotalTrainingHours,
    decimal TotalTrainingSpend,
    decimal ComplianceRatePercent,
    string SubmissionStatus,
    DateTimeOffset? SubmittedAt,
    string? Notes);

public sealed record GenerateThaiSkillDevReportRequest(
    int ReportingYear,
    string? Notes);
