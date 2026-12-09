import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CourseEnrollmentDto,
  CreateLearningCourseRequest,
  CreateSkillDefinitionRequest,
  CreateTrainingBudgetRequest,
  EmployeeSkillDto,
  EnrollCourseRequest,
  GenerateThaiSkillDevReportRequest,
  LearningCourseDto,
  SkillDefinitionDto,
  TrainingBudgetDto,
  TrainingComplianceReportDto,
  UpdateEnrollmentProgressRequest,
  UpsertEmployeeSkillRequest,
} from '../models/learning.models';

@Injectable({ providedIn: 'root' })
export class LearningService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getSkills(): Observable<SkillDefinitionDto[]> {
    return this.http.get<SkillDefinitionDto[]>(`${this.appConfig.apiBaseUrl}/learning/skills`);
  }

  createSkill(request: CreateSkillDefinitionRequest): Observable<SkillDefinitionDto> {
    return this.http.post<SkillDefinitionDto>(
      `${this.appConfig.apiBaseUrl}/learning/skills`,
      request,
    );
  }

  getEmployeeSkills(employeeId?: string): Observable<EmployeeSkillDto[]> {
    let params = new HttpParams();
    if (employeeId) {
      params = params.set('employeeId', employeeId);
    }
    return this.http.get<EmployeeSkillDto[]>(
      `${this.appConfig.apiBaseUrl}/learning/employee-skills`,
      { params },
    );
  }

  upsertEmployeeSkill(request: UpsertEmployeeSkillRequest): Observable<EmployeeSkillDto> {
    return this.http.put<EmployeeSkillDto>(
      `${this.appConfig.apiBaseUrl}/learning/employee-skills`,
      request,
    );
  }

  getCourses(includeDrafts = false): Observable<LearningCourseDto[]> {
    const params = new HttpParams().set('includeDrafts', String(includeDrafts));
    return this.http.get<LearningCourseDto[]>(`${this.appConfig.apiBaseUrl}/learning/courses`, {
      params,
    });
  }

  createCourse(request: CreateLearningCourseRequest): Observable<LearningCourseDto> {
    return this.http.post<LearningCourseDto>(
      `${this.appConfig.apiBaseUrl}/learning/courses`,
      request,
    );
  }

  getMyEnrollments(): Observable<CourseEnrollmentDto[]> {
    return this.http.get<CourseEnrollmentDto[]>(
      `${this.appConfig.apiBaseUrl}/learning/my-enrollments`,
    );
  }

  enroll(request: EnrollCourseRequest): Observable<CourseEnrollmentDto> {
    return this.http.post<CourseEnrollmentDto>(
      `${this.appConfig.apiBaseUrl}/learning/enroll`,
      request,
    );
  }

  updateProgress(
    id: string,
    request: UpdateEnrollmentProgressRequest,
  ): Observable<CourseEnrollmentDto> {
    return this.http.put<CourseEnrollmentDto>(
      `${this.appConfig.apiBaseUrl}/learning/enrollments/${id}/progress`,
      request,
    );
  }

  getBudgets(fiscalYear?: number): Observable<TrainingBudgetDto[]> {
    let params = new HttpParams();
    if (fiscalYear !== undefined) {
      params = params.set('fiscalYear', String(fiscalYear));
    }
    return this.http.get<TrainingBudgetDto[]>(`${this.appConfig.apiBaseUrl}/learning/budgets`, {
      params,
    });
  }

  createBudget(request: CreateTrainingBudgetRequest): Observable<TrainingBudgetDto> {
    return this.http.post<TrainingBudgetDto>(
      `${this.appConfig.apiBaseUrl}/learning/budgets`,
      request,
    );
  }

  getThaiSkillDevReports(reportingYear?: number): Observable<TrainingComplianceReportDto[]> {
    let params = new HttpParams();
    if (reportingYear !== undefined) {
      params = params.set('reportingYear', String(reportingYear));
    }
    return this.http.get<TrainingComplianceReportDto[]>(
      `${this.appConfig.apiBaseUrl}/learning/compliance-reports/thai-skill-dev`,
      { params },
    );
  }

  generateThaiSkillDevReport(
    request: GenerateThaiSkillDevReportRequest,
  ): Observable<TrainingComplianceReportDto> {
    return this.http.post<TrainingComplianceReportDto>(
      `${this.appConfig.apiBaseUrl}/learning/compliance-reports/thai-skill-dev`,
      request,
    );
  }
}
