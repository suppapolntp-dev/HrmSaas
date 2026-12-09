namespace HrmSaas.Application.Features.Compliance;

public sealed record PdpaConsentVersionDto(
    Guid Id,
    string Code,
    string VersionNumber,
    string Title,
    string ContentMarkdown,
    string PurposeCategory,
    DateOnly EffectiveFrom,
    bool IsActive);

public sealed record CreatePdpaConsentVersionRequest(
    string Code,
    string VersionNumber,
    string Title,
    string ContentMarkdown,
    string PurposeCategory,
    DateOnly EffectiveFrom,
    bool IsActive);

public sealed record PdpaConsentRecordDto(
    Guid Id,
    Guid ConsentVersionId,
    string VersionCode,
    string VersionNumber,
    string VersionTitle,
    Guid? EmployeeId,
    string? EmployeeCode,
    string? EmployeeName,
    string SubjectEmail,
    string SubjectName,
    string Status,
    DateTimeOffset ConsentedAt,
    DateTimeOffset? WithdrawnAt,
    string? IpAddress);

public sealed record RecordPdpaConsentRequest(
    Guid ConsentVersionId,
    Guid? EmployeeId,
    string SubjectEmail,
    string SubjectName);

public sealed record DataRetentionPolicyDto(
    Guid Id,
    string Code,
    string DataCategory,
    int RetentionDays,
    string ActionOnExpiry,
    string LegalBasis,
    bool IsActive,
    DateTimeOffset? LastExecutedAt);

public sealed record CreateDataRetentionPolicyRequest(
    string Code,
    string DataCategory,
    int RetentionDays,
    string ActionOnExpiry,
    string LegalBasis,
    bool IsActive);

public sealed record OhsIncidentDto(
    Guid Id,
    string IncidentNumber,
    Guid? AffectedEmployeeId,
    string? AffectedEmployeeCode,
    string? AffectedEmployeeName,
    Guid? BranchId,
    DateTimeOffset IncidentDateTime,
    string Location,
    string Severity,
    string Description,
    string? RootCause,
    string? CorrectiveAction,
    int WorkDaysLost,
    bool CompensationFundClaimed,
    string Status);

public sealed record ReportOhsIncidentRequest(
    Guid? AffectedEmployeeId,
    Guid? BranchId,
    DateTimeOffset IncidentDateTime,
    string Location,
    string Severity,
    string Description,
    int WorkDaysLost,
    bool CompensationFundClaimed);

public sealed record UpdateOhsIncidentRequest(
    string? RootCause,
    string? CorrectiveAction,
    string Status);
