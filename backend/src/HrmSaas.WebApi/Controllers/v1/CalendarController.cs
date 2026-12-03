using HrmSaas.Application.Features.Calendar;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/calendar")]
[Authorize]
public sealed class CalendarController : ControllerBase
{
    private readonly CalendarService _calendarService;

    public CalendarController(CalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    [HttpGet("events")]
    [RequirePermission("portal.calendar.read")]
    public async Task<ActionResult<IReadOnlyList<CompanyCalendarEventDto>>> GetEvents(
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] Guid? branchId,
        [FromQuery] string? eventType,
        CancellationToken cancellationToken)
    {
        return Ok(await _calendarService.GetEventsAsync(year, month, branchId, eventType, cancellationToken));
    }

    [HttpPost("events")]
    [RequirePermission("org.calendar.manage")]
    public async Task<ActionResult<CompanyCalendarEventDto>> CreateEvent(
        [FromBody] CreateCalendarEventRequest request,
        CancellationToken cancellationToken)
    {
        CompanyCalendarEventDto created = await _calendarService.CreateEventAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetEvents), new { id = created.Id }, created);
    }

    [HttpPut("events/{id:guid}")]
    [RequirePermission("org.calendar.manage")]
    public async Task<ActionResult<CompanyCalendarEventDto>> UpdateEvent(
        Guid id,
        [FromBody] UpdateCalendarEventRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _calendarService.UpdateEventAsync(id, request, cancellationToken));
    }

    [HttpDelete("events/{id:guid}")]
    [RequirePermission("org.calendar.manage")]
    public async Task<IActionResult> DeleteEvent(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _calendarService.DeleteEventAsync(id, cancellationToken);
        return NoContent();
    }
}
