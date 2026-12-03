namespace HrmSaas.Application.Features.Recruitment;

public sealed record JobPostingDto(
    Guid Id,
    string Code,
    string Title,
    Guid DepartmentId,
    string DepartmentName,
    Guid PositionId,
    string PositionTitle,
    Guid BranchId,
    string BranchName,
    string EmploymentType,
    int Headcount,
    decimal? MinSalary,
    decimal? MaxSalary,
    string Description,
    string Status,
    DateTimeOffset? PublishedAt,
    DateOnly? ClosingDate);

public sealed record CreateJobPostingRequest(
    string Code,
    string Title,
    Guid DepartmentId,
    Guid PositionId,
    Guid BranchId,
    string EmploymentType,
    int Headcount,
    decimal? MinSalary,
    decimal? MaxSalary,
    string Description,
    DateOnly? ClosingDate);

public sealed record UpdateJobPostingRequest(
    string Title,
    Guid DepartmentId,
    Guid PositionId,
    Guid BranchId,
    string EmploymentType,
    int Headcount,
    decimal? MinSalary,
    decimal? MaxSalary,
    string Description,
    DateOnly? ClosingDate);

public sealed record JobApplicationDto(
    Guid Id,
    Guid JobPostingId,
    string JobPostingTitle,
    string CandidateFullName,
    string Email,
    string Phone,
    string? ResumeUrl,
    decimal? ExpectedSalary,
    string Stage,
    DateTimeOffset? InterviewAt,
    Guid? InterviewerEmployeeId,
    decimal? EvaluationScore,
    string? EvaluationNotes,
    DateTimeOffset AppliedAt,
    Guid? HiredEmployeeId);

public sealed record CreateJobApplicationRequest(
    Guid JobPostingId,
    string CandidateFullName,
    string Email,
    string Phone,
    string? ResumeUrl,
    decimal? ExpectedSalary);

public sealed record UpdateApplicationStageRequest(
    string Stage,
    DateTimeOffset? InterviewAt,
    Guid? InterviewerEmployeeId,
    decimal? EvaluationScore,
    string? EvaluationNotes,
    Guid? HiredEmployeeId);

public sealed record OnboardingTaskDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    Guid? AssigneeEmployeeId,
    string Title,
    string Category,
    DateOnly DueDate,
    string Status,
    DateTimeOffset? CompletedAt,
    string? Notes);

public sealed record CreateOnboardingTaskRequest(
    Guid EmployeeId,
    Guid? AssigneeEmployeeId,
    string Title,
    string Category,
    DateOnly DueDate,
    string? Notes);

public sealed record UpdateOnboardingTaskStatusRequest(
    string Status,
    string? Notes);
