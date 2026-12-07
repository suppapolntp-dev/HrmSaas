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
    private readonly RecruitmentExtendedService _recruitmentExtendedService;

    public RecruitmentController(
        RecruitmentService recruitmentService,
        RecruitmentExtendedService recruitmentExtendedService)
    {
        _recruitmentService = recruitmentService;
        _recruitmentExtendedService = recruitmentExtendedService;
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

    [HttpGet("requisitions")]
    [RequirePermission("recruitment.read")]
    public async Task<ActionResult<IReadOnlyList<HeadcountRequisitionDto>>> GetRequisitions(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentExtendedService.GetRequisitionsAsync(status, cancellationToken));
    }

    [HttpPost("requisitions")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<HeadcountRequisitionDto>> CreateRequisition(
        [FromBody] CreateHeadcountRequisitionRequest request,
        CancellationToken cancellationToken)
    {
        HeadcountRequisitionDto created = await _recruitmentExtendedService.CreateRequisitionAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRequisitions), new { id = created.Id }, created);
    }

    [HttpPost("requisitions/{id:guid}/decide")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<HeadcountRequisitionDto>> DecideRequisition(
        Guid id,
        [FromBody] DecideHeadcountRequisitionRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentExtendedService.DecideRequisitionAsync(id, request, cancellationToken));
    }

    [HttpGet("interviews")]
    [RequirePermission("recruitment.read")]
    public async Task<ActionResult<IReadOnlyList<InterviewScheduleDto>>> GetInterviews(
        [FromQuery] Guid? jobApplicationId,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentExtendedService.GetInterviewsAsync(jobApplicationId, cancellationToken));
    }

    [HttpPost("interviews")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<InterviewScheduleDto>> ScheduleInterview(
        [FromBody] CreateInterviewScheduleRequest request,
        CancellationToken cancellationToken)
    {
        InterviewScheduleDto created = await _recruitmentExtendedService.ScheduleInterviewAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetInterviews), new { id = created.Id }, created);
    }

    [HttpPost("interviews/{id:guid}/scorecards")]
    [RequirePermission("recruitment.read")]
    public async Task<ActionResult<InterviewScorecardDto>> SubmitScorecard(
        Guid id,
        [FromBody] SubmitInterviewScorecardRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentExtendedService.SubmitScorecardAsync(id, request, cancellationToken));
    }

    [HttpGet("offers")]
    [RequirePermission("recruitment.read")]
    public async Task<ActionResult<IReadOnlyList<JobOfferDto>>> GetOffers(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentExtendedService.GetOffersAsync(status, cancellationToken));
    }

    [HttpPost("offers")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobOfferDto>> CreateOffer(
        [FromBody] CreateJobOfferRequest request,
        CancellationToken cancellationToken)
    {
        JobOfferDto created = await _recruitmentExtendedService.CreateOfferAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetOffers), new { id = created.Id }, created);
    }

    [HttpPost("offers/{id:guid}/send")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobOfferDto>> SendOffer(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentExtendedService.SendOfferAsync(id, cancellationToken));
    }

    [HttpPost("offers/{id:guid}/respond")]
    [RequirePermission("recruitment.manage")]
    public async Task<ActionResult<JobOfferDto>> RespondOffer(
        Guid id,
        [FromBody] RespondJobOfferRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _recruitmentExtendedService.RespondOfferAsync(id, request, cancellationToken));
    }
}
