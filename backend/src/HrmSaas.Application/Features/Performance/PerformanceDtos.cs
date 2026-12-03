namespace HrmSaas.Application.Features.Performance;

public sealed record PerformanceCycleDto(
    Guid Id,
    string Code,
    string Name,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly SelfReviewDueDate,
    DateOnly ManagerReviewDueDate,
    string Status);

public sealed record CreatePerformanceCycleRequest(
    string Code,
    string Name,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly SelfReviewDueDate,
    DateOnly ManagerReviewDueDate);

public sealed record ChangeCycleStatusRequest(string Status);

public sealed record EmployeeGoalDto(
    Guid Id,
    Guid CycleId,
    string CycleName,
    Guid EmployeeId,
    string EmployeeName,
    string FrameworkType,
    string Title,
    string MetricUnit,
    decimal TargetValue,
    decimal CurrentValue,
    decimal AchievementPercent,
    decimal WeightPercent,
    string Status,
    DateOnly DueDate);

public sealed record CreateEmployeeGoalRequest(
    Guid CycleId,
    Guid? EmployeeId,
    string FrameworkType,
    string Title,
    string MetricUnit,
    decimal TargetValue,
    decimal CurrentValue,
    decimal WeightPercent,
    DateOnly DueDate);

public sealed record UpdateGoalProgressRequest(
    decimal CurrentValue,
    string Status);

public sealed record PerformanceReviewDto(
    Guid Id,
    Guid CycleId,
    string CycleName,
    Guid EmployeeId,
    string EmployeeName,
    Guid ReviewerEmployeeId,
    string ReviewerName,
    string ReviewType,
    decimal? OverallScore,
    string? Strengths,
    string? Improvements,
    string Status,
    DateTimeOffset? SubmittedAt,
    DateTimeOffset? AcknowledgedAt);

public sealed record CreatePerformanceReviewRequest(
    Guid CycleId,
    Guid EmployeeId,
    Guid ReviewerEmployeeId,
    string ReviewType);

public sealed record SubmitPerformanceReviewRequest(
    decimal OverallScore,
    string? Strengths,
    string? Improvements);
