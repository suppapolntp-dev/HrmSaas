namespace HrmSaas.Application.Features.Helpdesk;

public sealed record HrSlaPolicyDto(
    Guid Id,
    string Code,
    string Name,
    string Category,
    string Priority,
    int FirstResponseHours,
    int ResolutionHours,
    bool IsActive);

public sealed record CreateHrSlaPolicyRequest(
    string Code,
    string Name,
    string Category,
    string Priority,
    int FirstResponseHours,
    int ResolutionHours,
    bool IsActive);

public sealed record HrTicketDto(
    Guid Id,
    string TicketNumber,
    Guid RequesterEmployeeId,
    string RequesterEmployeeCode,
    string RequesterEmployeeName,
    Guid? AssignedToEmployeeId,
    string? AssignedToEmployeeName,
    Guid? SlaPolicyId,
    string? SlaPolicyName,
    string Category,
    string Priority,
    string Subject,
    string Description,
    string Status,
    DateTimeOffset? SlaDueAt,
    DateTimeOffset? FirstRespondedAt,
    DateTimeOffset? ResolvedAt,
    DateTimeOffset CreatedAt);

public sealed record CreateHrTicketRequest(
    string Category,
    string Priority,
    string Subject,
    string Description);

public sealed record AssignHrTicketRequest(
    Guid? AssigneeEmployeeId);

public sealed record UpdateHrTicketStatusRequest(
    string Status);

public sealed record HrTicketCommentDto(
    Guid Id,
    Guid TicketId,
    Guid AuthorEmployeeId,
    string AuthorEmployeeName,
    string CommentText,
    bool IsInternalNote,
    DateTimeOffset PostedAt);

public sealed record AddHrTicketCommentRequest(
    string CommentText,
    bool IsInternalNote);

public sealed record KnowledgeArticleDto(
    Guid Id,
    string Code,
    string Category,
    string Title,
    string Summary,
    string ContentMarkdown,
    bool IsPublished,
    DateTimeOffset? PublishedAt,
    int ViewCount);

public sealed record CreateKnowledgeArticleRequest(
    string Code,
    string Category,
    string Title,
    string Summary,
    string ContentMarkdown,
    bool IsPublished);

public sealed record GeneratedHrLetterDto(
    Guid Id,
    string LetterNumber,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    DateOnly HireDate,
    string LetterType,
    string Purpose,
    string LanguageCode,
    string Status,
    Guid? IssuedByEmployeeId,
    string? IssuedByEmployeeName,
    DateTimeOffset? IssuedAt,
    string? SignatureHash);

public sealed record GenerateHrLetterRequest(
    Guid? EmployeeId,
    string LetterType,
    string Purpose,
    string LanguageCode,
    bool AutoIssue);
