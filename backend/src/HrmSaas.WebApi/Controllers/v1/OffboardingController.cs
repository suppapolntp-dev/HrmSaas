using HrmSaas.Application.Features.Offboarding;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/offboarding")]
[Authorize]
public sealed class OffboardingController : ControllerBase
{
    private readonly IOffboardingService _offboardingService;

    public OffboardingController(IOffboardingService offboardingService)
    {
        _offboardingService = offboardingService;
    }

    [HttpGet("employee-options")]
    [RequirePermission("offboarding.read")]
    public async Task<ActionResult<IReadOnlyList<OffboardingEmployeeOptionDto>>> GetEmployeeOptions(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.GetEmployeeOptionsAsync(cancellationToken));
    }

    [HttpGet("cases")]
    [RequirePermission("offboarding.read")]
    public async Task<ActionResult<IReadOnlyList<OffboardingCaseDto>>> GetCases(
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.GetCasesAsync(status, cancellationToken));
    }

    [HttpPost("cases")]
    [RequirePermission("offboarding.manage")]
    public async Task<ActionResult<OffboardingCaseDto>> CreateCase(
        [FromBody] CreateOffboardingCaseRequest request,
        CancellationToken cancellationToken = default)
    {
        OffboardingCaseDto created = await _offboardingService.CreateCaseAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCases), new { id = created.Id }, created);
    }

    [HttpPost("cases/{id:guid}/status")]
    [RequirePermission("offboarding.manage")]
    public async Task<ActionResult<OffboardingCaseDto>> UpdateCaseStatus(
        Guid id,
        [FromBody] UpdateOffboardingCaseStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.UpdateCaseStatusAsync(id, request, cancellationToken));
    }

    [HttpPost("cases/{caseId:guid}/clearance-items")]
    [RequirePermission("offboarding.manage")]
    public async Task<ActionResult<OffboardingClearanceItemDto>> AddClearanceItem(
        Guid caseId,
        [FromBody] CreateClearanceItemRequest request,
        CancellationToken cancellationToken = default)
    {
        OffboardingClearanceItemDto created = await _offboardingService.AddClearanceItemAsync(caseId, request, cancellationToken);
        return CreatedAtAction(nameof(GetCases), new { id = created.Id }, created);
    }

    [HttpPost("clearance-items/{itemId:guid}/action")]
    [RequirePermission("offboarding.manage")]
    public async Task<ActionResult<OffboardingClearanceItemDto>> UpdateClearanceItem(
        Guid itemId,
        [FromBody] UpdateClearanceItemRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.UpdateClearanceItemAsync(itemId, request, cancellationToken));
    }

    [HttpGet("retirement/policies")]
    [RequirePermission("offboarding.read")]
    public async Task<ActionResult<IReadOnlyList<RetirementPolicyDto>>> GetRetirementPolicies(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.GetRetirementPoliciesAsync(includeInactive, cancellationToken));
    }

    [HttpPost("retirement/policies")]
    [RequirePermission("offboarding.manage")]
    public async Task<ActionResult<RetirementPolicyDto>> CreateRetirementPolicy(
        [FromBody] CreateRetirementPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        RetirementPolicyDto created = await _offboardingService.CreateRetirementPolicyAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRetirementPolicies), new { id = created.Id }, created);
    }

    [HttpGet("retirement/schedules")]
    [RequirePermission("offboarding.read")]
    public async Task<ActionResult<IReadOnlyList<RetirementScheduleDto>>> GetRetirementSchedules(
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.GetRetirementSchedulesAsync(status, cancellationToken));
    }

    [HttpPost("retirement/schedules")]
    [RequirePermission("offboarding.manage")]
    public async Task<ActionResult<RetirementScheduleDto>> CreateRetirementSchedule(
        [FromBody] CreateRetirementScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        RetirementScheduleDto created = await _offboardingService.CreateRetirementScheduleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRetirementSchedules), new { id = created.Id }, created);
    }

    [HttpPost("retirement/schedules/{id:guid}/action")]
    [RequirePermission("offboarding.manage")]
    public async Task<ActionResult<RetirementScheduleDto>> UpdateRetirementSchedule(
        Guid id,
        [FromBody] UpdateRetirementScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.UpdateRetirementScheduleAsync(id, request, cancellationToken));
    }

    [HttpGet("retirement/calculate-severance")]
    [RequirePermission("offboarding.read")]
    public async Task<ActionResult<RetirementSeveranceEstimateDto>> CalculateRetirementSeverance(
        [FromQuery] Guid employeeId,
        [FromQuery] Guid policyId,
        [FromQuery] DateOnly? asOfDate,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _offboardingService.CalculateRetirementSeveranceAsync(employeeId, policyId, asOfDate, cancellationToken));
    }
}
