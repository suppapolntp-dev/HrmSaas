namespace HrmSaas.Application.Features.Contingent;

public sealed record ContractorContractDto(
    Guid Id,
    string ContractNumber,
    string ContractorName,
    string ContractorType,
    string Email,
    string? TaxId,
    Guid? DepartmentId,
    string? DepartmentName,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal BillingRate,
    string RateUnit,
    string Currency,
    decimal WithholdingTaxRatePercent,
    string Status);

public sealed record CreateContractorContractRequest(
    string ContractNumber,
    string ContractorName,
    string ContractorType,
    string Email,
    string? TaxId,
    Guid? DepartmentId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal BillingRate,
    string RateUnit,
    string Currency,
    decimal WithholdingTaxRatePercent);

public sealed record WithholdingTaxCertificateDto(
    Guid Id,
    string CertificateNumber,
    Guid ContractorContractId,
    string ContractNumber,
    string ContractorName,
    string? ContractorTaxId,
    string TaxFormType,
    int TaxYear,
    DateOnly PaymentDate,
    decimal GrossAmount,
    decimal TaxWithheldAmount,
    decimal NetPaidAmount,
    string Status,
    DateTimeOffset? IssuedAt);

public sealed record CreateWithholdingTaxCertificateRequest(
    string CertificateNumber,
    Guid ContractorContractId,
    string TaxFormType,
    int TaxYear,
    DateOnly PaymentDate,
    decimal GrossAmount,
    decimal TaxWithheldAmount,
    bool IssueImmediately);

public sealed record ForeignWorkPermitDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string PassportNumber,
    string Nationality,
    string VisaType,
    string VisaNumber,
    DateOnly VisaExpiryDate,
    string WorkPermitNumber,
    DateOnly WorkPermitExpiryDate,
    DateOnly NinetyDayReportDueDate,
    DateOnly? LastNinetyDayReportedAt,
    string Status,
    int DaysUntilVisaExpiry,
    int DaysUntilWorkPermitExpiry,
    int DaysUntilNinetyDayReport,
    bool HasExpiryAlert,
    bool HasNinetyDayReportAlert);

public sealed record CreateForeignWorkPermitRequest(
    Guid EmployeeId,
    string PassportNumber,
    string Nationality,
    string VisaType,
    string VisaNumber,
    DateOnly VisaExpiryDate,
    string WorkPermitNumber,
    DateOnly WorkPermitExpiryDate,
    DateOnly NinetyDayReportDueDate);

public sealed record RecordNinetyDayReportRequest(DateOnly ReportedDate);

public sealed record ProjectTimesheetDto(
    Guid Id,
    Guid ContractorContractId,
    string ContractNumber,
    string ContractorName,
    string ProjectCode,
    string ProjectName,
    DateOnly WorkDate,
    decimal HoursWorked,
    decimal BillableAmount,
    string Description,
    string Status,
    DateTimeOffset? ApprovedAt);

public sealed record LogProjectTimesheetRequest(
    Guid ContractorContractId,
    string ProjectCode,
    string ProjectName,
    DateOnly WorkDate,
    decimal HoursWorked,
    decimal BillableAmount,
    string Description);

public sealed record ContingentLookupItemDto(
    Guid Id,
    string Code,
    string Name);

public sealed record ContingentLookupsDto(
    IReadOnlyList<ContingentLookupItemDto> Employees,
    IReadOnlyList<ContingentLookupItemDto> Departments);
