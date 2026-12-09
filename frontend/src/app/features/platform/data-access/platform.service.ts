import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateSaasPlanRequest,
  GenerateBillingSnapshotRequest,
  ProvisionTenantRequest,
  SaasPlanDto,
  TenantBillingSnapshotDto,
  TenantFeatureFlagDto,
  TenantSubscriptionDto,
  UpdateSaasPlanRequest,
  UpdateTenantSubscriptionRequest,
  UpsertTenantFeatureFlagRequest,
} from '../models/platform.models';

@Injectable({ providedIn: 'root' })
export class PlatformService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getPlans(): Observable<SaasPlanDto[]> {
    return this.http.get<SaasPlanDto[]>(`${this.appConfig.apiBaseUrl}/platform/plans`);
  }

  createPlan(request: CreateSaasPlanRequest): Observable<SaasPlanDto> {
    return this.http.post<SaasPlanDto>(`${this.appConfig.apiBaseUrl}/platform/plans`, request);
  }

  updatePlan(id: string, request: UpdateSaasPlanRequest): Observable<SaasPlanDto> {
    return this.http.put<SaasPlanDto>(`${this.appConfig.apiBaseUrl}/platform/plans/${id}`, request);
  }

  getTenantSubscriptions(): Observable<TenantSubscriptionDto[]> {
    return this.http.get<TenantSubscriptionDto[]>(
      `${this.appConfig.apiBaseUrl}/platform/tenant-subscriptions`,
    );
  }

  provisionTenant(request: ProvisionTenantRequest): Observable<TenantSubscriptionDto> {
    return this.http.post<TenantSubscriptionDto>(
      `${this.appConfig.apiBaseUrl}/platform/tenants/provision`,
      request,
    );
  }

  updateTenantSubscription(
    id: string,
    request: UpdateTenantSubscriptionRequest,
  ): Observable<TenantSubscriptionDto> {
    return this.http.put<TenantSubscriptionDto>(
      `${this.appConfig.apiBaseUrl}/platform/tenant-subscriptions/${id}`,
      request,
    );
  }

  getFeatureFlags(tenantId?: string): Observable<TenantFeatureFlagDto[]> {
    let params = new HttpParams();
    if (tenantId && tenantId.trim().length > 0) {
      params = params.set('tenantId', tenantId.trim());
    }
    return this.http.get<TenantFeatureFlagDto[]>(
      `${this.appConfig.apiBaseUrl}/platform/feature-flags`,
      { params },
    );
  }

  upsertFeatureFlag(request: UpsertTenantFeatureFlagRequest): Observable<TenantFeatureFlagDto> {
    return this.http.post<TenantFeatureFlagDto>(
      `${this.appConfig.apiBaseUrl}/platform/feature-flags`,
      request,
    );
  }

  getBillingSnapshots(
    tenantId?: string,
    billingMonth?: string,
  ): Observable<TenantBillingSnapshotDto[]> {
    let params = new HttpParams();
    if (tenantId && tenantId.trim().length > 0) {
      params = params.set('tenantId', tenantId.trim());
    }
    if (billingMonth && billingMonth.trim().length > 0) {
      params = params.set('billingMonth', billingMonth.trim());
    }
    return this.http.get<TenantBillingSnapshotDto[]>(
      `${this.appConfig.apiBaseUrl}/platform/billing-snapshots`,
      { params },
    );
  }

  generateBillingSnapshot(
    request: GenerateBillingSnapshotRequest,
  ): Observable<TenantBillingSnapshotDto> {
    return this.http.post<TenantBillingSnapshotDto>(
      `${this.appConfig.apiBaseUrl}/platform/billing-snapshots/generate`,
      request,
    );
  }

  updateBillingSnapshotStatus(
    id: string,
    status: string,
  ): Observable<TenantBillingSnapshotDto> {
    return this.http.post<TenantBillingSnapshotDto>(
      `${this.appConfig.apiBaseUrl}/platform/billing-snapshots/${id}/status`,
      { status },
    );
  }
}
