import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../../../core/config/app-config.token';
import {
  ContingentLookupsDto,
  ContractorContractDto,
  CreateContractorContractRequest,
  CreateForeignWorkPermitRequest,
  CreateWithholdingTaxCertificateRequest,
  ForeignWorkPermitDto,
  LogProjectTimesheetRequest,
  ProjectTimesheetDto,
  RecordNinetyDayReportRequest,
  WithholdingTaxCertificateDto,
} from '../models/contingent.models';

@Injectable({ providedIn: 'root' })
export class ContingentService {
  private readonly http = inject(HttpClient);
  private readonly appConfig = inject(APP_CONFIG);

  getContracts(status?: string, contractorType?: string): Observable<ContractorContractDto[]> {
    let params = new HttpParams();
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    if (contractorType && contractorType.trim().length > 0) {
      params = params.set('contractorType', contractorType.trim());
    }
    return this.http.get<ContractorContractDto[]>(
      `${this.appConfig.apiBaseUrl}/contingent/contracts`,
      { params },
    );
  }

  createContract(request: CreateContractorContractRequest): Observable<ContractorContractDto> {
    return this.http.post<ContractorContractDto>(
      `${this.appConfig.apiBaseUrl}/contingent/contracts`,
      request,
    );
  }

  getWhtCertificates(
    contractId?: string,
    taxYear?: number,
    status?: string,
  ): Observable<WithholdingTaxCertificateDto[]> {
    let params = new HttpParams();
    if (contractId && contractId.trim().length > 0) {
      params = params.set('contractId', contractId.trim());
    }
    if (taxYear !== undefined && taxYear !== null) {
      params = params.set('taxYear', String(taxYear));
    }
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<WithholdingTaxCertificateDto[]>(
      `${this.appConfig.apiBaseUrl}/contingent/wht-certificates`,
      { params },
    );
  }

  createWhtCertificate(
    request: CreateWithholdingTaxCertificateRequest,
  ): Observable<WithholdingTaxCertificateDto> {
    return this.http.post<WithholdingTaxCertificateDto>(
      `${this.appConfig.apiBaseUrl}/contingent/wht-certificates`,
      request,
    );
  }

  issueWhtCertificate(id: string): Observable<WithholdingTaxCertificateDto> {
    return this.http.post<WithholdingTaxCertificateDto>(
      `${this.appConfig.apiBaseUrl}/contingent/wht-certificates/${id}/issue`,
      {},
    );
  }

  getWorkPermits(status?: string, alertsOnly = false): Observable<ForeignWorkPermitDto[]> {
    let params = new HttpParams().set('alertsOnly', String(alertsOnly));
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<ForeignWorkPermitDto[]>(
      `${this.appConfig.apiBaseUrl}/contingent/work-permits`,
      { params },
    );
  }

  createWorkPermit(request: CreateForeignWorkPermitRequest): Observable<ForeignWorkPermitDto> {
    return this.http.post<ForeignWorkPermitDto>(
      `${this.appConfig.apiBaseUrl}/contingent/work-permits`,
      request,
    );
  }

  recordNinetyDayReport(
    id: string,
    request: RecordNinetyDayReportRequest,
  ): Observable<ForeignWorkPermitDto> {
    return this.http.post<ForeignWorkPermitDto>(
      `${this.appConfig.apiBaseUrl}/contingent/work-permits/${id}/ninety-day-report`,
      request,
    );
  }

  getTimesheets(contractId?: string, status?: string): Observable<ProjectTimesheetDto[]> {
    let params = new HttpParams();
    if (contractId && contractId.trim().length > 0) {
      params = params.set('contractId', contractId.trim());
    }
    if (status && status.trim().length > 0) {
      params = params.set('status', status.trim());
    }
    return this.http.get<ProjectTimesheetDto[]>(
      `${this.appConfig.apiBaseUrl}/contingent/timesheets`,
      { params },
    );
  }

  logTimesheet(request: LogProjectTimesheetRequest): Observable<ProjectTimesheetDto> {
    return this.http.post<ProjectTimesheetDto>(
      `${this.appConfig.apiBaseUrl}/contingent/timesheets`,
      request,
    );
  }

  approveTimesheet(id: string): Observable<ProjectTimesheetDto> {
    return this.http.post<ProjectTimesheetDto>(
      `${this.appConfig.apiBaseUrl}/contingent/timesheets/${id}/approve`,
      {},
    );
  }

  getLookups(): Observable<ContingentLookupsDto> {
    return this.http.get<ContingentLookupsDto>(
      `${this.appConfig.apiBaseUrl}/contingent/lookups`,
    );
  }
}
