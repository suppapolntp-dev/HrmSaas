import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { throwError } from 'rxjs';
import { ProblemDetails } from '../../shared/models/api-response.model';
import { APP_CONFIG } from '../config/app-config.token';
import { ApiToggleService } from './api-toggle.service';
import { isApiRequest } from './api-url.helper';

export const apiToggleInterceptor: HttpInterceptorFn = (req, next) => {
  const apiToggleService = inject(ApiToggleService);
  const appConfig = inject(APP_CONFIG);

  if (!isApiRequest(req.url, appConfig.apiBaseUrl)) {
    return next(req);
  }

  if (apiToggleService.isApiEnabled()) {
    return next(req);
  }

  const problemDetails: ProblemDetails = {
    type: 'https://httpstatuses.com/503',
    title: 'API ถูกปิดสำหรับการทดสอบ (API: OFF)',
    status: 503,
    detail: 'ระบบจำลองสถานะขาดการเชื่อมต่อ API เพื่อตรวจสอบว่าหน้าจอนี้ไม่ได้ Hardcode ข้อมูลไว้',
  };

  const blockedResponse = new HttpErrorResponse({
    status: 503,
    statusText: 'Service Unavailable',
    url: req.url,
    error: problemDetails,
  });

  return throwError(() => blockedResponse);
};
