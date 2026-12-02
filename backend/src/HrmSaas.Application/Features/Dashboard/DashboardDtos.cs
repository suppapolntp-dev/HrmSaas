namespace HrmSaas.Application.Features.Dashboard;

public sealed record MyDashboardRequestItemDto(
    Guid Id,
    string RequestType,
    int CurrentStepOrder,
    string Status,
    string PayloadSummary,
    DateTimeOffset SubmittedAt);

public sealed record LatestPayslipSnapshotDto(
    Guid PayslipId,
    Guid PayrollPeriodId,
    string PeriodCode,
    DateOnly PayDate,
    decimal GrossIncome,
    decimal TotalDeductions,
    decimal NetPay,
    bool IsLocked);

public sealed record MyDashboardSummaryDto(
    DateOnly? RecentMissingPunchDate,
    IReadOnlyList<MyDashboardRequestItemDto> RecentRequests,
    LatestPayslipSnapshotDto? LatestPayslip);

public sealed record TeamExceptionItemDto(
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string AttendanceStatus,
    int LateMinutes,
    DateTimeOffset? ActualInUtc);

public sealed record WhoIsOutItemDto(
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string DepartmentName);

public sealed record TeamPulseDto(
    DateOnly WorkDate,
    int TotalScheduledCount,
    int PresentCount,
    int LateCount,
    int MissingPunchCount,
    int AbsentCount,
    int OnLeaveCount,
    IReadOnlyList<TeamExceptionItemDto> Exceptions,
    IReadOnlyList<WhoIsOutItemDto> WhoIsOut);

public sealed record DepartmentHeadcountDto(
    Guid DepartmentId,
    string DepartmentName,
    int ActiveCount,
    int ProbationCount);

public sealed record LifecycleAlertDto(
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string AlertType,
    DateOnly DueDate,
    int DaysRemaining);

public sealed record PlannedAbsenceItemDto(
    Guid RequestId,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string DepartmentName,
    string PayloadSummary,
    string Status,
    DateTimeOffset SubmittedAt);

public sealed record OnboardingEmployeeItemDto(
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string DepartmentName,
    DateOnly HireDate,
    DateOnly? ProbationEndDate,
    int DaysSinceHire,
    string EmploymentStatus);

public sealed record DailyAttendanceTrendPointDto(
    DateOnly WorkDate,
    int PresentCount,
    int LateCount,
    int IssueOrLeaveCount,
    int TotalCount);

public sealed record EmploymentTypeCountDto(
    string EmploymentType,
    int Count);

public sealed record HrOverviewDto(
    int ActiveCount,
    int ProbationCount,
    int NewHiresThisMonthCount,
    IReadOnlyList<DepartmentHeadcountDto> DepartmentBreakdown,
    IReadOnlyList<LifecycleAlertDto> LifecycleAlerts,
    IReadOnlyList<PlannedAbsenceItemDto> PlannedAbsences,
    IReadOnlyList<OnboardingEmployeeItemDto> OnboardingEmployees,
    IReadOnlyList<DailyAttendanceTrendPointDto> DailyAttendanceTrend,
    IReadOnlyList<EmploymentTypeCountDto> EmploymentTypeBreakdown);

public sealed record PayrollReadinessDto(
    Guid? PeriodId,
    string? PeriodCode,
    DateOnly? PeriodStart,
    DateOnly? PeriodEnd,
    DateOnly? AttendanceCutoffDate,
    DateOnly? PayDate,
    string? Status,
    int? DaysUntilCutoff,
    int PendingApprovalsCount,
    int MissingPunchCount,
    decimal? TotalGrossEstimate,
    decimal? TotalNetEstimate);

public sealed record EmployeeCareSelectorItemDto(
    Guid Id,
    string EmployeeCode,
    string FullName,
    string PositionName,
    string DepartmentName,
    string EmploymentStatus);

public sealed record EmployeeCareProfileDto(
    Guid Id,
    string EmployeeCode,
    string FullName,
    string? Email,
    string PositionName,
    string DepartmentName,
    string BranchName,
    string EmploymentStatus,
    DateOnly HireDate,
    DateOnly? ProbationEndDate,
    int DaysInCompany);

public sealed record EmployeeCareAttendanceDto(
    int TotalDays30d,
    int OnTimeCount,
    int LateCount,
    int LeaveOrAbsentCount,
    int TotalWorkedMinutes30d);

public sealed record EmployeeCareActivityDto(
    string Title,
    string DateText,
    string MetricText,
    string Status,
    string ToneHint);

public sealed record EmployeeCareLeaveBalanceDto(
    string LeaveTypeName,
    decimal EntitledDays,
    decimal UsedDays,
    decimal RemainingDays);

public sealed record EmployeeCareSalaryPointDto(
    string PeriodCode,
    DateOnly PayDate,
    decimal GrossIncome,
    decimal NetPay);

public sealed record EmployeeCareDashboardDto(
    IReadOnlyList<EmployeeCareSelectorItemDto> Employees,
    EmployeeCareProfileDto? SelectedEmployee,
    EmployeeCareAttendanceDto AttendanceBreakdown,
    IReadOnlyList<EmployeeCareActivityDto> RecentActivities,
    IReadOnlyList<EmployeeCareLeaveBalanceDto> LeaveBalances,
    IReadOnlyList<EmployeeCareSalaryPointDto> SalaryHistory);
