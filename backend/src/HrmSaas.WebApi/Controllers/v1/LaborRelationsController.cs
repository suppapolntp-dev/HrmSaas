using HrmSaas.Application.Features.LaborRelations;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/labor-relations")]
[Authorize]
public sealed class LaborRelationsController : ControllerBase
{
    private readonly ILaborRelationsService _laborRelationsService;

    public LaborRelationsController(ILaborRelationsService laborRelationsService)
    {
        _laborRelationsService = laborRelationsService;
    }

    [HttpGet("employee-options")]
    [RequirePermission("labor_relations.read")]
    public async Task<ActionResult<IReadOnlyList<LaborEmployeeOptionDto>>> GetEmployeeOptions(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.GetEmployeeOptionsAsync(cancellationToken));
    }

    [HttpGet("disciplinary-cases")]
    [RequirePermission("labor_relations.read")]
    public async Task<ActionResult<IReadOnlyList<DisciplinaryCaseDto>>> GetDisciplinaryCases(
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.GetDisciplinaryCasesAsync(status, cancellationToken));
    }

    [HttpPost("disciplinary-cases")]
    [RequirePermission("labor_relations.manage")]
    public async Task<ActionResult<DisciplinaryCaseDto>> CreateDisciplinaryCase(
        [FromBody] CreateDisciplinaryCaseRequest request,
        CancellationToken cancellationToken = default)
    {
        DisciplinaryCaseDto created = await _laborRelationsService.CreateDisciplinaryCaseAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetDisciplinaryCases), new { id = created.Id }, created);
    }

    [HttpPost("disciplinary-cases/{id:guid}/action")]
    [RequirePermission("labor_relations.manage")]
    public async Task<ActionResult<DisciplinaryCaseDto>> UpdateDisciplinaryCase(
        Guid id,
        [FromBody] UpdateDisciplinaryCaseRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.UpdateDisciplinaryCaseAsync(id, request, cancellationToken));
    }

    [HttpGet("warning-letters")]
    [RequirePermission("labor_relations.read")]
    public async Task<ActionResult<IReadOnlyList<WarningLetterDto>>> GetWarningLetters(
        [FromQuery] Guid? disciplinaryCaseId,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.GetWarningLettersAsync(disciplinaryCaseId, cancellationToken));
    }

    [HttpPost("warning-letters")]
    [RequirePermission("labor_relations.manage")]
    public async Task<ActionResult<WarningLetterDto>> CreateWarningLetter(
        [FromBody] CreateWarningLetterRequest request,
        CancellationToken cancellationToken = default)
    {
        WarningLetterDto created = await _laborRelationsService.CreateWarningLetterAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetWarningLetters), new { id = created.Id }, created);
    }

    [HttpPost("warning-letters/{id:guid}/action")]
    [RequirePermission("labor_relations.manage")]
    public async Task<ActionResult<WarningLetterDto>> UpdateWarningLetter(
        Guid id,
        [FromBody] UpdateWarningLetterRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.UpdateWarningLetterAsync(id, request, cancellationToken));
    }

    [HttpGet("grievances")]
    [RequirePermission("labor_relations.read")]
    public async Task<ActionResult<IReadOnlyList<GrievanceReportDto>>> GetGrievanceReports(
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.GetGrievanceReportsAsync(status, cancellationToken));
    }

    [HttpPost("grievances")]
    [RequirePermission("labor_relations.read")]
    public async Task<ActionResult<GrievanceReportDto>> CreateGrievanceReport(
        [FromBody] CreateGrievanceReportRequest request,
        CancellationToken cancellationToken = default)
    {
        GrievanceReportDto created = await _laborRelationsService.CreateGrievanceReportAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetGrievanceReports), new { id = created.Id }, created);
    }

    [HttpPost("grievances/{id:guid}/action")]
    [RequirePermission("labor_relations.manage")]
    public async Task<ActionResult<GrievanceReportDto>> UpdateGrievanceReport(
        Guid id,
        [FromBody] UpdateGrievanceReportRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.UpdateGrievanceReportAsync(id, request, cancellationToken));
    }

    [HttpGet("severance-rules")]
    [RequirePermission("labor_relations.read")]
    public async Task<ActionResult<IReadOnlyList<SeveranceRuleConfigDto>>> GetSeveranceRules(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.GetSeveranceRulesAsync(includeInactive, cancellationToken));
    }

    [HttpPost("severance-rules")]
    [RequirePermission("labor_relations.manage")]
    public async Task<ActionResult<SeveranceRuleConfigDto>> CreateSeveranceRule(
        [FromBody] CreateSeveranceRuleConfigRequest request,
        CancellationToken cancellationToken = default)
    {
        SeveranceRuleConfigDto created = await _laborRelationsService.CreateSeveranceRuleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSeveranceRules), new { id = created.Id }, created);
    }

    [HttpGet("calculate-severance")]
    [RequirePermission("labor_relations.read")]
    public async Task<ActionResult<SeveranceCalculationDto>> CalculateSeverance(
        [FromQuery] Guid? employeeId,
        [FromQuery] int? tenureDays,
        [FromQuery] decimal? monthlySalary,
        [FromQuery] string? countryCode,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _laborRelationsService.CalculateSeveranceAsync(
            employeeId,
            tenureDays,
            monthlySalary,
            countryCode,
            cancellationToken));
    }
}
