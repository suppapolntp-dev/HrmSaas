using HrmSaas.Application.Features.Engagement;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/engagement")]
[Authorize]
public sealed class EngagementController : ControllerBase
{
    private readonly EngagementService _engagementService;

    public EngagementController(EngagementService engagementService)
    {
        _engagementService = engagementService;
    }

    [HttpGet("badges")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<IReadOnlyList<RecognitionBadgeDto>>> GetBadges(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.Claims.Any(c =>
            c.Type == "permission" &&
            string.Equals(c.Value, "engagement.manage", StringComparison.OrdinalIgnoreCase));

        return Ok(await _engagementService.GetBadgesAsync(includeInactive && canManage, cancellationToken));
    }

    [HttpPost("badges")]
    [RequirePermission("engagement.manage")]
    public async Task<ActionResult<RecognitionBadgeDto>> CreateBadge(
        [FromBody] CreateRecognitionBadgeRequest request,
        CancellationToken cancellationToken)
    {
        RecognitionBadgeDto created = await _engagementService.CreateBadgeAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBadges), new { id = created.Id }, created);
    }

    [HttpGet("feed")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<IReadOnlyList<EmployeeRecognitionDto>>> GetFeed(
        [FromQuery] int limit = 25,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _engagementService.GetFeedAsync(limit, cancellationToken));
    }

    [HttpGet("my-summary")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<MyEngagementSummaryDto>> GetMySummary(CancellationToken cancellationToken)
    {
        return Ok(await _engagementService.GetMySummaryAsync(cancellationToken));
    }

    [HttpPost("recognitions")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<EmployeeRecognitionDto>> SendRecognition(
        [FromBody] SendRecognitionRequest request,
        CancellationToken cancellationToken)
    {
        EmployeeRecognitionDto created = await _engagementService.SendRecognitionAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetFeed), new { id = created.Id }, created);
    }

    [HttpGet("announcements")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<IReadOnlyList<CompanyAnnouncementDto>>> GetAnnouncements(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _engagementService.GetAnnouncementsAsync(cancellationToken));
    }

    [HttpPost("announcements")]
    [RequirePermission("engagement.announce.manage")]
    public async Task<ActionResult<CompanyAnnouncementDto>> CreateAnnouncement(
        [FromBody] CreateAnnouncementRequest request,
        CancellationToken cancellationToken)
    {
        CompanyAnnouncementDto created = await _engagementService.CreateAnnouncementAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAnnouncements), new { id = created.Id }, created);
    }

    [HttpPost("announcements/{id:guid}/read")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<AnnouncementReadReceiptDto>> MarkAnnouncementRead(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _engagementService.MarkAnnouncementReadAsync(id, cancellationToken));
    }

    [HttpGet("surveys")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<IReadOnlyList<PulseSurveyDto>>> GetSurveys(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _engagementService.GetSurveysAsync(cancellationToken));
    }

    [HttpPost("surveys")]
    [RequirePermission("engagement.announce.manage")]
    public async Task<ActionResult<PulseSurveyDto>> CreateSurvey(
        [FromBody] CreatePulseSurveyRequest request,
        CancellationToken cancellationToken)
    {
        PulseSurveyDto created = await _engagementService.CreateSurveyAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSurveys), new { id = created.Id }, created);
    }

    [HttpPost("surveys/{id:guid}/respond")]
    [RequirePermission("portal.engagement.read")]
    public async Task<ActionResult<PulseSurveyDto>> RespondToSurvey(
        Guid id,
        [FromBody] RespondPulseSurveyRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _engagementService.RespondToSurveyAsync(id, request, cancellationToken));
    }
}
