using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Assets;
using HrmSaas.Domain.Attendance;
using HrmSaas.Domain.Compensation;
using HrmSaas.Domain.Contingent;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Expenses;
using HrmSaas.Domain.Learning;
using HrmSaas.Domain.Offboarding;
using HrmSaas.Domain.Payroll;
using HrmSaas.Domain.Performance;
using HrmSaas.Domain.Recruitment;
using HrmSaas.Domain.Workforce;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Analytics;

public sealed class AnalyticsService
{
    private readonly IAppDbContext _dbContext;

    public AnalyticsService(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ExecutiveAnalyticsSummaryDto> GetExecutiveSummaryAsync(CancellationToken cancellationToken = default)
    {
        var employees = await _dbContext.Employees
            .AsNoTracking()
            .Where(e => e.EmploymentStatus == EmploymentStatus.Active || e.EmploymentStatus == EmploymentStatus.Probation)
            .Select(e => new { e.Id, e.DepartmentId, e.EmploymentStatus })
            .ToListAsync(cancellationToken);

        int activeCount = 0;
        int probationCount = 0;
        var employeeDeptMap = new Dictionary<Guid, Guid>();
        var deptHeadcount = new Dictionary<Guid, int>();

        foreach (var emp in employees)
        {
            employeeDeptMap[emp.Id] = emp.DepartmentId;
            if (emp.EmploymentStatus == EmploymentStatus.Probation)
            {
                probationCount++;
            }
            else
            {
                activeCount++;
            }

            if (deptHeadcount.TryGetValue(emp.DepartmentId, out int count))
            {
                deptHeadcount[emp.DepartmentId] = count + 1;
            }
            else
            {
                deptHeadcount[emp.DepartmentId] = 1;
            }
        }

        int openPostingsCount = await _dbContext.JobPostings
            .AsNoTracking()
            .CountAsync(p => p.Status == JobPostingStatus.Open, cancellationToken);

        int activeCandidatesCount = await _dbContext.JobApplications
            .AsNoTracking()
            .CountAsync(a => a.Stage != ApplicationStage.Hired && a.Stage != ApplicationStage.Rejected, cancellationToken);

        int pendingOnboardingCount = await _dbContext.OnboardingTasks
            .AsNoTracking()
            .CountAsync(t => t.Status != OnboardingTaskStatus.Completed, cancellationToken);

        PayrollPeriod? latestPeriod = await _dbContext.PayrollPeriods
            .AsNoTracking()
            .OrderByDescending(p => p.PeriodEnd)
            .FirstOrDefaultAsync(cancellationToken);

        decimal latestGross = 0m;
        decimal latestNet = 0m;
        if (latestPeriod is not null)
        {
            var payslips = await _dbContext.Payslips
                .AsNoTracking()
                .Where(p => p.PayrollPeriodId == latestPeriod.Id)
                .Select(p => new { p.GrossIncome, p.NetPay })
                .ToListAsync(cancellationToken);

            foreach (var p in payslips)
            {
                latestGross += p.GrossIncome;
                latestNet += p.NetPay;
            }
        }

        var expenseRows = await _dbContext.ExpenseClaims
            .AsNoTracking()
            .Select(c => new { c.Status, c.Amount })
            .ToListAsync(cancellationToken);

        decimal pendingExpenses = 0m;
        decimal reimbursedExpenses = 0m;
        foreach (var exp in expenseRows)
        {
            if (exp.Status == ExpenseClaimStatus.Pending || exp.Status == ExpenseClaimStatus.Approved)
            {
                pendingExpenses += exp.Amount;
            }
            else if (exp.Status == ExpenseClaimStatus.Reimbursed)
            {
                reimbursedExpenses += exp.Amount;
            }
        }

        List<EmployeeGoal> goals = await _dbContext.EmployeeGoals
            .AsNoTracking()
            .Where(g => g.Status != GoalStatus.Cancelled)
            .ToListAsync(cancellationToken);

        decimal totalGoalAchievement = 0m;
        var deptGoalSum = new Dictionary<Guid, decimal>();
        var deptGoalCount = new Dictionary<Guid, int>();

        foreach (EmployeeGoal goal in goals)
        {
            decimal achievement = goal.AchievementPercent;
            totalGoalAchievement += achievement;

            if (employeeDeptMap.TryGetValue(goal.EmployeeId, out Guid deptId))
            {
                deptGoalSum[deptId] = deptGoalSum.GetValueOrDefault(deptId, 0m) + achievement;
                deptGoalCount[deptId] = deptGoalCount.GetValueOrDefault(deptId, 0) + 1;
            }
        }

        decimal avgGoalAchievement = goals.Count == 0
            ? 0m
            : Math.Round(totalGoalAchievement / goals.Count, 2);

        int totalEnrollments = await _dbContext.CourseEnrollments
            .AsNoTracking()
            .CountAsync(cancellationToken);

        int completedCourses = await _dbContext.CourseEnrollments
            .AsNoTracking()
            .CountAsync(e => e.Status == EnrollmentStatus.Completed, cancellationToken);

        int totalAssets = await _dbContext.CompanyAssets
            .AsNoTracking()
            .CountAsync(cancellationToken);

        int assignedAssets = await _dbContext.CompanyAssets
            .AsNoTracking()
            .CountAsync(a => a.Status == AssetStatus.Assigned, cancellationToken);

        int totalRecognitions = await _dbContext.EmployeeRecognitions
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var departments = await _dbContext.Departments
            .AsNoTracking()
            .Select(d => new { d.Id, d.Name })
            .ToListAsync(cancellationToken);

        var deptMetrics = new List<DepartmentAnalyticsDto>(departments.Count);
        foreach (var dept in departments)
        {
            int hc = deptHeadcount.GetValueOrDefault(dept.Id, 0);
            int gCount = deptGoalCount.GetValueOrDefault(dept.Id, 0);
            decimal avgDeptGoal = gCount == 0
                ? 0m
                : Math.Round(deptGoalSum.GetValueOrDefault(dept.Id, 0m) / gCount, 2);

            deptMetrics.Add(new DepartmentAnalyticsDto(
                dept.Id,
                dept.Name,
                hc,
                avgDeptGoal));
        }

        return new ExecutiveAnalyticsSummaryDto(
            activeCount,
            probationCount,
            openPostingsCount,
            activeCandidatesCount,
            pendingOnboardingCount,
            latestGross,
            latestNet,
            pendingExpenses,
            reimbursedExpenses,
            avgGoalAchievement,
            completedCourses,
            totalEnrollments,
            totalAssets,
            assignedAssets,
            totalRecognitions,
            deptMetrics.OrderByDescending(d => d.Headcount).ToList());
    }

    public async Task<TurnoverAnalyticsDto> GetTurnoverAnalyticsAsync(CancellationToken cancellationToken = default)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly oneYearAgo = today.AddYears(-1);

        var employees = await _dbContext.Employees
            .AsNoTracking()
            .Select(e => new { e.Id, e.DepartmentId, e.HireDate, e.EmploymentStatus })
            .ToListAsync(cancellationToken);

        var offboardings = await _dbContext.OffboardingCases
            .AsNoTracking()
            .Where(o => o.Status != OffboardingCaseStatus.Cancelled && o.EffectiveDate >= oneYearAgo)
            .Select(o => new { o.EmployeeId, o.EffectiveDate })
            .ToListAsync(cancellationToken);

        var departments = await _dbContext.Departments
            .AsNoTracking()
            .Select(d => new { d.Id, d.Name })
            .ToListAsync(cancellationToken);

        var employeeDeptMap = new Dictionary<Guid, Guid>();
        var deptActiveCount = new Dictionary<Guid, int>();
        var deptHiresCount = new Dictionary<Guid, int>();
        var deptSeparationsCount = new Dictionary<Guid, int>();

        int totalActive = 0;
        int totalHires = 0;

        int under1Year = 0;
        int oneToThreeYears = 0;
        int threeToFiveYears = 0;
        int fivePlusYears = 0;

        foreach (var emp in employees)
        {
            employeeDeptMap[emp.Id] = emp.DepartmentId;

            if (emp.HireDate >= oneYearAgo)
            {
                totalHires++;
                deptHiresCount[emp.DepartmentId] = deptHiresCount.GetValueOrDefault(emp.DepartmentId, 0) + 1;
            }

            if (emp.EmploymentStatus == EmploymentStatus.Active || emp.EmploymentStatus == EmploymentStatus.Probation)
            {
                totalActive++;
                deptActiveCount[emp.DepartmentId] = deptActiveCount.GetValueOrDefault(emp.DepartmentId, 0) + 1;

                int tenureDays = today.DayNumber - emp.HireDate.DayNumber;
                if (tenureDays < 365)
                {
                    under1Year++;
                }
                else if (tenureDays < 365 * 3)
                {
                    oneToThreeYears++;
                }
                else if (tenureDays < 365 * 5)
                {
                    threeToFiveYears++;
                }
                else
                {
                    fivePlusYears++;
                }
            }
        }

        int totalSeparations = 0;
        foreach (var ob in offboardings)
        {
            totalSeparations++;
            if (employeeDeptMap.TryGetValue(ob.EmployeeId, out Guid deptId))
            {
                deptSeparationsCount[deptId] = deptSeparationsCount.GetValueOrDefault(deptId, 0) + 1;
            }
        }

        decimal overallTurnoverRate = totalActive > 0
            ? Math.Round((decimal)totalSeparations * 100m / totalActive, 2)
            : 0m;

        var byDepartment = new List<DepartmentTurnoverDto>(departments.Count);
        foreach (var dept in departments)
        {
            int active = deptActiveCount.GetValueOrDefault(dept.Id, 0);
            int hires = deptHiresCount.GetValueOrDefault(dept.Id, 0);
            int separations = deptSeparationsCount.GetValueOrDefault(dept.Id, 0);
            decimal rate = active > 0
                ? Math.Round((decimal)separations * 100m / active, 2)
                : 0m;

            byDepartment.Add(new DepartmentTurnoverDto(
                dept.Id,
                dept.Name,
                active,
                hires,
                separations,
                rate));
        }

        var byTenureBand = new List<TenureBandDto>
        {
            CreateTenureBand("< 1 ปี", under1Year, totalActive),
            CreateTenureBand("1 - 3 ปี", oneToThreeYears, totalActive),
            CreateTenureBand("3 - 5 ปี", threeToFiveYears, totalActive),
            CreateTenureBand("5+ ปี", fivePlusYears, totalActive)
        };

        return new TurnoverAnalyticsDto(
            totalActive,
            totalHires,
            totalSeparations,
            overallTurnoverRate,
            byDepartment.OrderByDescending(d => d.ActiveHeadcount).ToList(),
            byTenureBand);
    }

