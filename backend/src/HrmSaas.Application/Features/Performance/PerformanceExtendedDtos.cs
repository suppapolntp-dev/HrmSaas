namespace HrmSaas.Application.Features.Performance;

public sealed record Feedback360RequestDto(
    Guid Id,
    Guid CycleId,
    string CycleName,
    Guid SubjectEmployeeId,
    string SubjectName,
    Guid ReviewerEmployeeId,
    string ReviewerName,
    string Relationship,
    DateOnly DueDate,
    string Status,
    Feedback360ResponseDto? Response);

public sealed record Feedback360ResponseDto(
    Guid Id,
    string Strengths,
    string AreasForImprovement,
    int CollaborationRating,
    int ExecutionRating,
    int LeadershipRating,
    DateTimeOffset SubmittedAtUtc);

public sealed record CreateFeedback360Request(
    Guid CycleId,
    Guid SubjectEmployeeId,
    Guid ReviewerEmployeeId,
    string Relationship,
    DateOnly DueDate);

public sealed record SubmitFeedback360ResponseRequest(
    string Strengths,
    string AreasForImprovement,
    int CollaborationRating,
    int ExecutionRating,
    int LeadershipRating);

public sealed record MeritBonusMatrixDto(
    Guid Id,
    Guid CycleId,
    string CycleName,
    string RatingGrade,
    decimal MinScore,
    decimal MaxScore,
    decimal MeritIncreasePercent,
    decimal BonusMultiplierPercent,
    string? Notes);

public sealed record CreateMeritBonusMatrixRequest(
    Guid CycleId,
    string RatingGrade,
    decimal MinScore,
    decimal MaxScore,
    decimal MeritIncreasePercent,
    decimal BonusMultiplierPercent,
    string? Notes);

public sealed record PerformanceImprovementPlanDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    Guid ManagerEmployeeId,
    string ManagerName,
    Guid? CycleId,
    DateOnly StartDate,
    DateOnly EndDate,
    string FocusAreas,
    string SuccessCriteria,
    string Status,
    string? OutcomeNotes);

public sealed record CreatePipRequest(
    Guid EmployeeId,
    Guid ManagerEmployeeId,
    Guid? CycleId,
    DateOnly StartDate,
    DateOnly EndDate,
    string FocusAreas,
    string SuccessCriteria);

public sealed record CompletePipRequest(
    bool IsSuccess,
    string? OutcomeNotes);
