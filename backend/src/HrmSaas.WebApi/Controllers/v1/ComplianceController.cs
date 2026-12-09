using HrmSaas.Application.Features.Compliance;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/compliance")]
[Authorize]
public sealed class ComplianceController : ControllerBase
{
    private readonly IComplianceService _complianceService;

    public ComplianceController(IComplianceService complianceService)
    {
        _complianceService = complianceService;
    }

    [HttpGet("consent-versions")]
    [RequirePermission("compliance.read")]
    public async Task<ActionResult<IReadOnlyList<PdpaConsentVersionDto>>> GetConsentVersions(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _complianceService.GetConsentVersionsAsync(includeInactive, cancellationToken));
    }

    [HttpPost("consent-versions")]
    [RequirePermission("compliance.manage")]
    public async Task<ActionResult<PdpaConsentVersionDto>> CreateConsentVersion(
        [FromBody] CreatePdpaConsentVersionRequest request,
        CancellationToken cancellationToken = default)
    {
        PdpaConsentVersionDto created = await _complianceService.CreateConsentVersionAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetConsentVersions), new { id = created.Id }, created);
    }

    [HttpGet("consent-records")]
    [RequirePermission("compliance.read")]
    public async Task<ActionResult<IReadOnlyList<PdpaConsentRecordDto>>> GetConsentRecords(
        [FromQuery] Guid? versionId,
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _complianceService.GetConsentRecordsAsync(versionId, status, cancellationToken));
    }

    [HttpPost("consent-records")]
    [RequirePermission("compliance.manage")]
    public async Task<ActionResult<PdpaConsentRecordDto>> RecordConsent(
        [FromBody] RecordPdpaConsentRequest request,
        CancellationToken cancellationToken = default)
    {
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        PdpaConsentRecordDto created = await _complianceService.RecordConsentAsync(request, ipAddress, cancellationToken);
        return CreatedAtAction(nameof(GetConsentRecords), new { id = created.Id }, created);
    }

    [HttpPost("consent-records/{id:guid}/withdraw")]
    [RequirePermission("compliance.manage")]
    public async Task<ActionResult<PdpaConsentRecordDto>> WithdrawConsent(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _complianceService.WithdrawConsentAsync(id, cancellationToken));
    }

    [HttpGet("retention-policies")]
    [RequirePermission("compliance.read")]
    public async Task<ActionResult<IReadOnlyList<DataRetentionPolicyDto>>> GetRetentionPolicies(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _complianceService.GetRetentionPoliciesAsync(includeInactive, cancellationToken));
    }

    [HttpPost("retention-policies")]
    [RequirePermission("compliance.manage")]
    public async Task<ActionResult<DataRetentionPolicyDto>> CreateRetentionPolicy(
        [FromBody] CreateDataRetentionPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        DataRetentionPolicyDto created = await _complianceService.CreateRetentionPolicyAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRetentionPolicies), new { id = created.Id }, created);
    }

    [HttpPost("retention-policies/{id:guid}/execute")]
    [RequirePermission("compliance.manage")]
    public async Task<ActionResult<DataRetentionPolicyDto>> ExecuteRetentionPolicy(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _complianceService.ExecuteRetentionPolicyAsync(id, cancellationToken));
    }

    [HttpGet("ohs-incidents")]
    [RequirePermission("compliance.read")]
    public async Task<ActionResult<IReadOnlyList<OhsIncidentDto>>> GetOhsIncidents(
        [FromQuery] string? status,
        [FromQuery] string? severity,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _complianceService.GetOhsIncidentsAsync(status, severity, cancellationToken));
    }

    [HttpPost("ohs-incidents")]
    [RequirePermission("compliance.manage")]
    public async Task<ActionResult<OhsIncidentDto>> ReportOhsIncident(
        [FromBody] ReportOhsIncidentRequest request,
        CancellationToken cancellationToken = default)
    {
        OhsIncidentDto created = await _complianceService.ReportOhsIncidentAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetOhsIncidents), new { id = created.Id }, created);
    }

    [HttpPut("ohs-incidents/{id:guid}")]
    [RequirePermission("compliance.manage")]
    public async Task<ActionResult<OhsIncidentDto>> UpdateOhsIncident(
        Guid id,
        [FromBody] UpdateOhsIncidentRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _complianceService.UpdateOhsIncidentAsync(id, request, cancellationToken));
    }
}
