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

export interface Feedback360ResponseDto {
  id: string;
  strengths: string;
  areasForImprovement: string;
  collaborationRating: number;
  executionRating: number;
  leadershipRating: number;
  submittedAtUtc: string;
}

export interface Feedback360RequestDto {
  id: string;
  cycleId: string;
  cycleName: string;
  subjectEmployeeId: string;
  subjectName: string;
  reviewerEmployeeId: string;
  reviewerName: string;
  relationship: string;
  dueDate: string;
  status: string;
  response: Feedback360ResponseDto | null;
}

export interface CreateFeedback360Request {
  cycleId: string;
  subjectEmployeeId: string;
  reviewerEmployeeId: string;
  relationship: string;
  dueDate: string;
}

export interface SubmitFeedback360ResponseRequest {
  strengths: string;
  areasForImprovement: string;
  collaborationRating: number;
  executionRating: number;
  leadershipRating: number;
}

export interface MeritBonusMatrixDto {
  id: string;
  cycleId: string;
  cycleName: string;
  ratingGrade: string;
  minScore: number;
  maxScore: number;
  meritIncreasePercent: number;
  bonusMultiplierPercent: number;
  notes: string | null;
}

export interface CreateMeritBonusMatrixRequest {
  cycleId: string;
  ratingGrade: string;
  minScore: number;
  maxScore: number;
  meritIncreasePercent: number;
  bonusMultiplierPercent: number;
  notes: string | null;
}

export interface PerformanceImprovementPlanDto {
  id: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  managerEmployeeId: string;
  managerName: string;
  cycleId: string | null;
  startDate: string;
  endDate: string;
  focusAreas: string;
  successCriteria: string;
  status: string;
  outcomeNotes: string | null;
}

export interface CreatePipRequest {
  employeeId: string;
  managerEmployeeId: string;
  cycleId: string | null;
  startDate: string;
  endDate: string;
  focusAreas: string;
  successCriteria: string;
}

export interface CompletePipRequest {
  isSuccess: boolean;
  outcomeNotes: string | null;
}
