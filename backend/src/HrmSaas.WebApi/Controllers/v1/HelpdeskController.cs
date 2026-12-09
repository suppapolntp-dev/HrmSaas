using HrmSaas.Application.Features.Helpdesk;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/helpdesk")]
[Authorize]
public sealed class HelpdeskController : ControllerBase
{
    private readonly IHelpdeskService _helpdeskService;

    public HelpdeskController(IHelpdeskService helpdeskService)
    {
        _helpdeskService = helpdeskService;
    }

    [HttpGet("sla-policies")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<IReadOnlyList<HrSlaPolicyDto>>> GetSlaPolicies(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _helpdeskService.GetSlaPoliciesAsync(includeInactive, cancellationToken));
    }

    [HttpPost("sla-policies")]
    [RequirePermission("helpdesk.manage")]
    public async Task<ActionResult<HrSlaPolicyDto>> CreateSlaPolicy(
        [FromBody] CreateHrSlaPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        HrSlaPolicyDto created = await _helpdeskService.CreateSlaPolicyAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSlaPolicies), new { id = created.Id }, created);
    }

    [HttpGet("tickets")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<IReadOnlyList<HrTicketDto>>> GetTickets(
        [FromQuery] string? status,
        [FromQuery] string? category,
        [FromQuery] bool mineOnly = false,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.HasClaim("permission", "helpdesk.manage");
        bool effectiveMineOnly = !canManage || mineOnly;
        return Ok(await _helpdeskService.GetTicketsAsync(status, category, effectiveMineOnly, cancellationToken));
    }

    [HttpPost("tickets")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<HrTicketDto>> CreateTicket(
        [FromBody] CreateHrTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        HrTicketDto created = await _helpdeskService.CreateTicketAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetTickets), new { id = created.Id }, created);
    }

    [HttpPost("tickets/{id:guid}/assign")]
    [RequirePermission("helpdesk.manage")]
    public async Task<ActionResult<HrTicketDto>> AssignTicket(
        Guid id,
        [FromBody] AssignHrTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _helpdeskService.AssignTicketAsync(id, request, cancellationToken));
    }

    [HttpPost("tickets/{id:guid}/status")]
    [RequirePermission("helpdesk.manage")]
    public async Task<ActionResult<HrTicketDto>> UpdateTicketStatus(
        Guid id,
        [FromBody] UpdateHrTicketStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _helpdeskService.UpdateTicketStatusAsync(id, request, cancellationToken));
    }

    [HttpGet("tickets/{id:guid}/comments")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<IReadOnlyList<HrTicketCommentDto>>> GetTicketComments(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.HasClaim("permission", "helpdesk.manage");
        return Ok(await _helpdeskService.GetTicketCommentsAsync(id, canManage, cancellationToken));
    }

    [HttpPost("tickets/{id:guid}/comments")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<HrTicketCommentDto>> AddTicketComment(
        Guid id,
        [FromBody] AddHrTicketCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.HasClaim("permission", "helpdesk.manage");
        HrTicketCommentDto created = await _helpdeskService.AddTicketCommentAsync(id, request, canManage, cancellationToken);
        return CreatedAtAction(nameof(GetTicketComments), new { id }, created);
    }

    [HttpGet("knowledge-articles")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<IReadOnlyList<KnowledgeArticleDto>>> GetKnowledgeArticles(
        [FromQuery] bool publishedOnly = true,
        [FromQuery] string? category = null,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.HasClaim("permission", "helpdesk.manage");
        bool effectivePublishedOnly = !canManage || publishedOnly;
        return Ok(await _helpdeskService.GetKnowledgeArticlesAsync(effectivePublishedOnly, category, cancellationToken));
    }

    [HttpGet("knowledge-articles/{id:guid}")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<KnowledgeArticleDto>> GetKnowledgeArticleById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _helpdeskService.GetKnowledgeArticleByIdAsync(id, cancellationToken));
    }

    [HttpPost("knowledge-articles")]
    [RequirePermission("helpdesk.manage")]
    public async Task<ActionResult<KnowledgeArticleDto>> CreateKnowledgeArticle(
        [FromBody] CreateKnowledgeArticleRequest request,
        CancellationToken cancellationToken = default)
    {
        KnowledgeArticleDto created = await _helpdeskService.CreateKnowledgeArticleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetKnowledgeArticleById), new { id = created.Id }, created);
    }

    [HttpGet("letters")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<IReadOnlyList<GeneratedHrLetterDto>>> GetHrLetters(
        [FromQuery] bool mineOnly = false,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.HasClaim("permission", "helpdesk.manage");
        bool effectiveMineOnly = !canManage || mineOnly;
        return Ok(await _helpdeskService.GetHrLettersAsync(effectiveMineOnly, cancellationToken));
    }

    [HttpPost("letters/generate")]
    [RequirePermission("helpdesk.read")]
    public async Task<ActionResult<GeneratedHrLetterDto>> GenerateHrLetter(
        [FromBody] GenerateHrLetterRequest request,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.HasClaim("permission", "helpdesk.manage");
        GeneratedHrLetterDto created = await _helpdeskService.GenerateHrLetterAsync(request, canManage, cancellationToken);
        return CreatedAtAction(nameof(GetHrLetters), new { id = created.Id }, created);
    }

    [HttpPost("letters/{id:guid}/issue")]
    [RequirePermission("helpdesk.manage")]
    public async Task<ActionResult<GeneratedHrLetterDto>> IssueHrLetter(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _helpdeskService.IssueHrLetterAsync(id, cancellationToken));
    }

    [HttpPost("letters/{id:guid}/revoke")]
    [RequirePermission("helpdesk.manage")]
    public async Task<ActionResult<GeneratedHrLetterDto>> RevokeHrLetter(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _helpdeskService.RevokeHrLetterAsync(id, cancellationToken));
    }
}
