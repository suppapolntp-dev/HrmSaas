using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Common;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Expenses;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Expenses;

public sealed class ExpenseExtendedService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public ExpenseExtendedService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<MileagePerDiemRateDto>> GetRatesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.MileagePerDiemRates.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        return await query
            .OrderBy(x => x.RateType)
            .ThenBy(x => x.Code)
            .Select(x => new MileagePerDiemRateDto(
                x.Id,
                x.Code,
                x.Name,
                x.RateType,
                x.RateAmount,
                x.Currency,
                x.EffectiveFrom,
                x.EffectiveTo,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<MileagePerDiemRateDto> CreateRateAsync(
        CreateMileagePerDiemRateRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.MileagePerDiemRates
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Rate code '{normalizedCode}' already exists.");
        }

        var rate = MileagePerDiemRate.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Name,
            request.RateType,
            request.RateAmount,
            request.Currency,
            request.EffectiveFrom,
            request.EffectiveTo,
            request.IsActive);

        _dbContext.MileagePerDiemRates.Add(rate);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new MileagePerDiemRateDto(
            rate.Id,
            rate.Code,
            rate.Name,
            rate.RateType,
            rate.RateAmount,
            rate.Currency,
            rate.EffectiveFrom,
            rate.EffectiveTo,
            rate.IsActive);
    }

    public async Task<IReadOnlyList<CashAdvanceDto>> GetMyAdvancesAsync(CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);
        return await QueryAdvancesAsync(employee.Id, null, cancellationToken);
    }

    public async Task<IReadOnlyList<CashAdvanceDto>> GetAdvancesAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        return await QueryAdvancesAsync(null, status, cancellationToken);
    }

    public async Task<CashAdvanceDto> RequestAdvanceAsync(
        RequestCashAdvanceRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        string number = $"ADV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";

        var advance = CashAdvance.Create(
            tenantId,
            companyId,
            employee.Id,
            number,
            request.Purpose,
            request.RequestedAmount,
            request.Currency,
            request.NeededByDate);

        _dbContext.CashAdvances.Add(advance);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var items = await QueryAdvancesAsync(employee.Id, null, cancellationToken);
        return items.First(x => x.Id == advance.Id);
    }

    public async Task<CashAdvanceDto> DecideAdvanceAsync(
        Guid advanceId,
        DecideCashAdvanceRequest request,
        CancellationToken cancellationToken = default)
    {
        Employee approver = await RequireCurrentEmployeeAsync(cancellationToken);
        CashAdvance advance = await _dbContext.CashAdvances
            .FirstOrDefaultAsync(x => x.Id == advanceId, cancellationToken)
            ?? throw new NotFoundException("Cash advance not found.");

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Result result = request.Approve
            ? advance.Approve(approver.Id, now)
            : advance.Reject(approver.Id, request.RejectionReason, now);

        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var items = await QueryAdvancesAsync(advance.EmployeeId, null, cancellationToken);
        return items.First(x => x.Id == advance.Id);
    }

    public async Task<CashAdvanceDto> DisburseAdvanceAsync(
        Guid advanceId,
        CancellationToken cancellationToken = default)
    {
        CashAdvance advance = await _dbContext.CashAdvances
            .FirstOrDefaultAsync(x => x.Id == advanceId, cancellationToken)
            ?? throw new NotFoundException("Cash advance not found.");

        Result result = advance.Disburse(DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var items = await QueryAdvancesAsync(advance.EmployeeId, null, cancellationToken);
        return items.First(x => x.Id == advance.Id);
    }

    public async Task<CashAdvanceDto> SettleAdvanceAsync(
        Guid advanceId,
        SettleCashAdvanceRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        CashAdvance advance = await _dbContext.CashAdvances
            .FirstOrDefaultAsync(x => x.Id == advanceId, cancellationToken)
            ?? throw new NotFoundException("Cash advance not found.");

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Result settleResult = advance.MarkSettled(now);
        if (settleResult.IsFailure)
        {
            throw new ConflictException(settleResult.Error.Message);
        }

        var settlement = CashAdvanceSettlement.Create(
            tenantId,
            companyId,
            advance.Id,
            advance.RequestedAmount,
            request.TotalSpentAmount,
            now,
            request.Notes);

        _dbContext.CashAdvanceSettlements.Add(settlement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var items = await QueryAdvancesAsync(advance.EmployeeId, null, cancellationToken);
        return items.First(x => x.Id == advance.Id);
    }

    private async Task<IReadOnlyList<CashAdvanceDto>> QueryAdvancesAsync(
        Guid? employeeId,
        string? status,
        CancellationToken cancellationToken)
    {
        var query = from a in _dbContext.CashAdvances.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on a.EmployeeId equals e.Id
                    join s in _dbContext.CashAdvanceSettlements.AsNoTracking() on a.Id equals s.CashAdvanceId into settleJoin
                    from settlement in settleJoin.DefaultIfEmpty()
                    select new { Advance = a, Employee = e, Settlement = settlement };

        if (employeeId.HasValue)
        {
            query = query.Where(x => x.Advance.EmployeeId == employeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Advance.Status == normalized);
        }

        var rows = await query
            .OrderByDescending(x => x.Advance.CreatedAt)
            .ToListAsync(cancellationToken);

        var result = new List<CashAdvanceDto>(rows.Count);
        foreach (var row in rows)
        {
            CashAdvanceSettlementDto? settlementDto = row.Settlement is null
                ? null
                : new CashAdvanceSettlementDto(
                    row.Settlement.Id,
                    row.Settlement.TotalSpentAmount,
                    row.Settlement.RefundedToCompanyAmount,
                    row.Settlement.ReimbursedToEmployeeAmount,
                    row.Settlement.SettledAtUtc,
                    row.Settlement.Notes);

            result.Add(new CashAdvanceDto(
                row.Advance.Id,
                row.Advance.EmployeeId,
                row.Employee.EmployeeCode,
                $"{row.Employee.FirstName} {row.Employee.LastName}",
                row.Advance.AdvanceNumber,
                row.Advance.Purpose,
                row.Advance.RequestedAmount,
                row.Advance.Currency,
                row.Advance.NeededByDate,
                row.Advance.Status,
                row.Advance.ApprovedAtUtc,
                row.Advance.DisbursedAtUtc,
                row.Advance.RejectionReason,
                settlementDto));
        }

        return result;
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private async Task<Employee> RequireCurrentEmployeeAsync(CancellationToken cancellationToken)
    {
        Guid userId = _tenantContext.CurrentUserId
            ?? throw new UnauthorizedException("Authenticated user context is required.");

        Employee? employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        return employee ?? throw new NotFoundException("Employee profile for current user was not found.");
    }
}