    public async Task<AbsenteeismAnalyticsDto> GetAbsenteeismAnalyticsAsync(CancellationToken cancellationToken = default)
    {
        var summaries = await _dbContext.AttendanceDailySummaries
            .AsNoTracking()
            .Select(a => new
            {
                a.WorkDate,
                a.AttendanceStatus,
                a.LateMinutes,
                a.EarlyOutMinutes,
                a.OtMinutes
            })
            .ToListAsync(cancellationToken);

        int totalRecords = summaries.Count;
        int lateCount = 0;
        int earlyOutCount = 0;
        int absentCount = 0;
        int missingPunchCount = 0;
        int totalOtMinutes = 0;

        var monthlyBuckets = new Dictionary<string, (int Total, int Late, int EarlyOut, int Absent, int MissingPunch, int OtMinutes)>();

        foreach (var row in summaries)
        {
            bool isLate = row.AttendanceStatus == AttendanceStatus.Late || row.LateMinutes > 0;
            bool isEarlyOut = row.AttendanceStatus == AttendanceStatus.EarlyOut || row.EarlyOutMinutes > 0;
            bool isAbsent = row.AttendanceStatus == AttendanceStatus.Absent;
            bool isMissing = row.AttendanceStatus == AttendanceStatus.MissingPunch;

            if (isLate) lateCount++;
            if (isEarlyOut) earlyOutCount++;
            if (isAbsent) absentCount++;
            if (isMissing) missingPunchCount++;
            totalOtMinutes += row.OtMinutes;

            string monthKey = $"{row.WorkDate.Year:D4}-{row.WorkDate.Month:D2}";
            var current = monthlyBuckets.GetValueOrDefault(monthKey);
            monthlyBuckets[monthKey] = (
                current.Total + 1,
                current.Late + (isLate ? 1 : 0),
                current.EarlyOut + (isEarlyOut ? 1 : 0),
                current.Absent + (isAbsent ? 1 : 0),
                current.MissingPunch + (isMissing ? 1 : 0),
                current.OtMinutes + row.OtMinutes);
        }

        decimal totalOtHours = Math.Round((decimal)totalOtMinutes / 60m, 2);
        decimal absenteeismRate = totalRecords > 0
            ? Math.Round((decimal)(absentCount + missingPunchCount) * 100m / totalRecords, 2)
            : 0m;

        var trends = new List<MonthlyAttendanceTrendDto>(monthlyBuckets.Count);
        foreach (string key in monthlyBuckets.Keys.OrderBy(k => k))
        {
            var bucket = monthlyBuckets[key];
            trends.Add(new MonthlyAttendanceTrendDto(
                key,
                bucket.Total,
                bucket.Late,
                bucket.EarlyOut,
                bucket.Absent,
                bucket.MissingPunch,
                Math.Round((decimal)bucket.OtMinutes / 60m, 2)));
        }

        return new AbsenteeismAnalyticsDto(
            totalRecords,
            lateCount,
            earlyOutCount,
            absentCount,
            missingPunchCount,
            totalOtHours,
            absenteeismRate,
            trends);
    }

