using HrmSaas.Application.Features.Workforce;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/workforce")]
[Authorize]
public sealed class WorkforceController : ControllerBase
{
    private readonly IWorkforceService _workforceService;

    public WorkforceController(IWorkforceService workforceService)
    {
        _workforceService = workforceService;
    }

    [HttpGet("options")]
    [RequirePermission("workforce.read")]
    public async Task<ActionResult<WorkforceOptionsDto>> GetOptions(CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.GetOptionsAsync(cancellationToken));
    }

    [HttpGet("headcount-budgets")]
    [RequirePermission("workforce.read")]
    public async Task<ActionResult<IReadOnlyList<HeadcountBudgetDto>>> GetHeadcountBudgets(
        [FromQuery] int? fiscalYear,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.GetHeadcountBudgetsAsync(fiscalYear, cancellationToken));
    }

    [HttpPost("headcount-budgets")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<HeadcountBudgetDto>> CreateHeadcountBudget(
        [FromBody] CreateHeadcountBudgetRequest request,
        CancellationToken cancellationToken = default)
    {
        HeadcountBudgetDto created = await _workforceService.CreateHeadcountBudgetAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetHeadcountBudgets), new { id = created.Id }, created);
    }

    [HttpPost("headcount-budgets/{id:guid}/approve")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<HeadcountBudgetDto>> ApproveHeadcountBudget(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.ApproveHeadcountBudgetAsync(id, cancellationToken));
    }

    [HttpDelete("headcount-budgets/{id:guid}")]
    [RequirePermission("workforce.manage")]
    public async Task<IActionResult> DeleteHeadcountBudget(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await _workforceService.DeleteHeadcountBudgetAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("key-positions")]
    [RequirePermission("workforce.read")]
    public async Task<ActionResult<IReadOnlyList<KeyPositionDto>>> GetKeyPositions(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.GetKeyPositionsAsync(cancellationToken));
    }

    [HttpPost("key-positions")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<KeyPositionDto>> CreateKeyPosition(
        [FromBody] CreateKeyPositionRequest request,
        CancellationToken cancellationToken = default)
    {
        KeyPositionDto created = await _workforceService.CreateKeyPositionAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetKeyPositions), new { id = created.Id }, created);
    }

    [HttpDelete("key-positions/{id:guid}")]
    [RequirePermission("workforce.manage")]
    public async Task<IActionResult> DeleteKeyPosition(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await _workforceService.DeleteKeyPositionAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("succession-candidates")]
    [RequirePermission("workforce.read")]
    public async Task<ActionResult<IReadOnlyList<SuccessionCandidateDto>>> GetSuccessionCandidates(
        [FromQuery] Guid? keyPositionId,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.GetSuccessionCandidatesAsync(keyPositionId, cancellationToken));
    }

    [HttpPost("succession-candidates")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<SuccessionCandidateDto>> CreateSuccessionCandidate(
        [FromBody] CreateSuccessionCandidateRequest request,
        CancellationToken cancellationToken = default)
    {
        SuccessionCandidateDto created = await _workforceService.CreateSuccessionCandidateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSuccessionCandidates), new { id = created.Id }, created);
    }

    [HttpPost("succession-candidates/{id:guid}/readiness")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<SuccessionCandidateDto>> UpdateSuccessionCandidateReadiness(
        Guid id,
        [FromBody] UpdateSuccessionCandidateReadinessRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.UpdateSuccessionCandidateReadinessAsync(id, request, cancellationToken));
    }

    [HttpDelete("succession-candidates/{id:guid}")]
    [RequirePermission("workforce.manage")]
    public async Task<IActionResult> DeleteSuccessionCandidate(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await _workforceService.DeleteSuccessionCandidateAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("nine-box")]
    [RequirePermission("workforce.read")]
    public async Task<ActionResult<IReadOnlyList<TalentNineBoxAssessmentDto>>> GetNineBoxAssessments(
        [FromQuery] string? cycleCode,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.GetNineBoxAssessmentsAsync(cycleCode, cancellationToken));
    }

    [HttpPost("nine-box")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<TalentNineBoxAssessmentDto>> CreateNineBoxAssessment(
        [FromBody] CreateTalentNineBoxAssessmentRequest request,
        CancellationToken cancellationToken = default)
    {
        TalentNineBoxAssessmentDto created = await _workforceService.CreateNineBoxAssessmentAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetNineBoxAssessments), new { id = created.Id }, created);
    }

    [HttpDelete("nine-box/{id:guid}")]
    [RequirePermission("workforce.manage")]
    public async Task<IActionResult> DeleteNineBoxAssessment(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await _workforceService.DeleteNineBoxAssessmentAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("internal-applications")]
    [RequirePermission("workforce.read")]
    public async Task<ActionResult<IReadOnlyList<InternalJobApplicationDto>>> GetInternalJobApplications(
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.GetInternalJobApplicationsAsync(status, cancellationToken));
    }

    [HttpPost("internal-applications")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<InternalJobApplicationDto>> CreateInternalJobApplication(
        [FromBody] CreateInternalJobApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        InternalJobApplicationDto created = await _workforceService.CreateInternalJobApplicationAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetInternalJobApplications), new { id = created.Id }, created);
    }

    [HttpPost("internal-applications/{id:guid}/status")]
    [RequirePermission("workforce.manage")]
    public async Task<ActionResult<InternalJobApplicationDto>> UpdateInternalJobApplicationStatus(
        Guid id,
        [FromBody] UpdateInternalJobApplicationStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _workforceService.UpdateInternalJobApplicationStatusAsync(id, request, cancellationToken));
    }
}
