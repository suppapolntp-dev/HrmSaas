import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateExpenseCategoryRequest,
  ExpenseCategoryDto,
  ExpenseClaimDto,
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
}
