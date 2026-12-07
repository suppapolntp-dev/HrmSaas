import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  CompanyCalendarEventDto,
  CreateCalendarEventRequest,
  UpdateCalendarEventRequest,
} from '../models/portal-calendar.models';

export interface CalendarEventsQuery {
  year?: number | null;
  month?: number | null;
  branchId?: string | null;
  eventType?: string | null;
}

@Injectable({ providedIn: 'root' })
export class PortalCalendarService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getEvents(query: CalendarEventsQuery = {}): Observable<CompanyCalendarEventDto[]> {
    let params = new HttpParams();

    if (query.year !== undefined && query.year !== null) {
      params = params.set('year', String(query.year));
    }
    if (query.month !== undefined && query.month !== null) {
      params = params.set('month', String(query.month));
    }
    if (query.branchId) {
      params = params.set('branchId', query.branchId);
    }
    if (query.eventType) {
      params = params.set('eventType', query.eventType);
    }

    return this.http.get<CompanyCalendarEventDto[]>(
      `${this.appConfig.apiBaseUrl}/calendar/events`,
      { params },
    );
  }

  createEvent(request: CreateCalendarEventRequest): Observable<CompanyCalendarEventDto> {
    return this.http.post<CompanyCalendarEventDto>(
      `${this.appConfig.apiBaseUrl}/calendar/events`,
      request,
    );
  }

  updateEvent(id: string, request: UpdateCalendarEventRequest): Observable<CompanyCalendarEventDto> {
    return this.http.put<CompanyCalendarEventDto>(
      `${this.appConfig.apiBaseUrl}/calendar/events/${id}`,
      request,
    );
  }

  deleteEvent(id: string): Observable<void> {
    return this.http.delete<void>(`${this.appConfig.apiBaseUrl}/calendar/events/${id}`);
  }
}
