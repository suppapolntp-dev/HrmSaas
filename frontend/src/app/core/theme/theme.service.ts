import { Injectable, computed, effect, signal } from '@angular/core';

export type ThemeMode = 'light' | 'dark';
export type ThemePreference = 'light' | 'dark' | 'system';
export type ThemeAccent = 'blue' | 'graphite' | 'orange' | 'emerald' | 'indigo' | 'khaojai' | 'custom';
export type ThemeDensity = 'comfortable' | 'compact';
export type GradientType = 'linear' | 'radial';
export type ThemeFontSize = number;

export interface ThemeTextColors {
  readonly textPrimary: string | null;
  readonly textSecondary: string | null;
  readonly textMuted: string | null;
  readonly textBrand: string | null;
  readonly statusSuccess: string | null;
  readonly statusWarning: string | null;
  readonly statusDanger: string | null;
  readonly statusInfo: string | null;
  readonly statusNeutral: string | null;
}

export interface ThemeChartColors {
  readonly series1: string | null;
  readonly series2: string | null;
  readonly series3: string | null;
  readonly series4: string | null;
  readonly series5: string | null;
}

interface ThemeSnapshot {
  readonly preference: ThemePreference;
  readonly accent: ThemeAccent;
  readonly density: ThemeDensity;
  readonly gradientType: GradientType;
  readonly gradientAngle: number;
  readonly gradientStops: readonly GradientStop[];
  readonly textColors: ThemeTextColors;
  readonly chartColors: ThemeChartColors;
  readonly fontSize: ThemeFontSize;
}

export interface GradientStop {
  readonly id: string;
  readonly color: string;
  readonly position: number;
}

export interface SavedGradientPreset {
  readonly id: string;
  readonly name: string;
  readonly type: GradientType;
  readonly angle: number;
  readonly stops: readonly GradientStop[];
}

export const MIN_GRADIENT_STOPS = 2;
export const MAX_GRADIENT_STOPS = 6;

const THEME_STORAGE_KEY = 'hrm_theme';
const THEME_ACCENT_STORAGE_KEY = 'hrm_theme_accent';
const THEME_DENSITY_STORAGE_KEY = 'hrm_theme_density';
const GRADIENT_TYPE_STORAGE_KEY = 'hrm_theme_gradient_type';
const GRADIENT_ANGLE_STORAGE_KEY = 'hrm_theme_gradient_angle';
const GRADIENT_STOPS_STORAGE_KEY = 'hrm_theme_gradient_stops';
const SAVED_GRADIENTS_STORAGE_KEY = 'hrm_theme_saved_gradients';
const TEXT_COLORS_STORAGE_KEY = 'hrm_theme_text_colors';
const CHART_COLORS_STORAGE_KEY = 'hrm_theme_chart_colors';
const FONT_SIZE_STORAGE_KEY = 'hrm_theme_font_size';

const DEFAULT_TEXT_COLORS: ThemeTextColors = {
  textPrimary: null,
  textSecondary: null,
  textMuted: null,
  textBrand: null,
  statusSuccess: null,
  statusWarning: null,
  statusDanger: null,
  statusInfo: null,
  statusNeutral: null,
};

