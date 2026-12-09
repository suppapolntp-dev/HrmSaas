import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateHeadcountBudgetRequest,
  CreateInternalJobApplicationRequest,
  CreateKeyPositionRequest,
  CreateSuccessionCandidateRequest,
  CreateTalentNineBoxAssessmentRequest,
  HeadcountBudgetDto,
  InternalJobApplicationDto,
  KeyPositionDto,
  SuccessionCandidateDto,
  TalentNineBoxAssessmentDto,
  WorkforceOptionsDto,
} from '../models/workforce.models';

@Injectable({ providedIn: 'root' })
export class WorkforceService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getOptions(): Observable<WorkforceOptionsDto> {
    return this.http.get<WorkforceOptionsDto>(`${this.appConfig.apiBaseUrl}/workforce/options`);
  }

  getHeadcountBudgets(fiscalYear?: number): Observable<HeadcountBudgetDto[]> {
    let params = new HttpParams();
    if (fiscalYear !== undefined) {
      params = params.set('fiscalYear', String(fiscalYear));
    }
    return this.http.get<HeadcountBudgetDto[]>(
      `${this.appConfig.apiBaseUrl}/workforce/headcount-budgets`,
      { params },
    );
  }

  createHeadcountBudget(request: CreateHeadcountBudgetRequest): Observable<HeadcountBudgetDto> {
    return this.http.post<HeadcountBudgetDto>(
      `${this.appConfig.apiBaseUrl}/workforce/headcount-budgets`,
      request,
    );
  }

  approveHeadcountBudget(id: string): Observable<HeadcountBudgetDto> {
    return this.http.post<HeadcountBudgetDto>(
      `${this.appConfig.apiBaseUrl}/workforce/headcount-budgets/${id}/approve`,
      {},
    );
  }

  getKeyPositions(): Observable<KeyPositionDto[]> {
    return this.http.get<KeyPositionDto[]>(`${this.appConfig.apiBaseUrl}/workforce/key-positions`);
  }

  createKeyPosition(request: CreateKeyPositionRequest): Observable<KeyPositionDto> {
    return this.http.post<KeyPositionDto>(
      `${this.appConfig.apiBaseUrl}/workforce/key-positions`,
      request,
    );
  }

  getSuccessionCandidates(keyPositionId?: string): Observable<SuccessionCandidateDto[]> {
    let params = new HttpParams();
    if (keyPositionId && keyPositionId.trim().length > 0) {
      params = params.set('keyPositionId', keyPositionId.trim());
    }
    return this.http.get<SuccessionCandidateDto[]>(
      `${this.appConfig.apiBaseUrl}/workforce/succession-candidates`,
      { params },
    );
  }

  createSuccessionCandidate(
    request: CreateSuccessionCandidateRequest,
  ): Observable<SuccessionCandidateDto> {
    return this.http.post<SuccessionCandidateDto>(
      `${this.appConfig.apiBaseUrl}/workforce/succession-candidates`,
      request,
    );
  }

  updateSuccessionCandidateReadiness(
    id: string,
    readinessLevel: string,
    status: string,
    developmentNotes?: string | null,
  ): Observable<SuccessionCandidateDto> {
    return this.http.post<SuccessionCandidateDto>(
      `${this.appConfig.apiBaseUrl}/workforce/succession-candidates/${id}/readiness`,
      { readinessLevel, status, developmentNotes: developmentNotes ?? null },
    );
  }

  getNineBoxAssessments(cycleCode?: string): Observable<TalentNineBoxAssessmentDto[]> {
    let params = new HttpParams();
    if (cycleCode && cycleCode.trim().length > 0) {
      params = params.set('cycleCode', cycleCode.trim());
    }
    return this.http.get<TalentNineBoxAssessmentDto[]>(
      `${this.appConfig.apiBaseUrl}/workforce/nine-box`,
      { params },
    );
  }

  createNineBoxAssessment(
    request: CreateTalentNineBoxAssessmentRequest,
  ): Observable<TalentNineBoxAssessmentDto> {
    return this.http.post<TalentNineBoxAssessmentDto>(
      `${this.appConfig.apiBaseUrl}/workforce/nine-box`,
      request,
    );
  }

  getInternalJobApplications(status?: string): Observable<InternalJobApplicationDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<InternalJobApplicationDto[]>(
      `${this.appConfig.apiBaseUrl}/workforce/internal-applications`,
      { params },
    );
  }

  createInternalJobApplication(
    request: CreateInternalJobApplicationRequest,
  ): Observable<InternalJobApplicationDto> {
    return this.http.post<InternalJobApplicationDto>(
      `${this.appConfig.apiBaseUrl}/workforce/internal-applications`,
      request,
    );
  }

  updateInternalJobApplicationStatus(
    id: string,
    status: string,
  ): Observable<InternalJobApplicationDto> {
    return this.http.post<InternalJobApplicationDto>(
      `${this.appConfig.apiBaseUrl}/workforce/internal-applications/${id}/status`,
      { status },
    );
  }
}
