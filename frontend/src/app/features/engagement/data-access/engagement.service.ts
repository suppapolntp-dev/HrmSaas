import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CreateRecognitionBadgeRequest,
  EmployeeRecognitionDto,
  MyEngagementSummaryDto,
  RecognitionBadgeDto,
  SendRecognitionRequest,
} from '../models/engagement.models';

@Injectable({ providedIn: 'root' })
export class EngagementService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getBadges(includeInactive = false): Observable<RecognitionBadgeDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<RecognitionBadgeDto[]>(
      `${this.appConfig.apiBaseUrl}/engagement/badges`,
      { params },
    );
  }

  createBadge(request: CreateRecognitionBadgeRequest): Observable<RecognitionBadgeDto> {
    return this.http.post<RecognitionBadgeDto>(
      `${this.appConfig.apiBaseUrl}/engagement/badges`,
      request,
    );
  }

  getFeed(limit = 25): Observable<EmployeeRecognitionDto[]> {
    const params = new HttpParams().set('limit', String(limit));
    return this.http.get<EmployeeRecognitionDto[]>(
      `${this.appConfig.apiBaseUrl}/engagement/feed`,
      { params },
    );
  }

  getMySummary(): Observable<MyEngagementSummaryDto> {
    return this.http.get<MyEngagementSummaryDto>(
      `${this.appConfig.apiBaseUrl}/engagement/my-summary`,
    );
  }

  sendRecognition(request: SendRecognitionRequest): Observable<EmployeeRecognitionDto> {
    return this.http.post<EmployeeRecognitionDto>(
      `${this.appConfig.apiBaseUrl}/engagement/recognitions`,
      request,
    );
  }
}
