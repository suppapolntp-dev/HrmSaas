using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Performance;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Performance;

public sealed class PerformanceService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public PerformanceService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<PerformanceCycleDto>> GetCyclesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.PerformanceCycles
            .AsNoTracking()
            .OrderByDescending(c => c.PeriodStart)
            .Select(c => new PerformanceCycleDto(
                c.Id,
                c.Code,
                c.Name,
                c.PeriodStart,
                c.PeriodEnd,
                c.SelfReviewDueDate,
                c.ManagerReviewDueDate,
                c.Status))
            .ToListAsync(cancellationToken);
    }

    public async Task<PerformanceCycleDto> CreateCycleAsync(
        CreatePerformanceCycleRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.PerformanceCycles
            .AnyAsync(c => c.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Performance cycle code '{normalizedCode}' already exists.");
        }

        var cycle = PerformanceCycle.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Name,
            request.PeriodStart,
            request.PeriodEnd,
            request.SelfReviewDueDate,
            request.ManagerReviewDueDate);

        _dbContext.PerformanceCycles.Add(cycle);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new PerformanceCycleDto(
            cycle.Id,
            cycle.Code,
            cycle.Name,
            cycle.PeriodStart,
            cycle.PeriodEnd,
            cycle.SelfReviewDueDate,
            cycle.ManagerReviewDueDate,
            cycle.Status);
    }

    public async Task<PerformanceCycleDto> ChangeCycleStatusAsync(
        Guid id,
        ChangeCycleStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        PerformanceCycle cycle = await _dbContext.PerformanceCycles
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException("Performance cycle not found.");

        var result = cycle.ChangeStatus(request.Status, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new PerformanceCycleDto(
            cycle.Id,
            cycle.Code,
            cycle.Name,
            cycle.PeriodStart,
            cycle.PeriodEnd,
            cycle.SelfReviewDueDate,
            cycle.ManagerReviewDueDate,
            cycle.Status);
    }

    public async Task<IReadOnlyList<EmployeeGoalDto>> GetMyGoalsAsync(
        Guid? cycleId,
        CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);
        return await GetGoalsAsync(cycleId, employee.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<EmployeeGoalDto>> GetGoalsAsync(
        Guid? cycleId,
        Guid? employeeId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.EmployeeGoals.AsNoTracking();

        if (cycleId.HasValue)
        {
            query = query.Where(g => g.CycleId == cycleId.Value);
        }

        if (employeeId.HasValue)
        {
            query = query.Where(g => g.EmployeeId == employeeId.Value);
        }

        List<EmployeeGoal> goals = await query
            .OrderBy(g => g.DueDate)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> cycleNames = await _dbContext.PerformanceCycles
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        var result = new List<EmployeeGoalDto>(goals.Count);
        foreach (EmployeeGoal goal in goals)
        {
            cycleNames.TryGetValue(goal.CycleId, out string? cycleName);
            employeeNames.TryGetValue(goal.EmployeeId, out string? empName);
            result.Add(new EmployeeGoalDto(
                goal.Id,
                goal.CycleId,
                cycleName ?? string.Empty,
                goal.EmployeeId,
                empName ?? string.Empty,
                goal.FrameworkType,
                goal.Title,
                goal.MetricUnit,
                goal.TargetValue,
                goal.CurrentValue,
                goal.AchievementPercent,
                goal.WeightPercent,
                goal.Status,
                goal.DueDate));
        }

        return result;
    }

    public async Task<EmployeeGoalDto> CreateGoalAsync(
        CreateEmployeeGoalRequest request,
        bool canManageOthers,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        Guid targetEmployeeId = currentEmployee.Id;
        if (request.EmployeeId.HasValue && request.EmployeeId.Value != currentEmployee.Id)
        {
            if (!canManageOthers)
            {
                throw new ForbiddenException("You do not have permission to create goals for other employees.");
            }

            targetEmployeeId = request.EmployeeId.Value;
        }

        PerformanceCycle cycle = await _dbContext.PerformanceCycles
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.CycleId, cancellationToken)
            ?? throw new NotFoundException("Performance cycle not found.");

        Employee targetEmployee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == targetEmployeeId, cancellationToken)
            ?? throw new NotFoundException("Employee not found.");

        var goal = EmployeeGoal.Create(
            tenantId,
            companyId,
            cycle.Id,
            targetEmployee.Id,
            request.FrameworkType,
            request.Title,
            request.MetricUnit,
            request.TargetValue,
            request.CurrentValue,
            request.WeightPercent,
            request.DueDate);

        _dbContext.EmployeeGoals.Add(goal);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new EmployeeGoalDto(
            goal.Id,
            goal.CycleId,
            cycle.Name,
            goal.EmployeeId,
            $"{targetEmployee.FirstName} {targetEmployee.LastName}".Trim(),
            goal.FrameworkType,
            goal.Title,
            goal.MetricUnit,
            goal.TargetValue,
            goal.CurrentValue,
            goal.AchievementPercent,
            goal.WeightPercent,
            goal.Status,
            goal.DueDate);
    }

    public async Task<EmployeeGoalDto> UpdateGoalProgressAsync(
        Guid id,
        UpdateGoalProgressRequest request,
        bool canManageOthers,
        CancellationToken cancellationToken = default)
    {
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        EmployeeGoal goal = await _dbContext.EmployeeGoals
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken)
            ?? throw new NotFoundException("Goal not found.");

        if (!canManageOthers && goal.EmployeeId != currentEmployee.Id)
        {
            throw new ForbiddenException("You can only update your own goals.");
        }

        var result = goal.UpdateProgress(request.CurrentValue, request.Status, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<EmployeeGoalDto> list = await GetGoalsAsync(goal.CycleId, goal.EmployeeId, cancellationToken);
        return list.First(g => g.Id == goal.Id);
    }

    public async Task<IReadOnlyList<PerformanceReviewDto>> GetReviewsAsync(
        Guid? cycleId,
        bool mineOnly,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.PerformanceReviews.AsNoTracking();

        if (cycleId.HasValue)
        {
            query = query.Where(r => r.CycleId == cycleId.Value);
        }

        if (mineOnly)
        {
            Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);
            query = query.Where(r =>
                r.EmployeeId == currentEmployee.Id ||
                r.ReviewerEmployeeId == currentEmployee.Id);
        }

        List<PerformanceReview> reviews = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> cycleNames = await _dbContext.PerformanceCycles
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        var result = new List<PerformanceReviewDto>(reviews.Count);
        foreach (PerformanceReview review in reviews)
        {
            cycleNames.TryGetValue(review.CycleId, out string? cycleName);
            employeeNames.TryGetValue(review.EmployeeId, out string? empName);
            employeeNames.TryGetValue(review.ReviewerEmployeeId, out string? reviewerName);

            result.Add(new PerformanceReviewDto(
                review.Id,
                review.CycleId,
                cycleName ?? string.Empty,
                review.EmployeeId,
                empName ?? string.Empty,
                review.ReviewerEmployeeId,
                reviewerName ?? string.Empty,
                review.ReviewType,
                review.OverallScore,
                review.Strengths,
                review.Improvements,
                review.Status,
                review.SubmittedAt,
                review.AcknowledgedAt));
        }

        return result;
    }

    public async Task<PerformanceReviewDto> CreateReviewAsync(
        CreatePerformanceReviewRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        var review = PerformanceReview.Create(
            tenantId,
            companyId,
            request.CycleId,
            request.EmployeeId,
            request.ReviewerEmployeeId,
            request.ReviewType);

        _dbContext.PerformanceReviews.Add(review);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<PerformanceReviewDto> list = await GetReviewsAsync(review.CycleId, false, cancellationToken);
        return list.First(r => r.Id == review.Id);
    }

    public async Task<PerformanceReviewDto> SubmitReviewAsync(
        Guid id,
        SubmitPerformanceReviewRequest request,
        bool canManageOthers,
        CancellationToken cancellationToken = default)
    {
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        PerformanceReview review = await _dbContext.PerformanceReviews
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new NotFoundException("Performance review not found.");

        if (!canManageOthers && review.ReviewerEmployeeId != currentEmployee.Id)
        {
            throw new ForbiddenException("Only the assigned reviewer can submit this review.");
        }

        var result = review.Submit(request.OverallScore, request.Strengths, request.Improvements, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<PerformanceReviewDto> list = await GetReviewsAsync(review.CycleId, false, cancellationToken);
        return list.First(r => r.Id == review.Id);
    }

    public async Task<PerformanceReviewDto> AcknowledgeReviewAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        PerformanceReview review = await _dbContext.PerformanceReviews
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new NotFoundException("Performance review not found.");

        if (review.EmployeeId != currentEmployee.Id)
        {
            throw new ForbiddenException("Only the reviewed employee can acknowledge this review.");
        }

        var result = review.Acknowledge(DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<PerformanceReviewDto> list = await GetReviewsAsync(review.CycleId, false, cancellationToken);
        return list.First(r => r.Id == review.Id);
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
