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