const DEFAULT_CHART_COLORS: ThemeChartColors = {
  series1: null,
  series2: null,
  series3: null,
  series4: null,
  series5: null,
};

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
  readonly savedGradients = signal<readonly SavedGradientPreset[]>(this.readInitialSavedGradients());
  readonly textColors = signal<ThemeTextColors>(this.readInitialTextColors());
  readonly chartColors = signal<ThemeChartColors>(this.readInitialChartColors());
  readonly fontSize = signal<ThemeFontSize>(this.readInitialFontSize());
  readonly hasPendingChanges = signal<boolean>(false);

  private committedSnapshot: ThemeSnapshot = this.captureSnapshot();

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
      const currentTextColors = this.textColors();
      const currentChartColors = this.chartColors();
      const currentFontSize = this.fontSize();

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

      this.applyCssVarOrRemove(root, '--text-primary', currentTextColors.textPrimary);
      this.applyCssVarOrRemove(root, '--text-secondary', currentTextColors.textSecondary);
      this.applyCssVarOrRemove(root, '--text-muted', currentTextColors.textMuted);
      this.applyCssVarOrRemove(root, '--text-brand', currentTextColors.textBrand ?? (currentAccent === 'custom' ? (this.sortStops(stops)[0]?.color ?? null) : null));
      this.applyCssVarOrRemove(root, '--status-success-fg', currentTextColors.statusSuccess);
      this.applyCssVarOrRemove(root, '--status-warning-fg', currentTextColors.statusWarning);
      this.applyCssVarOrRemove(root, '--status-danger-fg', currentTextColors.statusDanger);
      this.applyCssVarOrRemove(root, '--status-info-fg', currentTextColors.statusInfo);
      this.applyCssVarOrRemove(root, '--status-neutral-fg', currentTextColors.statusNeutral);

      this.applyCssVarOrRemove(root, '--chart-series-1', currentChartColors.series1 ?? (currentAccent === 'custom' ? (this.sortStops(stops)[0]?.color ?? null) : null));
      this.applyCssVarOrRemove(root, '--chart-series-2', currentChartColors.series2);
      this.applyCssVarOrRemove(root, '--chart-series-3', currentChartColors.series3);
      this.applyCssVarOrRemove(root, '--chart-series-4', currentChartColors.series4);
      this.applyCssVarOrRemove(root, '--chart-series-5', currentChartColors.series5);

      if (currentFontSize === 15) {
        root.style.removeProperty('font-size');
      } else {
        const clamped = Math.min(48, Math.max(9, currentFontSize));
        const rootPx = Math.round((clamped / 15) * 16 * 100) / 100;
        root.style.fontSize = `${rootPx}px`;
      }
    });
  }

  toggleTheme(): void {
    const nextTheme: ThemeMode = this.theme() === 'dark' ? 'light' : 'dark';
    this.setPreference(nextTheme);
    this.confirmThemeChanges();
  }

  setTheme(mode: ThemeMode): void {
    this.setPreference(mode);
    this.confirmThemeChanges();
  }

  setPreference(preference: ThemePreference): void {
    this.preference.set(preference);
    this.hasPendingChanges.set(true);
  }

  setAccent(accent: ThemeAccent): void {
    this.accent.set(accent);
    this.hasPendingChanges.set(true);
    if (accent === 'khaojai') {
      this.setGradientConfig('linear', 135, KHAOJAI_IT_GRADIENT_STOPS);
    }
  }

  setDensity(density: ThemeDensity): void {
    this.density.set(density);
    this.hasPendingChanges.set(true);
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
    this.hasPendingChanges.set(true);
  }

  applyCustomGradient(): void {
    this.setAccent('custom');
  }

  saveCurrentGradient(name: string): SavedGradientPreset {
    const trimmed = name.trim() || `ชุดสีที่ ${this.savedGradients().length + 1}`;
    const preset: SavedGradientPreset = {
      id: `grad-${Date.now()}`,
      name: trimmed,
      type: this.gradientType(),
      angle: this.gradientAngle(),
      stops: this.gradientStops().map((s) => ({ ...s })),
    };
    const next = [preset, ...this.savedGradients()];
    this.savedGradients.set(next);
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(SAVED_GRADIENTS_STORAGE_KEY, JSON.stringify(next));
    }
    return preset;
  }

  applySavedGradient(preset: SavedGradientPreset): void {
    this.setGradientConfig(preset.type, preset.angle, preset.stops);
    this.setAccent('custom');
  }

  deleteSavedGradient(id: string): void {
    const next = this.savedGradients().filter((item) => item.id !== id);
    this.savedGradients.set(next);
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(SAVED_GRADIENTS_STORAGE_KEY, JSON.stringify(next));
    }
  }

  setTextColor(key: keyof ThemeTextColors, hex: string | null): void {
    const normalized = hex ? this.normalizeHex(hex) : null;
    const next: ThemeTextColors = { ...this.textColors(), [key]: normalized };
    this.textColors.set(next);
    this.hasPendingChanges.set(true);
  }

  resetTextColors(): void {
    this.textColors.set({ ...DEFAULT_TEXT_COLORS });
    this.hasPendingChanges.set(true);
  }

  setChartColor(key: keyof ThemeChartColors, hex: string | null): void {
    const normalized = hex ? this.normalizeHex(hex) : null;
    const next: ThemeChartColors = { ...this.chartColors(), [key]: normalized };
    this.chartColors.set(next);
    this.hasPendingChanges.set(true);
  }

  resetChartColors(): void {
    this.chartColors.set({ ...DEFAULT_CHART_COLORS });
    this.hasPendingChanges.set(true);
  }

  setFontSize(size: ThemeFontSize): void {
    const clamped = Math.min(48, Math.max(9, Math.round(size)));
    this.fontSize.set(clamped);
    this.hasPendingChanges.set(true);
  }

  confirmThemeChanges(): void {
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(THEME_STORAGE_KEY, this.preference());
      localStorage.setItem(THEME_ACCENT_STORAGE_KEY, this.accent());
      localStorage.setItem(THEME_DENSITY_STORAGE_KEY, this.density());
      localStorage.setItem(GRADIENT_TYPE_STORAGE_KEY, this.gradientType());
      localStorage.setItem(GRADIENT_ANGLE_STORAGE_KEY, String(this.gradientAngle()));
      localStorage.setItem(GRADIENT_STOPS_STORAGE_KEY, JSON.stringify(this.gradientStops()));
      localStorage.setItem(TEXT_COLORS_STORAGE_KEY, JSON.stringify(this.textColors()));
      localStorage.setItem(CHART_COLORS_STORAGE_KEY, JSON.stringify(this.chartColors()));
      localStorage.setItem(FONT_SIZE_STORAGE_KEY, String(this.fontSize()));
    }
    this.committedSnapshot = this.captureSnapshot();
    this.hasPendingChanges.set(false);
  }

  revertUncommittedChanges(): void {
    const snap = this.committedSnapshot;
    this.preference.set(snap.preference);
    this.accent.set(snap.accent);
    this.density.set(snap.density);
    this.gradientType.set(snap.gradientType);
    this.gradientAngle.set(snap.gradientAngle);
    this.gradientStops.set(snap.gradientStops.map((s) => ({ ...s })));
    this.textColors.set({ ...snap.textColors });
    this.chartColors.set({ ...snap.chartColors });
    this.fontSize.set(snap.fontSize);
    this.hasPendingChanges.set(false);
  }

  resetToDefaults(): void {
    this.setPreference('system');
    this.setAccent('graphite');
    this.setDensity('comfortable');
    this.resetTextColors();
    this.resetChartColors();
    this.setFontSize(15);
    this.setGradientConfig('linear', 135, DEFAULT_GRADIENT_STOPS);
    this.confirmThemeChanges();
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
    return 'graphite';
  }

  private readInitialSavedGradients(): SavedGradientPreset[] {
    if (typeof localStorage !== 'undefined') {
      try {
        const raw = localStorage.getItem(SAVED_GRADIENTS_STORAGE_KEY);
        if (raw) {
          const parsed = JSON.parse(raw) as SavedGradientPreset[];
          if (Array.isArray(parsed)) {
            return parsed;
          }
        }
      } catch {
        // ignore invalid storage payload
      }
    }
    return [];
  }

  private applyCssVarOrRemove(root: HTMLElement, varName: string, value: string | null): void {
    if (value) {
      root.style.setProperty(varName, value);
    } else {
      root.style.removeProperty(varName);
    }
  }

  private readInitialTextColors(): ThemeTextColors {
    if (typeof localStorage !== 'undefined') {
      try {
        const raw = localStorage.getItem(TEXT_COLORS_STORAGE_KEY);
        if (raw) {
          const parsed = JSON.parse(raw) as Partial<ThemeTextColors>;
          return {
            textPrimary: parsed.textPrimary ?? null,
            textSecondary: parsed.textSecondary ?? null,
            textMuted: parsed.textMuted ?? null,
            textBrand: parsed.textBrand ?? null,
            statusSuccess: parsed.statusSuccess ?? null,
            statusWarning: parsed.statusWarning ?? null,
            statusDanger: parsed.statusDanger ?? null,
            statusInfo: parsed.statusInfo ?? null,
            statusNeutral: parsed.statusNeutral ?? null,
          };
        }
      } catch {
        // ignore invalid storage payload
      }
    }
    return { ...DEFAULT_TEXT_COLORS };
  }

  private readInitialChartColors(): ThemeChartColors {
    if (typeof localStorage !== 'undefined') {
      try {
        const raw = localStorage.getItem(CHART_COLORS_STORAGE_KEY);
        if (raw) {
          const parsed = JSON.parse(raw) as Partial<ThemeChartColors>;
          return {
            series1: parsed.series1 ?? null,
            series2: parsed.series2 ?? null,
            series3: parsed.series3 ?? null,
            series4: parsed.series4 ?? null,
            series5: parsed.series5 ?? null,
          };
        }
      } catch {
        // ignore invalid storage payload
      }
    }
    return { ...DEFAULT_CHART_COLORS };
  }

  private captureSnapshot(): ThemeSnapshot {
    return {
      preference: this.preference(),
      accent: this.accent(),
      density: this.density(),
      gradientType: this.gradientType(),
      gradientAngle: this.gradientAngle(),
      gradientStops: this.gradientStops().map((s) => ({ ...s })),
      textColors: { ...this.textColors() },
      chartColors: { ...this.chartColors() },
      fontSize: this.fontSize(),
    };
  }

  private readInitialFontSize(): ThemeFontSize {
    if (typeof localStorage !== 'undefined') {
      const saved = localStorage.getItem(FONT_SIZE_STORAGE_KEY);
      if (saved === 'xs') return 12;
      if (saved === 'sm') return 14;
      if (saved === 'md') return 15;
      if (saved === 'lg') return 18;
      if (saved !== null) {
        const parsed = Number(saved);
        if (Number.isFinite(parsed) && parsed >= 9 && parsed <= 48) {
          return Math.round(parsed);
        }
      }
    }
    return 15;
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
