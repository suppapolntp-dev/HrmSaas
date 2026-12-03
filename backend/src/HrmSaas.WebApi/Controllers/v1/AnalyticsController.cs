using HrmSaas.Application.Features.Analytics;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/analytics")]
[Authorize]
public sealed class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _analyticsService;

    public AnalyticsController(AnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("executive-summary")]
    [RequirePermission("analytics.executive.read")]
    public async Task<ActionResult<ExecutiveAnalyticsSummaryDto>> GetExecutiveSummary(CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetExecutiveSummaryAsync(cancellationToken));
    }
}
