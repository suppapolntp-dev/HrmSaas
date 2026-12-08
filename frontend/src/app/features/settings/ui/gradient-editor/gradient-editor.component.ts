import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import {
  GradientStop,
  GradientType,
  KHAOJAI_IT_GRADIENT_STOPS,
  MAX_GRADIENT_STOPS,
  MIN_GRADIENT_STOPS,
  SavedGradientPreset,
  ThemeService,
} from '../../../../core/theme/theme.service';

interface HsvColor {
  readonly h: number; // 0..360
  readonly s: number; // 0..100
  readonly v: number; // 0..100
}

interface SwatchPreset {
  readonly label: string;
  readonly color: string;
}

@Component({
  selector: 'app-gradient-editor',
  standalone: true,
  templateUrl: './gradient-editor.component.html',
  styleUrl: './gradient-editor.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GradientEditorComponent {
  protected readonly themeService = inject(ThemeService);

  protected readonly maxStops = MAX_GRADIENT_STOPS;
  protected readonly minStops = MIN_GRADIENT_STOPS;

  protected readonly selectedStopId = signal<string>('');
  protected readonly hexInput = signal<string>('#f97316');
  protected readonly hsv = signal<HsvColor>({ h: 25, s: 91, v: 98 });
  protected readonly isDraggingCanvas = signal<boolean>(false);
  protected readonly draggingTrackStopId = signal<string | null>(null);
  protected readonly copiedNotice = signal<string | null>(null);
  protected readonly presetNameInput = signal<string>('');

  protected readonly quickSwatches: readonly SwatchPreset[] = [
    { label: 'Khaojai Deep', color: '#0369a1' },
    { label: 'Khaojai Primary', color: '#0284c7' },
    { label: 'Khaojai Cyan', color: '#06b6d4' },
    { label: 'Sunset Orange', color: '#f97316' },
    { label: 'Emerald', color: '#059669' },
    { label: 'Royal Indigo', color: '#4f46e5' },
    { label: 'Amber Gold', color: '#f59e0b' },
    { label: 'Slate Dark', color: '#0f172a' },
  ];

  protected readonly anglePresets: readonly number[] = [0, 45, 90, 135, 180];

  protected readonly stops = computed(() => this.themeService.gradientStops());

  protected readonly selectedStop = computed<GradientStop | null>(() => {
    const allStops = this.stops();
    const currentId = this.selectedStopId();
    for (const stop of allStops) {
      if (stop.id === currentId) {
        return stop;
      }
    }
    return allStops[0] ?? null;
  });

  protected readonly huePureColor = computed<string>(() => {
    return this.hsvToHex(this.hsv().h, 100, 100);
  });

  protected readonly trackPreviewCss = computed<string>(() => {
    return this.themeService.buildGradientCss('linear', 90, this.stops());
  });

  protected readonly rgbLabel = computed<string>(() => {
    const active = this.selectedStop();
    if (!active) {
      return 'rgb(0, 0, 0)';
    }
    const { r, g, b } = this.hexToRgb(active.color);
    return `rgb(${r}, ${g}, ${b})`;
  });

  constructor() {
    effect(() => {
      const allStops = this.stops();
      const currentId = this.selectedStopId();
      const exists = allStops.some((s) => s.id === currentId);
      if (!exists && allStops.length > 0) {
        const first = allStops[0];
        this.selectedStopId.set(first.id);
        this.syncPickerFromHex(first.color);
      }
    });
  }

  protected selectStop(stop: GradientStop): void {
    this.selectedStopId.set(stop.id);
    this.syncPickerFromHex(stop.color);
  }

  protected addStop(position = 50): void {
    const current = this.stops();
    if (current.length >= MAX_GRADIENT_STOPS) {
      return;
    }

    const activeColor = this.selectedStop()?.color ?? '#0ea5e9';
    const newStop: GradientStop = {
      id: `stop-${Date.now()}-${current.length + 1}`,
      color: activeColor,
      position: Math.max(0, Math.min(100, Math.round(position))),
    };

    const nextStops = [...current, newStop];
    this.saveAndApply(this.themeService.gradientType(), this.themeService.gradientAngle(), nextStops);
    this.selectedStopId.set(newStop.id);
    this.syncPickerFromHex(newStop.color);
  }

  protected removeSelectedStop(): void {
    const current = this.stops();
    if (current.length <= MIN_GRADIENT_STOPS) {
      return;
    }

    const active = this.selectedStop();
    if (!active) {
      return;
    }

    const nextStops = current.filter((s) => s.id !== active.id);
    this.saveAndApply(this.themeService.gradientType(), this.themeService.gradientAngle(), nextStops);

    const fallback = nextStops[0];
    if (fallback) {
      this.selectedStopId.set(fallback.id);
      this.syncPickerFromHex(fallback.color);
    }
  }

  protected setGradientType(type: GradientType): void {
    this.saveAndApply(type, this.themeService.gradientAngle(), this.stops());
  }

  protected setAngle(angle: number): void {
    this.saveAndApply(this.themeService.gradientType(), angle, this.stops());
  }

  protected onAngleInput(event: Event): void {
    const value = Number((event.target as HTMLInputElement).value);
    if (!Number.isNaN(value)) {
      this.setAngle(value);
    }
  }

  protected onStopPositionInput(event: Event): void {
    const active = this.selectedStop();
    if (!active) {
      return;
    }
    const pos = Number((event.target as HTMLInputElement).value);
    if (Number.isNaN(pos)) {
      return;
    }
    this.updateStop(active.id, active.color, pos);
  }

  protected onHueInput(event: Event): void {
    const hue = Number((event.target as HTMLInputElement).value);
    if (Number.isNaN(hue)) {
      return;
    }
    const current = this.hsv();
    const nextHsv: HsvColor = { h: hue, s: current.s, v: current.v };
    this.hsv.set(nextHsv);
    const hex = this.hsvToHex(nextHsv.h, nextHsv.s, nextHsv.v);
    this.hexInput.set(hex);
    const active = this.selectedStop();
    if (active) {
      this.updateStop(active.id, hex, active.position);
    }
  }

  protected onHexFieldInput(event: Event): void {
    const raw = (event.target as HTMLInputElement).value.trim();
    this.hexInput.set(raw);
    if (/^#[0-9a-fA-F]{6}$/.test(raw)) {
      const normalized = raw.toLowerCase();
      this.hsv.set(this.hexToHsv(normalized));
      const active = this.selectedStop();
      if (active) {
        this.updateStop(active.id, normalized, active.position);
      }
    }
  }

  protected onNativeColorPick(event: Event): void {
    const hex = (event.target as HTMLInputElement).value.toLowerCase();
    this.applyColorToSelectedStop(hex);
  }

  protected applySwatch(color: string): void {
    this.applyColorToSelectedStop(color);
  }

  protected loadKhaojaiGradient(): void {
    this.themeService.setAccent('khaojai');
    const first = KHAOJAI_IT_GRADIENT_STOPS[0];
    if (first) {
      this.selectedStopId.set(first.id);
      this.syncPickerFromHex(first.color);
    }
  }

  protected applyGradientToTheme(): void {
    this.themeService.applyCustomGradient();
  }

  protected copyCss(): void {
    const cssValue = `background: ${this.themeService.customGradientCss()};`;
    if (typeof navigator !== 'undefined' && navigator.clipboard) {
      navigator.clipboard.writeText(cssValue).then(() => {
        this.copiedNotice.set('คัดลอก CSS แล้ว');
        setTimeout(() => this.copiedNotice.set(null), 2000);
      });
    }
  }

  protected onCanvasPointerDown(event: PointerEvent): void {
    const target = event.currentTarget as HTMLElement;
    target.setPointerCapture(event.pointerId);
    this.isDraggingCanvas.set(true);
    this.updateSvFromPointer(event, target);
  }

  protected onCanvasPointerMove(event: PointerEvent): void {
    if (!this.isDraggingCanvas()) {
      return;
    }
    const target = event.currentTarget as HTMLElement;
    this.updateSvFromPointer(event, target);
  }

  protected onCanvasPointerUp(event: PointerEvent): void {
    if (!this.isDraggingCanvas()) {
      return;
    }
    const target = event.currentTarget as HTMLElement;
    if (target.hasPointerCapture(event.pointerId)) {
      target.releasePointerCapture(event.pointerId);
    }
    this.isDraggingCanvas.set(false);
  }

  protected onTrackClick(event: MouseEvent): void {
    if (this.draggingTrackStopId() !== null) {
      return;
    }
    if (this.stops().length >= MAX_GRADIENT_STOPS) {
      return;
    }
    const track = event.currentTarget as HTMLElement;
    const rect = track.getBoundingClientRect();
    if (rect.width <= 0) {
      return;
    }
    const ratio = (event.clientX - rect.left) / rect.width;
    const pos = Math.max(0, Math.min(100, Math.round(ratio * 100)));
    this.addStop(pos);
  }

  protected onThumbPointerDown(event: PointerEvent, stop: GradientStop): void {
    event.stopPropagation();
    this.selectStop(stop);
    const thumb = event.currentTarget as HTMLElement;
    thumb.setPointerCapture(event.pointerId);
    this.draggingTrackStopId.set(stop.id);
  }

  protected onThumbPointerMove(event: PointerEvent, stop: GradientStop): void {
    if (this.draggingTrackStopId() !== stop.id) {
      return;
    }
    const thumb = event.currentTarget as HTMLElement;
    const track = thumb.parentElement;
    if (!track) {
      return;
    }
    const rect = track.getBoundingClientRect();
    if (rect.width <= 0) {
      return;
    }
    const ratio = (event.clientX - rect.left) / rect.width;
    const pos = Math.max(0, Math.min(100, Math.round(ratio * 100)));
    this.updateStop(stop.id, stop.color, pos);
  }

  protected onThumbPointerUp(event: PointerEvent): void {
    const thumb = event.currentTarget as HTMLElement;
    if (thumb.hasPointerCapture(event.pointerId)) {
      thumb.releasePointerCapture(event.pointerId);
    }
    this.draggingTrackStopId.set(null);
  }

  private updateSvFromPointer(event: PointerEvent, element: HTMLElement): void {
    const rect = element.getBoundingClientRect();
    if (rect.width <= 0 || rect.height <= 0) {
      return;
    }
    const xRatio = Math.max(0, Math.min(1, (event.clientX - rect.left) / rect.width));
    const yRatio = Math.max(0, Math.min(1, (event.clientY - rect.top) / rect.height));
    const saturation = Math.round(xRatio * 100);
    const value = Math.round((1 - yRatio) * 100);

    const nextHsv: HsvColor = { h: this.hsv().h, s: saturation, v: value };
    this.hsv.set(nextHsv);
    const hex = this.hsvToHex(nextHsv.h, nextHsv.s, nextHsv.v);
    this.hexInput.set(hex);

    const active = this.selectedStop();
    if (active) {
      this.updateStop(active.id, hex, active.position);
    }
  }

  private applyColorToSelectedStop(hex: string): void {
    this.syncPickerFromHex(hex);
    const active = this.selectedStop();
    if (active) {
      this.updateStop(active.id, hex, active.position);
    }
  }

  private updateStop(id: string, color: string, position: number): void {
    const nextStops = this.stops().map((stop) => {
      if (stop.id === id) {
        return { id: stop.id, color, position: Math.max(0, Math.min(100, Math.round(position))) };
      }
      return stop;
    });
    this.saveAndApply(this.themeService.gradientType(), this.themeService.gradientAngle(), nextStops);
  }

  private saveAndApply(
    type: GradientType,
    angle: number,
    stops: readonly GradientStop[],
  ): void {
    this.themeService.setGradientConfig(type, angle, stops);
    if (this.themeService.accent() !== 'custom') {
      this.themeService.applyCustomGradient();
    }
  }

  private syncPickerFromHex(hex: string): void {
    this.hexInput.set(hex);
    this.hsv.set(this.hexToHsv(hex));
  }

  protected saveCurrentPreset(): void {
    this.themeService.saveCurrentGradient(this.presetNameInput());
    this.presetNameInput.set('');
  }

  protected applySavedPreset(preset: SavedGradientPreset): void {
    this.themeService.applySavedGradient(preset);
  }

  protected deleteSavedPreset(id: string, event: Event): void {
    event.stopPropagation();
    this.themeService.deleteSavedGradient(id);
  }

  private hexToRgb(hex: string): { r: number; g: number; b: number } {
    const clean = hex.replace('#', '');
    if (clean.length !== 6) {
      return { r: 249, g: 115, b: 22 };
    }
    const r = parseInt(clean.slice(0, 2), 16);
    const g = parseInt(clean.slice(2, 4), 16);
    const b = parseInt(clean.slice(4, 6), 16);
    return {
      r: Number.isNaN(r) ? 0 : r,
      g: Number.isNaN(g) ? 0 : g,
      b: Number.isNaN(b) ? 0 : b,
    };
  }

  private hexToHsv(hex: string): HsvColor {
    const { r, g, b } = this.hexToRgb(hex);
    const rn = r / 255;
    const gn = g / 255;
    const bn = b / 255;

    const max = Math.max(rn, gn, bn);
    const min = Math.min(rn, gn, bn);
    const delta = max - min;

    let h = 0;
    if (delta !== 0) {
      if (max === rn) {
        h = ((gn - bn) / delta) % 6;
      } else if (max === gn) {
        h = (bn - rn) / delta + 2;
      } else {
        h = (rn - gn) / delta + 4;
      }
      h = Math.round(h * 60);
      if (h < 0) {
        h += 360;
      }
    }

    const s = max === 0 ? 0 : Math.round((delta / max) * 100);
    const v = Math.round(max * 100);
    return { h, s, v };
  }

  private hsvToHex(h: number, s: number, v: number): string {
    const sn = s / 100;
    const vn = v / 100;
    const c = vn * sn;
    const x = c * (1 - Math.abs(((h / 60) % 2) - 1));
    const m = vn - c;

    let rp = 0;
    let gp = 0;
    let bp = 0;

    if (h < 60) {
      rp = c;
      gp = x;
    } else if (h < 120) {
      rp = x;
      gp = c;
    } else if (h < 180) {
      gp = c;
      bp = x;
    } else if (h < 240) {
      gp = x;
      bp = c;
    } else if (h < 300) {
      rp = x;
      bp = c;
    } else {
      rp = c;
      bp = x;
    }

    const toHex = (val: number): string =>
      Math.round((val + m) * 255)
        .toString(16)
        .padStart(2, '0');

    return `#${toHex(rp)}${toHex(gp)}${toHex(bp)}`;
  }
}
