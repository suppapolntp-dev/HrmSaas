namespace HrmSaas.Application.Features.Engagement;

public sealed record RecognitionBadgeDto(
    Guid Id,
    string Code,
    string Name,
    string CoreValue,
    string Description,
    int PointsReward,
    bool IsActive);

public sealed record CreateRecognitionBadgeRequest(
    string Code,
    string Name,
    string CoreValue,
    string Description,
    int PointsReward,
    bool IsActive);

public sealed record EmployeeRecognitionDto(
    Guid Id,
    Guid SenderEmployeeId,
    string SenderName,
    Guid RecipientEmployeeId,
    string RecipientName,
    Guid BadgeId,
    string BadgeName,
    string CoreValue,
    string Message,
    int PointsAwarded,
    bool IsPublic,
    DateTimeOffset SentAt);

public sealed record SendRecognitionRequest(
    Guid RecipientEmployeeId,
    Guid BadgeId,
    string Message,
    bool IsPublic);

public sealed record MyEngagementSummaryDto(
    int TotalPointsReceived,
    int ReceivedCount,
    int SentCount);

public sealed record CompanyAnnouncementDto(
    Guid Id,
    string Code,
    string Title,
    string Category,
    string ContentMarkdown,
    bool IsPinned,
    bool RequiresAcknowledgement,
    Guid? TargetBranchId,
    Guid PublishedByEmployeeId,
    string PublishedByName,
    DateTimeOffset PublishedAt,
    DateTimeOffset? ExpiresAt,
    int ReadCount,
    bool HasRead,
    DateTimeOffset? AcknowledgedAt);

public sealed record CreateAnnouncementRequest(
    string Code,
    string Title,
    string Category,
    string ContentMarkdown,
    bool IsPinned,
    bool RequiresAcknowledgement,
    Guid? TargetBranchId = null,
    DateTimeOffset? PublishedAt = null,
    DateTimeOffset? ExpiresAt = null);

public sealed record AnnouncementReadReceiptDto(
    Guid AnnouncementId,
    Guid EmployeeId,
    DateTimeOffset ReadAt,
    DateTimeOffset? AcknowledgedAt,
    int ReadCount,
    bool HasRead);

public sealed record PulseSurveyEnpsSummaryDto(
    int TotalResponses,
    int Promoters,
    int Passives,
    int Detractors,
    double EnpsScore);

public sealed record PulseSurveyDto(
    Guid Id,
    string Code,
    string Title,
    string Description,
    string QuestionPrompt,
    string SurveyType,
    bool IsAnonymous,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    bool HasResponded,
    PulseSurveyEnpsSummaryDto EnpsSummary);

public sealed record CreatePulseSurveyRequest(
    string Code,
    string Title,
    string Description,
    string QuestionPrompt,
    string SurveyType,
    bool IsAnonymous,
    DateOnly StartDate,
    DateOnly EndDate,
    bool PublishImmediately = true);

public sealed record RespondPulseSurveyRequest(
    int Score,
    string? Comment = null);
