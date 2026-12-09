using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Learning;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Learning;

public sealed class LearningService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public LearningService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<SkillDefinitionDto>> GetSkillsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SkillDefinitions
            .AsNoTracking()
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Name)
            .Select(s => new SkillDefinitionDto(
                s.Id,
                s.Code,
                s.Name,
                s.Category,
                s.Description,
                s.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<SkillDefinitionDto> CreateSkillAsync(
        CreateSkillDefinitionRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.SkillDefinitions
            .AnyAsync(s => s.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Skill code '{normalizedCode}' already exists.");
        }

        var skill = SkillDefinition.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Name,
            request.Category,
            request.Description,
            request.IsActive);

        _dbContext.SkillDefinitions.Add(skill);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new SkillDefinitionDto(
            skill.Id,
            skill.Code,
            skill.Name,
            skill.Category,
            skill.Description,
            skill.IsActive);
    }

    public async Task<IReadOnlyList<EmployeeSkillDto>> GetEmployeeSkillsAsync(
        Guid? employeeId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.EmployeeSkills.AsNoTracking();
        if (employeeId.HasValue)
        {
            query = query.Where(es => es.EmployeeId == employeeId.Value);
        }

        List<EmployeeSkill> items = await query.ToListAsync(cancellationToken);

        Dictionary<Guid, SkillDefinition> skills = await _dbContext.SkillDefinitions
            .AsNoTracking()
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        var result = new List<EmployeeSkillDto>(items.Count);
        foreach (EmployeeSkill item in items)
        {
            if (!skills.TryGetValue(item.SkillDefinitionId, out SkillDefinition? skill))
            {
                continue;
            }

            employeeNames.TryGetValue(item.EmployeeId, out string? empName);
            result.Add(new EmployeeSkillDto(
                item.Id,
                item.EmployeeId,
                empName ?? string.Empty,
                skill.Id,
                skill.Code,
                skill.Name,
                skill.Category,
                item.ProficiencyLevel,
                item.TargetLevel,
                item.VerifiedByEmployeeId,
                item.VerifiedAt,
                item.Notes));
        }

        return result;
    }

    public async Task<EmployeeSkillDto> UpsertEmployeeSkillAsync(
        UpsertEmployeeSkillRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee verifier = await RequireCurrentEmployeeAsync(cancellationToken);

        EmployeeSkill? existing = await _dbContext.EmployeeSkills
            .FirstOrDefaultAsync(
                es => es.EmployeeId == request.EmployeeId && es.SkillDefinitionId == request.SkillDefinitionId,
                cancellationToken);

        DateTimeOffset now = DateTimeOffset.UtcNow;

        if (existing is null)
        {
            existing = EmployeeSkill.Create(
                tenantId,
                companyId,
                request.EmployeeId,
                request.SkillDefinitionId,
                request.ProficiencyLevel,
                request.TargetLevel,
                verifier.Id,
                now,
                request.Notes);
            _dbContext.EmployeeSkills.Add(existing);
        }
        else
        {
            existing.UpdateAssessment(
                request.ProficiencyLevel,
                request.TargetLevel,
                verifier.Id,
                request.Notes,
                now);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<EmployeeSkillDto> list = await GetEmployeeSkillsAsync(request.EmployeeId, cancellationToken);
        return list.First(s => s.Id == existing.Id);
    }

    public async Task<IReadOnlyList<LearningCourseDto>> GetCoursesAsync(
        bool includeDrafts,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.LearningCourses.AsNoTracking();
        if (!includeDrafts)
        {
            query = query.Where(c => c.Status == CourseStatus.Published);
        }

        return await query
            .OrderBy(c => c.Title)
            .Select(c => new LearningCourseDto(
                c.Id,
                c.Code,
                c.Title,
                c.Category,
                c.SkillDefinitionId,
                c.DurationMinutes,
                c.IsMandatory,
                c.ContentUrl,
                c.PassingScore,
                c.Status))
            .ToListAsync(cancellationToken);
    }

    public async Task<LearningCourseDto> CreateCourseAsync(
        CreateLearningCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.LearningCourses
            .AnyAsync(c => c.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Course code '{normalizedCode}' already exists.");
        }

        var course = LearningCourse.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Title,
            request.Category,
            request.SkillDefinitionId,
            request.DurationMinutes,
            request.IsMandatory,
            request.ContentUrl,
            request.PassingScore);

        if (request.PublishImmediately)
        {
            course.ChangeStatus(CourseStatus.Published, DateTimeOffset.UtcNow);
        }

        _dbContext.LearningCourses.Add(course);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new LearningCourseDto(
            course.Id,
            course.Code,
            course.Title,
            course.Category,
            course.SkillDefinitionId,
            course.DurationMinutes,
            course.IsMandatory,
            course.ContentUrl,
            course.PassingScore,
            course.Status);
    }

    public async Task<IReadOnlyList<CourseEnrollmentDto>> GetMyEnrollmentsAsync(CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        List<CourseEnrollment> enrollments = await _dbContext.CourseEnrollments
            .AsNoTracking()
            .Where(e => e.EmployeeId == employee.Id)
            .OrderByDescending(e => e.EnrolledAt)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, LearningCourse> courses = await _dbContext.LearningCourses
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        string empName = $"{employee.FirstName} {employee.LastName}".Trim();
        var result = new List<CourseEnrollmentDto>(enrollments.Count);

        foreach (CourseEnrollment enrollment in enrollments)
        {
            courses.TryGetValue(enrollment.CourseId, out LearningCourse? course);
            result.Add(new CourseEnrollmentDto(
                enrollment.Id,
                enrollment.CourseId,
                course?.Code ?? string.Empty,
                course?.Title ?? string.Empty,
                enrollment.EmployeeId,
                empName,
                enrollment.ProgressPercent,
                enrollment.AssessmentScore,
                enrollment.Status,
                enrollment.EnrolledAt,
                enrollment.CompletedAt));
        }

        return result;
    }

    public async Task<CourseEnrollmentDto> EnrollAsync(
        EnrollCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        LearningCourse course = await _dbContext.LearningCourses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken)
            ?? throw new NotFoundException("Learning course not found.");

        if (course.Status != CourseStatus.Published)
        {
            throw new ConflictException("Only published courses can be enrolled.");
        }

        bool alreadyEnrolled = await _dbContext.CourseEnrollments
            .AnyAsync(e => e.CourseId == course.Id && e.EmployeeId == employee.Id, cancellationToken);

        if (alreadyEnrolled)
        {
            throw new ConflictException("Employee is already enrolled in this course.");
        }

        var enrollment = CourseEnrollment.Create(
            tenantId,
            companyId,
            course.Id,
            employee.Id,
            DateTimeOffset.UtcNow);

        _dbContext.CourseEnrollments.Add(enrollment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CourseEnrollmentDto(
            enrollment.Id,
            course.Id,
            course.Code,
            course.Title,
            employee.Id,
            $"{employee.FirstName} {employee.LastName}".Trim(),
            enrollment.ProgressPercent,
            enrollment.AssessmentScore,
            enrollment.Status,
            enrollment.EnrolledAt,
            enrollment.CompletedAt);
    }

    public async Task<CourseEnrollmentDto> UpdateEnrollmentProgressAsync(
        Guid enrollmentId,
        UpdateEnrollmentProgressRequest request,
        CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        CourseEnrollment enrollment = await _dbContext.CourseEnrollments
            .FirstOrDefaultAsync(e => e.Id == enrollmentId, cancellationToken)
            ?? throw new NotFoundException("Course enrollment not found.");

        if (enrollment.EmployeeId != employee.Id)
        {
            throw new ForbiddenException("You can only update your own course progress.");
        }

        LearningCourse course = await _dbContext.LearningCourses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == enrollment.CourseId, cancellationToken)
            ?? throw new NotFoundException("Learning course not found.");

        var result = enrollment.UpdateProgress(
            request.ProgressPercent,
            request.AssessmentScore,
            course.PassingScore,
            DateTimeOffset.UtcNow);

        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CourseEnrollmentDto(
            enrollment.Id,
            course.Id,
            course.Code,
            course.Title,
            employee.Id,
            $"{employee.FirstName} {employee.LastName}".Trim(),
            enrollment.ProgressPercent,
            enrollment.AssessmentScore,
            enrollment.Status,
            enrollment.EnrolledAt,
            enrollment.CompletedAt);
    }

    public async Task<IReadOnlyList<TrainingBudgetDto>> GetBudgetsAsync(
        int? fiscalYear,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TrainingBudget> query = _dbContext.TrainingBudgets.AsNoTracking();
        if (fiscalYear.HasValue)
        {
            query = query.Where(b => b.FiscalYear == fiscalYear.Value);
        }

        List<TrainingBudget> budgets = await query
            .OrderByDescending(b => b.FiscalYear)
            .ThenBy(b => b.Code)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> departments = await _dbContext.Departments
            .AsNoTracking()
            .ToDictionaryAsync(d => d.Id, d => d.Name, cancellationToken);

        var result = new List<TrainingBudgetDto>(budgets.Count);
        foreach (TrainingBudget budget in budgets)
        {
            string? deptName = null;
            if (budget.DepartmentId.HasValue && departments.TryGetValue(budget.DepartmentId.Value, out string? foundName))
            {
                deptName = foundName;
            }

            decimal remaining = budget.AllocatedAmount - budget.CommittedAmount - budget.SpentAmount;
            result.Add(new TrainingBudgetDto(
                budget.Id,
                budget.FiscalYear,
                budget.DepartmentId,
                deptName,
                budget.Code,
                budget.Name,
                budget.AllocatedAmount,
                budget.CommittedAmount,
                budget.SpentAmount,
                remaining,
                budget.Currency,
                budget.IsActive));
        }

        return result;
    }

    public async Task<TrainingBudgetDto> CreateBudgetAsync(
        CreateTrainingBudgetRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        if (request.FiscalYear < 2000 || request.FiscalYear > 2100)
        {
            throw new ConflictException("FiscalYear must be between 2000 and 2100.");
        }

        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ConflictException("Budget code and name are required.");
        }

        string normalizedCode = request.Code.Trim().ToUpperInvariant();
        bool duplicate = await _dbContext.TrainingBudgets
            .AnyAsync(b => b.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Training budget code '{normalizedCode}' already exists.");
        }

        string? deptName = null;
        if (request.DepartmentId.HasValue)
        {
            var dept = await _dbContext.Departments
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == request.DepartmentId.Value, cancellationToken)
                ?? throw new NotFoundException("Department not found.");
            deptName = dept.Name;
        }

        var budget = TrainingBudget.Create(
            tenantId,
            companyId,
            request.FiscalYear,
            request.DepartmentId,
            normalizedCode,
            request.Name,
            request.AllocatedAmount,
            request.CommittedAmount,
            request.SpentAmount,
            string.IsNullOrWhiteSpace(request.Currency) ? "THB" : request.Currency);

        _dbContext.TrainingBudgets.Add(budget);
        await _dbContext.SaveChangesAsync(cancellationToken);

        decimal remaining = budget.AllocatedAmount - budget.CommittedAmount - budget.SpentAmount;
        return new TrainingBudgetDto(
            budget.Id,
            budget.FiscalYear,
            budget.DepartmentId,
            deptName,
            budget.Code,
            budget.Name,
            budget.AllocatedAmount,
            budget.CommittedAmount,
            budget.SpentAmount,
            remaining,
            budget.Currency,
            budget.IsActive);
    }

    public async Task<IReadOnlyList<TrainingComplianceReportDto>> GetThaiSkillDevReportsAsync(
        int? reportingYear,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TrainingComplianceReport> query = _dbContext.TrainingComplianceReports.AsNoTracking();
        if (reportingYear.HasValue)
        {
            query = query.Where(r => r.ReportingYear == reportingYear.Value);
        }

        List<TrainingComplianceReport> reports = await query
            .OrderByDescending(r => r.ReportingYear)
            .ThenByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        var result = new List<TrainingComplianceReportDto>(reports.Count);
        foreach (TrainingComplianceReport report in reports)
        {
            result.Add(new TrainingComplianceReportDto(
                report.Id,
                report.ReportNumber,
                report.ReportingYear,
                report.TotalEmployeesCount,
                report.TrainedEmployeesCount,
                report.TotalTrainingHours,
                report.TotalTrainingSpend,
                report.ComplianceRatePercent,
                report.SubmissionStatus,
                report.SubmittedAt,
                report.Notes));
        }

        return result;
    }

    public async Task<TrainingComplianceReportDto> GenerateThaiSkillDevReportAsync(
        GenerateThaiSkillDevReportRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        if (request.ReportingYear < 2000 || request.ReportingYear > 2100)
        {
            throw new ConflictException("ReportingYear must be between 2000 and 2100.");
        }

        int totalEmployeesCount = await _dbContext.Employees
            .AsNoTracking()
            .CountAsync(
                e => e.EmploymentStatus == EmploymentStatus.Active || e.EmploymentStatus == EmploymentStatus.Probation,
                cancellationToken);

        List<CourseEnrollment> completedEnrollments = await _dbContext.CourseEnrollments
            .AsNoTracking()
            .Where(e => e.Status == EnrollmentStatus.Completed)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, int> courseDurationMap = await _dbContext.LearningCourses
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.DurationMinutes, cancellationToken);

        var trainedEmployeeIds = new HashSet<Guid>();
        int totalMinutes = 0;

        foreach (CourseEnrollment enrollment in completedEnrollments)
        {
            DateTimeOffset effectiveDate = enrollment.CompletedAt ?? enrollment.EnrolledAt;
            if (effectiveDate.Year != request.ReportingYear)
            {
                continue;
            }

            trainedEmployeeIds.Add(enrollment.EmployeeId);
            if (courseDurationMap.TryGetValue(enrollment.CourseId, out int durationMinutes))
            {
                totalMinutes += durationMinutes;
            }
        }

        decimal totalTrainingHours = Math.Round((decimal)totalMinutes / 60m, 2);

        decimal totalTrainingSpend = await _dbContext.TrainingBudgets
            .AsNoTracking()
            .Where(b => b.FiscalYear == request.ReportingYear && b.IsActive)
            .SumAsync(b => (decimal?)b.SpentAmount, cancellationToken) ?? 0m;

        int existingYearCount = await _dbContext.TrainingComplianceReports
            .AsNoTracking()
            .CountAsync(r => r.ReportingYear == request.ReportingYear, cancellationToken);

        string reportNumber = $"TSD-{request.ReportingYear}-{(existingYearCount + 1):D3}";

        var report = TrainingComplianceReport.Create(
            tenantId,
            companyId,
            reportNumber,
            request.ReportingYear,
            totalEmployeesCount,
            trainedEmployeeIds.Count,
            totalTrainingHours,
            totalTrainingSpend,
            request.Notes);

        _dbContext.TrainingComplianceReports.Add(report);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new TrainingComplianceReportDto(
            report.Id,
            report.ReportNumber,
            report.ReportingYear,
            report.TotalEmployeesCount,
            report.TrainedEmployeesCount,
            report.TotalTrainingHours,
            report.TotalTrainingSpend,
            report.ComplianceRatePercent,
            report.SubmissionStatus,
            report.SubmittedAt,
            report.Notes);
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
