import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  AnnouncementReadReceiptDto,
  CompanyAnnouncementDto,
  CreateAnnouncementRequest,
  CreatePulseSurveyRequest,
  CreateRecognitionBadgeRequest,
  EmployeeRecognitionDto,
  MyEngagementSummaryDto,
  PulseSurveyDto,
  RecognitionBadgeDto,
  RespondPulseSurveyRequest,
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

  getAnnouncements(): Observable<CompanyAnnouncementDto[]> {
    return this.http.get<CompanyAnnouncementDto[]>(
      `${this.appConfig.apiBaseUrl}/engagement/announcements`,
    );
  }

  createAnnouncement(request: CreateAnnouncementRequest): Observable<CompanyAnnouncementDto> {
    return this.http.post<CompanyAnnouncementDto>(
      `${this.appConfig.apiBaseUrl}/engagement/announcements`,
      request,
    );
  }

  markAnnouncementRead(announcementId: string): Observable<AnnouncementReadReceiptDto> {
    return this.http.post<AnnouncementReadReceiptDto>(
      `${this.appConfig.apiBaseUrl}/engagement/announcements/${announcementId}/read`,
      {},
    );
  }

  getSurveys(): Observable<PulseSurveyDto[]> {
    return this.http.get<PulseSurveyDto[]>(
      `${this.appConfig.apiBaseUrl}/engagement/surveys`,
    );
  }

  createSurvey(request: CreatePulseSurveyRequest): Observable<PulseSurveyDto> {
    return this.http.post<PulseSurveyDto>(
      `${this.appConfig.apiBaseUrl}/engagement/surveys`,
      request,
    );
  }

  respondToSurvey(
    surveyId: string,
    request: RespondPulseSurveyRequest,
  ): Observable<PulseSurveyDto> {
    return this.http.post<PulseSurveyDto>(
      `${this.appConfig.apiBaseUrl}/engagement/surveys/${surveyId}/respond`,
      request,
    );
  }
}
