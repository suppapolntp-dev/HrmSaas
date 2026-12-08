import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateWelfarePolicyRequest,
  EmployeeLoanDto,
  GroupInsurancePolicyDto,
  RequestEmployeeLoanRequest,
  SalaryStructureDto,
  SubmitWelfareClaimRequest,
  WelfareClaimDto,
  WelfarePolicyDto,
} from '../models/compensation.models';

@Injectable({ providedIn: 'root' })
export class CompensationService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getWelfarePolicies(includeInactive = false): Observable<WelfarePolicyDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<WelfarePolicyDto[]>(
      `${this.appConfig.apiBaseUrl}/compensation/welfare-policies`,
      { params },
    );
  }

  createWelfarePolicy(request: CreateWelfarePolicyRequest): Observable<WelfarePolicyDto> {
    return this.http.post<WelfarePolicyDto>(
      `${this.appConfig.apiBaseUrl}/compensation/welfare-policies`,
      request,
    );
  }

  getMyWelfareClaims(): Observable<WelfareClaimDto[]> {
    return this.http.get<WelfareClaimDto[]>(
      `${this.appConfig.apiBaseUrl}/compensation/welfare-claims/my`,
    );
  }

  getAllWelfareClaims(status?: string): Observable<WelfareClaimDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<WelfareClaimDto[]>(
      `${this.appConfig.apiBaseUrl}/compensation/welfare-claims`,
      { params },
    );
  }

  submitWelfareClaim(request: SubmitWelfareClaimRequest): Observable<WelfareClaimDto> {
    return this.http.post<WelfareClaimDto>(
      `${this.appConfig.apiBaseUrl}/compensation/welfare-claims`,
      request,
    );
  }

  decideWelfareClaim(
    id: string,
    approve: boolean,
    rejectionReason: string | null,
  ): Observable<WelfareClaimDto> {
    return this.http.post<WelfareClaimDto>(
      `${this.appConfig.apiBaseUrl}/compensation/welfare-claims/${id}/decide`,
      { approve, rejectionReason },
    );
  }

  getMyLoans(): Observable<EmployeeLoanDto[]> {
    return this.http.get<EmployeeLoanDto[]>(`${this.appConfig.apiBaseUrl}/compensation/loans/my`);
  }

  getAllLoans(status?: string): Observable<EmployeeLoanDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<EmployeeLoanDto[]>(`${this.appConfig.apiBaseUrl}/compensation/loans`, {
      params,
    });
  }

  requestLoan(request: RequestEmployeeLoanRequest): Observable<EmployeeLoanDto> {
    return this.http.post<EmployeeLoanDto>(`${this.appConfig.apiBaseUrl}/compensation/loans`, request);
  }

  getSalaryStructures(includeInactive = false): Observable<SalaryStructureDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<SalaryStructureDto[]>(
      `${this.appConfig.apiBaseUrl}/compensation/salary-structures`,
      { params },
    );
  }

  getInsurancePolicies(): Observable<GroupInsurancePolicyDto[]> {
    return this.http.get<GroupInsurancePolicyDto[]>(
      `${this.appConfig.apiBaseUrl}/compensation/insurance-policies`,
    );
  }
}