    public async Task<PayrollForecastDto> GetPayrollForecastAsync(CancellationToken cancellationToken = default)
    {
        var activeEmployees = await _dbContext.Employees
            .AsNoTracking()
            .Where(e => e.EmploymentStatus == EmploymentStatus.Active || e.EmploymentStatus == EmploymentStatus.Probation)
            .Select(e => new { e.Id, e.DepartmentId })
            .ToListAsync(cancellationToken);

        var empDeptMap = new Dictionary<Guid, Guid>();
        var deptHeadcount = new Dictionary<Guid, int>();
        foreach (var emp in activeEmployees)
        {
            empDeptMap[emp.Id] = emp.DepartmentId;
            deptHeadcount[emp.DepartmentId] = deptHeadcount.GetValueOrDefault(emp.DepartmentId, 0) + 1;
        }

        var activeContracts = await _dbContext.EmploymentContracts
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Select(c => new { c.EmployeeId, c.BaseSalary, c.PaymentCycle })
            .ToListAsync(cancellationToken);

        decimal projectedMonthlyBase = 0m;
        var deptBasePayroll = new Dictionary<Guid, decimal>();

        foreach (var contract in activeContracts)
        {
            decimal monthlySalary = contract.PaymentCycle == PaymentCycle.BiWeekly
                ? contract.BaseSalary * 2m
                : contract.BaseSalary;

            projectedMonthlyBase += monthlySalary;

            if (empDeptMap.TryGetValue(contract.EmployeeId, out Guid deptId))
            {
                deptBasePayroll[deptId] = deptBasePayroll.GetValueOrDefault(deptId, 0m) + monthlySalary;
            }
        }

        PayrollPeriod? latestPeriod = await _dbContext.PayrollPeriods
            .AsNoTracking()
            .OrderByDescending(p => p.PeriodEnd)
            .FirstOrDefaultAsync(cancellationToken);

        decimal latestActualGross = 0m;
        if (latestPeriod is not null)
        {
            latestActualGross = await _dbContext.Payslips
                .AsNoTracking()
                .Where(p => p.PayrollPeriodId == latestPeriod.Id)
                .SumAsync(p => (decimal?)p.GrossIncome, cancellationToken) ?? 0m;
        }

        DateOnly oneYearAgo = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-1);
        decimal annualWelfareTotal = await _dbContext.WelfareClaims
            .AsNoTracking()
            .Where(w => (w.Status == WelfareClaimStatus.Approved || w.Status == WelfareClaimStatus.Paid) && w.ClaimDate >= oneYearAgo)
            .SumAsync(w => (decimal?)w.Amount, cancellationToken) ?? 0m;
        decimal estimatedMonthlyWelfare = Math.Round(annualWelfareTotal / 12m, 2);

