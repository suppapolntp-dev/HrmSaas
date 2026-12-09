using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Common;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Offboarding;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Offboarding;

public sealed class OffboardingService : IOffboardingService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public OffboardingService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<OffboardingEmployeeOptionDto>> GetEmployeeOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .OrderBy(x => x.EmployeeCode)
            .Select(x => new OffboardingEmployeeOptionDto(
                x.Id,
                x.EmployeeCode,
                x.FirstName + " " + x.LastName))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OffboardingCaseDto>> GetCasesAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from c in _dbContext.OffboardingCases.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on c.EmployeeId equals e.Id
                    join d in _dbContext.Departments.AsNoTracking() on e.DepartmentId equals d.Id into deptJoin
                    from dept in deptJoin.DefaultIfEmpty()
                    select new { Case = c, Employee = e, DepartmentName = dept != null ? dept.Name : "-" };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Case.Status == normalizedStatus);
        }

        var rows = await query
            .OrderByDescending(x => x.Case.CreatedAt)
            .ToListAsync(cancellationToken);

        List<Guid> caseIds = rows.Select(x => x.Case.Id).ToList();
        Dictionary<Guid, string> empNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Id, x => x.FirstName + " " + x.LastName, cancellationToken);

        List<OffboardingClearanceItem> allItems = caseIds.Count == 0
            ? []
            : await _dbContext.OffboardingClearanceItems
                .AsNoTracking()
                .Where(x => caseIds.Contains(x.OffboardingCaseId))
                .OrderBy(x => x.DepartmentCode)
                .ThenBy(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

        Dictionary<Guid, List<OffboardingClearanceItemDto>> itemsByCase = allItems
            .GroupBy(x => x.OffboardingCaseId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(item => MapClearanceItem(item, empNames)).ToList());

        List<OffboardingCaseDto> result = new(rows.Count);
        foreach (var row in rows)
        {
            List<OffboardingClearanceItemDto> items = itemsByCase.TryGetValue(row.Case.Id, out var list)
                ? list
                : [];
            int clearedCount = items.Count(x =>
                x.Status == ClearanceItemStatus.Cleared || x.Status == ClearanceItemStatus.Waived);

            result.Add(new OffboardingCaseDto(
                row.Case.Id,
                row.Case.CaseNumber,
                row.Case.EmployeeId,
                row.Employee.EmployeeCode,
                row.Employee.FirstName + " " + row.Employee.LastName,
                row.DepartmentName,
                row.Case.OffboardingType,
                row.Case.NoticeDate,
                row.Case.LastWorkingDate,
                row.Case.EffectiveDate,
                row.Case.Reason,
                row.Case.Status,
                row.Case.ExitInterviewNotes,
                row.Case.FinalSettlementAmount,
                row.Case.AccessRevokedAt,
                row.Case.CompletedAt,
                items.Count,
                clearedCount,
                items));
        }

        return result;
    }

    public async Task<OffboardingCaseDto> CreateCaseAsync(
        CreateOffboardingCaseRequest request,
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

        int existingCount = await _dbContext.OffboardingCases.CountAsync(cancellationToken);
        string caseNumber = $"OFF-{DateTime.UtcNow.Year}-{(existingCount + 1):D4}";

        OffboardingCase entity;
        try
        {
            entity = OffboardingCase.Create(
                tenantId,
                companyId,
                caseNumber,
                request.EmployeeId,
                request.OffboardingType,
                request.NoticeDate,
                request.LastWorkingDate,
                request.EffectiveDate,
                request.Reason);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.OffboardingCases.Add(entity);

        // Auto-populate clearance items from active asset assignments
        var activeAssets = await (
            from a in _dbContext.AssetAssignments.AsNoTracking()
            join asset in _dbContext.CompanyAssets.AsNoTracking() on a.AssetId equals asset.Id
            where a.EmployeeId == request.EmployeeId && a.ReturnedAt == null
            select new { Assignment = a, Asset = asset })
            .ToListAsync(cancellationToken);

        foreach (var active in activeAssets)
        {
            var assetItem = OffboardingClearanceItem.Create(
                tenantId,
                companyId,
                entity.Id,
                ClearanceDepartmentCode.It,
                $"ส่งคืนทรัพย์สิน {active.Asset.AssetTag} — {active.Asset.Name}",
                active.Assignment.Id,
                null);
            _dbContext.OffboardingClearanceItems.Add(assetItem);
        }

        // Standard multi-department clearance checklist items
        _dbContext.OffboardingClearanceItems.Add(OffboardingClearanceItem.Create(
            tenantId,
            companyId,
            entity.Id,
            ClearanceDepartmentCode.Hr,
            "สัมภาษณ์ Exit Interview และจัดทำเอกสารรับรอง/50 ทวิ"));
        _dbContext.OffboardingClearanceItems.Add(OffboardingClearanceItem.Create(
            tenantId,
            companyId,
            entity.Id,
            ClearanceDepartmentCode.Finance,
            "ตรวจสอบยอดเงินทดรองจ่าย สินเชื่อ และค่าใช้จ่ายคงค้าง"));
        _dbContext.OffboardingClearanceItems.Add(OffboardingClearanceItem.Create(
            tenantId,
            companyId,
            entity.Id,
            ClearanceDepartmentCode.It,
            "ระงับสิทธิ์บัญชีอีเมล ระบบภายใน และคืนบัตรเข้าอาคาร"));

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<OffboardingCaseDto> createdList = await GetCasesAsync(null, cancellationToken);
        return createdList.First(x => x.Id == entity.Id);
    }

    public async Task<OffboardingCaseDto> UpdateCaseStatusAsync(
        Guid id,
        UpdateOffboardingCaseStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        OffboardingCase? entity = await _dbContext.OffboardingCases
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Offboarding case not found.");
        }

        string action = request.Action.Trim().ToUpperInvariant();
        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        Result result;

        switch (action)
        {
            case "START_CLEARANCE":
                result = entity.StartClearance(utcNow);
                break;
            case "READY_FOR_SETTLEMENT":
                result = entity.MarkReadyForSettlement(request.ExitInterviewNotes, utcNow);
                break;
            case "COMPLETE":
                bool hasPendingClearance = await _dbContext.OffboardingClearanceItems
                    .AnyAsync(
                        x => x.OffboardingCaseId == id
                            && x.Status != ClearanceItemStatus.Cleared
                            && x.Status != ClearanceItemStatus.Waived,
                        cancellationToken);
                if (hasPendingClearance)
                {
                    throw new ConflictException("Cannot complete offboarding case while clearance items remain pending or have reported issues.");
                }
                result = entity.Complete(request.FinalSettlementAmount, utcNow);
                break;
            case "REVOKE_ACCESS":
                entity.MarkAccessRevoked(utcNow);
                result = Result.Success();
                break;
            case "CANCEL":
                result = entity.Cancel(utcNow);
                break;
            default:
                throw new ValidationAppException(
                    new Dictionary<string, string[]> { ["action"] = [$"Unsupported action '{request.Action}'."] },
                    "Unsupported offboarding case action.");
        }

        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<OffboardingCaseDto> all = await GetCasesAsync(null, cancellationToken);
        return all.First(x => x.Id == id);
    }

    public async Task<OffboardingClearanceItemDto> AddClearanceItemAsync(
        Guid caseId,
        CreateClearanceItemRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        bool caseExists = await _dbContext.OffboardingCases
            .AnyAsync(x => x.Id == caseId, cancellationToken);
        if (!caseExists)
        {
            throw new NotFoundException("Offboarding case not found.");
        }

        OffboardingClearanceItem item = OffboardingClearanceItem.Create(
            tenantId,
            companyId,
            caseId,
            request.DepartmentCode,
            request.ItemTitle,
            null,
            request.AssignedToEmployeeId);

        _dbContext.OffboardingClearanceItems.Add(item);
        await _dbContext.SaveChangesAsync(cancellationToken);

        Dictionary<Guid, string> empNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Id, x => x.FirstName + " " + x.LastName, cancellationToken);

        return MapClearanceItem(item, empNames);
    }

    public async Task<OffboardingClearanceItemDto> UpdateClearanceItemAsync(
        Guid itemId,
        UpdateClearanceItemRequest request,
        CancellationToken cancellationToken = default)
    {
        OffboardingClearanceItem? item = await _dbContext.OffboardingClearanceItems
            .FirstOrDefaultAsync(x => x.Id == itemId, cancellationToken);
        if (item is null)
        {
            throw new NotFoundException("Clearance item not found.");
        }

        Guid actorEmployeeId = await ResolveCurrentActorEmployeeIdAsync(cancellationToken);
        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string action = request.Action.Trim().ToUpperInvariant();

        switch (action)
        {
            case "CLEAR":
                item.Clear(actorEmployeeId, request.Remarks, utcNow);
                break;
            case "WAIVE":
                item.Waive(actorEmployeeId, request.Remarks, utcNow);
                break;
            case "REPORT_ISSUE":
                item.ReportIssue(request.Remarks ?? "Issue reported", utcNow);
                break;
            default:
                throw new ValidationAppException(
                    new Dictionary<string, string[]> { ["action"] = [$"Unsupported clearance action '{request.Action}'."] },
                    "Unsupported clearance action.");
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        Dictionary<Guid, string> empNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Id, x => x.FirstName + " " + x.LastName, cancellationToken);

        return MapClearanceItem(item, empNames);
    }

    public async Task<IReadOnlyList<RetirementPolicyDto>> GetRetirementPoliciesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        IQueryable<RetirementPolicy> query = _dbContext.RetirementPolicies.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        return await query
            .OrderBy(x => x.RetirementAgeYears)
            .ThenBy(x => x.Code)
            .Select(x => new RetirementPolicyDto(
                x.Id,
                x.Code,
                x.Name,
                x.RetirementAgeYears,
                x.NoticeLeadDays,
                x.SeveranceEligible,
                x.PvdSettlementRule,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<RetirementPolicyDto> CreateRetirementPolicyAsync(
        CreateRetirementPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.RetirementPolicies
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Retirement policy code '{normalizedCode}' already exists.");
        }

        RetirementPolicy policy;
        try
        {
            policy = RetirementPolicy.Create(
                tenantId,
                companyId,
                normalizedCode,
                request.Name,
                request.RetirementAgeYears,
                request.NoticeLeadDays,
                request.SeveranceEligible,
                request.PvdSettlementRule,
                request.IsActive);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["request"] = [ex.Message] },
                ex.Message);
        }

        _dbContext.RetirementPolicies.Add(policy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RetirementPolicyDto(
            policy.Id,
            policy.Code,
            policy.Name,
            policy.RetirementAgeYears,
            policy.NoticeLeadDays,
            policy.SeveranceEligible,
            policy.PvdSettlementRule,
            policy.IsActive);
    }

    public async Task<IReadOnlyList<RetirementScheduleDto>> GetRetirementSchedulesAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from s in _dbContext.RetirementSchedules.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on s.EmployeeId equals e.Id
                    join p in _dbContext.RetirementPolicies.AsNoTracking() on s.RetirementPolicyId equals p.Id
                    join succ in _dbContext.Employees.AsNoTracking() on s.SuccessorEmployeeId equals succ.Id into succJoin
                    from successor in succJoin.DefaultIfEmpty()
                    select new
                    {
                        Schedule = s,
                        Employee = e,
                        Policy = p,
                        SuccessorName = successor != null ? successor.FirstName + " " + successor.LastName : null
                    };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Schedule.Status == normalized);
        }

        return await query
            .OrderBy(x => x.Schedule.ScheduledRetirementDate)
            .Select(x => new RetirementScheduleDto(
                x.Schedule.Id,
                x.Schedule.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Schedule.RetirementPolicyId,
                x.Policy.Code,
                x.Policy.Name,
                x.Schedule.ScheduledRetirementDate,
                x.Schedule.EstimatedSeveranceAmount,
                x.Schedule.PvdBalanceSnapshot,
                x.Schedule.SuccessorEmployeeId,
                x.SuccessorName,
                x.Schedule.Status,
                x.Schedule.NotifiedAt,
                x.Schedule.CompletedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<RetirementScheduleDto> CreateRetirementScheduleAsync(
        CreateRetirementScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        RetirementSeveranceEstimateDto estimate = await CalculateRetirementSeveranceAsync(
            request.EmployeeId,
            request.RetirementPolicyId,
            request.ScheduledRetirementDate,
            cancellationToken);

        RetirementSchedule schedule = RetirementSchedule.Create(
            tenantId,
            companyId,
            request.EmployeeId,
            request.RetirementPolicyId,
            request.ScheduledRetirementDate,
            estimate.EstimatedSeveranceAmount,
            request.PvdBalanceSnapshot ?? 0m,
            request.SuccessorEmployeeId);

        _dbContext.RetirementSchedules.Add(schedule);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<RetirementScheduleDto> list = await GetRetirementSchedulesAsync(null, cancellationToken);
        return list.First(x => x.Id == schedule.Id);
    }

    public async Task<RetirementScheduleDto> UpdateRetirementScheduleAsync(
        Guid id,
        UpdateRetirementScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        RetirementSchedule? schedule = await _dbContext.RetirementSchedules
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (schedule is null)
        {
            throw new NotFoundException("Retirement schedule not found.");
        }

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string action = request.Action.Trim().ToUpperInvariant();

        switch (action)
        {
            case "NOTIFY":
                schedule.MarkNotified(utcNow);
                break;
            case "START_TRANSITION":
                schedule.StartTransition(request.SuccessorEmployeeId, utcNow);
                break;
            case "MARK_RETIRED":
                schedule.MarkRetired(utcNow);
                break;
            default:
                throw new ValidationAppException(
                    new Dictionary<string, string[]> { ["action"] = [$"Unsupported retirement schedule action '{request.Action}'."] },
                    "Unsupported retirement schedule action.");
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<RetirementScheduleDto> list = await GetRetirementSchedulesAsync(null, cancellationToken);
        return list.First(x => x.Id == id);
    }

    public async Task<RetirementSeveranceEstimateDto> CalculateRetirementSeveranceAsync(
        Guid employeeId,
        Guid policyId,
        DateOnly? asOfDate,
        CancellationToken cancellationToken = default)
    {
        Employee? employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == employeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Employee not found.");
        }

        RetirementPolicy? policy = await _dbContext.RetirementPolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == policyId, cancellationToken);
        if (policy is null)
        {
            throw new NotFoundException("Retirement policy not found.");
        }

        EmploymentContract? contract = await _dbContext.EmploymentContracts
            .AsNoTracking()
            .Where(x => x.EmployeeId == employeeId && x.IsActive)
            .OrderByDescending(x => x.EffectiveFrom)
            .FirstOrDefaultAsync(cancellationToken);

        decimal baseSalary = contract?.BaseSalary ?? 0m;
        decimal dailyWage = Math.Round(baseSalary / 30m, 2, MidpointRounding.AwayFromZero);

        DateOnly targetDate = asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        int tenureDays = Math.Max(0, targetDate.DayNumber - employee.HireDate.DayNumber);

        var rules = await _dbContext.SeveranceRuleConfigs
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.MinTenureDays)
            .ToListAsync(cancellationToken);

        var matched = rules.FirstOrDefault(r =>
            tenureDays >= r.MinTenureDays && (!r.MaxTenureDays.HasValue || tenureDays <= r.MaxTenureDays.Value));

        int severanceDaysPay = (policy.SeveranceEligible && matched is not null) ? matched.SeveranceDaysPay : 0;
        decimal estimatedAmount = Math.Round(dailyWage * severanceDaysPay, 2, MidpointRounding.AwayFromZero);

        return new RetirementSeveranceEstimateDto(
            employee.Id,
            employee.EmployeeCode,
            employee.FirstName + " " + employee.LastName,
            policy.Id,
            policy.Name,
            policy.SeveranceEligible,
            tenureDays,
            baseSalary,
            dailyWage,
            severanceDaysPay,
            estimatedAmount,
            matched?.Code,
            matched?.Description);
    }

    private static OffboardingClearanceItemDto MapClearanceItem(
        OffboardingClearanceItem item,
        IReadOnlyDictionary<Guid, string> employeeNames)
    {
        string? assignedName = item.AssignedToEmployeeId.HasValue
            && employeeNames.TryGetValue(item.AssignedToEmployeeId.Value, out string? aName)
            ? aName
            : null;
        string? clearedName = item.ClearedByEmployeeId.HasValue
            && employeeNames.TryGetValue(item.ClearedByEmployeeId.Value, out string? cName)
            ? cName
            : null;

        return new OffboardingClearanceItemDto(
            item.Id,
            item.OffboardingCaseId,
            item.DepartmentCode,
            item.ItemTitle,
            item.AssetAssignmentId,
            item.AssignedToEmployeeId,
            assignedName,
            item.Status,
            item.ClearedByEmployeeId,
            clearedName,
            item.ClearedAt,
            item.Remarks);
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private async Task<Guid> ResolveCurrentActorEmployeeIdAsync(CancellationToken cancellationToken)
    {
        Guid? userId = _tenantContext.CurrentUserId;
        if (userId.HasValue)
        {
            Employee? emp = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId.Value, cancellationToken);
            if (emp is not null)
            {
                return emp.Id;
            }
        }

        return userId ?? Guid.Empty;
    }
}
