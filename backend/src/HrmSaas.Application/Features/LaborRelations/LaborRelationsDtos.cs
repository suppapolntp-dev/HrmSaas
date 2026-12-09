namespace HrmSaas.Application.Features.LaborRelations;

public sealed record LaborEmployeeOptionDto(
    Guid Id,
    string EmployeeCode,
    string FullName);

public sealed record DisciplinaryCaseDto(
    Guid Id,
    string CaseNumber,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    Guid? ReportedByEmployeeId,
    string? ReportedByEmployeeName,
    string Category,
    string Severity,
    DateOnly IncidentDate,
    string Summary,
    string Details,
    string Status,
    string? ResolutionNotes,
    DateTimeOffset? ClosedAt);

public sealed record CreateDisciplinaryCaseRequest(
    Guid EmployeeId,
    string Category,
    string Severity,
    DateOnly IncidentDate,
    string Summary,
    string Details);

public sealed record UpdateDisciplinaryCaseRequest(
    string Action,
    string? Notes);

public sealed record WarningLetterDto(
    Guid Id,
    Guid DisciplinaryCaseId,
    string CaseNumber,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    Guid IssuedByEmployeeId,
    string IssuedByEmployeeName,
    string LetterNumber,
    string WarningLevel,
    DateOnly IssuedDate,
    DateOnly ExpiresOnDate,
    string Subject,
    string Content,
    bool AcknowledgedByEmployee,
    DateTimeOffset? AcknowledgedAt,
    string Status);

public sealed record CreateWarningLetterRequest(
    Guid DisciplinaryCaseId,
    string WarningLevel,
    DateOnly IssuedDate,
    DateOnly ExpiresOnDate,
    string Subject,
    string Content);

public sealed record UpdateWarningLetterRequest(
    string Action);

public sealed record GrievanceReportDto(
    Guid Id,
    string TicketNumber,
    Guid? ReporterEmployeeId,
    string ReporterDisplayName,
    bool IsAnonymous,
    string Category,
    string Subject,
    string Description,
    Guid? AssignedHrEmployeeId,
    string? AssignedHrEmployeeName,
    string Status,
    string? ResolutionSummary,
    DateTimeOffset? ResolvedAt);

public sealed record CreateGrievanceReportRequest(
    bool IsAnonymous,
    string Category,
    string Subject,
    string Description);

public sealed record UpdateGrievanceReportRequest(
    string Action,
    Guid? AssignedHrEmployeeId,
    string? ResolutionSummary);

public sealed record SeveranceRuleConfigDto(
    Guid Id,
    string Code,
    string CountryCode,
    int MinTenureDays,
    int? MaxTenureDays,
    int SeveranceDaysPay,
    int AdvanceNoticeDays,
    string Description,
    bool IsActive);

public sealed record CreateSeveranceRuleConfigRequest(
    string Code,
    string CountryCode,
    int MinTenureDays,
    int? MaxTenureDays,
    int SeveranceDaysPay,
    int AdvanceNoticeDays,
    string Description,
    bool IsActive);

public sealed record SeveranceCalculationDto(
    Guid? EmployeeId,
    string? EmployeeCode,
    string? EmployeeName,
    int TenureDays,
    decimal MonthlySalary,
    string CountryCode,
    decimal DailyWage,
    string? MatchedRuleCode,
    string? MatchedRuleDescription,
    int SeveranceDaysPay,
    int AdvanceNoticeDays,
    decimal SeveranceAmount,
    decimal NoticePayAmount,
    decimal TotalStatutoryAmount);
