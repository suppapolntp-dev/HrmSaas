using HrmSaas.Application.Features.Performance;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/performance")]
[Authorize]
public sealed class PerformanceController : ControllerBase
{
    private readonly PerformanceService _performanceService;

    public PerformanceController(PerformanceService performanceService)
    {
        _performanceService = performanceService;
    }

    [HttpGet("cycles")]
    [RequirePermission("portal.performance.read")]
    public async Task<ActionResult<IReadOnlyList<PerformanceCycleDto>>> GetCycles(CancellationToken cancellationToken)
    {
        return Ok(await _performanceService.GetCyclesAsync(cancellationToken));
    }

    [HttpPost("cycles")]
    [RequirePermission("performance.manage")]
    public async Task<ActionResult<PerformanceCycleDto>> CreateCycle(
        [FromBody] CreatePerformanceCycleRequest request,
        CancellationToken cancellationToken)
    {
        PerformanceCycleDto created = await _performanceService.CreateCycleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCycles), new { id = created.Id }, created);
    }

    [HttpPut("cycles/{id:guid}/status")]
    [RequirePermission("performance.manage")]
    public async Task<ActionResult<PerformanceCycleDto>> ChangeCycleStatus(
        Guid id,
        [FromBody] ChangeCycleStatusRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _performanceService.ChangeCycleStatusAsync(id, request, cancellationToken));
    }

    [HttpGet("my-goals")]
    [RequirePermission("portal.performance.read")]
    public async Task<ActionResult<IReadOnlyList<EmployeeGoalDto>>> GetMyGoals(
        [FromQuery] Guid? cycleId,
        CancellationToken cancellationToken)
    {
        return Ok(await _performanceService.GetMyGoalsAsync(cycleId, cancellationToken));
    }

    [HttpGet("goals")]
    [RequirePermission("performance.manage")]
    public async Task<ActionResult<IReadOnlyList<EmployeeGoalDto>>> GetGoals(
        [FromQuery] Guid? cycleId,
        [FromQuery] Guid? employeeId,
        CancellationToken cancellationToken)
    {
        return Ok(await _performanceService.GetGoalsAsync(cycleId, employeeId, cancellationToken));
    }

    [HttpPost("goals")]
    [RequirePermission("portal.performance.read")]
    public async Task<ActionResult<EmployeeGoalDto>> CreateGoal(
        [FromBody] CreateEmployeeGoalRequest request,
        CancellationToken cancellationToken)
    {
        bool canManageOthers = HasPermission("performance.manage");
        EmployeeGoalDto created = await _performanceService.CreateGoalAsync(request, canManageOthers, cancellationToken);
        return CreatedAtAction(nameof(GetMyGoals), new { id = created.Id }, created);
    }

    [HttpPut("goals/{id:guid}/progress")]
    [RequirePermission("portal.performance.read")]
    public async Task<ActionResult<EmployeeGoalDto>> UpdateGoalProgress(
        Guid id,
        [FromBody] UpdateGoalProgressRequest request,
        CancellationToken cancellationToken)
    {
        bool canManageOthers = HasPermission("performance.manage");
        return Ok(await _performanceService.UpdateGoalProgressAsync(id, request, canManageOthers, cancellationToken));
    }

    [HttpGet("reviews")]
    [RequirePermission("portal.performance.read")]
    public async Task<ActionResult<IReadOnlyList<PerformanceReviewDto>>> GetReviews(
        [FromQuery] Guid? cycleId,
        [FromQuery] bool mineOnly = true,
        CancellationToken cancellationToken = default)
    {
        bool canManageOthers = HasPermission("performance.manage");
        bool effectiveMineOnly = !canManageOthers || mineOnly;
        return Ok(await _performanceService.GetReviewsAsync(cycleId, effectiveMineOnly, cancellationToken));
    }

    [HttpPost("reviews")]
    [RequirePermission("performance.manage")]
    public async Task<ActionResult<PerformanceReviewDto>> CreateReview(
        [FromBody] CreatePerformanceReviewRequest request,
        CancellationToken cancellationToken)
    {
        PerformanceReviewDto created = await _performanceService.CreateReviewAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetReviews), new { id = created.Id }, created);
    }

    [HttpPost("reviews/{id:guid}/submit")]
    [RequirePermission("portal.performance.read")]
    public async Task<ActionResult<PerformanceReviewDto>> SubmitReview(
        Guid id,
        [FromBody] SubmitPerformanceReviewRequest request,
        CancellationToken cancellationToken)
    {
        bool canManageOthers = HasPermission("performance.manage");
        return Ok(await _performanceService.SubmitReviewAsync(id, request, canManageOthers, cancellationToken));
    }

    [HttpPost("reviews/{id:guid}/acknowledge")]
    [RequirePermission("portal.performance.read")]
    public async Task<ActionResult<PerformanceReviewDto>> AcknowledgeReview(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _performanceService.AcknowledgeReviewAsync(id, cancellationToken));
    }

    private bool HasPermission(string permissionCode)
    {
        return User.Claims.Any(c =>
            c.Type == "permission" &&
            string.Equals(c.Value, permissionCode, StringComparison.OrdinalIgnoreCase));
    }
}
