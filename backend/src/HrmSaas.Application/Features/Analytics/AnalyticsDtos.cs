namespace HrmSaas.Application.Features.Analytics;

public sealed record DepartmentAnalyticsDto(
    Guid DepartmentId,
    string DepartmentName,
    int Headcount,
    decimal AverageGoalAchievementPercent);

public sealed record ExecutiveAnalyticsSummaryDto(
    int TotalActiveHeadcount,
    int ProbationHeadcount,
    int OpenJobPostingsCount,
    int ActiveCandidatesCount,
    int PendingOnboardingTasksCount,
    decimal LatestPayrollGrossTotal,
    decimal LatestPayrollNetTotal,
    decimal PendingExpensesTotal,
    decimal ReimbursedExpensesTotal,
    decimal AverageGoalAchievementPercent,
    int CompletedCoursesCount,
    int TotalEnrollmentsCount,
    int TotalAssetsCount,
    int AssignedAssetsCount,
    int TotalRecognitionsCount,
    IReadOnlyList<DepartmentAnalyticsDto> DepartmentMetrics);
