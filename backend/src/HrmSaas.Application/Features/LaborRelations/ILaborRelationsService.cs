namespace HrmSaas.Application.Features.LaborRelations;

public interface ILaborRelationsService
{
    Task<IReadOnlyList<LaborEmployeeOptionDto>> GetEmployeeOptionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DisciplinaryCaseDto>> GetDisciplinaryCasesAsync(string? status, CancellationToken cancellationToken = default);
    Task<DisciplinaryCaseDto> CreateDisciplinaryCaseAsync(CreateDisciplinaryCaseRequest request, CancellationToken cancellationToken = default);
    Task<DisciplinaryCaseDto> UpdateDisciplinaryCaseAsync(Guid id, UpdateDisciplinaryCaseRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WarningLetterDto>> GetWarningLettersAsync(Guid? disciplinaryCaseId, CancellationToken cancellationToken = default);
    Task<WarningLetterDto> CreateWarningLetterAsync(CreateWarningLetterRequest request, CancellationToken cancellationToken = default);
    Task<WarningLetterDto> UpdateWarningLetterAsync(Guid id, UpdateWarningLetterRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GrievanceReportDto>> GetGrievanceReportsAsync(string? status, CancellationToken cancellationToken = default);
    Task<GrievanceReportDto> CreateGrievanceReportAsync(CreateGrievanceReportRequest request, CancellationToken cancellationToken = default);
    Task<GrievanceReportDto> UpdateGrievanceReportAsync(Guid id, UpdateGrievanceReportRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SeveranceRuleConfigDto>> GetSeveranceRulesAsync(bool includeInactive, CancellationToken cancellationToken = default);
    Task<SeveranceRuleConfigDto> CreateSeveranceRuleAsync(CreateSeveranceRuleConfigRequest request, CancellationToken cancellationToken = default);
    Task<SeveranceCalculationDto> CalculateSeveranceAsync(
        Guid? employeeId,
        int? tenureDaysOverride,
        decimal? monthlySalaryOverride,
        string? countryCode,
        CancellationToken cancellationToken = default);
}
