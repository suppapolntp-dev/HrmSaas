namespace HrmSaas.Application.Features.Calendar;

public sealed record CompanyCalendarEventDto(
    Guid Id,
    Guid? BranchId,
    string? BranchName,
    string Code,
    string Title,
    DateOnly EventDate,
    DateOnly EndDate,
    string EventType,
    bool IsWorkingDay,
    string? Description);

public sealed record CreateCalendarEventRequest(
    Guid? BranchId,
    string Code,
    string Title,
    DateOnly EventDate,
    DateOnly EndDate,
    string EventType,
    bool IsWorkingDay,
    string? Description);

public sealed record UpdateCalendarEventRequest(
    Guid? BranchId,
    string Title,
    DateOnly EventDate,
    DateOnly EndDate,
    string EventType,
    bool IsWorkingDay,
    string? Description);
