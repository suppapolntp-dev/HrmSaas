namespace HrmSaas.Application.Features.Contingent;

public interface IContingentService
{
    Task<IReadOnlyList<ContractorContractDto>> GetContractsAsync(
        string? status,
        string? contractorType,
        CancellationToken cancellationToken = default);

    Task<ContractorContractDto> CreateContractAsync(
        CreateContractorContractRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WithholdingTaxCertificateDto>> GetWhtCertificatesAsync(
        Guid? contractId,
        int? taxYear,
        string? status,
        CancellationToken cancellationToken = default);

    Task<WithholdingTaxCertificateDto> CreateWhtCertificateAsync(
        CreateWithholdingTaxCertificateRequest request,
        CancellationToken cancellationToken = default);

    Task<WithholdingTaxCertificateDto> IssueWhtCertificateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ForeignWorkPermitDto>> GetWorkPermitsAsync(
        string? status,
        bool alertsOnly,
        CancellationToken cancellationToken = default);

    Task<ForeignWorkPermitDto> CreateWorkPermitAsync(
        CreateForeignWorkPermitRequest request,
        CancellationToken cancellationToken = default);

    Task<ForeignWorkPermitDto> RecordNinetyDayReportAsync(
        Guid id,
        RecordNinetyDayReportRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProjectTimesheetDto>> GetTimesheetsAsync(
        Guid? contractId,
        string? status,
        CancellationToken cancellationToken = default);

    Task<ProjectTimesheetDto> LogTimesheetAsync(
        LogProjectTimesheetRequest request,
        CancellationToken cancellationToken = default);

    Task<ProjectTimesheetDto> ApproveTimesheetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ContingentLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default);
}
