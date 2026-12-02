using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Attendance;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Payroll;
using HrmSaas.Domain.Workflows;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Dashboard;

public sealed class DashboardService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public DashboardService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<MyDashboardSummaryDto> GetMySummaryAsync(
        bool includePayslip,
        CancellationToken cancellationToken = default)
    {
        Guid? userId = _tenantContext.CurrentUserId;
        if (!userId.HasValue)
        {
            return new MyDashboardSummaryDto(null, [], null);
        }

        Employee? employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId.Value, cancellationToken);

        if (employee is null)
        {
            return new MyDashboardSummaryDto(null, [], null);
        }

        DateOnly today = await ResolveBranchTodayAsync(employee.BranchId, cancellationToken);
        DateOnly lookbackStart = today.AddDays(-7);

        DateOnly? recentMissingPunchDate = await _dbContext.AttendanceDailySummaries
            .AsNoTracking()
            .Where(s =>
                s.EmployeeId == employee.Id &&
                s.WorkDate >= lookbackStart &&
                s.WorkDate < today &&
                s.AttendanceStatus == AttendanceStatus.MissingPunch)
            .OrderByDescending(s => s.WorkDate)
            .Select(s => (DateOnly?)s.WorkDate)
            .FirstOrDefaultAsync(cancellationToken);

        List<MyDashboardRequestItemDto> recentRequests = await _dbContext.ApprovalRequests
            .AsNoTracking()
            .Where(r => r.RequesterEmployeeId == employee.Id)
            .OrderByDescending(r => r.SubmittedAt)
            .Take(5)
            .Select(r => new MyDashboardRequestItemDto(
                r.Id,
                r.RequestType,
                r.CurrentStepOrder,
                r.Status,
                r.PayloadSummary,
                r.SubmittedAt))
            .ToListAsync(cancellationToken);

        LatestPayslipSnapshotDto? latestPayslip = null;
        if (includePayslip)
        {
            latestPayslip = await (
                from p in _dbContext.Payslips.AsNoTracking()
                join period in _dbContext.PayrollPeriods.AsNoTracking() on p.PayrollPeriodId equals period.Id
                where p.EmployeeId == employee.Id
                orderby period.PeriodEnd descending
                select new LatestPayslipSnapshotDto(
                    p.Id,
                    period.Id,
                    period.PeriodCode,
                    period.PayDate,
                    p.GrossIncome,
                    p.TotalDeductions,
                    p.NetPay,
                    p.IsLocked))
                .FirstOrDefaultAsync(cancellationToken);
        }

        return new MyDashboardSummaryDto(
            recentMissingPunchDate,
            recentRequests,
            latestPayslip);
    }

    public async Task<TeamPulseDto> GetTeamPulseAsync(CancellationToken cancellationToken = default)
    {
        Guid? activeBranchId = _tenantContext.ActiveBranchId;
        DateOnly today = await ResolveBranchTodayAsync(activeBranchId, cancellationToken);

        var todayQuery =
            from s in _dbContext.AttendanceDailySummaries.AsNoTracking()
            join e in _dbContext.Employees.AsNoTracking() on s.EmployeeId equals e.Id
            join d in _dbContext.Departments.AsNoTracking() on e.DepartmentId equals d.Id
            where s.WorkDate == today
            select new
            {
                s.EmployeeId,
                e.BranchId,
                e.EmployeeCode,
                e.FirstName,
                e.LastName,
                DepartmentName = d.Name,
                s.AttendanceStatus,
                s.LateMinutes,
                s.ActualInUtc
            };

        if (activeBranchId.HasValue)
        {
            todayQuery = todayQuery.Where(x => x.BranchId == activeBranchId.Value);
        }

        var todayRows = await todayQuery.ToListAsync(cancellationToken);

        int presentCount = 0;
        int lateCount = 0;
        int missingPunchCount = 0;
        int absentCount = 0;
        int onLeaveCount = 0;

        var exceptions = new List<TeamExceptionItemDto>();
        var whoIsOut = new List<WhoIsOutItemDto>();

        foreach (var row in todayRows)
        {
            string fullName = $"{row.FirstName} {row.LastName}".Trim();

            if (row.AttendanceStatus == AttendanceStatus.Present)
            {
                presentCount++;
            }
            else if (row.AttendanceStatus == AttendanceStatus.Late)
            {
                lateCount++;
                if (exceptions.Count < 8)
                {
                    exceptions.Add(new TeamExceptionItemDto(
                        row.EmployeeId,
                        row.EmployeeCode,
                        fullName,
                        row.AttendanceStatus,
                        row.LateMinutes,
                        row.ActualInUtc));
                }
            }
            else if (row.AttendanceStatus == AttendanceStatus.MissingPunch)
            {
                missingPunchCount++;
                if (exceptions.Count < 8)
                {
                    exceptions.Add(new TeamExceptionItemDto(
                        row.EmployeeId,
                        row.EmployeeCode,
                        fullName,
                        row.AttendanceStatus,
                        row.LateMinutes,
                        row.ActualInUtc));
                }
            }
            else if (row.AttendanceStatus == AttendanceStatus.Absent)
            {
                absentCount++;
                if (exceptions.Count < 8)
                {
                    exceptions.Add(new TeamExceptionItemDto(
                        row.EmployeeId,
                        row.EmployeeCode,
                        fullName,
                        row.AttendanceStatus,
                        row.LateMinutes,
                        row.ActualInUtc));
                }
            }
            else if (row.AttendanceStatus == AttendanceStatus.OnLeave)
            {
                onLeaveCount++;
                if (whoIsOut.Count < 8)
                {
                    whoIsOut.Add(new WhoIsOutItemDto(
                        row.EmployeeId,
                        row.EmployeeCode,
                        fullName,
                        row.DepartmentName));
                }
            }
        }

        IQueryable<EmployeeShiftRoster> rosterQuery = _dbContext.EmployeeShiftRosters
            .AsNoTracking()
            .Where(r => r.WorkDate == today && r.DayType == RosterDayType.Workday);

        if (activeBranchId.HasValue)
        {
            rosterQuery =
                from r in rosterQuery
                join e in _dbContext.Employees.AsNoTracking() on r.EmployeeId equals e.Id
                where e.BranchId == activeBranchId.Value
                select r;
        }

        int totalScheduled = await rosterQuery.CountAsync(cancellationToken);
        if (totalScheduled == 0 && todayRows.Count > 0)
        {
            totalScheduled = todayRows.Count;
        }

        return new TeamPulseDto(
            today,
            totalScheduled,
            presentCount,
            lateCount,
            missingPunchCount,
            absentCount,
            onLeaveCount,
            exceptions,
            whoIsOut);
    }

    public async Task<HrOverviewDto> GetHrOverviewAsync(CancellationToken cancellationToken = default)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
        DateOnly monthStart = new(today.Year, today.Month, 1);
        DateOnly alertHorizon = today.AddDays(30);

        var employees = await (
            from e in _dbContext.Employees.AsNoTracking()
            join d in _dbContext.Departments.AsNoTracking() on e.DepartmentId equals d.Id
            where e.EmploymentStatus == EmploymentStatus.Active || e.EmploymentStatus == EmploymentStatus.Probation
            select new
            {
                e.Id,
                e.EmployeeCode,
                e.FirstName,
                e.LastName,
                e.DepartmentId,
                DepartmentName = d.Name,
                e.HireDate,
                e.ProbationEndDate,
                e.EmploymentStatus
            })
            .ToListAsync(cancellationToken);

        int activeCount = 0;
        int probationCount = 0;
        int newHiresThisMonthCount = 0;

        var deptBuckets = new Dictionary<Guid, (string Name, int Active, int Probation)>();
        var employmentTypeBuckets = new Dictionary<string, int>(StringComparer.Ordinal);
        var alerts = new List<LifecycleAlertDto>();

        foreach (var emp in employees)
        {
            bool isProbation = emp.EmploymentStatus == EmploymentStatus.Probation;
            if (isProbation)
            {
                probationCount++;
            }
            else
            {
                activeCount++;
            }

            string employmentType = string.IsNullOrWhiteSpace(emp.EmploymentStatus)
                ? EmploymentStatus.Active
                : emp.EmploymentStatus;
            if (employmentTypeBuckets.TryGetValue(employmentType, out int currentTypeCount))
            {
                employmentTypeBuckets[employmentType] = currentTypeCount + 1;
            }
            else
            {
                employmentTypeBuckets[employmentType] = 1;
            }

            if (emp.HireDate >= monthStart && emp.HireDate <= today)
            {
                newHiresThisMonthCount++;
            }

            if (!deptBuckets.TryGetValue(emp.DepartmentId, out var bucket))
            {
                bucket = (emp.DepartmentName, 0, 0);
            }

            deptBuckets[emp.DepartmentId] = isProbation
                ? (bucket.Name, bucket.Active, bucket.Probation + 1)
                : (bucket.Name, bucket.Active + 1, bucket.Probation);

            if (isProbation && emp.ProbationEndDate.HasValue && emp.ProbationEndDate.Value <= alertHorizon)
            {
                int daysRemaining = emp.ProbationEndDate.Value.DayNumber - today.DayNumber;
                alerts.Add(new LifecycleAlertDto(
                    emp.Id,
                    emp.EmployeeCode,
                    $"{emp.FirstName} {emp.LastName}".Trim(),
                    "PROBATION_END",
                    emp.ProbationEndDate.Value,
                    daysRemaining));
            }
        }

        var expiringContracts = await (
            from c in _dbContext.EmploymentContracts.AsNoTracking()
            join e in _dbContext.Employees.AsNoTracking() on c.EmployeeId equals e.Id
            where c.IsActive &&
                  c.EffectiveTo.HasValue &&
                  c.EffectiveTo.Value <= alertHorizon &&
                  (e.EmploymentStatus == EmploymentStatus.Active || e.EmploymentStatus == EmploymentStatus.Probation)
            select new
            {
                e.Id,
                e.EmployeeCode,
                e.FirstName,
                e.LastName,
                DueDate = c.EffectiveTo!.Value
            })
            .ToListAsync(cancellationToken);

        foreach (var contract in expiringContracts)
        {
            int daysRemaining = contract.DueDate.DayNumber - today.DayNumber;
            alerts.Add(new LifecycleAlertDto(
                contract.Id,
                contract.EmployeeCode,
                $"{contract.FirstName} {contract.LastName}".Trim(),
                "CONTRACT_EXPIRY",
                contract.DueDate,
                daysRemaining));
        }

        List<DepartmentHeadcountDto> departmentBreakdown = deptBuckets
            .Select(kvp => new DepartmentHeadcountDto(
                kvp.Key,
                kvp.Value.Name,
                kvp.Value.Active,
                kvp.Value.Probation))
            .OrderByDescending(d => d.ActiveCount + d.ProbationCount)
            .Take(6)
            .ToList();

        List<LifecycleAlertDto> sortedAlerts = alerts
            .OrderBy(a => a.DaysRemaining)
            .Take(8)
            .ToList();

        List<PlannedAbsenceItemDto> plannedAbsences = await (
            from ar in _dbContext.ApprovalRequests.AsNoTracking()
            join e in _dbContext.Employees.AsNoTracking() on ar.RequesterEmployeeId equals e.Id
            join d in _dbContext.Departments.AsNoTracking() on e.DepartmentId equals d.Id
            where ar.RequestType == WorkflowRequestType.Leave &&
                  (ar.Status == ApprovalStatus.Approved || ar.Status == ApprovalStatus.Pending)
            orderby ar.SubmittedAt descending
            select new PlannedAbsenceItemDto(
                ar.Id,
                e.Id,
                e.EmployeeCode,
                (e.FirstName + " " + e.LastName).Trim(),
                d.Name,
                ar.PayloadSummary,
                ar.Status,
                ar.SubmittedAt))
            .Take(6)
            .ToListAsync(cancellationToken);

        var onboardingEmployees = new List<OnboardingEmployeeItemDto>();
        foreach (var emp in employees)
        {
            int daysSinceHire = Math.Max(0, today.DayNumber - emp.HireDate.DayNumber);
            bool isOnboarding = emp.EmploymentStatus == EmploymentStatus.Probation || daysSinceHire <= 45;
            if (!isOnboarding)
            {
                continue;
            }

            onboardingEmployees.Add(new OnboardingEmployeeItemDto(
                emp.Id,
                emp.EmployeeCode,
                $"{emp.FirstName} {emp.LastName}".Trim(),
                emp.DepartmentName,
                emp.HireDate,
                emp.ProbationEndDate,
                daysSinceHire,
                emp.EmploymentStatus));
        }

        List<OnboardingEmployeeItemDto> sortedOnboarding = onboardingEmployees
            .OrderByDescending(o => o.HireDate)
            .Take(6)
            .ToList();

        List<EmploymentTypeCountDto> employmentTypeBreakdown = employmentTypeBuckets
            .Select(kvp => new EmploymentTypeCountDto(kvp.Key, kvp.Value))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.EmploymentType)
            .ToList();

        DateOnly trendStart = today.AddDays(-13);
        var attendanceTrendRows = await _dbContext.AttendanceDailySummaries
            .AsNoTracking()
            .Where(s => s.WorkDate >= trendStart && s.WorkDate <= today)
            .GroupBy(s => new { s.WorkDate, s.AttendanceStatus })
            .Select(g => new
            {
                g.Key.WorkDate,
                g.Key.AttendanceStatus,
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        var trendByDate = new Dictionary<DateOnly, (int Present, int Late, int IssueOrLeave)>();
        foreach (var row in attendanceTrendRows)
        {
            if (!trendByDate.TryGetValue(row.WorkDate, out var counts))
            {
                counts = (0, 0, 0);
            }

            if (row.AttendanceStatus == AttendanceStatus.Present)
            {
                counts = (counts.Present + row.Count, counts.Late, counts.IssueOrLeave);
            }
            else if (row.AttendanceStatus == AttendanceStatus.Late)
            {
                counts = (counts.Present, counts.Late + row.Count, counts.IssueOrLeave);
            }
            else if (row.AttendanceStatus == AttendanceStatus.EarlyOut ||
                     row.AttendanceStatus == AttendanceStatus.MissingPunch ||
                     row.AttendanceStatus == AttendanceStatus.Absent ||
                     row.AttendanceStatus == AttendanceStatus.OnLeave)
            {
                counts = (counts.Present, counts.Late, counts.IssueOrLeave + row.Count);
            }

            trendByDate[row.WorkDate] = counts;
        }

        var dailyAttendanceTrend = new List<DailyAttendanceTrendPointDto>(14);
        for (int offset = 13; offset >= 0; offset--)
        {
            DateOnly date = today.AddDays(-offset);
            trendByDate.TryGetValue(date, out var counts);
            int total = counts.Present + counts.Late + counts.IssueOrLeave;
            dailyAttendanceTrend.Add(new DailyAttendanceTrendPointDto(
                date,
                counts.Present,
                counts.Late,
                counts.IssueOrLeave,
                total));
        }

        return new HrOverviewDto(
            activeCount,
            probationCount,
            newHiresThisMonthCount,
            departmentBreakdown,
            sortedAlerts,
            plannedAbsences,
            sortedOnboarding,
            dailyAttendanceTrend,
            employmentTypeBreakdown);
    }

    public async Task<PayrollReadinessDto> GetPayrollReadinessAsync(CancellationToken cancellationToken = default)
    {
        PayrollPeriod? latestPeriod = await _dbContext.PayrollPeriods
            .AsNoTracking()
            .OrderByDescending(p => p.PeriodEnd)
            .FirstOrDefaultAsync(cancellationToken);

        int pendingApprovalsCount = await _dbContext.ApprovalRequests
            .AsNoTracking()
            .CountAsync(r => r.Status == ApprovalStatus.Pending, cancellationToken);

        if (latestPeriod is null)
        {
            return new PayrollReadinessDto(
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                pendingApprovalsCount,
                0,
                null,
                null);
        }

        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
        int daysUntilCutoff = latestPeriod.AttendanceCutoffDate.DayNumber - today.DayNumber;

        int missingPunchCount = await _dbContext.AttendanceDailySummaries
            .AsNoTracking()
            .CountAsync(s =>
                s.WorkDate >= latestPeriod.PeriodStart &&
                s.WorkDate <= latestPeriod.AttendanceCutoffDate &&
                s.AttendanceStatus == AttendanceStatus.MissingPunch,
                cancellationToken);

        var totals = await _dbContext.Payslips
            .AsNoTracking()
            .Where(p => p.PayrollPeriodId == latestPeriod.Id)
            .GroupBy(p => p.PayrollPeriodId)
            .Select(g => new
            {
                TotalGross = g.Sum(x => x.GrossIncome),
                TotalNet = g.Sum(x => x.NetPay)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new PayrollReadinessDto(
            latestPeriod.Id,
            latestPeriod.PeriodCode,
            latestPeriod.PeriodStart,
            latestPeriod.PeriodEnd,
            latestPeriod.AttendanceCutoffDate,
            latestPeriod.PayDate,
            latestPeriod.Status,
            daysUntilCutoff,
            pendingApprovalsCount,
            missingPunchCount,
            totals?.TotalGross,
            totals?.TotalNet);
    }

    public async Task<EmployeeCareDashboardDto> GetEmployeeCareAsync(
        Guid? employeeId,
        CancellationToken cancellationToken = default)
    {
        Guid? activeBranchId = _tenantContext.ActiveBranchId;

        var employeeQuery =
            from e in _dbContext.Employees.AsNoTracking()
            join d in _dbContext.Departments.AsNoTracking() on e.DepartmentId equals d.Id
            join p in _dbContext.Positions.AsNoTracking() on e.PositionId equals p.Id
            join b in _dbContext.Branches.AsNoTracking() on e.BranchId equals b.Id
            where e.EmploymentStatus == EmploymentStatus.Active || e.EmploymentStatus == EmploymentStatus.Probation
            select new
            {
                e.Id,
                e.BranchId,
                e.UserId,
                e.EmployeeCode,
                e.FirstName,
                e.LastName,
                PositionName = p.Title,
                DepartmentName = d.Name,
                BranchName = b.Name,
                e.EmploymentStatus,
                e.HireDate,
                e.ProbationEndDate
            };

        if (activeBranchId.HasValue)
        {
            employeeQuery = employeeQuery.Where(x => x.BranchId == activeBranchId.Value);
        }

        var employeeRows = await employeeQuery
            .OrderBy(x => x.EmployeeCode)
            .ToListAsync(cancellationToken);

        var selectorItems = new List<EmployeeCareSelectorItemDto>(employeeRows.Count);
        foreach (var row in employeeRows)
        {
            string fullName = $"{row.FirstName} {row.LastName}".Trim();
            selectorItems.Add(new EmployeeCareSelectorItemDto(
                row.Id,
                row.EmployeeCode,
                fullName,
                row.PositionName,
                row.DepartmentName,
                row.EmploymentStatus));
        }

        if (employeeRows.Count == 0)
        {
            return new EmployeeCareDashboardDto(
                selectorItems,
                null,
                new EmployeeCareAttendanceDto(0, 0, 0, 0, 0),
                [],
                [],
                []);
        }

        var selectedRow = employeeRows[0];
        if (employeeId.HasValue && employeeId.Value != Guid.Empty)
        {
            foreach (var row in employeeRows)
            {
                if (row.Id == employeeId.Value)
                {
                    selectedRow = row;
                    break;
                }
            }
        }

        string? email = null;
        if (selectedRow.UserId.HasValue)
        {
            email = await _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == selectedRow.UserId.Value)
                .Select(u => u.Email)
                .FirstOrDefaultAsync(cancellationToken);
        }

        DateOnly today = await ResolveBranchTodayAsync(selectedRow.BranchId, cancellationToken);
        int daysInCompany = Math.Max(0, today.DayNumber - selectedRow.HireDate.DayNumber);

        var selectedEmployee = new EmployeeCareProfileDto(
            selectedRow.Id,
            selectedRow.EmployeeCode,
            $"{selectedRow.FirstName} {selectedRow.LastName}".Trim(),
            email,
            selectedRow.PositionName,
            selectedRow.DepartmentName,
            selectedRow.BranchName,
            selectedRow.EmploymentStatus,
            selectedRow.HireDate,
            selectedRow.ProbationEndDate,
            daysInCompany);

        DateOnly windowStart = today.AddDays(-29);
        var attendanceRows30d = await _dbContext.AttendanceDailySummaries
            .AsNoTracking()
            .Where(s =>
                s.EmployeeId == selectedRow.Id &&
                s.WorkDate >= windowStart &&
                s.WorkDate <= today &&
                s.AttendanceStatus != AttendanceStatus.DayOff)
            .OrderByDescending(s => s.WorkDate)
            .Select(s => new
            {
                s.WorkDate,
                s.ActualInUtc,
                s.AttendanceStatus,
                s.WorkedMinutes,
                s.LateMinutes
            })
            .ToListAsync(cancellationToken);

        int onTimeCount = 0;
        int lateCount = 0;
        int leaveOrAbsentCount = 0;
        int totalWorkedMinutes30d = 0;

        foreach (var row in attendanceRows30d)
        {
            totalWorkedMinutes30d += row.WorkedMinutes;
            if (row.AttendanceStatus == AttendanceStatus.Present)
            {
                onTimeCount++;
            }
            else if (row.AttendanceStatus == AttendanceStatus.Late)
            {
                lateCount++;
            }
            else
            {
                leaveOrAbsentCount++;
            }
        }

        var attendanceBreakdown = new EmployeeCareAttendanceDto(
            attendanceRows30d.Count,
            onTimeCount,
            lateCount,
            leaveOrAbsentCount,
            totalWorkedMinutes30d);

        var activityCandidates = new List<(DateTimeOffset SortAt, EmployeeCareActivityDto Item)>();

        foreach (var att in attendanceRows30d.Take(6))
        {
            DateTimeOffset sortAt = att.ActualInUtc ??
                new DateTimeOffset(att.WorkDate.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(7));
            string metricText = "-";
            if (att.LateMinutes > 0)
            {
                metricText = $"สาย {att.LateMinutes} นาที";
            }
            else if (att.WorkedMinutes > 0)
            {
                int hours = att.WorkedMinutes / 60;
                int mins = att.WorkedMinutes % 60;
                metricText = $"{hours} ชม. {mins} นาที";
            }

            activityCandidates.Add((
                sortAt,
                new EmployeeCareActivityDto(
                    ResolveAttendanceTitle(att.AttendanceStatus),
                    att.WorkDate.ToString("yyyy-MM-dd"),
                    metricText,
                    att.AttendanceStatus,
                    ResolveAttendanceTone(att.AttendanceStatus))));
        }

        var recentApprovals = await _dbContext.ApprovalRequests
            .AsNoTracking()
            .Where(r => r.RequesterEmployeeId == selectedRow.Id)
            .OrderByDescending(r => r.SubmittedAt)
            .Take(6)
            .Select(r => new
            {
                r.RequestType,
                r.CurrentStepOrder,
                r.Status,
                r.SubmittedAt
            })
            .ToListAsync(cancellationToken);

        foreach (var req in recentApprovals)
        {
            activityCandidates.Add((
                req.SubmittedAt,
                new EmployeeCareActivityDto(
                    $"คำขอ {req.RequestType}",
                    req.SubmittedAt.ToOffset(TimeSpan.FromHours(7)).ToString("yyyy-MM-dd"),
                    $"ขั้นตอนที่ {req.CurrentStepOrder}",
                    req.Status,
                    ResolveApprovalTone(req.Status))));
        }

        List<EmployeeCareActivityDto> recentActivities = activityCandidates
            .OrderByDescending(x => x.SortAt)
            .Take(6)
            .Select(x => x.Item)
            .ToList();

        List<EmployeeCareLeaveBalanceDto> leaveBalances = await (
            from b in _dbContext.EmployeeLeaveBalances.AsNoTracking()
            join lt in _dbContext.LeaveTypes.AsNoTracking() on b.LeaveTypeId equals lt.Id
            where b.EmployeeId == selectedRow.Id && b.QuotaYear == today.Year
            orderby lt.Name
            select new EmployeeCareLeaveBalanceDto(
                lt.Name,
                b.EntitledDays,
                b.UsedDays,
                b.CarriedOverDays + b.EntitledDays - b.UsedDays - b.PendingDays))
            .ToListAsync(cancellationToken);

        if (leaveBalances.Count == 0)
        {
            int? latestQuotaYear = await _dbContext.EmployeeLeaveBalances
                .AsNoTracking()
                .Where(b => b.EmployeeId == selectedRow.Id)
                .OrderByDescending(b => b.QuotaYear)
                .Select(b => (int?)b.QuotaYear)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestQuotaYear.HasValue)
            {
                leaveBalances = await (
                    from b in _dbContext.EmployeeLeaveBalances.AsNoTracking()
                    join lt in _dbContext.LeaveTypes.AsNoTracking() on b.LeaveTypeId equals lt.Id
                    where b.EmployeeId == selectedRow.Id && b.QuotaYear == latestQuotaYear.Value
                    orderby lt.Name
                    select new EmployeeCareLeaveBalanceDto(
                        lt.Name,
                        b.EntitledDays,
                        b.UsedDays,
                        b.CarriedOverDays + b.EntitledDays - b.UsedDays - b.PendingDays))
                    .ToListAsync(cancellationToken);
            }
        }

        var recentPayslips = await (
            from p in _dbContext.Payslips.AsNoTracking()
            join period in _dbContext.PayrollPeriods.AsNoTracking() on p.PayrollPeriodId equals period.Id
            where p.EmployeeId == selectedRow.Id
            orderby period.PeriodEnd descending
            select new
            {
                period.PeriodCode,
                period.PayDate,
                period.PeriodEnd,
                p.GrossIncome,
                p.NetPay
            })
            .Take(12)
            .ToListAsync(cancellationToken);

        List<EmployeeCareSalaryPointDto> salaryHistory = recentPayslips
            .OrderBy(x => x.PeriodEnd)
            .Select(x => new EmployeeCareSalaryPointDto(
                x.PeriodCode,
                x.PayDate,
                x.GrossIncome,
                x.NetPay))
            .ToList();

        return new EmployeeCareDashboardDto(
            selectorItems,
            selectedEmployee,
            attendanceBreakdown,
            recentActivities,
            leaveBalances,
            salaryHistory);
    }

    private static string ResolveAttendanceTitle(string attendanceStatus)
    {
        return attendanceStatus switch
        {
            AttendanceStatus.Absent => "ขาดงาน",
            AttendanceStatus.OnLeave => "ลางาน",
            AttendanceStatus.MissingPunch => "ลงเวลาไม่ครบ",
            _ => "ลงเวลาทำงาน"
        };
    }

    private static string ResolveAttendanceTone(string attendanceStatus)
    {
        return attendanceStatus switch
        {
            AttendanceStatus.Present => "success",
            AttendanceStatus.Late or AttendanceStatus.EarlyOut or AttendanceStatus.MissingPunch => "warning",
            AttendanceStatus.Absent => "danger",
            AttendanceStatus.OnLeave => "info",
            _ => "neutral"
        };
    }

    private static string ResolveApprovalTone(string approvalStatus)
    {
        return approvalStatus switch
        {
            ApprovalStatus.Approved => "success",
            ApprovalStatus.Pending => "warning",
            ApprovalStatus.Rejected => "danger",
            _ => "neutral"
        };
    }

    private async Task<DateOnly> ResolveBranchTodayAsync(Guid? branchId, CancellationToken cancellationToken)
    {
        string timeZoneId = "Asia/Bangkok";
        if (branchId.HasValue)
        {
            string? branchTz = await _dbContext.Branches
                .AsNoTracking()
                .Where(b => b.Id == branchId.Value)
                .Select(b => b.Timezone)
                .FirstOrDefaultAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(branchTz))
            {
                timeZoneId = branchTz;
            }
        }

        try
        {
            TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            DateTime localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
            return DateOnly.FromDateTime(localNow);
        }
        catch (TimeZoneNotFoundException)
        {
            return DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
        }
    }
}
