using HrmSaas.Application.Features.Contingent;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/contingent")]
[Authorize]
public sealed class ContingentController : ControllerBase
{
    private readonly IContingentService _contingentService;

    public ContingentController(IContingentService contingentService)
    {
        _contingentService = contingentService;
    }

    [HttpGet("contracts")]
    [RequirePermission("contingent.read")]
    public async Task<ActionResult<IReadOnlyList<ContractorContractDto>>> GetContracts(
        [FromQuery] string? status,
        [FromQuery] string? contractorType,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.GetContractsAsync(status, contractorType, cancellationToken));
    }

    [HttpPost("contracts")]
    [RequirePermission("contingent.manage")]
    public async Task<ActionResult<ContractorContractDto>> CreateContract(
        [FromBody] CreateContractorContractRequest request,
        CancellationToken cancellationToken = default)
    {
        ContractorContractDto created = await _contingentService.CreateContractAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetContracts), new { id = created.Id }, created);
    }

    [HttpGet("wht-certificates")]
    [RequirePermission("contingent.read")]
    public async Task<ActionResult<IReadOnlyList<WithholdingTaxCertificateDto>>> GetWhtCertificates(
        [FromQuery] Guid? contractId,
        [FromQuery] int? taxYear,
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.GetWhtCertificatesAsync(contractId, taxYear, status, cancellationToken));
    }

    [HttpPost("wht-certificates")]
    [RequirePermission("contingent.manage")]
    public async Task<ActionResult<WithholdingTaxCertificateDto>> CreateWhtCertificate(
        [FromBody] CreateWithholdingTaxCertificateRequest request,
        CancellationToken cancellationToken = default)
    {
        WithholdingTaxCertificateDto created = await _contingentService.CreateWhtCertificateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetWhtCertificates), new { id = created.Id }, created);
    }

    [HttpPost("wht-certificates/{id:guid}/issue")]
    [RequirePermission("contingent.manage")]
    public async Task<ActionResult<WithholdingTaxCertificateDto>> IssueWhtCertificate(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.IssueWhtCertificateAsync(id, cancellationToken));
    }

    [HttpGet("work-permits")]
    [RequirePermission("contingent.read")]
    public async Task<ActionResult<IReadOnlyList<ForeignWorkPermitDto>>> GetWorkPermits(
        [FromQuery] string? status,
        [FromQuery] bool alertsOnly = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.GetWorkPermitsAsync(status, alertsOnly, cancellationToken));
    }

    [HttpPost("work-permits")]
    [RequirePermission("contingent.manage")]
    public async Task<ActionResult<ForeignWorkPermitDto>> CreateWorkPermit(
        [FromBody] CreateForeignWorkPermitRequest request,
        CancellationToken cancellationToken = default)
    {
        ForeignWorkPermitDto created = await _contingentService.CreateWorkPermitAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetWorkPermits), new { id = created.Id }, created);
    }

    [HttpPost("work-permits/{id:guid}/ninety-day-report")]
    [RequirePermission("contingent.manage")]
    public async Task<ActionResult<ForeignWorkPermitDto>> RecordNinetyDayReport(
        Guid id,
        [FromBody] RecordNinetyDayReportRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.RecordNinetyDayReportAsync(id, request, cancellationToken));
    }

    [HttpGet("timesheets")]
    [RequirePermission("contingent.read")]
    public async Task<ActionResult<IReadOnlyList<ProjectTimesheetDto>>> GetTimesheets(
        [FromQuery] Guid? contractId,
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.GetTimesheetsAsync(contractId, status, cancellationToken));
    }

    [HttpPost("timesheets")]
    [RequirePermission("contingent.manage")]
    public async Task<ActionResult<ProjectTimesheetDto>> LogTimesheet(
        [FromBody] LogProjectTimesheetRequest request,
        CancellationToken cancellationToken = default)
    {
        ProjectTimesheetDto created = await _contingentService.LogTimesheetAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetTimesheets), new { id = created.Id }, created);
    }

    [HttpPost("timesheets/{id:guid}/approve")]
    [RequirePermission("contingent.manage")]
    public async Task<ActionResult<ProjectTimesheetDto>> ApproveTimesheet(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.ApproveTimesheetAsync(id, cancellationToken));
    }

    [HttpGet("lookups")]
    [RequirePermission("contingent.read")]
    public async Task<ActionResult<ContingentLookupsDto>> GetLookups(CancellationToken cancellationToken = default)
    {
        return Ok(await _contingentService.GetLookupsAsync(cancellationToken));
    }
}
