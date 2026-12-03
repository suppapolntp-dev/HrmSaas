using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Assets;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Expenses;
using HrmSaas.Domain.Learning;
using HrmSaas.Domain.Payroll;
using HrmSaas.Domain.Performance;
using HrmSaas.Domain.Recruitment;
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
}