        var activeContractors = await _dbContext.ContractorContracts
            .AsNoTracking()
            .Where(c => c.Status == ContractorContractStatus.Active)
            .Select(c => new { c.BillingRate, c.RateUnit })
            .ToListAsync(cancellationToken);

        decimal estimatedMonthlyContractor = 0m;
        foreach (var cc in activeContractors)
        {
            decimal monthly = cc.RateUnit switch
            {
                ContractorRateUnit.Daily => cc.BillingRate * 22m,
                ContractorRateUnit.Hourly => cc.BillingRate * 160m,
                _ => cc.BillingRate
            };
            estimatedMonthlyContractor += monthly;
        }
        estimatedMonthlyContractor = Math.Round(estimatedMonthlyContractor, 2);

        int currentYear = DateTime.UtcNow.Year;
        var budgets = await _dbContext.HeadcountBudgets
            .AsNoTracking()
            .Where(b => b.FiscalYear == currentYear)
            .Select(b => new { b.DepartmentId, b.AnnualPayrollBudget })
            .ToListAsync(cancellationToken);

        if (budgets.Count == 0)
        {
            budgets = await _dbContext.HeadcountBudgets
                .AsNoTracking()
                .Select(b => new { b.DepartmentId, b.AnnualPayrollBudget })
                .ToListAsync(cancellationToken);
        }

