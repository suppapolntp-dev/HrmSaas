import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  ChangeCycleStatusRequest,
  CreateEmployeeGoalRequest,
  CreatePerformanceCycleRequest,
  CreatePerformanceReviewRequest,
  EmployeeGoalDto,
  PerformanceCycleDto,
  PerformanceReviewDto,
  SubmitPerformanceReviewRequest,
  UpdateGoalProgressRequest,
} from '../models/performance.models';

@Injectable({ providedIn: 'root' })
export class PerformanceService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getCycles(): Observable<PerformanceCycleDto[]> {
    return this.http.get<PerformanceCycleDto[]>(`${this.appConfig.apiBaseUrl}/performance/cycles`);
  }

  createCycle(request: CreatePerformanceCycleRequest): Observable<PerformanceCycleDto> {
    return this.http.post<PerformanceCycleDto>(
      `${this.appConfig.apiBaseUrl}/performance/cycles`,
      request,
    );
  }

  changeCycleStatus(id: string, request: ChangeCycleStatusRequest): Observable<PerformanceCycleDto> {
    return this.http.put<PerformanceCycleDto>(
      `${this.appConfig.apiBaseUrl}/performance/cycles/${id}/status`,
      request,
    );
  }

  getMyGoals(cycleId?: string): Observable<EmployeeGoalDto[]> {
    let params = new HttpParams();
    if (cycleId) {
      params = params.set('cycleId', cycleId);
    }
    return this.http.get<EmployeeGoalDto[]>(`${this.appConfig.apiBaseUrl}/performance/my-goals`, {
      params,
    });
  }

  getAllGoals(cycleId?: string, employeeId?: string): Observable<EmployeeGoalDto[]> {
    let params = new HttpParams();
    if (cycleId) {
      params = params.set('cycleId', cycleId);
    }
    if (employeeId) {
      params = params.set('employeeId', employeeId);
    }
    return this.http.get<EmployeeGoalDto[]>(`${this.appConfig.apiBaseUrl}/performance/goals`, {
      params,
    });
  }

  createGoal(request: CreateEmployeeGoalRequest): Observable<EmployeeGoalDto> {
    return this.http.post<EmployeeGoalDto>(`${this.appConfig.apiBaseUrl}/performance/goals`, request);
  }

  updateGoalProgress(id: string, request: UpdateGoalProgressRequest): Observable<EmployeeGoalDto> {
    return this.http.put<EmployeeGoalDto>(
      `${this.appConfig.apiBaseUrl}/performance/goals/${id}/progress`,
      request,
    );
  }

  getReviews(mineOnly = true, cycleId?: string): Observable<PerformanceReviewDto[]> {
    let params = new HttpParams().set('mineOnly', String(mineOnly));
    if (cycleId) {
      params = params.set('cycleId', cycleId);
    }
    return this.http.get<PerformanceReviewDto[]>(
      `${this.appConfig.apiBaseUrl}/performance/reviews`,
      { params },
    );
  }

  createReview(request: CreatePerformanceReviewRequest): Observable<PerformanceReviewDto> {
    return this.http.post<PerformanceReviewDto>(
      `${this.appConfig.apiBaseUrl}/performance/reviews`,
      request,
    );
  }

  submitReview(
    id: string,
    request: SubmitPerformanceReviewRequest,
  ): Observable<PerformanceReviewDto> {
    return this.http.post<PerformanceReviewDto>(
      `${this.appConfig.apiBaseUrl}/performance/reviews/${id}/submit`,
      request,
    );
  }
}
