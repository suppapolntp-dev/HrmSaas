export interface PerformanceCycleDto {
  id: string;
  code: string;
  name: string;
  periodStart: string;
  periodEnd: string;
  selfReviewDueDate: string;
  managerReviewDueDate: string;
  status: string;
}

export interface CreatePerformanceCycleRequest {
  code: string;
  name: string;
  periodStart: string;
  periodEnd: string;
  selfReviewDueDate: string;
  managerReviewDueDate: string;
}

export interface ChangeCycleStatusRequest {
  status: string;
}

export interface EmployeeGoalDto {
  id: string;
  cycleId: string;
  cycleName: string;
  employeeId: string;
  employeeName: string;
  frameworkType: string;
  title: string;
  metricUnit: string;
  targetValue: number;
  currentValue: number;
  achievementPercent: number;
  weightPercent: number;
  status: string;
  dueDate: string;
}

export interface CreateEmployeeGoalRequest {
  cycleId: string;
  employeeId: string | null;
  frameworkType: string;
  title: string;
  metricUnit: string;
  targetValue: number;
  currentValue: number;
  weightPercent: number;
  dueDate: string;
}

export interface UpdateGoalProgressRequest {
  currentValue: number;
  status: string;
}

export interface PerformanceReviewDto {
  id: string;
  cycleId: string;
  cycleName: string;
  employeeId: string;
  employeeName: string;
  reviewerEmployeeId: string;
  reviewerName: string;
  reviewType: string;
  overallScore: number | null;
  strengths: string | null;
  improvements: string | null;
  status: string;
  submittedAt: string | null;
  acknowledgedAt: string | null;
}

export interface CreatePerformanceReviewRequest {
  cycleId: string;
  employeeId: string;
  reviewerEmployeeId: string;
  reviewType: string;
}

export interface SubmitPerformanceReviewRequest {
  overallScore: number;
  strengths: string | null;
  improvements: string | null;
}
