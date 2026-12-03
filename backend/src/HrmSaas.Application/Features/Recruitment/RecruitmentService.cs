using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Recruitment;

public sealed class RecruitmentService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public RecruitmentService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<JobPostingDto>> GetJobPostingsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.JobPostings.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(p => p.Status == normalizedStatus);
        }

        List<JobPosting> postings = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> deptNames = await _dbContext.Departments
            .AsNoTracking()
            .ToDictionaryAsync(d => d.Id, d => d.Name, cancellationToken);

        Dictionary<Guid, string> posTitles = await _dbContext.Positions
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Id, p => p.Title, cancellationToken);

        Dictionary<Guid, string> branchNames = await _dbContext.Branches
            .AsNoTracking()
            .ToDictionaryAsync(b => b.Id, b => b.Name, cancellationToken);

        var result = new List<JobPostingDto>(postings.Count);
        foreach (JobPosting posting in postings)
        {
            deptNames.TryGetValue(posting.DepartmentId, out string? deptName);
            posTitles.TryGetValue(posting.PositionId, out string? posTitle);
            branchNames.TryGetValue(posting.BranchId, out string? branchName);

            result.Add(new JobPostingDto(
                posting.Id,
                posting.Code,
                posting.Title,
                posting.DepartmentId,
                deptName ?? string.Empty,
                posting.PositionId,
                posTitle ?? string.Empty,
                posting.BranchId,
                branchName ?? string.Empty,
                posting.EmploymentType,
                posting.Headcount,
                posting.MinSalary,
                posting.MaxSalary,
                posting.Description,
                posting.Status,
                posting.PublishedAt,
                posting.ClosingDate));
        }

        return result;
    }

    public async Task<JobPostingDto> CreateJobPostingAsync(
        CreateJobPostingRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.JobPostings
            .AnyAsync(p => p.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Job posting code '{normalizedCode}' already exists.");
        }

        var posting = JobPosting.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Title,
            request.DepartmentId,
            request.PositionId,
            request.BranchId,
            request.EmploymentType,
            request.Headcount,
            request.MinSalary,
            request.MaxSalary,
            request.Description,
            request.ClosingDate);

        _dbContext.JobPostings.Add(posting);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<JobPostingDto> all = await GetJobPostingsAsync(null, cancellationToken);
        return all.First(p => p.Id == posting.Id);
    }

    public async Task<JobPostingDto> UpdateJobPostingAsync(
        Guid id,
        UpdateJobPostingRequest request,
        CancellationToken cancellationToken = default)
    {
        JobPosting posting = await _dbContext.JobPostings
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Job posting not found.");

        posting.Update(
            request.Title,
            request.DepartmentId,
            request.PositionId,
            request.BranchId,
            request.EmploymentType,
            request.Headcount,
            request.MinSalary,
            request.MaxSalary,
            request.Description,
            request.ClosingDate,
            DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<JobPostingDto> all = await GetJobPostingsAsync(null, cancellationToken);
        return all.First(p => p.Id == posting.Id);
    }

    public async Task<JobPostingDto> PublishJobPostingAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        JobPosting posting = await _dbContext.JobPostings
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Job posting not found.");

        var result = posting.Publish(DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<JobPostingDto> all = await GetJobPostingsAsync(null, cancellationToken);
        return all.First(p => p.Id == posting.Id);
    }

    public async Task<JobPostingDto> CloseJobPostingAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        JobPosting posting = await _dbContext.JobPostings
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Job posting not found.");

        var result = posting.Close(DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<JobPostingDto> all = await GetJobPostingsAsync(null, cancellationToken);
        return all.First(p => p.Id == posting.Id);
    }

    public async Task<IReadOnlyList<JobApplicationDto>> GetApplicationsAsync(
        Guid? jobPostingId,
        string? stage,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.JobApplications.AsNoTracking();

        if (jobPostingId.HasValue)
        {
            query = query.Where(a => a.JobPostingId == jobPostingId.Value);
        }

        if (!string.IsNullOrWhiteSpace(stage))
        {
            string normalizedStage = stage.Trim().ToUpperInvariant();
            query = query.Where(a => a.Stage == normalizedStage);
        }

        List<JobApplication> apps = await query
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> postingTitles = await _dbContext.JobPostings
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Id, p => p.Title, cancellationToken);

        var result = new List<JobApplicationDto>(apps.Count);
        foreach (JobApplication app in apps)
        {
            postingTitles.TryGetValue(app.JobPostingId, out string? title);
            result.Add(new JobApplicationDto(
                app.Id,
                app.JobPostingId,
                title ?? string.Empty,
                app.CandidateFullName,
                app.Email,
                app.Phone,
                app.ResumeUrl,
                app.ExpectedSalary,
                app.Stage,
                app.InterviewAt,
                app.InterviewerEmployeeId,
                app.EvaluationScore,
                app.EvaluationNotes,
                app.AppliedAt,
                app.HiredEmployeeId));
        }

        return result;
    }

    public async Task<JobApplicationDto> CreateApplicationAsync(
        CreateJobApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        JobPosting posting = await _dbContext.JobPostings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.JobPostingId, cancellationToken)
            ?? throw new NotFoundException("Job posting not found.");

        if (posting.Status == JobPostingStatus.Closed)
        {
            throw new ConflictException("Cannot submit application to a closed job posting.");
        }

        var application = JobApplication.Create(
            tenantId,
            companyId,
            posting.Id,
            request.CandidateFullName,
            request.Email,
            request.Phone,
            request.ResumeUrl,
            request.ExpectedSalary,
            DateTimeOffset.UtcNow);

        _dbContext.JobApplications.Add(application);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new JobApplicationDto(
            application.Id,
            application.JobPostingId,
            posting.Title,
            application.CandidateFullName,
            application.Email,
            application.Phone,
            application.ResumeUrl,
            application.ExpectedSalary,
            application.Stage,
            application.InterviewAt,
            application.InterviewerEmployeeId,
            application.EvaluationScore,
            application.EvaluationNotes,
            application.AppliedAt,
            application.HiredEmployeeId);
    }

    public async Task<JobApplicationDto> UpdateApplicationStageAsync(
        Guid id,
        UpdateApplicationStageRequest request,
        CancellationToken cancellationToken = default)
    {
        JobApplication application = await _dbContext.JobApplications
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new NotFoundException("Job application not found.");

        var result = application.UpdateStage(
            request.Stage,
            request.InterviewAt,
            request.InterviewerEmployeeId,
            request.EvaluationScore,
            request.EvaluationNotes,
            request.HiredEmployeeId,
            DateTimeOffset.UtcNow);

        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        string postingTitle = await _dbContext.JobPostings
            .AsNoTracking()
            .Where(p => p.Id == application.JobPostingId)
            .Select(p => p.Title)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return new JobApplicationDto(
            application.Id,
            application.JobPostingId,
            postingTitle,
            application.CandidateFullName,
            application.Email,
            application.Phone,
            application.ResumeUrl,
            application.ExpectedSalary,
            application.Stage,
            application.InterviewAt,
            application.InterviewerEmployeeId,
            application.EvaluationScore,
            application.EvaluationNotes,
            application.AppliedAt,
            application.HiredEmployeeId);
    }

    public async Task<IReadOnlyList<OnboardingTaskDto>> GetOnboardingTasksAsync(
        Guid? employeeId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.OnboardingTasks.AsNoTracking();
        if (employeeId.HasValue)
        {
            query = query.Where(t => t.EmployeeId == employeeId.Value);
        }

        List<OnboardingTask> tasks = await query
            .OrderBy(t => t.DueDate)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        var result = new List<OnboardingTaskDto>(tasks.Count);
        foreach (OnboardingTask task in tasks)
        {
            employeeNames.TryGetValue(task.EmployeeId, out string? empName);
            result.Add(new OnboardingTaskDto(
                task.Id,
                task.EmployeeId,
                empName ?? string.Empty,
                task.AssigneeEmployeeId,
                task.Title,
                task.Category,
                task.DueDate,
                task.Status,
                task.CompletedAt,
                task.Notes));
        }

        return result;
    }

    public async Task<OnboardingTaskDto> CreateOnboardingTaskAsync(
        CreateOnboardingTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        Employee employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken)
            ?? throw new NotFoundException("Employee not found.");

        var task = OnboardingTask.Create(
            tenantId,
            companyId,
            employee.Id,
            request.AssigneeEmployeeId,
            request.Title,
            request.Category,
            request.DueDate,
            request.Notes);

        _dbContext.OnboardingTasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OnboardingTaskDto(
            task.Id,
            task.EmployeeId,
            $"{employee.FirstName} {employee.LastName}".Trim(),
            task.AssigneeEmployeeId,
            task.Title,
            task.Category,
            task.DueDate,
            task.Status,
            task.CompletedAt,
            task.Notes);
    }

    public async Task<OnboardingTaskDto> UpdateOnboardingTaskStatusAsync(
        Guid id,
        UpdateOnboardingTaskStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        OnboardingTask task = await _dbContext.OnboardingTasks
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new NotFoundException("Onboarding task not found.");

        var result = task.UpdateStatus(request.Status, request.Notes, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["status"] = [result.Error.Message]
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        string empName = await _dbContext.Employees
            .AsNoTracking()
            .Where(e => e.Id == task.EmployeeId)
            .Select(e => (e.FirstName + " " + e.LastName).Trim())
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return new OnboardingTaskDto(
            task.Id,
            task.EmployeeId,
            empName,
            task.AssigneeEmployeeId,
            task.Title,
            task.Category,
            task.DueDate,
            task.Status,
            task.CompletedAt,
            task.Notes);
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
