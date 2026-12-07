namespace HrmSaas.Application.Features.Recruitment;

public sealed record HeadcountRequisitionDto(
    Guid Id,
    string RequisitionNumber,
    Guid DepartmentId,
    string DepartmentName,
    Guid PositionId,
    string PositionTitle,
    Guid RequestedByEmployeeId,
    string RequestedByName,
    int HeadcountCount,
    string EmploymentType,
    string Justification,
    DateOnly TargetStartDate,
    string Status,
    DateTimeOffset? ApprovedAt,
    string? RejectionReason);

public sealed record CreateHeadcountRequisitionRequest(
    Guid DepartmentId,
    Guid PositionId,
    int HeadcountCount,
    string EmploymentType,
    string Justification,
    DateOnly TargetStartDate,
    bool SubmitImmediately = true);

public sealed record DecideHeadcountRequisitionRequest(
    bool Approve,
    string? RejectionReason);

public sealed record InterviewScheduleDto(
    Guid Id,
    Guid JobApplicationId,
    string CandidateName,
    string CandidateEmail,
    int RoundNumber,
    string InterviewType,
    DateTimeOffset ScheduledAtUtc,
    int DurationMinutes,
    string LocationOrLink,
    IReadOnlyList<Guid> InterviewerEmployeeIds,
    string Status,
    string? Notes,
    IReadOnlyList<InterviewScorecardDto> Scorecards);

public sealed record CreateInterviewScheduleRequest(
    Guid JobApplicationId,
    int RoundNumber,
    string InterviewType,
    DateTimeOffset ScheduledAtUtc,
    int DurationMinutes,
    string LocationOrLink,
    IReadOnlyList<Guid> InterviewerEmployeeIds,
    string? Notes);

public sealed record InterviewScorecardDto(
    Guid Id,
    Guid InterviewScheduleId,
    Guid InterviewerEmployeeId,
    string InterviewerName,
    int TechnicalScore,
    int CommunicationScore,
    int CultureFitScore,
    string OverallRecommendation,
    string Comments,
    DateTimeOffset SubmittedAtUtc);

public sealed record SubmitInterviewScorecardRequest(
    int TechnicalScore,
    int CommunicationScore,
    int CultureFitScore,
    string OverallRecommendation,
    string Comments);

public sealed record JobOfferDto(
    Guid Id,
    Guid JobApplicationId,
    string CandidateName,
    string OfferNumber,
    Guid PositionId,
    string PositionTitle,
    decimal OfferedBaseSalary,
    string Currency,
    DateOnly ProposedStartDate,
    DateOnly ExpiresAtDate,
    string PreboardingToken,
    string Status,
    DateTimeOffset? SentAtUtc,
    DateTimeOffset? RespondedAtUtc,
    string? CandidateNotes);

public sealed record CreateJobOfferRequest(
    Guid JobApplicationId,
    Guid PositionId,
    decimal OfferedBaseSalary,
    string Currency,
    DateOnly ProposedStartDate,
    DateOnly ExpiresAtDate);

public sealed record RespondJobOfferRequest(
    bool Accept,
    string? CandidateNotes);
