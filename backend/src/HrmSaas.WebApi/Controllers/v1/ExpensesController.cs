using HrmSaas.Application.Features.Expenses;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/expenses")]
[Authorize]
public sealed class ExpensesController : ControllerBase
{
    private readonly ExpenseService _expenseService;
    private readonly ExpenseExtendedService _expenseExtendedService;

    public ExpensesController(
        ExpenseService expenseService,
        ExpenseExtendedService expenseExtendedService)
    {
        _expenseService = expenseService;
        _expenseExtendedService = expenseExtendedService;
    }

    [HttpGet("categories")]
    [RequirePermission("portal.expense.read")]
    public async Task<ActionResult<IReadOnlyList<ExpenseCategoryDto>>> GetCategories(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.Claims.Any(c =>
            c.Type == "permission" &&
            string.Equals(c.Value, "expense.manage", StringComparison.OrdinalIgnoreCase));

        return Ok(await _expenseService.GetCategoriesAsync(includeInactive && canManage, cancellationToken));
    }

    [HttpPost("categories")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<ExpenseCategoryDto>> CreateCategory(
        [FromBody] CreateExpenseCategoryRequest request,
        CancellationToken cancellationToken)
    {
        ExpenseCategoryDto created = await _expenseService.CreateCategoryAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCategories), new { id = created.Id }, created);
    }

    [HttpGet("my-claims")]
    [RequirePermission("portal.expense.read")]
    public async Task<ActionResult<IReadOnlyList<ExpenseClaimDto>>> GetMyClaims(CancellationToken cancellationToken)
    {
        return Ok(await _expenseService.GetMyClaimsAsync(cancellationToken));
    }

    [HttpGet("claims")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<IReadOnlyList<ExpenseClaimDto>>> GetClaims(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        return Ok(await _expenseService.GetClaimsAsync(status, cancellationToken));
    }

    [HttpPost("claims")]
    [RequirePermission("portal.expense.read")]
    public async Task<ActionResult<ExpenseClaimDto>> SubmitClaim(
        [FromBody] SubmitExpenseClaimRequest request,
        CancellationToken cancellationToken)
    {
        ExpenseClaimDto created = await _expenseService.SubmitClaimAsync(request, cancellationToken);
        return Accepted(created);
    }

    [HttpPost("claims/{id:guid}/cancel")]
    [RequirePermission("portal.expense.read")]
    public async Task<ActionResult<ExpenseClaimDto>> CancelClaim(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _expenseService.CancelClaimAsync(id, cancellationToken));
    }

    [HttpPost("claims/{id:guid}/reimburse")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<ExpenseClaimDto>> ReimburseClaim(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _expenseService.MarkReimbursedAsync(id, cancellationToken));
    }

    [HttpGet("rates")]
    [RequirePermission("portal.expense.read")]
    public async Task<ActionResult<IReadOnlyList<MileagePerDiemRateDto>>> GetRates(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.Claims.Any(c =>
            c.Type == "permission" &&
            string.Equals(c.Value, "expense.manage", StringComparison.OrdinalIgnoreCase));

        return Ok(await _expenseExtendedService.GetRatesAsync(includeInactive && canManage, cancellationToken));
    }

    [HttpPost("rates")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<MileagePerDiemRateDto>> CreateRate(
        [FromBody] CreateMileagePerDiemRateRequest request,
        CancellationToken cancellationToken)
    {
        MileagePerDiemRateDto created = await _expenseExtendedService.CreateRateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRates), new { id = created.Id }, created);
    }

    [HttpGet("advances/my")]
    [RequirePermission("portal.expense.read")]
    public async Task<ActionResult<IReadOnlyList<CashAdvanceDto>>> GetMyAdvances(CancellationToken cancellationToken)
    {
        return Ok(await _expenseExtendedService.GetMyAdvancesAsync(cancellationToken));
    }

    [HttpGet("advances")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<IReadOnlyList<CashAdvanceDto>>> GetAdvances(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        return Ok(await _expenseExtendedService.GetAdvancesAsync(status, cancellationToken));
    }

    [HttpPost("advances")]
    [RequirePermission("portal.expense.read")]
    public async Task<ActionResult<CashAdvanceDto>> RequestAdvance(
        [FromBody] RequestCashAdvanceRequest request,
        CancellationToken cancellationToken)
    {
        CashAdvanceDto created = await _expenseExtendedService.RequestAdvanceAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetMyAdvances), new { id = created.Id }, created);
    }

    [HttpPost("advances/{id:guid}/decide")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<CashAdvanceDto>> DecideAdvance(
        Guid id,
        [FromBody] DecideCashAdvanceRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _expenseExtendedService.DecideAdvanceAsync(id, request, cancellationToken));
    }

    [HttpPost("advances/{id:guid}/disburse")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<CashAdvanceDto>> DisburseAdvance(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _expenseExtendedService.DisburseAdvanceAsync(id, cancellationToken));
    }

    [HttpPost("advances/{id:guid}/settle")]
    [RequirePermission("expense.manage")]
    public async Task<ActionResult<CashAdvanceDto>> SettleAdvance(
        Guid id,
        [FromBody] SettleCashAdvanceRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _expenseExtendedService.SettleAdvanceAsync(id, request, cancellationToken));
    }
}
