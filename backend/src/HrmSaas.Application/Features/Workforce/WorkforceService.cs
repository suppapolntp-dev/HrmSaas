using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Recruitment;
using HrmSaas.Domain.Workforce;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Workforce;

public sealed class WorkforceService : IWorkforceService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public WorkforceService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<WorkforceOptionsDto> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        List<WorkforceDepartmentOptionDto> departments = await _dbContext.Departments
            .AsNoTracking()
            .OrderBy(x => x.Code)
            .Select(x => new WorkforceDepartmentOptionDto(x.Id, x.Code, x.Name))
            .ToListAsync(cancellationToken);

        List<WorkforcePositionOptionDto> positions = await _dbContext.Positions
            .AsNoTracking()
            .OrderBy(x => x.Code)
            .Select(x => new WorkforcePositionOptionDto(x.Id, x.Code, x.Title))
            .ToListAsync(cancellationToken);

        List<WorkforceEmployeeOptionDto> employees = await _dbContext.Employees
            .AsNoTracking()
            .OrderBy(x => x.EmployeeCode)
            .Select(x => new WorkforceEmployeeOptionDto(
                x.Id,
                x.EmployeeCode,
                x.FirstName + " " + x.LastName))
            .ToListAsync(cancellationToken);

        List<WorkforceJobPostingOptionDto> jobPostings = await (
            from p in _dbContext.JobPostings.AsNoTracking()
            join d in _dbContext.Departments.AsNoTracking() on p.DepartmentId equals d.Id into deptJoin
            from dept in deptJoin.DefaultIfEmpty()
            orderby p.Code
            select new WorkforceJobPostingOptionDto(
                p.Id,
                p.Code,
                p.Title,
                dept != null ? dept.Name : "-",
                p.Status))
            .ToListAsync(cancellationToken);

        return new WorkforceOptionsDto(departments, positions, employees, jobPostings);
    }

    public async Task<IReadOnlyList<HeadcountBudgetDto>> GetHeadcountBudgetsAsync(
        int? fiscalYear,
        CancellationToken cancellationToken = default)
    {
        var query = from b in _dbContext.HeadcountBudgets.AsNoTracking()
                    join d in _dbContext.Departments.AsNoTracking() on b.DepartmentId equals d.Id into deptJoin
                    from dept in deptJoin.DefaultIfEmpty()
                    join p in _dbContext.Positions.AsNoTracking() on b.PositionId equals p.Id into posJoin
                    from pos in posJoin.DefaultIfEmpty()
                    select new
                    {
                        Budget = b,
                        DepartmentName = dept != null ? dept.Name : "-",
                        PositionTitle = pos != null ? pos.Title : null
                    };

        if (fiscalYear.HasValue)
        {
            query = query.Where(x => x.Budget.FiscalYear == fiscalYear.Value);
        }

        var rows = await query
            .OrderByDescending(x => x.Budget.FiscalYear)
            .ThenBy(x => x.DepartmentName)
            .ToListAsync(cancellationToken);

        List<HeadcountBudgetDto> result = new(rows.Count);
        foreach (var row in rows)
        {
            int openCount = Math.Max(0, row.Budget.PlannedHeadcount - row.Budget.FilledHeadcount);
            result.Add(new HeadcountBudgetDto(
                row.Budget.Id,
                row.Budget.FiscalYear,
                row.Budget.DepartmentId,
                row.DepartmentName,
                row.Budget.PositionId,
                row.PositionTitle,
                row.Budget.PlannedHeadcount,
                row.Budget.FilledHeadcount,
                openCount,
                row.Budget.AnnualPayrollBudget,
                row.Budget.Currency,
                row.Budget.Status,
                row.Budget.Notes));
        }

        return result;
    }

    public async Task<HeadcountBudgetDto> CreateHeadcountBudgetAsync(
        CreateHeadcountBudgetRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        Department? department = await _dbContext.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.DepartmentId, cancellationToken);
        if (department is null)
        {
            throw new NotFoundException("Department not found.");
        }

        string? positionTitle = null;
        if (request.PositionId.HasValue)
        {
            Position? position = await _dbContext.Positions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.PositionId.Value, cancellationToken);
            if (position is null)
            {
                throw new NotFoundException("Position not found.");
            }
            positionTitle = position.Title;
        }

        HeadcountBudget entity;
        try
        {
            entity = HeadcountBudget.Create(
                tenantId,
                companyId,
                request.FiscalYear,
                request.DepartmentId,
                request.PositionId,
                request.PlannedHeadcount,
                request.FilledHeadcount,
                request.AnnualPayrollBudget,
                request.Currency,
                request.Notes);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.HeadcountBudgets.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new HeadcountBudgetDto(
            entity.Id,
            entity.FiscalYear,
            entity.DepartmentId,
            department.Name,
            entity.PositionId,
            positionTitle,
            entity.PlannedHeadcount,
            entity.FilledHeadcount,
            Math.Max(0, entity.PlannedHeadcount - entity.FilledHeadcount),
            entity.AnnualPayrollBudget,
            entity.Currency,
            entity.Status,
            entity.Notes);
    }

    public async Task<HeadcountBudgetDto> ApproveHeadcountBudgetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        HeadcountBudget? entity = await _dbContext.HeadcountBudgets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Headcount budget not found.");
        }

        entity.Approve(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<HeadcountBudgetDto> list = await GetHeadcountBudgetsAsync(null, cancellationToken);
        return list.First(x => x.Id == id);
    }

    public async Task DeleteHeadcountBudgetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        HeadcountBudget? entity = await _dbContext.HeadcountBudgets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Headcount budget not found.");
        }

        _dbContext.HeadcountBudgets.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KeyPositionDto>> GetKeyPositionsAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await (
            from kp in _dbContext.KeyPositions.AsNoTracking()
            join p in _dbContext.Positions.AsNoTracking() on kp.PositionId equals p.Id into posJoin
            from pos in posJoin.DefaultIfEmpty()
            join d in _dbContext.Departments.AsNoTracking() on kp.DepartmentId equals d.Id into deptJoin
            from dept in deptJoin.DefaultIfEmpty()
            join e in _dbContext.Employees.AsNoTracking() on kp.IncumbentEmployeeId equals e.Id into empJoin
            from emp in empJoin.DefaultIfEmpty()
            orderby kp.Code
            select new
            {
                KeyPosition = kp,
                PositionTitle = pos != null ? pos.Title : "-",
                DepartmentName = dept != null ? dept.Name : "-",
                IncumbentName = emp != null ? emp.FirstName + " " + emp.LastName : null
            })
            .ToListAsync(cancellationToken);

        Dictionary<Guid, int> candidateCounts = await _dbContext.SuccessionCandidates
            .AsNoTracking()
            .GroupBy(x => x.KeyPositionId)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        List<KeyPositionDto> result = new(rows.Count);
        foreach (var row in rows)
        {
            int count = candidateCounts.TryGetValue(row.KeyPosition.Id, out int c) ? c : 0;
            result.Add(new KeyPositionDto(
                row.KeyPosition.Id,
                row.KeyPosition.Code,
                row.KeyPosition.PositionId,
                row.PositionTitle,
                row.KeyPosition.DepartmentId,
                row.DepartmentName,
                row.KeyPosition.IncumbentEmployeeId,
                row.IncumbentName,
                row.KeyPosition.CriticalityLevel,
                row.KeyPosition.VacancyRisk,
                row.KeyPosition.IsActive,
                count));
        }

        return result;
    }

    public async Task<KeyPositionDto> CreateKeyPositionAsync(
        CreateKeyPositionRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        Position? position = await _dbContext.Positions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PositionId, cancellationToken);
        if (position is null)
        {
            throw new NotFoundException("Position not found.");
        }

        Department? department = await _dbContext.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.DepartmentId, cancellationToken);
        if (department is null)
        {
            throw new NotFoundException("Department not found.");
        }

        string? incumbentName = null;
        if (request.IncumbentEmployeeId.HasValue)
        {
            Employee? incumbent = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.IncumbentEmployeeId.Value, cancellationToken);
            if (incumbent is null)
            {
                throw new NotFoundException("Incumbent employee not found.");
            }
            incumbentName = incumbent.FirstName + " " + incumbent.LastName;
        }

        string normalizedCode = request.Code.Trim().ToUpperInvariant();
        bool codeExists = await _dbContext.KeyPositions
            .AsNoTracking()
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (codeExists)
        {
            throw new ConflictException($"Key position code '{normalizedCode}' already exists.");
        }

        KeyPosition entity;
        try
        {
            entity = KeyPosition.Create(
                tenantId,
                companyId,
                request.Code,
                request.PositionId,
                request.DepartmentId,
                request.IncumbentEmployeeId,
                request.CriticalityLevel,
                request.VacancyRisk,
                request.IsActive);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.KeyPositions.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new KeyPositionDto(
            entity.Id,
            entity.Code,
            entity.PositionId,
            position.Title,
            entity.DepartmentId,
            department.Name,
            entity.IncumbentEmployeeId,
            incumbentName,
            entity.CriticalityLevel,
            entity.VacancyRisk,
            entity.IsActive,
            0);
    }

    public async Task DeleteKeyPositionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        KeyPosition? entity = await _dbContext.KeyPositions
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Key position not found.");
        }

        _dbContext.KeyPositions.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SuccessionCandidateDto>> GetSuccessionCandidatesAsync(
        Guid? keyPositionId,
        CancellationToken cancellationToken = default)
    {
        var query = from sc in _dbContext.SuccessionCandidates.AsNoTracking()
                    join kp in _dbContext.KeyPositions.AsNoTracking() on sc.KeyPositionId equals kp.Id
                    join p in _dbContext.Positions.AsNoTracking() on kp.PositionId equals p.Id into posJoin
                    from pos in posJoin.DefaultIfEmpty()
                    join e in _dbContext.Employees.AsNoTracking() on sc.CandidateEmployeeId equals e.Id
                    select new
                    {
                        Candidate = sc,
                        KeyPositionCode = kp.Code,
                        PositionTitle = pos != null ? pos.Title : "-",
                        EmployeeCode = e.EmployeeCode,
                        EmployeeName = e.FirstName + " " + e.LastName
                    };

        if (keyPositionId.HasValue)
        {
            query = query.Where(x => x.Candidate.KeyPositionId == keyPositionId.Value);
        }

        var rows = await query
            .OrderBy(x => x.KeyPositionCode)
            .ThenBy(x => x.Candidate.RankingOrder)
            .ToListAsync(cancellationToken);

        return rows.Select(x => new SuccessionCandidateDto(
            x.Candidate.Id,
            x.Candidate.KeyPositionId,
            x.KeyPositionCode,
            x.PositionTitle,
            x.Candidate.CandidateEmployeeId,
            x.EmployeeCode,
            x.EmployeeName,
            x.Candidate.ReadinessLevel,
            x.Candidate.RankingOrder,
            x.Candidate.DevelopmentNotes,
            x.Candidate.Status)).ToList();
    }

    public async Task<SuccessionCandidateDto> CreateSuccessionCandidateAsync(
        CreateSuccessionCandidateRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        KeyPosition? keyPosition = await _dbContext.KeyPositions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.KeyPositionId, cancellationToken);
        if (keyPosition is null)
        {
            throw new NotFoundException("Key position not found.");
        }

        Employee? employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.CandidateEmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Candidate employee not found.");
        }

        SuccessionCandidate entity;
        try
        {
            entity = SuccessionCandidate.Create(
                tenantId,
                companyId,
                request.KeyPositionId,
                request.CandidateEmployeeId,
                request.ReadinessLevel,
                request.RankingOrder,
                request.DevelopmentNotes);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.SuccessionCandidates.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<SuccessionCandidateDto> list = await GetSuccessionCandidatesAsync(request.KeyPositionId, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task<SuccessionCandidateDto> UpdateSuccessionCandidateReadinessAsync(
        Guid id,
        UpdateSuccessionCandidateReadinessRequest request,
        CancellationToken cancellationToken = default)
    {
        SuccessionCandidate? entity = await _dbContext.SuccessionCandidates
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Succession candidate not found.");
        }

        entity.UpdateReadiness(
            request.ReadinessLevel,
            request.Status,
            request.DevelopmentNotes,
            DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<SuccessionCandidateDto> list = await GetSuccessionCandidatesAsync(entity.KeyPositionId, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task DeleteSuccessionCandidateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SuccessionCandidate? entity = await _dbContext.SuccessionCandidates
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Succession candidate not found.");
        }

        _dbContext.SuccessionCandidates.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TalentNineBoxAssessmentDto>> GetNineBoxAssessmentsAsync(
        string? cycleCode,
        CancellationToken cancellationToken = default)
    {
        var query = from nb in _dbContext.TalentNineBoxAssessments.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on nb.EmployeeId equals e.Id
                    join d in _dbContext.Departments.AsNoTracking() on e.DepartmentId equals d.Id into deptJoin
                    from dept in deptJoin.DefaultIfEmpty()
                    join a in _dbContext.Employees.AsNoTracking() on nb.AssessedByEmployeeId equals a.Id into assessorJoin
                    from assessor in assessorJoin.DefaultIfEmpty()
                    select new
                    {
                        Assessment = nb,
                        EmployeeCode = e.EmployeeCode,
                        EmployeeName = e.FirstName + " " + e.LastName,
                        DepartmentName = dept != null ? dept.Name : "-",
                        AssessorName = assessor != null ? assessor.FirstName + " " + assessor.LastName : null
                    };

        if (!string.IsNullOrWhiteSpace(cycleCode))
        {
            string normalizedCycle = cycleCode.Trim().ToUpperInvariant();
            query = query.Where(x => x.Assessment.CycleCode == normalizedCycle);
        }

        var rows = await query
            .OrderByDescending(x => x.Assessment.AssessedAt)
            .ToListAsync(cancellationToken);

        return rows.Select(x => new TalentNineBoxAssessmentDto(
            x.Assessment.Id,
            x.Assessment.CycleCode,
            x.Assessment.EmployeeId,
            x.EmployeeCode,
            x.EmployeeName,
            x.DepartmentName,
            x.Assessment.PerformanceScore,
            x.Assessment.PotentialScore,
            x.Assessment.PerformanceTier,
            x.Assessment.PotentialTier,
            x.Assessment.BoxLabel,
            x.Assessment.AssessedByEmployeeId,
            x.AssessorName,
            x.Assessment.AssessedAt,
            x.Assessment.Notes)).ToList();
    }

    public async Task<TalentNineBoxAssessmentDto> CreateNineBoxAssessmentAsync(
        CreateTalentNineBoxAssessmentRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        Employee? employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Employee not found.");
        }

        string performanceTier = NormalizeTier(request.PerformanceTier);
        string potentialTier = NormalizeTier(request.PotentialTier);
        string boxLabel = string.IsNullOrWhiteSpace(request.BoxLabel)
            ? ResolveNineBoxLabel(performanceTier, potentialTier)
            : request.BoxLabel.Trim();

        TalentNineBoxAssessment entity;
        try
        {
            entity = TalentNineBoxAssessment.Create(
                tenantId,
                companyId,
                request.CycleCode,
                request.EmployeeId,
                request.PerformanceScore,
                request.PotentialScore,
                performanceTier,
                potentialTier,
                boxLabel,
                request.AssessedByEmployeeId,
                DateTimeOffset.UtcNow,
                request.Notes);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.TalentNineBoxAssessments.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<TalentNineBoxAssessmentDto> list = await GetNineBoxAssessmentsAsync(entity.CycleCode, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task DeleteNineBoxAssessmentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TalentNineBoxAssessment? entity = await _dbContext.TalentNineBoxAssessments
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("9-Box assessment not found.");
        }

        _dbContext.TalentNineBoxAssessments.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<InternalJobApplicationDto>> GetInternalJobApplicationsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from app in _dbContext.InternalJobApplications.AsNoTracking()
                    join jp in _dbContext.JobPostings.AsNoTracking() on app.JobPostingId equals jp.Id
                    join d in _dbContext.Departments.AsNoTracking() on jp.DepartmentId equals d.Id into deptJoin
                    from dept in deptJoin.DefaultIfEmpty()
                    join e in _dbContext.Employees.AsNoTracking() on app.ApplicantEmployeeId equals e.Id
                    select new
                    {
                        Application = app,
                        JobCode = jp.Code,
                        JobTitle = jp.Title,
                        DepartmentName = dept != null ? dept.Name : "-",
                        EmployeeCode = e.EmployeeCode,
                        EmployeeName = e.FirstName + " " + e.LastName
                    };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Application.Status == normalizedStatus);
        }

        var rows = await query
            .OrderByDescending(x => x.Application.AppliedAt)
            .ToListAsync(cancellationToken);

        return rows.Select(x => new InternalJobApplicationDto(
            x.Application.Id,
            x.Application.JobPostingId,
            x.JobCode,
            x.JobTitle,
            x.DepartmentName,
            x.Application.ApplicantEmployeeId,
            x.EmployeeCode,
            x.EmployeeName,
            x.Application.CoverNote,
            x.Application.Status,
            x.Application.AppliedAt,
            x.Application.ReviewedAt)).ToList();
    }

    public async Task<InternalJobApplicationDto> CreateInternalJobApplicationAsync(
        CreateInternalJobApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        JobPosting? posting = await _dbContext.JobPostings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.JobPostingId, cancellationToken);
        if (posting is null)
        {
            throw new NotFoundException("Job posting not found.");
        }

        Employee? applicant = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ApplicantEmployeeId, cancellationToken);
        if (applicant is null)
        {
            throw new NotFoundException("Applicant employee not found.");
        }

        bool duplicateExists = await _dbContext.InternalJobApplications
            .AsNoTracking()
            .AnyAsync(x =>
                x.JobPostingId == request.JobPostingId &&
                x.ApplicantEmployeeId == request.ApplicantEmployeeId &&
                x.Status != InternalApplicationStatus.Withdrawn &&
                x.Status != InternalApplicationStatus.Rejected,
                cancellationToken);
        if (duplicateExists)
        {
            throw new ConflictException("Employee already has an active internal application for this posting.");
        }

        InternalJobApplication entity = InternalJobApplication.Create(
            tenantId,
            companyId,
            request.JobPostingId,
            request.ApplicantEmployeeId,
            request.CoverNote,
            DateTimeOffset.UtcNow);

        _dbContext.InternalJobApplications.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<InternalJobApplicationDto> list = await GetInternalJobApplicationsAsync(null, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task<InternalJobApplicationDto> UpdateInternalJobApplicationStatusAsync(
        Guid id,
        UpdateInternalJobApplicationStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        InternalJobApplication? entity = await _dbContext.InternalJobApplications
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Internal job application not found.");
        }

        string normalizedStatus = request.Status.Trim().ToUpperInvariant();
        if (normalizedStatus != InternalApplicationStatus.Submitted &&
            normalizedStatus != InternalApplicationStatus.Shortlisted &&
            normalizedStatus != InternalApplicationStatus.Interviewing &&
            normalizedStatus != InternalApplicationStatus.Selected &&
            normalizedStatus != InternalApplicationStatus.Withdrawn &&
            normalizedStatus != InternalApplicationStatus.Rejected)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["status"] = ["Unsupported internal application status."] },
                "Unsupported internal application status.");
        }

        entity.UpdateStatus(normalizedStatus, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<InternalJobApplicationDto> list = await GetInternalJobApplicationsAsync(null, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private static string NormalizeTier(string tier)
    {
        string normalized = string.IsNullOrWhiteSpace(tier)
            ? NineBoxTier.Moderate
            : tier.Trim().ToUpperInvariant();

        if (normalized != NineBoxTier.Low &&
            normalized != NineBoxTier.Moderate &&
            normalized != NineBoxTier.High)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["tier"] = ["Tier must be LOW, MODERATE, or HIGH."] },
                "Tier must be LOW, MODERATE, or HIGH.");
        }

        return normalized;
    }

    private static string ResolveNineBoxLabel(string performanceTier, string potentialTier)
    {
        if (potentialTier == NineBoxTier.High && performanceTier == NineBoxTier.High)
        {
            return "Star (High Perf / High Pot)";
        }
        if (potentialTier == NineBoxTier.High && performanceTier == NineBoxTier.Moderate)
        {
            return "High Potential";
        }
        if (potentialTier == NineBoxTier.High && performanceTier == NineBoxTier.Low)
        {
            return "Enigma / Rough Diamond";
        }
        if (potentialTier == NineBoxTier.Moderate && performanceTier == NineBoxTier.High)
        {
            return "High Performer";
        }
        if (potentialTier == NineBoxTier.Moderate && performanceTier == NineBoxTier.Moderate)
        {
            return "Core Player";
        }
        if (potentialTier == NineBoxTier.Moderate && performanceTier == NineBoxTier.Low)
        {
            return "Inconsistent Player";
        }
        if (potentialTier == NineBoxTier.Low && performanceTier == NineBoxTier.High)
        {
            return "Trusted Professional";
        }
        if (potentialTier == NineBoxTier.Low && performanceTier == NineBoxTier.Moderate)
        {
            return "Effective Performer";
        }
        return "Underperformer";
    }
}
