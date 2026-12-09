export interface JobPostingDto {
  id: string;
  code: string;
  title: string;
  departmentId: string;
  departmentName: string;
  positionId: string;
  positionTitle: string;
  branchId: string;
  branchName: string;
  employmentType: string;
  headcount: number;
  minSalary: number | null;
  maxSalary: number | null;
  description: string;
  status: string;
  publishedAt: string | null;
  closingDate: string | null;
}

export interface CreateJobPostingRequest {
  code: string;
  title: string;
  departmentId: string;
  positionId: string;
  branchId: string;
  employmentType: string;
  headcount: number;
  minSalary: number | null;
  maxSalary: number | null;
  description: string;
  closingDate: string | null;
}

export interface JobApplicationDto {
  id: string;
  jobPostingId: string;
  jobPostingTitle: string;
  candidateFullName: string;
  email: string;
  phone: string;
  resumeUrl: string | null;
  expectedSalary: number | null;
  stage: string;
  interviewAt: string | null;
  interviewerEmployeeId: string | null;
  evaluationScore: number | null;
  evaluationNotes: string | null;
  appliedAt: string;
  hiredEmployeeId: string | null;
}

export interface CreateJobApplicationRequest {
  jobPostingId: string;
  candidateFullName: string;
  email: string;
  phone: string;
  resumeUrl: string | null;
  expectedSalary: number | null;
}

export interface UpdateApplicationStageRequest {
  stage: string;
  interviewAt: string | null;
  interviewerEmployeeId: string | null;
  evaluationScore: number | null;
  evaluationNotes: string | null;
  hiredEmployeeId: string | null;
}

export interface OnboardingTaskDto {
  id: string;
  employeeId: string;
  employeeName: string;
  assigneeEmployeeId: string | null;
  title: string;
  category: string;
  dueDate: string;
  status: string;
  completedAt: string | null;
  notes: string | null;
}

export interface CreateOnboardingTaskRequest {
  employeeId: string;
  assigneeEmployeeId: string | null;
  title: string;
  category: string;
  dueDate: string;
  notes: string | null;
}

export interface UpdateOnboardingTaskStatusRequest {
  status: string;
  notes: string | null;
}

export interface HeadcountRequisitionDto {
  id: string;
  requisitionNumber: string;
  departmentId: string;
  departmentName: string;
  positionId: string;
  positionTitle: string;
  requestedByEmployeeId: string;
  requestedByName: string;
  headcountCount: number;
  employmentType: string;
  justification: string;
  targetStartDate: string;
  status: string;
  approvedAt: string | null;
  rejectionReason: string | null;
}

export interface CreateHeadcountRequisitionRequest {
  departmentId: string;
  positionId: string;
  headcountCount: number;
  employmentType: string;
  justification: string;
  targetStartDate: string;
  submitImmediately: boolean;
}

export interface DecideHeadcountRequisitionRequest {
  approve: boolean;
  rejectionReason: string | null;
}

export interface InterviewScorecardDto {
  id: string;
  interviewScheduleId: string;
  interviewerEmployeeId: string;
  interviewerName: string;
  technicalScore: number;
  communicationScore: number;
  cultureFitScore: number;
  overallRecommendation: string;
  comments: string;
  submittedAtUtc: string;
}

export interface InterviewScheduleDto {
  id: string;
  jobApplicationId: string;
  candidateName: string;
  candidateEmail: string;
  roundNumber: number;
  interviewType: string;
  scheduledAtUtc: string;
  durationMinutes: number;
  locationOrLink: string;
  interviewerEmployeeIds: string[];
  status: string;
  notes: string | null;
  scorecards: InterviewScorecardDto[];
}

export interface CreateInterviewScheduleRequest {
  jobApplicationId: string;
  roundNumber: number;
  interviewType: string;
  scheduledAtUtc: string;
  durationMinutes: number;
  locationOrLink: string;
  interviewerEmployeeIds: string[];
  notes: string | null;
}

export interface SubmitInterviewScorecardRequest {
  technicalScore: number;
  communicationScore: number;
  cultureFitScore: number;
  overallRecommendation: string;
  comments: string;
}

export interface JobOfferDto {
  id: string;
  jobApplicationId: string;
  candidateName: string;
  offerNumber: string;
  positionId: string;
  positionTitle: string;
  offeredBaseSalary: number;
  currency: string;
  proposedStartDate: string;
  expiresAtDate: string;
  preboardingToken: string;
  status: string;
  sentAtUtc: string | null;
  respondedAtUtc: string | null;
  candidateNotes: string | null;
}

export interface CreateJobOfferRequest {
  jobApplicationId: string;
  positionId: string;
  offeredBaseSalary: number;
  currency: string;
  proposedStartDate: string;
  expiresAtDate: string;
}

export interface RespondJobOfferRequest {
  accept: boolean;
  candidateNotes: string | null;
}
