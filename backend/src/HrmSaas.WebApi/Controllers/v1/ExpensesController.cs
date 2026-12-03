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

    public ExpensesController(ExpenseService expenseService)
    {
        _expenseService = expenseService;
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
}
