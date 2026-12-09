import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CashAdvanceDto,
  CreateExpenseCategoryRequest,
  CreateMileagePerDiemRateRequest,
  DecideCashAdvanceRequest,
  ExpenseCategoryDto,
  ExpenseClaimDto,
  MileagePerDiemRateDto,
  RequestCashAdvanceRequest,
  SettleCashAdvanceRequest,
  SubmitExpenseClaimRequest,
} from '../models/expenses.models';

@Injectable({ providedIn: 'root' })
export class ExpensesService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getCategories(includeInactive = false): Observable<ExpenseCategoryDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<ExpenseCategoryDto[]>(
      `${this.appConfig.apiBaseUrl}/expenses/categories`,
      { params },
    );
  }

  createCategory(request: CreateExpenseCategoryRequest): Observable<ExpenseCategoryDto> {
    return this.http.post<ExpenseCategoryDto>(
      `${this.appConfig.apiBaseUrl}/expenses/categories`,
      request,
    );
  }

  getMyClaims(): Observable<ExpenseClaimDto[]> {
    return this.http.get<ExpenseClaimDto[]>(`${this.appConfig.apiBaseUrl}/expenses/my-claims`);
  }

  getAllClaims(status?: string): Observable<ExpenseClaimDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<ExpenseClaimDto[]>(`${this.appConfig.apiBaseUrl}/expenses/claims`, {
      params,
    });
  }

  submitClaim(request: SubmitExpenseClaimRequest): Observable<ExpenseClaimDto> {
    return this.http.post<ExpenseClaimDto>(`${this.appConfig.apiBaseUrl}/expenses/claims`, request);
  }

  cancelClaim(id: string): Observable<ExpenseClaimDto> {
    return this.http.post<ExpenseClaimDto>(
      `${this.appConfig.apiBaseUrl}/expenses/claims/${id}/cancel`,
      {},
    );
  }

  reimburseClaim(id: string): Observable<ExpenseClaimDto> {
    return this.http.post<ExpenseClaimDto>(
      `${this.appConfig.apiBaseUrl}/expenses/claims/${id}/reimburse`,
      {},
    );
  }

  getRates(includeInactive = false): Observable<MileagePerDiemRateDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<MileagePerDiemRateDto[]>(`${this.appConfig.apiBaseUrl}/expenses/rates`, {
      params,
    });
  }

  createRate(request: CreateMileagePerDiemRateRequest): Observable<MileagePerDiemRateDto> {
    return this.http.post<MileagePerDiemRateDto>(
      `${this.appConfig.apiBaseUrl}/expenses/rates`,
      request,
    );
  }

  getMyAdvances(): Observable<CashAdvanceDto[]> {
    return this.http.get<CashAdvanceDto[]>(`${this.appConfig.apiBaseUrl}/expenses/advances/my`);
  }

  getAllAdvances(status?: string): Observable<CashAdvanceDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) params = params.set('status', status.trim());
    return this.http.get<CashAdvanceDto[]>(`${this.appConfig.apiBaseUrl}/expenses/advances`, {
      params,
    });
  }

  requestAdvance(request: RequestCashAdvanceRequest): Observable<CashAdvanceDto> {
    return this.http.post<CashAdvanceDto>(`${this.appConfig.apiBaseUrl}/expenses/advances`, request);
  }

  decideAdvance(id: string, request: DecideCashAdvanceRequest): Observable<CashAdvanceDto> {
    return this.http.post<CashAdvanceDto>(
      `${this.appConfig.apiBaseUrl}/expenses/advances/${id}/decide`,
      request,
    );
  }

  disburseAdvance(id: string): Observable<CashAdvanceDto> {
    return this.http.post<CashAdvanceDto>(
      `${this.appConfig.apiBaseUrl}/expenses/advances/${id}/disburse`,
      {},
    );
  }

  settleAdvance(id: string, request: SettleCashAdvanceRequest): Observable<CashAdvanceDto> {
    return this.http.post<CashAdvanceDto>(
      `${this.appConfig.apiBaseUrl}/expenses/advances/${id}/settle`,
      request,
    );
  }
}
