import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateDataRetentionPolicyRequest,
  CreatePdpaConsentVersionRequest,
  DataRetentionPolicyDto,
  OhsIncidentDto,
  PdpaConsentRecordDto,
  PdpaConsentVersionDto,
  RecordPdpaConsentRequest,
  ReportOhsIncidentRequest,
  UpdateOhsIncidentRequest,
} from '../models/compliance.models';

@Injectable({ providedIn: 'root' })
export class ComplianceService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getConsentVersions(includeInactive = true): Observable<PdpaConsentVersionDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<PdpaConsentVersionDto[]>(
      `${this.appConfig.apiBaseUrl}/compliance/consent-versions`,
      { params },
    );
  }

  createConsentVersion(request: CreatePdpaConsentVersionRequest): Observable<PdpaConsentVersionDto> {
    return this.http.post<PdpaConsentVersionDto>(
      `${this.appConfig.apiBaseUrl}/compliance/consent-versions`,
      request,
    );
  }

  getConsentRecords(versionId?: string, status?: string): Observable<PdpaConsentRecordDto[]> {
    let params = new HttpParams();
    if (versionId && versionId.trim().length > 0) {
      params = params.set('versionId', versionId.trim());
    }
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<PdpaConsentRecordDto[]>(
      `${this.appConfig.apiBaseUrl}/compliance/consent-records`,
      { params },
    );
  }

  recordConsent(request: RecordPdpaConsentRequest): Observable<PdpaConsentRecordDto> {
    return this.http.post<PdpaConsentRecordDto>(
      `${this.appConfig.apiBaseUrl}/compliance/consent-records`,
      request,
    );
  }

  withdrawConsent(id: string): Observable<PdpaConsentRecordDto> {
    return this.http.post<PdpaConsentRecordDto>(
      `${this.appConfig.apiBaseUrl}/compliance/consent-records/${id}/withdraw`,
      {},
    );
  }

  getRetentionPolicies(includeInactive = true): Observable<DataRetentionPolicyDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<DataRetentionPolicyDto[]>(
      `${this.appConfig.apiBaseUrl}/compliance/retention-policies`,
      { params },
    );
  }

  createRetentionPolicy(request: CreateDataRetentionPolicyRequest): Observable<DataRetentionPolicyDto> {
    return this.http.post<DataRetentionPolicyDto>(
      `${this.appConfig.apiBaseUrl}/compliance/retention-policies`,
      request,
    );
  }

  executeRetentionPolicy(id: string): Observable<DataRetentionPolicyDto> {
    return this.http.post<DataRetentionPolicyDto>(
      `${this.appConfig.apiBaseUrl}/compliance/retention-policies/${id}/execute`,
      {},
    );
  }

  getOhsIncidents(status?: string, severity?: string): Observable<OhsIncidentDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    if (severity && severity.trim().length > 0) {
      params = params.set('severity', severity.trim());
    }
    return this.http.get<OhsIncidentDto[]>(
      `${this.appConfig.apiBaseUrl}/compliance/ohs-incidents`,
      { params },
    );
  }

  reportOhsIncident(request: ReportOhsIncidentRequest): Observable<OhsIncidentDto> {
    return this.http.post<OhsIncidentDto>(
      `${this.appConfig.apiBaseUrl}/compliance/ohs-incidents`,
      request,
    );
  }

  updateOhsIncident(id: string, request: UpdateOhsIncidentRequest): Observable<OhsIncidentDto> {
    return this.http.put<OhsIncidentDto>(
      `${this.appConfig.apiBaseUrl}/compliance/ohs-incidents/${id}`,
      request,
    );
  }
}
