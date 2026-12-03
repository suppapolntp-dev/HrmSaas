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
