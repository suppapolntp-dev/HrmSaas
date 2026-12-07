using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Common;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Performance;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Performance;

public sealed class PerformanceExtendedService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public PerformanceExtendedService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<Feedback360RequestDto>> GetFeedback360RequestsAsync(
        Guid? cycleId,
        bool onlyMyPending,
        CancellationToken cancellationToken = default)
    {
        Guid? currentEmployeeId = null;
        if (onlyMyPending)
        {
            Employee current = await RequireCurrentEmployeeAsync(cancellationToken);
            currentEmployeeId = current.Id;
        }

        var query = from r in _dbContext.Feedback360Requests.AsNoTracking()
                    join c in _dbContext.PerformanceCycles.AsNoTracking() on r.CycleId equals c.Id
                    join sub in _dbContext.Employees.AsNoTracking() on r.SubjectEmployeeId equals sub.Id
                    join rev in _dbContext.Employees.AsNoTracking() on r.ReviewerEmployeeId equals rev.Id
                    join resp in _dbContext.Feedback360Responses.AsNoTracking() on r.Id equals resp.RequestId into respJoin
                    from response in respJoin.DefaultIfEmpty()
                    select new
                    {
                        Request = r,
                        Cycle = c,
                        Subject = sub,
                        Reviewer = rev,
                        Response = response
                    };

        if (cycleId.HasValue)
        {
            query = query.Where(x => x.Request.CycleId == cycleId.Value);
        }

        if (currentEmployeeId.HasValue)
        {
            query = query.Where(x => x.Request.ReviewerEmployeeId == currentEmployeeId.Value
                && x.Request.Status == Feedback360Status.Pending);
        }

        var rows = await query
            .OrderBy(x => x.Request.DueDate)
            .ToListAsync(cancellationToken);

        var result = new List<Feedback360RequestDto>(rows.Count);
        foreach (var row in rows)
        {
            Feedback360ResponseDto? responseDto = row.Response is null
                ? null
                : new Feedback360ResponseDto(
                    row.Response.Id,
                    row.Response.Strengths,
                    row.Response.AreasForImprovement,
                    row.Response.CollaborationRating,
                    row.Response.ExecutionRating,
                    row.Response.LeadershipRating,
                    row.Response.SubmittedAtUtc);

            result.Add(new Feedback360RequestDto(
                row.Request.Id,
                row.Request.CycleId,
                row.Cycle.Name,
                row.Request.SubjectEmployeeId,
                $"{row.Subject.FirstName} {row.Subject.LastName}",
                row.Request.ReviewerEmployeeId,
                $"{row.Reviewer.FirstName} {row.Reviewer.LastName}",
                row.Request.Relationship,
                row.Request.DueDate,
                row.Request.Status,
                responseDto));
        }

        return result;
    }

    public async Task<Feedback360RequestDto> CreateFeedback360RequestAsync(
        CreateFeedback360Request request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        bool cycleExists = await _dbContext.PerformanceCycles.AnyAsync(x => x.Id == request.CycleId, cancellationToken);
        if (!cycleExists)
        {
            throw new NotFoundException("Performance cycle not found.");
        }

        var entity = Feedback360Request.Create(
            tenantId,
            companyId,
            request.CycleId,
            request.SubjectEmployeeId,
            request.ReviewerEmployeeId,
            request.Relationship,
            request.DueDate);

        _dbContext.Feedback360Requests.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var list = await GetFeedback360RequestsAsync(request.CycleId, false, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task<Feedback360RequestDto> SubmitFeedback360ResponseAsync(
        Guid requestId,
        SubmitFeedback360ResponseRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee reviewer = await RequireCurrentEmployeeAsync(cancellationToken);

        Feedback360Request feedbackRequest = await _dbContext.Feedback360Requests
            .FirstOrDefaultAsync(x => x.Id == requestId, cancellationToken)
            ?? throw new NotFoundException("Feedback 360 request not found.");

        if (feedbackRequest.ReviewerEmployeeId != reviewer.Id)
        {
            throw new ForbiddenException("Only the assigned reviewer can submit this 360 feedback.");
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Result markResult = feedbackRequest.MarkSubmitted(now);
        if (markResult.IsFailure)
        {
            throw new ConflictException(markResult.Error.Message);
        }

        var response = Feedback360Response.Create(
            tenantId,
            companyId,
            feedbackRequest.Id,
            request.Strengths,
            request.AreasForImprovement,
            request.CollaborationRating,
            request.ExecutionRating,
            request.LeadershipRating,
            now);

        _dbContext.Feedback360Responses.Add(response);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var list = await GetFeedback360RequestsAsync(feedbackRequest.CycleId, false, cancellationToken);
        return list.First(x => x.Id == feedbackRequest.Id);
    }

    public async Task<IReadOnlyList<MeritBonusMatrixDto>> GetMeritMatrixAsync(
        Guid? cycleId,
        CancellationToken cancellationToken = default)
    {
        var query = from m in _dbContext.MeritBonusMatrices.AsNoTracking()
                    join c in _dbContext.PerformanceCycles.AsNoTracking() on m.CycleId equals c.Id
                    select new { Matrix = m, Cycle = c };

        if (cycleId.HasValue)
        {
            query = query.Where(x => x.Matrix.CycleId == cycleId.Value);
        }

        return await query
            .OrderByDescending(x => x.Matrix.MinScore)
            .Select(x => new MeritBonusMatrixDto(
                x.Matrix.Id,
                x.Matrix.CycleId,
                x.Cycle.Name,
                x.Matrix.RatingGrade,
                x.Matrix.MinScore,
                x.Matrix.MaxScore,
                x.Matrix.MeritIncreasePercent,
                x.Matrix.BonusMultiplierPercent,
                x.Matrix.Notes))
            .ToListAsync(cancellationToken);
    }

    public async Task<MeritBonusMatrixDto> CreateMeritMatrixAsync(
        CreateMeritBonusMatrixRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        PerformanceCycle cycle = await _dbContext.PerformanceCycles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.CycleId, cancellationToken)
            ?? throw new NotFoundException("Performance cycle not found.");

        string normalizedGrade = request.RatingGrade.Trim().ToUpperInvariant();
        bool duplicate = await _dbContext.MeritBonusMatrices
            .AnyAsync(x => x.CycleId == request.CycleId && x.RatingGrade == normalizedGrade, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Merit matrix grade '{normalizedGrade}' already exists for this cycle.");
        }

        var matrix = MeritBonusMatrix.Create(
            tenantId,
            companyId,
            request.CycleId,
            normalizedGrade,
            request.MinScore,
            request.MaxScore,
            request.MeritIncreasePercent,
            request.BonusMultiplierPercent,
            request.Notes);

        _dbContext.MeritBonusMatrices.Add(matrix);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new MeritBonusMatrixDto(
            matrix.Id,
            matrix.CycleId,
            cycle.Name,
            matrix.RatingGrade,
            matrix.MinScore,
            matrix.MaxScore,
            matrix.MeritIncreasePercent,
            matrix.BonusMultiplierPercent,
            matrix.Notes);
    }

    public async Task<IReadOnlyList<PerformanceImprovementPlanDto>> GetPipsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from p in _dbContext.PerformanceImprovementPlans.AsNoTracking()
                    join emp in _dbContext.Employees.AsNoTracking() on p.EmployeeId equals emp.Id
                    join mgr in _dbContext.Employees.AsNoTracking() on p.ManagerEmployeeId equals mgr.Id
                    select new { Pip = p, Employee = emp, Manager = mgr };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Pip.Status == normalized);
        }

        return await query
            .OrderByDescending(x => x.Pip.StartDate)
            .Select(x => new PerformanceImprovementPlanDto(
                x.Pip.Id,
                x.Pip.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Pip.ManagerEmployeeId,
                x.Manager.FirstName + " " + x.Manager.LastName,
                x.Pip.CycleId,
                x.Pip.StartDate,
                x.Pip.EndDate,
                x.Pip.FocusAreas,
                x.Pip.SuccessCriteria,
                x.Pip.Status,
                x.Pip.OutcomeNotes))
            .ToListAsync(cancellationToken);
    }

    public async Task<PerformanceImprovementPlanDto> CreatePipAsync(
        CreatePipRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        var pip = PerformanceImprovementPlan.Create(
            tenantId,
            companyId,
            request.EmployeeId,
            request.ManagerEmployeeId,
            request.CycleId,
            request.StartDate,
            request.EndDate,
            request.FocusAreas,
            request.SuccessCriteria);

        _dbContext.PerformanceImprovementPlans.Add(pip);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var list = await GetPipsAsync(null, cancellationToken);
        return list.First(x => x.Id == pip.Id);
    }

    public async Task<PerformanceImprovementPlanDto> CompletePipAsync(
        Guid pipId,
        CompletePipRequest request,
        CancellationToken cancellationToken = default)
    {
        PerformanceImprovementPlan pip = await _dbContext.PerformanceImprovementPlans
            .FirstOrDefaultAsync(x => x.Id == pipId, cancellationToken)
            ?? throw new NotFoundException("Performance improvement plan not found.");

        Result result = pip.Complete(request.IsSuccess, request.OutcomeNotes, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var list = await GetPipsAsync(null, cancellationToken);
        return list.First(x => x.Id == pip.Id);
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
