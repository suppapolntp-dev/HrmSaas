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

    [HttpGet("turnover")]
    [RequirePermission("analytics.executive.read")]
    public async Task<ActionResult<TurnoverAnalyticsDto>> GetTurnover(CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetTurnoverAnalyticsAsync(cancellationToken));
    }

    [HttpGet("absenteeism")]
    [RequirePermission("analytics.executive.read")]
    public async Task<ActionResult<AbsenteeismAnalyticsDto>> GetAbsenteeism(CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetAbsenteeismAnalyticsAsync(cancellationToken));
    }

    [HttpGet("payroll-forecast")]
    [RequirePermission("analytics.executive.read")]
    public async Task<ActionResult<PayrollForecastDto>> GetPayrollForecast(CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetPayrollForecastAsync(cancellationToken));
    }
}
