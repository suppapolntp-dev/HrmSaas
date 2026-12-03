import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import { ExecutiveAnalyticsSummaryDto } from '../models/analytics.models';

@Injectable({ providedIn: 'root' })
export class AnalyticsService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getExecutiveSummary(): Observable<ExecutiveAnalyticsSummaryDto> {
    return this.http.get<ExecutiveAnalyticsSummaryDto>(
      `${this.appConfig.apiBaseUrl}/analytics/executive-summary`,
    );
  }
}
