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

public sealed record DepartmentTurnoverDto(
    Guid DepartmentId,
    string DepartmentName,
    int ActiveHeadcount,
    int HiresCount,
    int SeparationsCount,
    decimal TurnoverRatePercent);

public sealed record TenureBandDto(
    string BandLabel,
    int EmployeeCount,
    decimal Percentage);

public sealed record TurnoverAnalyticsDto(
    int TotalActiveHeadcount,
    int TotalHiresLast12Months,
    int TotalResignationsLast12Months,
    decimal TurnoverRatePercent,
    IReadOnlyList<DepartmentTurnoverDto> ByDepartment,
    IReadOnlyList<TenureBandDto> ByTenureBand);

public sealed record MonthlyAttendanceTrendDto(
    string MonthLabel,
    int TotalRecords,
    int LateCount,
    int EarlyOutCount,
    int AbsentCount,
    int MissingPunchCount,
    decimal OtHours);

public sealed record AbsenteeismAnalyticsDto(
    int TotalAttendanceRecords,
    int LateCount,
    int EarlyOutCount,
    int AbsentCount,
    int MissingPunchCount,
    decimal TotalOtHours,
    decimal AbsenteeismRatePercent,
    IReadOnlyList<MonthlyAttendanceTrendDto> MonthlyTrends);

public sealed record DepartmentPayrollForecastDto(
    Guid DepartmentId,
    string DepartmentName,
    int ActiveHeadcount,
    decimal MonthlyBasePayroll,
    decimal AnnualHeadcountBudget,
    decimal MonthlyBudgetShare);

public sealed record PayrollForecastDto(
    int ActiveContractsCount,
    decimal ProjectedMonthlyBasePayroll,
    decimal LatestActualGrossPayroll,
    decimal EstimatedMonthlyWelfareCost,
    decimal EstimatedMonthlyContractorCost,
    decimal TotalProjectedMonthlyCost,
    decimal AnnualApprovedPayrollBudget,
    decimal BudgetVarianceMonthly,
    IReadOnlyList<DepartmentPayrollForecastDto> DepartmentForecasts);
