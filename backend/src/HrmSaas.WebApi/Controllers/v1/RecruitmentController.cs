using HrmSaas.Application.Features.Recruitment;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/recruitment")]
[Authorize]
public sealed class RecruitmentController : ControllerBase
{
    private readonly RecruitmentService _recruitmentService;

    public RecruitmentController(RecruitmentService recruitmentService)
    {
        _recruitmentService = recruitmentService;
    }

    [HttpGet("postings")]
    [RequirePermission("recruitment.read")]
    public async Task<ActionResult<IReadOnlyList<JobPostingDto>>> GetPostings(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.GetJobPostingsAsync(status, cancellationToken));
    }

    [HttpPost("postings")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobPostingDto>> CreatePosting(
        [FromBody] CreateJobPostingRequest request,
        CancellationToken cancellationToken)
    {
        JobPostingDto created = await _recruitmentService.CreateJobPostingAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetPostings), new { id = created.Id }, created);
    }

    [HttpPut("postings/{id:guid}")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobPostingDto>> UpdatePosting(
        Guid id,
        [FromBody] UpdateJobPostingRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.UpdateJobPostingAsync(id, request, cancellationToken));
    }

    [HttpPost("postings/{id:guid}/publish")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobPostingDto>> PublishPosting(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.PublishJobPostingAsync(id, cancellationToken));
    }

    [HttpPost("postings/{id:guid}/close")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobPostingDto>> ClosePosting(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.CloseJobPostingAsync(id, cancellationToken));
    }

    [HttpGet("applications")]
    [RequirePermission("recruitment.read")]
    public async Task<ActionResult<IReadOnlyList<JobApplicationDto>>> GetApplications(
        [FromQuery] Guid? jobPostingId,
        [FromQuery] string? stage,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.GetApplicationsAsync(jobPostingId, stage, cancellationToken));
    }

    [HttpPost("applications")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobApplicationDto>> CreateApplication(
        [FromBody] CreateJobApplicationRequest request,
        CancellationToken cancellationToken)
    {
        JobApplicationDto created = await _recruitmentService.CreateApplicationAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetApplications), new { id = created.Id }, created);
    }

    [HttpPut("applications/{id:guid}/stage")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobApplicationDto>> UpdateApplicationStage(
        Guid id,
        [FromBody] UpdateApplicationStageRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.UpdateApplicationStageAsync(id, request, cancellationToken));
    }

    [HttpGet("onboarding-tasks")]
    [RequirePermission("recruitment.read")]
    public async Task<ActionResult<IReadOnlyList<OnboardingTaskDto>>> GetOnboardingTasks(
        [FromQuery] Guid? employeeId,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.GetOnboardingTasksAsync(employeeId, cancellationToken));
    }

    [HttpPost("onboarding-tasks")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<OnboardingTaskDto>> CreateOnboardingTask(
        [FromBody] CreateOnboardingTaskRequest request,
        CancellationToken cancellationToken)
    {
        OnboardingTaskDto created = await _recruitmentService.CreateOnboardingTaskAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetOnboardingTasks), new { id = created.Id }, created);
    }

    [HttpPut("onboarding-tasks/{id:guid}/status")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<OnboardingTaskDto>> UpdateOnboardingTaskStatus(
        Guid id,
        [FromBody] UpdateOnboardingTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentService.UpdateOnboardingTaskStatusAsync(id, request, cancellationToken));
    }
}
