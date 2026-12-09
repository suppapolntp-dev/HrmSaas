import { HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { APP_CONFIG } from '../config/app-config.token';
import { isApiRequest } from './api-url.helper';

const XSRF_COOKIE_NAME = 'XSRF-TOKEN';
const XSRF_HEADER_NAME = 'X-XSRF-TOKEN';
let cachedCrossOriginXsrfToken: string | null = null;

export const credentialsInterceptor: HttpInterceptorFn = (req, next) => {
  const appConfig = inject(APP_CONFIG);
  if (!isApiRequest(req.url, appConfig.apiBaseUrl)) {
    return next(req);
  }

  const method = req.method.toUpperCase();
  const isStateChanging =
    method === 'POST' || method === 'PUT' || method === 'PATCH' || method === 'DELETE';

  let clonedReq = req.clone({ withCredentials: true });
  if (isStateChanging) {
    const xsrfToken = readCookieValue(XSRF_COOKIE_NAME) ?? cachedCrossOriginXsrfToken;
    if (xsrfToken !== null && xsrfToken.length > 0) {
      clonedReq = req.clone({
        withCredentials: true,
        setHeaders: {
          [XSRF_HEADER_NAME]: xsrfToken,
        },
      });
    }
  }

  return next(clonedReq).pipe(
    tap((event) => {
      if (event instanceof HttpResponse) {
        const headerToken = event.headers.get(XSRF_HEADER_NAME);
        if (headerToken !== null && headerToken.length > 0) {
          cachedCrossOriginXsrfToken = headerToken;
        }
      }
    }),
  );
};

function readCookieValue(cookieName: string): string | null {
  if (typeof document === 'undefined') {
    return null;
  }

  const pairs = document.cookie.split(';');
  for (const rawPair of pairs) {
    const trimmed = rawPair.trim();
    const prefix = `${cookieName}=`;
    if (trimmed.startsWith(prefix)) {
      const rawValue = trimmed.slice(prefix.length);
      return decodeURIComponent(rawValue);
    }
  }

  return null;
}
