export interface DepartmentAnalyticsDto {
  departmentId: string;
  departmentName: string;
  headcount: number;
  averageGoalAchievementPercent: number;
}

export interface ExecutiveAnalyticsSummaryDto {
  totalActiveHeadcount: number;
  probationHeadcount: number;
  openJobPostingsCount: number;
  activeCandidatesCount: number;
  pendingOnboardingTasksCount: number;
  latestPayrollGrossTotal: number;
  latestPayrollNetTotal: number;
  pendingExpensesTotal: number;
  reimbursedExpensesTotal: number;
  averageGoalAchievementPercent: number;
  completedCoursesCount: number;
  totalEnrollmentsCount: number;
  totalAssetsCount: number;
  assignedAssetsCount: number;
  totalRecognitionsCount: number;
  departmentMetrics: DepartmentAnalyticsDto[];
}

export interface DepartmentTurnoverDto {
  departmentId: string;
  departmentName: string;
  activeHeadcount: number;
  hiresCount: number;
  separationsCount: number;
  turnoverRatePercent: number;
}

export interface TenureBandDto {
  bandLabel: string;
  employeeCount: number;
  percentage: number;
}

export interface TurnoverAnalyticsDto {
  totalActiveHeadcount: number;
  totalHiresLast12Months: number;
  totalResignationsLast12Months: number;
  turnoverRatePercent: number;
  byDepartment: DepartmentTurnoverDto[];
  byTenureBand: TenureBandDto[];
}

export interface MonthlyAttendanceTrendDto {
  monthLabel: string;
  totalRecords: number;
  lateCount: number;
  earlyOutCount: number;
  absentCount: number;
  missingPunchCount: number;
  otHours: number;
}

export interface AbsenteeismAnalyticsDto {
  totalAttendanceRecords: number;
  lateCount: number;
  earlyOutCount: number;
  absentCount: number;
  missingPunchCount: number;
  totalOtHours: number;
  absenteeismRatePercent: number;
  monthlyTrends: MonthlyAttendanceTrendDto[];
}

export interface DepartmentPayrollForecastDto {
  departmentId: string;
  departmentName: string;
  activeHeadcount: number;
  monthlyBasePayroll: number;
  annualHeadcountBudget: number;
  monthlyBudgetShare: number;
}

export interface PayrollForecastDto {
  activeContractsCount: number;
  projectedMonthlyBasePayroll: number;
  latestActualGrossPayroll: number;
  estimatedMonthlyWelfareCost: number;
  estimatedMonthlyContractorCost: number;
  totalProjectedMonthlyCost: number;
  annualApprovedPayrollBudget: number;
  budgetVarianceMonthly: number;
  departmentForecasts: DepartmentPayrollForecastDto[];
}
