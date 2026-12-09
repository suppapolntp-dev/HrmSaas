import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateCustomFieldRequest,
  CreateTenantWebhookRequest,
  CustomFieldDefinitionDto,
  TenantWebhookDto,
  TestTriggerWebhookRequest,
  WebhookDeliveryLogDto,
} from '../models/customization.models';

@Injectable({ providedIn: 'root' })
export class CustomizationService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getCustomFields(entityName?: string): Observable<CustomFieldDefinitionDto[]> {
    let params = new HttpParams();
    if (entityName && entityName.trim().length > 0) {
      params = params.set('entityName', entityName.trim());
    }
    return this.http.get<CustomFieldDefinitionDto[]>(
      `${this.appConfig.apiBaseUrl}/settings/custom-fields`,
      { params },
    );
  }

  createCustomField(request: CreateCustomFieldRequest): Observable<CustomFieldDefinitionDto> {
    return this.http.post<CustomFieldDefinitionDto>(
      `${this.appConfig.apiBaseUrl}/settings/custom-fields`,
      request,
    );
  }

  toggleCustomFieldActive(id: string): Observable<CustomFieldDefinitionDto> {
    return this.http.post<CustomFieldDefinitionDto>(
      `${this.appConfig.apiBaseUrl}/settings/custom-fields/${id}/toggle`,
      {},
    );
  }

  deleteCustomField(id: string): Observable<void> {
    return this.http.delete<void>(`${this.appConfig.apiBaseUrl}/settings/custom-fields/${id}`);
  }

  getWebhooks(): Observable<TenantWebhookDto[]> {
    return this.http.get<TenantWebhookDto[]>(`${this.appConfig.apiBaseUrl}/settings/webhooks`);
  }

  createWebhook(request: CreateTenantWebhookRequest): Observable<TenantWebhookDto> {
    return this.http.post<TenantWebhookDto>(
      `${this.appConfig.apiBaseUrl}/settings/webhooks`,
      request,
    );
  }

  toggleWebhookActive(id: string): Observable<TenantWebhookDto> {
    return this.http.post<TenantWebhookDto>(
      `${this.appConfig.apiBaseUrl}/settings/webhooks/${id}/toggle`,
      {},
    );
  }

  testTriggerWebhook(
    id: string,
    request?: TestTriggerWebhookRequest,
  ): Observable<WebhookDeliveryLogDto> {
    return this.http.post<WebhookDeliveryLogDto>(
      `${this.appConfig.apiBaseUrl}/settings/webhooks/${id}/test`,
      request ?? {},
    );
  }

  getWebhookDeliveryLogs(webhookId?: string): Observable<WebhookDeliveryLogDto[]> {
    let params = new HttpParams();
    if (webhookId && webhookId.trim().length > 0) {
      params = params.set('webhookId', webhookId.trim());
    }
    return this.http.get<WebhookDeliveryLogDto[]>(
      `${this.appConfig.apiBaseUrl}/settings/webhooks/logs`,
      { params },
    );
  }
}
