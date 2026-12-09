import { Injectable, computed, signal } from '@angular/core';

export type AppLocale = 'th' | 'en';

const LOCALE_STORAGE_KEY = 'hrmsaas.locale';

@Injectable({ providedIn: 'root' })
export class I18nService {
  private readonly _locale = signal<AppLocale>(this.readStoredLocale());

  readonly locale = this._locale.asReadonly();
  readonly isThai = computed(() => this._locale() === 'th');

  setLocale(locale: AppLocale): void {
    this._locale.set(locale);
    this.writeStoredLocale(locale);
  }

  toggleLocale(): void {
    const next: AppLocale = this._locale() === 'th' ? 'en' : 'th';
    this.setLocale(next);
  }

  t(th: string, en: string): string {
    return this._locale() === 'th' ? th : en;
  }

  private readStoredLocale(): AppLocale {
    if (typeof window === 'undefined' || typeof window.localStorage === 'undefined') {
      return 'th';
    }
    try {
      const raw = window.localStorage.getItem(LOCALE_STORAGE_KEY);
      if (raw === 'en' || raw === 'th') {
        return raw;
      }
    } catch {
      // Ignore storage access errors in restricted browser contexts.
    }
    return 'th';
  }

  private writeStoredLocale(locale: AppLocale): void {
    if (typeof window === 'undefined' || typeof window.localStorage === 'undefined') {
      return;
    }
    try {
      window.localStorage.setItem(LOCALE_STORAGE_KEY, locale);
    } catch {
      // Ignore storage access errors in restricted browser contexts.
    }
  }
}
