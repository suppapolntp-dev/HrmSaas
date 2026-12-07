import { Injectable, computed, effect, signal } from '@angular/core';

export type ThemeMode = 'light' | 'dark';
export type ThemePreference = 'light' | 'dark' | 'system';
export type ThemeAccent = 'blue' | 'graphite' | 'orange' | 'emerald' | 'indigo' | 'khaojai' | 'custom';
export type ThemeDensity = 'comfortable' | 'compact';
export type GradientType = 'linear' | 'radial';

export interface GradientStop {
  readonly id: string;
  readonly color: string;
  readonly position: number;
}

export const MIN_GRADIENT_STOPS = 2;
export const MAX_GRADIENT_STOPS = 6;

const THEME_STORAGE_KEY = 'hrm_theme';
const THEME_ACCENT_STORAGE_KEY = 'hrm_theme_accent';
const THEME_DENSITY_STORAGE_KEY = 'hrm_theme_density';
const GRADIENT_TYPE_STORAGE_KEY = 'hrm_theme_gradient_type';
const GRADIENT_ANGLE_STORAGE_KEY = 'hrm_theme_gradient_angle';
const GRADIENT_STOPS_STORAGE_KEY = 'hrm_theme_gradient_stops';

export const KHAOJAI_IT_GRADIENT_STOPS: readonly GradientStop[] = [
  { id: 'kj-1', color: '#0369a1', position: 0 },
  { id: 'kj-2', color: '#0284c7', position: 50 },
  { id: 'kj-3', color: '#06b6d4', position: 100 },
];

const DEFAULT_GRADIENT_STOPS: readonly GradientStop[] = [
  { id: 'stop-1', color: '#0071e3', position: 0 },
  { id: 'stop-2', color: '#2997ff', position: 100 },
];

@Injectable({ providedIn: 'root' })
export class ThemeService {
  readonly preference = signal<ThemePreference>(this.readInitialPreference());
  readonly accent = signal<ThemeAccent>(this.readInitialAccent());
  readonly density = signal<ThemeDensity>(this.readInitialDensity());
  readonly gradientType = signal<GradientType>(this.readInitialGradientType());
  readonly gradientAngle = signal<number>(this.readInitialGradientAngle());
  readonly gradientStops = signal<readonly GradientStop[]>(this.readInitialGradientStops());

  private readonly systemPrefersDark = signal<boolean>(this.readSystemDarkMode());

  readonly theme = computed<ThemeMode>(() => {
    const pref = this.preference();
    if (pref === 'system') {
      return this.systemPrefersDark() ? 'dark' : 'light';
    }
    return pref;
  });

  readonly customGradientCss = computed<string>(() => {
    return this.buildGradientCss(
      this.gradientType(),
      this.gradientAngle(),
      this.gradientStops(),
    );
  });

  constructor() {
    this.listenSystemThemeChanges();

    effect(() => {
      const currentTheme = this.theme();
      const currentAccent = this.accent();
      const currentDensity = this.density();
      const gradientCss = this.customGradientCss();
      const stops = this.gradientStops();

      if (typeof document === 'undefined') {
        return;
      }

      const root = document.documentElement;

      if (currentTheme === 'dark') {
        root.setAttribute('data-theme', 'dark');
      } else {
        root.removeAttribute('data-theme');
      }

      if (currentAccent === 'blue' || currentAccent === 'custom') {
        root.removeAttribute('data-accent');
      } else {
        root.setAttribute('data-accent', currentAccent);
      }

      if (currentAccent === 'custom') {
        const sortedStops = this.sortStops(stops);
        const primaryColor = sortedStops[0]?.color ?? '#0071e3';
        const secondaryColor = sortedStops[sortedStops.length - 1]?.color ?? primaryColor;
        root.style.setProperty('--theme-brand-gradient', gradientCss);
        root.style.setProperty('--action-primary-bg', primaryColor);
        root.style.setProperty('--action-primary-hover', secondaryColor);
        root.style.setProperty('--border-focus', primaryColor);
        root.style.setProperty('--text-brand', primaryColor);
        root.style.setProperty('--chart-series-1', primaryColor);
      } else {
        root.style.removeProperty('--theme-brand-gradient');
        root.style.removeProperty('--action-primary-bg');
        root.style.removeProperty('--action-primary-hover');
        root.style.removeProperty('--border-focus');
        root.style.removeProperty('--text-brand');
        root.style.removeProperty('--chart-series-1');
      }

      if (currentDensity === 'compact') {
        root.setAttribute('data-density', 'compact');
      } else {
        root.removeAttribute('data-density');
      }
    });
  }

  toggleTheme(): void {
    const nextTheme: ThemeMode = this.theme() === 'dark' ? 'light' : 'dark';
    this.setTheme(nextTheme);
  }

  setTheme(mode: ThemeMode): void {
    this.setPreference(mode);
  }

