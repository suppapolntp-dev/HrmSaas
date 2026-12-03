using System.Text.Json;
using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Expenses;
using HrmSaas.Domain.Workflows;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Expenses;

public sealed class ExpenseService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public ExpenseService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<ExpenseCategoryDto>> GetCategoriesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ExpenseCategories.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(c => c.IsActive);
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new ExpenseCategoryDto(
                c.Id,
                c.Code,
                c.Name,
                c.MaxAmountPerClaim,
                c.RequiresReceipt,
                c.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<ExpenseCategoryDto> CreateCategoryAsync(
        CreateExpenseCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.ExpenseCategories
            .AnyAsync(c => c.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Expense category code '{normalizedCode}' already exists.");
        }

        var category = ExpenseCategory.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Name,
            request.MaxAmountPerClaim,
            request.RequiresReceipt,
            request.IsActive);

        _dbContext.ExpenseCategories.Add(category);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ExpenseCategoryDto(
            category.Id,
            category.Code,
            category.Name,
            category.MaxAmountPerClaim,
            category.RequiresReceipt,
            category.IsActive);
    }

    public async Task<IReadOnlyList<ExpenseClaimDto>> GetMyClaimsAsync(CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);
        return await QueryClaimsAsync(employee.Id, null, cancellationToken);
    }

    public async Task<IReadOnlyList<ExpenseClaimDto>> GetClaimsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        return await QueryClaimsAsync(null, status, cancellationToken);
    }

    public async Task<ExpenseClaimDto> SubmitClaimAsync(
        SubmitExpenseClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        ExpenseCategory category = await _dbContext.ExpenseCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ExpenseCategoryId && c.IsActive, cancellationToken)
            ?? throw new NotFoundException("Active expense category not found.");

        if (category.RequiresReceipt && string.IsNullOrWhiteSpace(request.ReceiptReference))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["receiptReference"] = [$"Category '{category.Name}' requires a receipt reference."]
            });
        }

        if (category.MaxAmountPerClaim.HasValue && request.Amount > category.MaxAmountPerClaim.Value)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["amount"] = [$"Amount exceeds the maximum limit ({category.MaxAmountPerClaim.Value:N2}) for '{category.Name}'."]
            });
        }

        WorkflowDefinition workflow = await _dbContext.WorkflowDefinitions
            .AsNoTracking()
            .Where(w =>
                w.IsActive &&
                w.RequestType == WorkflowRequestType.Expense &&
                (w.DepartmentId == employee.DepartmentId || w.DepartmentId == null))
            .OrderByDescending(w => w.DepartmentId.HasValue)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("No active approval workflow definition found for EXPENSE.");

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string claimNumber = $"EXP-{utcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var claim = ExpenseClaim.Create(
            tenantId,
            companyId,
            employee.Id,
            category.Id,
            claimNumber,
            request.ExpenseDate,
            request.Amount,
            request.Currency,
            request.Description,
            request.ReceiptReference);

        string payloadJson = JsonSerializer.Serialize(new
        {
            claimNumber = claim.ClaimNumber,
            categoryCode = category.Code,
            categoryName = category.Name,
            amount = claim.Amount,
            currency = claim.Currency,
            expenseDate = claim.ExpenseDate
        });

        var approval = ApprovalRequest.Create(
            tenantId,
            companyId,
            employee.Id,
            WorkflowRequestType.Expense,
            claim.Id,
            workflow.Id,
            payloadJson,
            utcNow);

        claim.AttachApprovalRequest(approval.Id);

        _dbContext.ExpenseClaims.Add(claim);
        _dbContext.ApprovalRequests.Add(approval);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ExpenseClaimDto(
            claim.Id,
            claim.EmployeeId,
            employee.EmployeeCode,
            $"{employee.FirstName} {employee.LastName}".Trim(),
            category.Id,
            category.Name,
            claim.ClaimNumber,
            claim.ExpenseDate,
            claim.Amount,
            claim.Currency,
            claim.Description,
            claim.ReceiptReference,
            claim.Status,
            claim.ApprovalRequestId,
            claim.ReimbursedAt);
    }

    public async Task<ExpenseClaimDto> CancelClaimAsync(
        Guid claimId,
        CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        ExpenseClaim claim = await _dbContext.ExpenseClaims
            .FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken)
            ?? throw new NotFoundException("Expense claim not found.");

        if (claim.EmployeeId != employee.Id)
        {
            throw new ForbiddenException("You can only cancel your own expense claims.");
        }

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        var cancelResult = claim.Cancel(utcNow);
        if (cancelResult.IsFailure)
        {
            throw new ConflictException(cancelResult.Error.Message);
        }

        if (claim.ApprovalRequestId.HasValue)
        {
            ApprovalRequest? approval = await _dbContext.ApprovalRequests
                .FirstOrDefaultAsync(a => a.Id == claim.ApprovalRequestId.Value, cancellationToken);
            approval?.Cancel(utcNow);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<ExpenseClaimDto> list = await QueryClaimsAsync(employee.Id, null, cancellationToken);
        return list.First(c => c.Id == claim.Id);
    }

    public async Task<ExpenseClaimDto> MarkReimbursedAsync(
        Guid claimId,
        CancellationToken cancellationToken = default)
    {
        Employee actor = await RequireCurrentEmployeeAsync(cancellationToken);

        ExpenseClaim claim = await _dbContext.ExpenseClaims
            .FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken)
            ?? throw new NotFoundException("Expense claim not found.");

        var result = claim.MarkReimbursed(actor.Id, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<ExpenseClaimDto> list = await QueryClaimsAsync(null, null, cancellationToken);
        return list.First(c => c.Id == claim.Id);
    }

    private async Task<IReadOnlyList<ExpenseClaimDto>> QueryClaimsAsync(
        Guid? employeeId,
        string? status,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.ExpenseClaims.AsNoTracking();

        if (employeeId.HasValue)
        {
            query = query.Where(c => c.EmployeeId == employeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(c => c.Status == normalizedStatus);
        }

        List<ExpenseClaim> claims = await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, Employee> employees = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, cancellationToken);

        Dictionary<Guid, string> categories = await _dbContext.ExpenseCategories
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        var result = new List<ExpenseClaimDto>(claims.Count);
        foreach (ExpenseClaim claim in claims)
        {
            employees.TryGetValue(claim.EmployeeId, out Employee? emp);
            categories.TryGetValue(claim.ExpenseCategoryId, out string? catName);

            result.Add(new ExpenseClaimDto(
                claim.Id,
                claim.EmployeeId,
                emp?.EmployeeCode ?? string.Empty,
                emp is null ? string.Empty : $"{emp.FirstName} {emp.LastName}".Trim(),
                claim.ExpenseCategoryId,
                catName ?? string.Empty,
                claim.ClaimNumber,
                claim.ExpenseDate,
                claim.Amount,
                claim.Currency,
                claim.Description,
                claim.ReceiptReference,
                claim.Status,
                claim.ApprovalRequestId,
                claim.ReimbursedAt));
        }

        return result;
    }

    private async Task<Employee> RequireCurrentEmployeeAsync(CancellationToken cancellationToken)
    {
        Guid userId = _tenantContext.CurrentUserId
            ?? throw new UnauthorizedException("Authenticated user context is required.");

        return await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Employee profile not found for the current user.");
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        Guid tenantId = _tenantContext.TenantId
            ?? throw new UnauthorizedException("Tenant context is required.");
        Guid companyId = _tenantContext.ActiveCompanyId
            ?? throw new ForbiddenException("Active company context is required.");
        return (tenantId, companyId);
    }
}
