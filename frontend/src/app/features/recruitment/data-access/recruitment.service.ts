import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateJobApplicationRequest,
  CreateJobPostingRequest,
  CreateOnboardingTaskRequest,
  JobApplicationDto,
  JobPostingDto,
  OnboardingTaskDto,
  UpdateApplicationStageRequest,
  UpdateOnboardingTaskStatusRequest,
} from '../models/recruitment.models';

@Injectable({ providedIn: 'root' })
export class RecruitmentService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getPostings(status?: string): Observable<JobPostingDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<JobPostingDto[]>(`${this.appConfig.apiBaseUrl}/recruitment/postings`, {
      params,
    });
  }

  createPosting(request: CreateJobPostingRequest): Observable<JobPostingDto> {
    return this.http.post<JobPostingDto>(`${this.appConfig.apiBaseUrl}/recruitment/postings`, request);
  }

  publishPosting(id: string): Observable<JobPostingDto> {
    return this.http.post<JobPostingDto>(
      `${this.appConfig.apiBaseUrl}/recruitment/postings/${id}/publish`,
      {},
    );
  }

  closePosting(id: string): Observable<JobPostingDto> {
    return this.http.post<JobPostingDto>(
      `${this.appConfig.apiBaseUrl}/recruitment/postings/${id}/close`,
      {},
    );
  }

  getApplications(jobPostingId?: string, stage?: string): Observable<JobApplicationDto[]> {
    let params = new HttpParams();
    if (jobPostingId) {
      params = params.set('jobPostingId', jobPostingId);
    }
    if (stage && stage.trim().length > 0) {
      params = params.set('stage', stage.trim());
    }
    return this.http.get<JobApplicationDto[]>(
      `${this.appConfig.apiBaseUrl}/recruitment/applications`,
      { params },
    );
  }

  createApplication(request: CreateJobApplicationRequest): Observable<JobApplicationDto> {
    return this.http.post<JobApplicationDto>(
      `${this.appConfig.apiBaseUrl}/recruitment/applications`,
      request,
    );
  }

  updateApplicationStage(
    id: string,
    request: UpdateApplicationStageRequest,
  ): Observable<JobApplicationDto> {
    return this.http.put<JobApplicationDto>(
      `${this.appConfig.apiBaseUrl}/recruitment/applications/${id}/stage`,
      request,
    );
  }

  getOnboardingTasks(employeeId?: string): Observable<OnboardingTaskDto[]> {
    let params = new HttpParams();
    if (employeeId) {
      params = params.set('employeeId', employeeId);
    }
    return this.http.get<OnboardingTaskDto[]>(
      `${this.appConfig.apiBaseUrl}/recruitment/onboarding-tasks`,
      { params },
    );
  }

  createOnboardingTask(request: CreateOnboardingTaskRequest): Observable<OnboardingTaskDto> {
    return this.http.post<OnboardingTaskDto>(
      `${this.appConfig.apiBaseUrl}/recruitment/onboarding-tasks`,
      request,
    );
  }

  updateOnboardingTaskStatus(
    id: string,
    request: UpdateOnboardingTaskStatusRequest,
  ): Observable<OnboardingTaskDto> {
    return this.http.put<OnboardingTaskDto>(
      `${this.appConfig.apiBaseUrl}/recruitment/onboarding-tasks/${id}/status`,
      request,
    );
  }
}