  setPreference(preference: ThemePreference): void {
    this.preference.set(preference);
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(THEME_STORAGE_KEY, preference);
    }
  }

  setAccent(accent: ThemeAccent): void {
    this.accent.set(accent);
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(THEME_ACCENT_STORAGE_KEY, accent);
    }
    if (accent === 'khaojai') {
      this.setGradientConfig('linear', 135, KHAOJAI_IT_GRADIENT_STOPS);
    }
  }

  setDensity(density: ThemeDensity): void {
    this.density.set(density);
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(THEME_DENSITY_STORAGE_KEY, density);
    }
  }

  setGradientConfig(
    type: GradientType,
    angle: number,
    stops: readonly GradientStop[],
  ): void {
    const clampedAngle = Math.max(0, Math.min(360, Math.round(angle)));
    const normalizedStops = stops.slice(0, MAX_GRADIENT_STOPS).map((stop) => ({
      id: stop.id,
      color: this.normalizeHex(stop.color),
      position: Math.max(0, Math.min(100, Math.round(stop.position))),
    }));

    this.gradientType.set(type);
    this.gradientAngle.set(clampedAngle);
    this.gradientStops.set(normalizedStops);

    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(GRADIENT_TYPE_STORAGE_KEY, type);
      localStorage.setItem(GRADIENT_ANGLE_STORAGE_KEY, String(clampedAngle));
      localStorage.setItem(GRADIENT_STOPS_STORAGE_KEY, JSON.stringify(normalizedStops));
    }
  }

  applyCustomGradient(): void {
    this.setAccent('custom');
  }

  resetToDefaults(): void {
    this.setPreference('system');
    this.setAccent('blue');
    this.setDensity('comfortable');
    this.setGradientConfig('linear', 135, DEFAULT_GRADIENT_STOPS);
  }

  buildGradientCss(
    type: GradientType,
    angle: number,
    stops: readonly GradientStop[],
  ): string {
    const sorted = this.sortStops(stops);
    const stopList = sorted.map((s) => `${s.color} ${s.position}%`).join(', ');
    if (type === 'radial') {
      return `radial-gradient(circle, ${stopList})`;
    }
    return `linear-gradient(${angle}deg, ${stopList})`;
  }

  private sortStops(stops: readonly GradientStop[]): GradientStop[] {
    return [...stops].sort((a, b) => a.position - b.position);
  }

  private normalizeHex(hex: string): string {
    const trimmed = hex.trim();
    if (/^#[0-9a-fA-F]{6}$/.test(trimmed)) {
      return trimmed.toLowerCase();
    }
    if (/^[0-9a-fA-F]{6}$/.test(trimmed)) {
      return `#${trimmed.toLowerCase()}`;
    }
    return '#0071e3';
  }

  private readInitialPreference(): ThemePreference {
    if (typeof localStorage !== 'undefined') {
      const saved = localStorage.getItem(THEME_STORAGE_KEY);
      if (saved === 'dark' || saved === 'light' || saved === 'system') {
        return saved;
      }
    }
    return 'system';
  }

  private readInitialAccent(): ThemeAccent {
    if (typeof localStorage !== 'undefined') {
      const saved = localStorage.getItem(THEME_ACCENT_STORAGE_KEY);
      if (
        saved === 'blue' ||
        saved === 'graphite' ||
        saved === 'orange' ||
        saved === 'emerald' ||
        saved === 'indigo' ||
        saved === 'khaojai' ||
        saved === 'custom'
      ) {
        return saved;
      }
    }
    return 'blue';
  }

  private readInitialDensity(): ThemeDensity {
    if (typeof localStorage !== 'undefined') {
      const saved = localStorage.getItem(THEME_DENSITY_STORAGE_KEY);
      if (saved === 'comfortable' || saved === 'compact') {
        return saved;
      }
    }
    return 'comfortable';
  }

  private readInitialGradientType(): GradientType {
    if (typeof localStorage !== 'undefined') {
      const saved = localStorage.getItem(GRADIENT_TYPE_STORAGE_KEY);
      if (saved === 'linear' || saved === 'radial') {
        return saved;
      }
    }
    return 'linear';
  }

  private readInitialGradientAngle(): number {
    if (typeof localStorage !== 'undefined') {
      const saved = localStorage.getItem(GRADIENT_ANGLE_STORAGE_KEY);
      if (saved !== null) {
        const parsed = Number(saved);
        if (!Number.isNaN(parsed) && parsed >= 0 && parsed <= 360) {
          return parsed;
        }
      }
    }
    return 135;
  }

  private readInitialGradientStops(): readonly GradientStop[] {
    if (typeof localStorage !== 'undefined') {
      const raw = localStorage.getItem(GRADIENT_STOPS_STORAGE_KEY);
      if (raw) {
        try {
          const parsed = JSON.parse(raw) as unknown;
          if (Array.isArray(parsed) && parsed.length >= MIN_GRADIENT_STOPS) {
            const validStops: GradientStop[] = [];
            for (const item of parsed.slice(0, MAX_GRADIENT_STOPS)) {
              if (
                item &&
                typeof item === 'object' &&
                typeof item.id === 'string' &&
                typeof item.color === 'string' &&
                typeof item.position === 'number'
              ) {
                validStops.push({
                  id: item.id,
                  color: this.normalizeHex(item.color),
                  position: Math.max(0, Math.min(100, Math.round(item.position))),
                });
              }
            }
            if (validStops.length >= MIN_GRADIENT_STOPS) {
              return validStops;
            }
          }
        } catch {
          // Ignore malformed localStorage value and fall back to default stops.
        }
      }
    }
    return DEFAULT_GRADIENT_STOPS;
  }

  private readSystemDarkMode(): boolean {
    if (typeof window !== 'undefined' && typeof window.matchMedia === 'function') {
      return window.matchMedia('(prefers-color-scheme: dark)').matches;
    }
    return false;
  }

  private listenSystemThemeChanges(): void {
    if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
      return;
    }

    const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
    const handleChange = (event: MediaQueryListEvent): void => {
      this.systemPrefersDark.set(event.matches);
    };

    if (typeof mediaQuery.addEventListener === 'function') {
      mediaQuery.addEventListener('change', handleChange);
    }
  }
}
