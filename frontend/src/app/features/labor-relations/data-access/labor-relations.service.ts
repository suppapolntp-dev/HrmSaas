import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateDisciplinaryCaseRequest,
  CreateGrievanceReportRequest,
  CreateSeveranceRuleConfigRequest,
  CreateWarningLetterRequest,
  DisciplinaryCaseDto,
  GrievanceReportDto,
  LaborEmployeeOptionDto,
  SeveranceCalculationDto,
  SeveranceRuleConfigDto,
  WarningLetterDto,
} from '../models/labor-relations.models';

@Injectable({ providedIn: 'root' })
export class LaborRelationsService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getEmployeeOptions(): Observable<LaborEmployeeOptionDto[]> {
    return this.http.get<LaborEmployeeOptionDto[]>(
      `${this.appConfig.apiBaseUrl}/labor-relations/employee-options`,
    );
  }

  getDisciplinaryCases(status?: string): Observable<DisciplinaryCaseDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<DisciplinaryCaseDto[]>(
      `${this.appConfig.apiBaseUrl}/labor-relations/disciplinary-cases`,
      { params },
    );
  }

  createDisciplinaryCase(request: CreateDisciplinaryCaseRequest): Observable<DisciplinaryCaseDto> {
    return this.http.post<DisciplinaryCaseDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/disciplinary-cases`,
      request,
    );
  }

  updateDisciplinaryCase(id: string, action: string, notes?: string | null): Observable<DisciplinaryCaseDto> {
    return this.http.post<DisciplinaryCaseDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/disciplinary-cases/${id}/action`,
      { action, notes: notes ?? null },
    );
  }

  getWarningLetters(disciplinaryCaseId?: string): Observable<WarningLetterDto[]> {
    let params = new HttpParams();
    if (disciplinaryCaseId) {
      params = params.set('disciplinaryCaseId', disciplinaryCaseId);
    }
    return this.http.get<WarningLetterDto[]>(
      `${this.appConfig.apiBaseUrl}/labor-relations/warning-letters`,
      { params },
    );
  }

  createWarningLetter(request: CreateWarningLetterRequest): Observable<WarningLetterDto> {
    return this.http.post<WarningLetterDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/warning-letters`,
      request,
    );
  }

  updateWarningLetter(id: string, action: string): Observable<WarningLetterDto> {
    return this.http.post<WarningLetterDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/warning-letters/${id}/action`,
      { action },
    );
  }

  getGrievances(status?: string): Observable<GrievanceReportDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<GrievanceReportDto[]>(
      `${this.appConfig.apiBaseUrl}/labor-relations/grievances`,
      { params },
    );
  }

  createGrievance(request: CreateGrievanceReportRequest): Observable<GrievanceReportDto> {
    return this.http.post<GrievanceReportDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/grievances`,
      request,
    );
  }

  updateGrievance(
    id: string,
    action: string,
    assignedHrEmployeeId?: string | null,
    resolutionSummary?: string | null,
  ): Observable<GrievanceReportDto> {
    return this.http.post<GrievanceReportDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/grievances/${id}/action`,
      {
        action,
        assignedHrEmployeeId: assignedHrEmployeeId ?? null,
        resolutionSummary: resolutionSummary ?? null,
      },
    );
  }

  getSeveranceRules(includeInactive = false): Observable<SeveranceRuleConfigDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<SeveranceRuleConfigDto[]>(
      `${this.appConfig.apiBaseUrl}/labor-relations/severance-rules`,
      { params },
    );
  }

  createSeveranceRule(request: CreateSeveranceRuleConfigRequest): Observable<SeveranceRuleConfigDto> {
    return this.http.post<SeveranceRuleConfigDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/severance-rules`,
      request,
    );
  }

  calculateSeverance(
    employeeId?: string | null,
    tenureDays?: number | null,
    monthlySalary?: number | null,
    countryCode = 'TH',
  ): Observable<SeveranceCalculationDto> {
    let params = new HttpParams().set('countryCode', countryCode);
    if (employeeId) {
      params = params.set('employeeId', employeeId);
    }
    if (tenureDays !== null && tenureDays !== undefined) {
      params = params.set('tenureDays', String(tenureDays));
    }
    if (monthlySalary !== null && monthlySalary !== undefined) {
      params = params.set('monthlySalary', String(monthlySalary));
    }
    return this.http.get<SeveranceCalculationDto>(
      `${this.appConfig.apiBaseUrl}/labor-relations/calculate-severance`,
      { params },
    );
  }
}
