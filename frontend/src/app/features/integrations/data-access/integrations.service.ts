import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  AccountingExportLogDto,
  AccountingGlMappingDto,
  BiometricDeviceDto,
  CreateBiometricDeviceRequest,
  IntegrationsOptionsDto,
  RunAccountingExportRequest,
  SsoProviderConfigDto,
  UpsertAccountingGlMappingRequest,
  UpsertSsoProviderConfigRequest,
} from '../models/integrations.models';

@Injectable({ providedIn: 'root' })
export class IntegrationsService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getOptions(): Observable<IntegrationsOptionsDto> {
    return this.http.get<IntegrationsOptionsDto>(`${this.appConfig.apiBaseUrl}/integrations/options`);
  }

  getSsoConfigs(): Observable<SsoProviderConfigDto[]> {
    return this.http.get<SsoProviderConfigDto[]>(`${this.appConfig.apiBaseUrl}/integrations/sso`);
  }

  upsertSsoConfig(request: UpsertSsoProviderConfigRequest): Observable<SsoProviderConfigDto> {
    return this.http.post<SsoProviderConfigDto>(
      `${this.appConfig.apiBaseUrl}/integrations/sso`,
      request,
    );
  }

  toggleSsoConfig(id: string, isEnabled: boolean): Observable<SsoProviderConfigDto> {
    return this.http.post<SsoProviderConfigDto>(
      `${this.appConfig.apiBaseUrl}/integrations/sso/${id}/toggle`,
      { isEnabled },
    );
  }

  getBiometricDevices(): Observable<BiometricDeviceDto[]> {
    return this.http.get<BiometricDeviceDto[]>(
      `${this.appConfig.apiBaseUrl}/integrations/biometric-devices`,
    );
  }

  createBiometricDevice(request: CreateBiometricDeviceRequest): Observable<BiometricDeviceDto> {
    return this.http.post<BiometricDeviceDto>(
      `${this.appConfig.apiBaseUrl}/integrations/biometric-devices`,
      request,
    );
  }

  syncBiometricDevice(id: string): Observable<BiometricDeviceDto> {
    return this.http.post<BiometricDeviceDto>(
      `${this.appConfig.apiBaseUrl}/integrations/biometric-devices/${id}/sync`,
      {},
    );
  }

  getGlMappings(targetSystem?: string): Observable<AccountingGlMappingDto[]> {
    let params = new HttpParams();
    if (targetSystem && targetSystem.trim().length > 0) {
      params = params.set('targetSystem', targetSystem.trim());
    }
    return this.http.get<AccountingGlMappingDto[]>(
      `${this.appConfig.apiBaseUrl}/integrations/gl-mappings`,
      { params },
    );
  }

  upsertGlMapping(request: UpsertAccountingGlMappingRequest): Observable<AccountingGlMappingDto> {
    return this.http.post<AccountingGlMappingDto>(
      `${this.appConfig.apiBaseUrl}/integrations/gl-mappings`,
      request,
    );
  }

  deleteGlMapping(id: string): Observable<void> {
    return this.http.delete<void>(`${this.appConfig.apiBaseUrl}/integrations/gl-mappings/${id}`);
  }

  getExportLogs(): Observable<AccountingExportLogDto[]> {
    return this.http.get<AccountingExportLogDto[]>(
      `${this.appConfig.apiBaseUrl}/integrations/export-logs`,
    );
  }

  runGlExport(request: RunAccountingExportRequest): Observable<AccountingExportLogDto> {
    return this.http.post<AccountingExportLogDto>(
      `${this.appConfig.apiBaseUrl}/integrations/export-gl`,
      request,
    );
  }
}
