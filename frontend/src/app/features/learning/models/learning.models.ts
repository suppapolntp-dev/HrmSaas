export interface SkillDefinitionDto {
  id: string;
  code: string;
  name: string;
  category: string;
  description: string | null;
  isActive: boolean;
}

export interface CreateSkillDefinitionRequest {
  code: string;
  name: string;
  category: string;
  description: string | null;
  isActive: boolean;
}

export interface EmployeeSkillDto {
  id: string;
  employeeId: string;
  employeeName: string;
  skillDefinitionId: string;
  skillCode: string;
  skillName: string;
  category: string;
  proficiencyLevel: number;
  targetLevel: number;
  verifiedByEmployeeId: string | null;
  verifiedAt: string | null;
  notes: string | null;
}

export interface UpsertEmployeeSkillRequest {
  employeeId: string;
  skillDefinitionId: string;
  proficiencyLevel: number;
  targetLevel: number;
  notes: string | null;
}

export interface LearningCourseDto {
  id: string;
  code: string;
  title: string;
  category: string;
  skillDefinitionId: string | null;
  durationMinutes: number;
  isMandatory: boolean;
  contentUrl: string | null;
  passingScore: number;
  status: string;
}

export interface CreateLearningCourseRequest {
  code: string;
  title: string;
  category: string;
  skillDefinitionId: string | null;
  durationMinutes: number;
  isMandatory: boolean;
  contentUrl: string | null;
  passingScore: number;
  publishImmediately: boolean;
}

export interface CourseEnrollmentDto {
  id: string;
  courseId: string;
  courseCode: string;
  courseTitle: string;
  employeeId: string;
  employeeName: string;
  progressPercent: number;
  assessmentScore: number | null;
  status: string;
  enrolledAt: string;
  completedAt: string | null;
}

export interface EnrollCourseRequest {
  courseId: string;
}

export interface UpdateEnrollmentProgressRequest {
  progressPercent: number;
  assessmentScore: number | null;
}
