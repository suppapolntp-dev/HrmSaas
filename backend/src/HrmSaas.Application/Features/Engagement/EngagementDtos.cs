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
