import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateOffboardingCaseRequest,
  CreateRetirementPolicyRequest,
  CreateRetirementScheduleRequest,
  OffboardingCaseDto,
  OffboardingClearanceItemDto,
  OffboardingEmployeeOptionDto,
  RetirementPolicyDto,
  RetirementScheduleDto,
  RetirementSeveranceEstimateDto,
} from '../models/offboarding.models';

@Injectable({ providedIn: 'root' })
export class OffboardingService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getEmployeeOptions(): Observable<OffboardingEmployeeOptionDto[]> {
    return this.http.get<OffboardingEmployeeOptionDto[]>(
      `${this.appConfig.apiBaseUrl}/offboarding/employee-options`,
    );
  }

  getCases(status?: string): Observable<OffboardingCaseDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<OffboardingCaseDto[]>(`${this.appConfig.apiBaseUrl}/offboarding/cases`, {
      params,
    });
  }

  createCase(request: CreateOffboardingCaseRequest): Observable<OffboardingCaseDto> {
    return this.http.post<OffboardingCaseDto>(
      `${this.appConfig.apiBaseUrl}/offboarding/cases`,
      request,
    );
  }

  updateCaseStatus(
    id: string,
    action: string,
    exitInterviewNotes?: string | null,
    finalSettlementAmount?: number | null,
  ): Observable<OffboardingCaseDto> {
    return this.http.post<OffboardingCaseDto>(
      `${this.appConfig.apiBaseUrl}/offboarding/cases/${id}/status`,
      { action, exitInterviewNotes: exitInterviewNotes ?? null, finalSettlementAmount: finalSettlementAmount ?? null },
    );
  }

  updateClearanceItem(
    itemId: string,
    action: string,
    remarks?: string | null,
  ): Observable<OffboardingClearanceItemDto> {
    return this.http.post<OffboardingClearanceItemDto>(
      `${this.appConfig.apiBaseUrl}/offboarding/clearance-items/${itemId}/action`,
      { action, remarks: remarks ?? null },
    );
  }

  getRetirementPolicies(includeInactive = false): Observable<RetirementPolicyDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<RetirementPolicyDto[]>(
      `${this.appConfig.apiBaseUrl}/offboarding/retirement/policies`,
      { params },
    );
  }

  createRetirementPolicy(request: CreateRetirementPolicyRequest): Observable<RetirementPolicyDto> {
    return this.http.post<RetirementPolicyDto>(
      `${this.appConfig.apiBaseUrl}/offboarding/retirement/policies`,
      request,
    );
  }

  getRetirementSchedules(status?: string): Observable<RetirementScheduleDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<RetirementScheduleDto[]>(
      `${this.appConfig.apiBaseUrl}/offboarding/retirement/schedules`,
      { params },
    );
  }

  createRetirementSchedule(request: CreateRetirementScheduleRequest): Observable<RetirementScheduleDto> {
    return this.http.post<RetirementScheduleDto>(
      `${this.appConfig.apiBaseUrl}/offboarding/retirement/schedules`,
      request,
    );
  }

  updateRetirementSchedule(
    id: string,
    action: string,
    successorEmployeeId?: string | null,
  ): Observable<RetirementScheduleDto> {
    return this.http.post<RetirementScheduleDto>(
      `${this.appConfig.apiBaseUrl}/offboarding/retirement/schedules/${id}/action`,
      { action, successorEmployeeId: successorEmployeeId ?? null },
    );
  }

  calculateRetirementSeverance(
    employeeId: string,
    policyId: string,
    asOfDate?: string,
  ): Observable<RetirementSeveranceEstimateDto> {
    let params = new HttpParams()
      .set('employeeId', employeeId)
      .set('policyId', policyId);
    if (asOfDate) {
      params = params.set('asOfDate', asOfDate);
    }
    return this.http.get<RetirementSeveranceEstimateDto>(
      `${this.appConfig.apiBaseUrl}/offboarding/retirement/calculate-severance`,
      { params },
    );
  }
}
