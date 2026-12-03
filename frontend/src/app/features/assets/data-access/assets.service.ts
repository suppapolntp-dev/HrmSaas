import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  AssetAssignmentDto,
  AssignAssetRequest,
  CompanyAssetDto,
  CreateCompanyAssetRequest,
  ReturnAssetRequest,
} from '../models/assets.models';

@Injectable({ providedIn: 'root' })
export class AssetsService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getMyAssets(): Observable<CompanyAssetDto[]> {
    return this.http.get<CompanyAssetDto[]>(`${this.appConfig.apiBaseUrl}/assets/my-assets`);
  }

  getAssets(status?: string): Observable<CompanyAssetDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<CompanyAssetDto[]>(`${this.appConfig.apiBaseUrl}/assets`, { params });
  }

  createAsset(request: CreateCompanyAssetRequest): Observable<CompanyAssetDto> {
    return this.http.post<CompanyAssetDto>(`${this.appConfig.apiBaseUrl}/assets`, request);
  }

  assignAsset(id: string, request: AssignAssetRequest): Observable<CompanyAssetDto> {
    return this.http.post<CompanyAssetDto>(
      `${this.appConfig.apiBaseUrl}/assets/${id}/assign`,
      request,
    );
  }

  returnAsset(id: string, request: ReturnAssetRequest): Observable<CompanyAssetDto> {
    return this.http.post<CompanyAssetDto>(
      `${this.appConfig.apiBaseUrl}/assets/${id}/return`,
      request,
    );
  }

  getAssignments(assetId?: string): Observable<AssetAssignmentDto[]> {
    let params = new HttpParams();
    if (assetId) {
      params = params.set('assetId', assetId);
    }
    return this.http.get<AssetAssignmentDto[]>(`${this.appConfig.apiBaseUrl}/assets/assignments`, {
      params,
    });
  }
}
