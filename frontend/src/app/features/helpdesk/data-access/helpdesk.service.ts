import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  AddHrTicketCommentRequest,
  CreateHrSlaPolicyRequest,
  CreateHrTicketRequest,
  CreateKnowledgeArticleRequest,
  GeneratedHrLetterDto,
  GenerateHrLetterRequest,
  HrSlaPolicyDto,
  HrTicketCommentDto,
  HrTicketDto,
  KnowledgeArticleDto,
} from '../models/helpdesk.models';

@Injectable({ providedIn: 'root' })
export class HelpdeskService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getSlaPolicies(includeInactive = false): Observable<HrSlaPolicyDto[]> {
    const params = new HttpParams().set('includeInactive', String(includeInactive));
    return this.http.get<HrSlaPolicyDto[]>(
      `${this.appConfig.apiBaseUrl}/helpdesk/sla-policies`,
      { params },
    );
  }

  createSlaPolicy(request: CreateHrSlaPolicyRequest): Observable<HrSlaPolicyDto> {
    return this.http.post<HrSlaPolicyDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/sla-policies`,
      request,
    );
  }

  getTickets(status?: string, category?: string, mineOnly = false): Observable<HrTicketDto[]> {
    let params = new HttpParams().set('mineOnly', String(mineOnly));
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    if (category && category.trim().length > 0) {
      params = params.set('category', category.trim());
    }
    return this.http.get<HrTicketDto[]>(`${this.appConfig.apiBaseUrl}/helpdesk/tickets`, { params });
  }

  createTicket(request: CreateHrTicketRequest): Observable<HrTicketDto> {
    return this.http.post<HrTicketDto>(`${this.appConfig.apiBaseUrl}/helpdesk/tickets`, request);
  }

  assignTicketToMe(id: string): Observable<HrTicketDto> {
    return this.http.post<HrTicketDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/tickets/${id}/assign`,
      { assigneeEmployeeId: null },
    );
  }

  updateTicketStatus(id: string, status: string): Observable<HrTicketDto> {
    return this.http.post<HrTicketDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/tickets/${id}/status`,
      { status },
    );
  }

  getTicketComments(ticketId: string): Observable<HrTicketCommentDto[]> {
    return this.http.get<HrTicketCommentDto[]>(
      `${this.appConfig.apiBaseUrl}/helpdesk/tickets/${ticketId}/comments`,
    );
  }

  addTicketComment(ticketId: string, request: AddHrTicketCommentRequest): Observable<HrTicketCommentDto> {
    return this.http.post<HrTicketCommentDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/tickets/${ticketId}/comments`,
      request,
    );
  }

  getKnowledgeArticles(publishedOnly = true, category?: string): Observable<KnowledgeArticleDto[]> {
    let params = new HttpParams().set('publishedOnly', String(publishedOnly));
    if (category && category.trim().length > 0) {
      params = params.set('category', category.trim());
    }
    return this.http.get<KnowledgeArticleDto[]>(
      `${this.appConfig.apiBaseUrl}/helpdesk/knowledge-articles`,
      { params },
    );
  }

  getKnowledgeArticleById(id: string): Observable<KnowledgeArticleDto> {
    return this.http.get<KnowledgeArticleDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/knowledge-articles/${id}`,
    );
  }

  createKnowledgeArticle(request: CreateKnowledgeArticleRequest): Observable<KnowledgeArticleDto> {
    return this.http.post<KnowledgeArticleDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/knowledge-articles`,
      request,
    );
  }

  getHrLetters(mineOnly = false): Observable<GeneratedHrLetterDto[]> {
    const params = new HttpParams().set('mineOnly', String(mineOnly));
    return this.http.get<GeneratedHrLetterDto[]>(
      `${this.appConfig.apiBaseUrl}/helpdesk/letters`,
      { params },
    );
  }

  generateHrLetter(request: GenerateHrLetterRequest): Observable<GeneratedHrLetterDto> {
    return this.http.post<GeneratedHrLetterDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/letters/generate`,
      request,
    );
  }

  issueHrLetter(id: string): Observable<GeneratedHrLetterDto> {
    return this.http.post<GeneratedHrLetterDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/letters/${id}/issue`,
      {},
    );
  }

  revokeHrLetter(id: string): Observable<GeneratedHrLetterDto> {
    return this.http.post<GeneratedHrLetterDto>(
      `${this.appConfig.apiBaseUrl}/helpdesk/letters/${id}/revoke`,
      {},
    );
  }
}
