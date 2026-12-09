using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.LaborRelations;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.LaborRelations;

public sealed class LaborRelationsService : ILaborRelationsService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public LaborRelationsService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<LaborEmployeeOptionDto>> GetEmployeeOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .OrderBy(x => x.EmployeeCode)
            .Select(x => new LaborEmployeeOptionDto(
                x.Id,
                x.EmployeeCode,
                x.FirstName + " " + x.LastName))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DisciplinaryCaseDto>> GetDisciplinaryCasesAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from c in _dbContext.DisciplinaryCases.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on c.EmployeeId equals e.Id
                    join rep in _dbContext.Employees.AsNoTracking() on c.ReportedByEmployeeId equals rep.Id into repJoin
                    from reporter in repJoin.DefaultIfEmpty()
                    select new
                    {
                        Case = c,
                        Employee = e,
                        ReporterName = reporter != null ? reporter.FirstName + " " + reporter.LastName : null
                    };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Case.Status == normalized);
        }

        return await query
            .OrderByDescending(x => x.Case.IncidentDate)
            .ThenByDescending(x => x.Case.CreatedAt)
            .Select(x => new DisciplinaryCaseDto(
                x.Case.Id,
                x.Case.CaseNumber,
                x.Case.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Case.ReportedByEmployeeId,
                x.ReporterName,
                x.Case.Category,
                x.Case.Severity,
                x.Case.IncidentDate,
                x.Case.Summary,
                x.Case.Details,
                x.Case.Status,
                x.Case.ResolutionNotes,
                x.Case.ClosedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<DisciplinaryCaseDto> CreateDisciplinaryCaseAsync(
        CreateDisciplinaryCaseRequest request,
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

        Guid? reporterId = await ResolveOptionalCurrentEmployeeIdAsync(cancellationToken);
        int count = await _dbContext.DisciplinaryCases.CountAsync(cancellationToken);
        string caseNumber = $"DISC-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        DisciplinaryCase entity;
        try
        {
            entity = DisciplinaryCase.Create(
                tenantId,
                companyId,
                caseNumber,
                request.EmployeeId,
                reporterId,
                request.Category,
                request.Severity,
                request.IncidentDate,
                request.Summary,
                request.Details);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.DisciplinaryCases.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<DisciplinaryCaseDto> list = await GetDisciplinaryCasesAsync(null, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task<DisciplinaryCaseDto> UpdateDisciplinaryCaseAsync(
        Guid id,
        UpdateDisciplinaryCaseRequest request,
        CancellationToken cancellationToken = default)
    {
        DisciplinaryCase? entity = await _dbContext.DisciplinaryCases
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Disciplinary case not found.");
        }

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string action = request.Action.Trim().ToUpperInvariant();

        switch (action)
        {
            case "INVESTIGATE":
                entity.StartInvestigation(utcNow);
                break;
            case "RECORD_ACTION":
                entity.RecordAction(request.Notes, utcNow);
                break;
            case "CLOSE":
                entity.Close(string.IsNullOrWhiteSpace(request.Notes) ? "Closed" : request.Notes, utcNow);
                break;
            case "DISMISS":
                entity.Dismiss(string.IsNullOrWhiteSpace(request.Notes) ? "Dismissed" : request.Notes, utcNow);
                break;
            default:
                throw new ValidationAppException(
                    new Dictionary<string, string[]> { ["action"] = [$"Unsupported disciplinary action '{request.Action}'."] },
                    "Unsupported disciplinary action.");
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<DisciplinaryCaseDto> list = await GetDisciplinaryCasesAsync(null, cancellationToken);
        return list.First(x => x.Id == id);
    }

    public async Task<IReadOnlyList<WarningLetterDto>> GetWarningLettersAsync(
        Guid? disciplinaryCaseId,
        CancellationToken cancellationToken = default)
    {
        var query = from w in _dbContext.WarningLetters.AsNoTracking()
                    join dc in _dbContext.DisciplinaryCases.AsNoTracking() on w.DisciplinaryCaseId equals dc.Id
                    join e in _dbContext.Employees.AsNoTracking() on w.EmployeeId equals e.Id
                    join iss in _dbContext.Employees.AsNoTracking() on w.IssuedByEmployeeId equals iss.Id into issJoin
                    from issuer in issJoin.DefaultIfEmpty()
                    select new
                    {
                        Letter = w,
                        Case = dc,
                        Employee = e,
                        IssuerName = issuer != null ? issuer.FirstName + " " + issuer.LastName : "HR Admin"
                    };

        if (disciplinaryCaseId.HasValue)
        {
            query = query.Where(x => x.Letter.DisciplinaryCaseId == disciplinaryCaseId.Value);
        }

        return await query
            .OrderByDescending(x => x.Letter.IssuedDate)
            .ThenByDescending(x => x.Letter.CreatedAt)
            .Select(x => new WarningLetterDto(
                x.Letter.Id,
                x.Letter.DisciplinaryCaseId,
                x.Case.CaseNumber,
                x.Letter.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Letter.IssuedByEmployeeId,
                x.IssuerName,
                x.Letter.LetterNumber,
                x.Letter.WarningLevel,
                x.Letter.IssuedDate,
                x.Letter.ExpiresOnDate,
                x.Letter.Subject,
                x.Letter.Content,
                x.Letter.AcknowledgedByEmployee,
                x.Letter.AcknowledgedAt,
                x.Letter.Status))
            .ToListAsync(cancellationToken);
    }

    public async Task<WarningLetterDto> CreateWarningLetterAsync(
        CreateWarningLetterRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        DisciplinaryCase? disciplinaryCase = await _dbContext.DisciplinaryCases
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.DisciplinaryCaseId, cancellationToken);
        if (disciplinaryCase is null)
        {
            throw new NotFoundException("Disciplinary case not found.");
        }

        Guid issuedByEmployeeId = (await ResolveOptionalCurrentEmployeeIdAsync(cancellationToken))
            ?? (_tenantContext.CurrentUserId ?? Guid.Empty);
        int count = await _dbContext.WarningLetters.CountAsync(cancellationToken);
        string letterNumber = $"WL-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        WarningLetter entity;
        try
        {
            entity = WarningLetter.Create(
                tenantId,
                companyId,
                disciplinaryCase.Id,
                disciplinaryCase.EmployeeId,
                issuedByEmployeeId,
                letterNumber,
                request.WarningLevel,
                request.IssuedDate,
                request.ExpiresOnDate,
                request.Subject,
                request.Content);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.WarningLetters.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<WarningLetterDto> list = await GetWarningLettersAsync(null, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task<WarningLetterDto> UpdateWarningLetterAsync(
        Guid id,
        UpdateWarningLetterRequest request,
        CancellationToken cancellationToken = default)
    {
        WarningLetter? entity = await _dbContext.WarningLetters
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Warning letter not found.");
        }

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string action = request.Action.Trim().ToUpperInvariant();

        switch (action)
        {
            case "ACKNOWLEDGE":
                entity.Acknowledge(utcNow);
                break;
            case "REVOKE":
                entity.Revoke(utcNow);
                break;
            default:
                throw new ValidationAppException(
                    new Dictionary<string, string[]> { ["action"] = [$"Unsupported warning letter action '{request.Action}'."] },
                    "Unsupported warning letter action.");
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<WarningLetterDto> list = await GetWarningLettersAsync(null, cancellationToken);
        return list.First(x => x.Id == id);
    }

    public async Task<IReadOnlyList<GrievanceReportDto>> GetGrievanceReportsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from g in _dbContext.GrievanceReports.AsNoTracking()
                    join rep in _dbContext.Employees.AsNoTracking() on g.ReporterEmployeeId equals rep.Id into repJoin
                    from reporter in repJoin.DefaultIfEmpty()
                    join hr in _dbContext.Employees.AsNoTracking() on g.AssignedHrEmployeeId equals hr.Id into hrJoin
                    from hrEmp in hrJoin.DefaultIfEmpty()
                    select new
                    {
                        Grievance = g,
                        ReporterName = reporter != null ? reporter.FirstName + " " + reporter.LastName : null,
                        HrName = hrEmp != null ? hrEmp.FirstName + " " + hrEmp.LastName : null
                    };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Grievance.Status == normalized);
        }

        var rows = await query
            .OrderByDescending(x => x.Grievance.CreatedAt)
            .ToListAsync(cancellationToken);

        return rows.Select(x => new GrievanceReportDto(
            x.Grievance.Id,
            x.Grievance.TicketNumber,
            x.Grievance.IsAnonymous ? null : x.Grievance.ReporterEmployeeId,
            x.Grievance.IsAnonymous
                ? "ไม่ระบุตัวตน (Anonymous)"
                : (x.ReporterName ?? "พนักงาน"),
            x.Grievance.IsAnonymous,
            x.Grievance.Category,
            x.Grievance.Subject,
            x.Grievance.Description,
            x.Grievance.AssignedHrEmployeeId,
            x.HrName,
            x.Grievance.Status,
            x.Grievance.ResolutionSummary,
            x.Grievance.ResolvedAt)).ToList();
    }

    public async Task<GrievanceReportDto> CreateGrievanceReportAsync(
        CreateGrievanceReportRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Guid? reporterEmployeeId = request.IsAnonymous
            ? null
            : await ResolveOptionalCurrentEmployeeIdAsync(cancellationToken);

        int count = await _dbContext.GrievanceReports.CountAsync(cancellationToken);
        string ticketNumber = $"GRV-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        GrievanceReport entity;
        try
        {
            entity = GrievanceReport.Create(
                tenantId,
                companyId,
                ticketNumber,
                reporterEmployeeId,
                request.IsAnonymous,
                request.Category,
                request.Subject,
                request.Description);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.GrievanceReports.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<GrievanceReportDto> list = await GetGrievanceReportsAsync(null, cancellationToken);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task<GrievanceReportDto> UpdateGrievanceReportAsync(
        Guid id,
        UpdateGrievanceReportRequest request,
        CancellationToken cancellationToken = default)
    {
        GrievanceReport? entity = await _dbContext.GrievanceReports
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Grievance report not found.");
        }

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string action = request.Action.Trim().ToUpperInvariant();

        switch (action)
        {
            case "ASSIGN":
                Guid hrEmployeeId = request.AssignedHrEmployeeId
                    ?? (await ResolveOptionalCurrentEmployeeIdAsync(cancellationToken))
                    ?? throw new ValidationAppException(
                        new Dictionary<string, string[]> { ["assignedHrEmployeeId"] = ["HR employee is required for assignment."] },
                        "HR employee is required for assignment.");
                entity.AssignToHr(hrEmployeeId, utcNow);
                break;
            case "RESOLVE":
                entity.Resolve(
                    string.IsNullOrWhiteSpace(request.ResolutionSummary) ? "Resolved" : request.ResolutionSummary,
                    utcNow);
                break;
            case "CLOSE":
                entity.Close(utcNow);
                break;
            default:
                throw new ValidationAppException(
                    new Dictionary<string, string[]> { ["action"] = [$"Unsupported grievance action '{request.Action}'."] },
                    "Unsupported grievance action.");
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<GrievanceReportDto> list = await GetGrievanceReportsAsync(null, cancellationToken);
        return list.First(x => x.Id == id);
    }

    public async Task<IReadOnlyList<SeveranceRuleConfigDto>> GetSeveranceRulesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        IQueryable<SeveranceRuleConfig> query = _dbContext.SeveranceRuleConfigs.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        return await query
            .OrderBy(x => x.CountryCode)
            .ThenBy(x => x.MinTenureDays)
            .Select(x => new SeveranceRuleConfigDto(
                x.Id,
                x.Code,
                x.CountryCode,
                x.MinTenureDays,
                x.MaxTenureDays,
                x.SeveranceDaysPay,
                x.AdvanceNoticeDays,
                x.Description,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<SeveranceRuleConfigDto> CreateSeveranceRuleAsync(
        CreateSeveranceRuleConfigRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.SeveranceRuleConfigs
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Severance rule code '{normalizedCode}' already exists.");
        }

        SeveranceRuleConfig entity;
        try
        {
            entity = SeveranceRuleConfig.Create(
                tenantId,
                companyId,
                normalizedCode,
                request.CountryCode,
                request.MinTenureDays,
                request.MaxTenureDays,
                request.SeveranceDaysPay,
                request.AdvanceNoticeDays,
                request.Description,
                request.IsActive);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.SeveranceRuleConfigs.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new SeveranceRuleConfigDto(
            entity.Id,
            entity.Code,
            entity.CountryCode,
            entity.MinTenureDays,
            entity.MaxTenureDays,
            entity.SeveranceDaysPay,
            entity.AdvanceNoticeDays,
            entity.Description,
            entity.IsActive);
    }

    public async Task<SeveranceCalculationDto> CalculateSeveranceAsync(
        Guid? employeeId,
        int? tenureDaysOverride,
        decimal? monthlySalaryOverride,
        string? countryCode,
        CancellationToken cancellationToken = default)
    {
        string normalizedCountry = string.IsNullOrWhiteSpace(countryCode)
            ? "TH"
            : countryCode.Trim().ToUpperInvariant();

        Employee? employee = null;
        decimal monthlySalary = monthlySalaryOverride ?? 0m;
        int tenureDays = tenureDaysOverride ?? 0;

        if (employeeId.HasValue)
        {
            employee = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == employeeId.Value, cancellationToken);
            if (employee is null)
            {
                throw new NotFoundException("Employee not found.");
            }

            if (!tenureDaysOverride.HasValue)
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
                tenureDays = Math.Max(0, today.DayNumber - employee.HireDate.DayNumber);
            }

            if (!monthlySalaryOverride.HasValue)
            {
                EmploymentContract? contract = await _dbContext.EmploymentContracts
                    .AsNoTracking()
                    .Where(x => x.EmployeeId == employee.Id && x.IsActive)
                    .OrderByDescending(x => x.EffectiveFrom)
                    .FirstOrDefaultAsync(cancellationToken);
                monthlySalary = contract?.BaseSalary ?? 0m;
            }
        }

        List<SeveranceRuleConfig> rules = await _dbContext.SeveranceRuleConfigs
            .AsNoTracking()
            .Where(x => x.IsActive && x.CountryCode == normalizedCountry)
            .OrderBy(x => x.MinTenureDays)
            .ToListAsync(cancellationToken);

        SeveranceRuleConfig? matched = rules.FirstOrDefault(r =>
            tenureDays >= r.MinTenureDays && (!r.MaxTenureDays.HasValue || tenureDays <= r.MaxTenureDays.Value));

        decimal dailyWage = Math.Round(monthlySalary / 30m, 2, MidpointRounding.AwayFromZero);
        int severanceDaysPay = matched?.SeveranceDaysPay ?? 0;
        int advanceNoticeDays = matched?.AdvanceNoticeDays ?? 0;
        decimal severanceAmount = Math.Round(dailyWage * severanceDaysPay, 2, MidpointRounding.AwayFromZero);
        decimal noticePayAmount = Math.Round(dailyWage * advanceNoticeDays, 2, MidpointRounding.AwayFromZero);

        return new SeveranceCalculationDto(
            employee?.Id,
            employee?.EmployeeCode,
            employee is not null ? employee.FirstName + " " + employee.LastName : null,
            tenureDays,
            monthlySalary,
            normalizedCountry,
            dailyWage,
            matched?.Code,
            matched?.Description,
            severanceDaysPay,
            advanceNoticeDays,
            severanceAmount,
            noticePayAmount,
            severanceAmount + noticePayAmount);
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private async Task<Guid?> ResolveOptionalCurrentEmployeeIdAsync(CancellationToken cancellationToken)
    {
        Guid? userId = _tenantContext.CurrentUserId;
        if (!userId.HasValue)
        {
            return null;
        }

        Employee? emp = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId.Value, cancellationToken);
        return emp?.Id;
    }
}