        decimal annualApprovedBudget = 0m;
        var deptAnnualBudget = new Dictionary<Guid, decimal>();
        foreach (var b in budgets)
        {
            annualApprovedBudget += b.AnnualPayrollBudget;
            deptAnnualBudget[b.DepartmentId] = deptAnnualBudget.GetValueOrDefault(b.DepartmentId, 0m) + b.AnnualPayrollBudget;
        }

        decimal totalProjectedMonthly = projectedMonthlyBase + estimatedMonthlyWelfare + estimatedMonthlyContractor;
        decimal monthlyBudgetShareTotal = Math.Round(annualApprovedBudget / 12m, 2);
        decimal budgetVarianceMonthly = monthlyBudgetShareTotal - totalProjectedMonthly;

        var departments = await _dbContext.Departments
            .AsNoTracking()
            .Select(d => new { d.Id, d.Name })
            .ToListAsync(cancellationToken);

        var deptForecasts = new List<DepartmentPayrollForecastDto>(departments.Count);
        foreach (var dept in departments)
        {
            int hc = deptHeadcount.GetValueOrDefault(dept.Id, 0);
            decimal baseMonthly = Math.Round(deptBasePayroll.GetValueOrDefault(dept.Id, 0m), 2);
            decimal annualBudget = Math.Round(deptAnnualBudget.GetValueOrDefault(dept.Id, 0m), 2);
            decimal monthlyBudget = Math.Round(annualBudget / 12m, 2);

            deptForecasts.Add(new DepartmentPayrollForecastDto(
                dept.Id,
                dept.Name,
                hc,
                baseMonthly,
                annualBudget,
                monthlyBudget));
        }

        return new PayrollForecastDto(
            activeContracts.Count,
            Math.Round(projectedMonthlyBase, 2),
            Math.Round(latestActualGross, 2),
            estimatedMonthlyWelfare,
            estimatedMonthlyContractor,
            Math.Round(totalProjectedMonthly, 2),
            Math.Round(annualApprovedBudget, 2),
            Math.Round(budgetVarianceMonthly, 2),
            deptForecasts.OrderByDescending(d => d.MonthlyBasePayroll).ToList());
    }

    private static TenureBandDto CreateTenureBand(string label, int count, int totalActive)
    {
        decimal pct = totalActive > 0
            ? Math.Round((decimal)count * 100m / totalActive, 2)
            : 0m;
        return new TenureBandDto(label, count, pct);
    }
}
