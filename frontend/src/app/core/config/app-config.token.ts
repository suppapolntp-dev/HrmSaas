import { InjectionToken, isDevMode } from '@angular/core';

export interface AppConfig {
  apiBaseUrl: string;
  defaultPageSize: number;
  pageSizeOptions: readonly number[];
  enableApiToggle: boolean;
}

interface RuntimeWindowConfig {
  __HRMSAAS_CONFIG__?: {
    apiBaseUrl?: string;
  };
}

function resolveApiBaseUrl(): string {
  if (typeof window !== 'undefined') {
    const runtimeUrl = (window as unknown as RuntimeWindowConfig).__HRMSAAS_CONFIG__?.apiBaseUrl;
    if (typeof runtimeUrl === 'string' && runtimeUrl.trim().length > 0) {
      return runtimeUrl.trim().replace(/\/+$/, '');
    }
  }
  return '/api/v1';
}

export const DEFAULT_APP_CONFIG: AppConfig = {
  apiBaseUrl: resolveApiBaseUrl(),
  defaultPageSize: 20,
  pageSizeOptions: [10, 20, 50, 100],
  enableApiToggle: isDevMode(),
};

export const APP_CONFIG = new InjectionToken<AppConfig>('APP_CONFIG', {
  providedIn: 'root',
  factory: () => ({
    ...DEFAULT_APP_CONFIG,
    apiBaseUrl: resolveApiBaseUrl(),
  }),
});
