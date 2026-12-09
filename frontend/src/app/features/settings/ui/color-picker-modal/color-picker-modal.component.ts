import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  input,
  output,
  signal,
} from '@angular/core';
import { ModalDialogComponent } from '../../../../shared/ui/modal-dialog/modal-dialog.component';

interface HsvColor {
  h: number;
  s: number;
  v: number;
}

@Component({
  selector: 'app-color-picker-modal',
  standalone: true,
  imports: [ModalDialogComponent],
  templateUrl: './color-picker-modal.component.html',
  styleUrl: './color-picker-modal.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ColorPickerModalComponent {
  readonly isOpen = input<boolean>(false);
  readonly title = input<string>('เลือกสี');
  readonly subtitle = input<string | null>(null);
  readonly initialHex = input<string>('#4b6b94');

  readonly colorApplied = output<string>();
  readonly closed = output<void>();

  protected readonly hue = signal<number>(214);
  protected readonly sat = signal<number>(50);
  protected readonly val = signal<number>(58);
  protected readonly hexDraft = signal<string>('#4b6b94');

  protected readonly pureHueHex = computed(() => hsvToHex(this.hue(), 100, 100));
  protected readonly activeHex = computed(() => hsvToHex(this.hue(), this.sat(), this.val()));

  protected readonly curatedSwatches: readonly string[] = [
    '#26292e',
    '#525866',
    '#78808f',
    '#4b6b94',
    '#5c8aa6',
    '#3d7a99',
    '#2f7d5b',
    '#4a8b71',
    '#b77932',
    '#c48a47',
    '#b84a4a',
    '#8b95a5',
  ];

  private isDraggingPad = false;

  constructor() {
    effect(() => {
      if (!this.isOpen()) {
        return;
      }
      const hex = normalizeHex(this.initialHex()) ?? '#4b6b94';
      const hsv = hexToHsv(hex);
      this.hue.set(hsv.h);
      this.sat.set(hsv.s);
      this.val.set(hsv.v);
      this.hexDraft.set(hex);
    });
  }

  protected onPadPointerDown(event: PointerEvent): void {
    const el = event.currentTarget as HTMLElement;
    el.setPointerCapture(event.pointerId);
    this.isDraggingPad = true;
    this.updateSvFromPointer(event, el);
  }

  protected onPadPointerMove(event: PointerEvent): void {
    if (!this.isDraggingPad) {
      return;
    }
    const el = event.currentTarget as HTMLElement;
    this.updateSvFromPointer(event, el);
  }

  protected onPadPointerUp(): void {
    this.isDraggingPad = false;
  }

  protected onHueInput(event: Event): void {
    const raw = Number((event.target as HTMLInputElement).value);
    this.hue.set(Math.min(360, Math.max(0, raw)));
    this.hexDraft.set(this.activeHex());
  }

  protected onHexInput(event: Event): void {
    const raw = (event.target as HTMLInputElement).value;
    this.hexDraft.set(raw);
    const norm = normalizeHex(raw);
    if (norm) {
      const hsv = hexToHsv(norm);
      this.hue.set(hsv.h);
      this.sat.set(hsv.s);
      this.val.set(hsv.v);
    }
  }

  protected selectSwatch(hex: string): void {
    const hsv = hexToHsv(hex);
    this.hue.set(hsv.h);
    this.sat.set(hsv.s);
    this.val.set(hsv.v);
    this.hexDraft.set(hex);
  }

  protected applyColor(): void {
    this.colorApplied.emit(this.activeHex());
  }

  private updateSvFromPointer(event: PointerEvent, el: HTMLElement): void {
    const rect = el.getBoundingClientRect();
    const x = Math.min(rect.width, Math.max(0, event.clientX - rect.left));
    const y = Math.min(rect.height, Math.max(0, event.clientY - rect.top));
    this.sat.set(Math.round((x / rect.width) * 100));
    this.val.set(Math.round((1 - y / rect.height) * 100));
    this.hexDraft.set(this.activeHex());
  }
}

function normalizeHex(inputHex: string): string | null {
  const trimmed = inputHex.trim();
  const match = /^#?([0-9a-fA-F]{6})$/.exec(trimmed);
  return match ? `#${match[1].toLowerCase()}` : null;
}

function hexToHsv(hex: string): HsvColor {
  const clean = hex.replace('#', '');
  const r = parseInt(clean.slice(0, 2), 16) / 255;
  const g = parseInt(clean.slice(2, 4), 16) / 255;
  const b = parseInt(clean.slice(4, 6), 16) / 255;

  const max = Math.max(r, g, b);
  const min = Math.min(r, g, b);
  const d = max - min;

  let h = 0;
  if (d !== 0) {
    if (max === r) {
      h = ((g - b) / d) % 6;
    } else if (max === g) {
      h = (b - r) / d + 2;
    } else {
      h = (r - g) / d + 4;
    }
    h = Math.round(h * 60);
    if (h < 0) h += 360;
  }

  const s = max === 0 ? 0 : Math.round((d / max) * 100);
  const v = Math.round(max * 100);
  return { h, s, v };
}

function hsvToHex(h: number, s: number, v: number): string {
  const sn = s / 100;
  const vn = v / 100;
  const c = vn * sn;
  const x = c * (1 - Math.abs(((h / 60) % 2) - 1));
  const m = vn - c;

  let r1 = 0;
  let g1 = 0;
  let b1 = 0;
  if (h < 60) {
    r1 = c; g1 = x; b1 = 0;
  } else if (h < 120) {
    r1 = x; g1 = c; b1 = 0;
  } else if (h < 180) {
    r1 = 0; g1 = c; b1 = x;
  } else if (h < 240) {
    r1 = 0; g1 = x; b1 = c;
  } else if (h < 300) {
    r1 = x; g1 = 0; b1 = c;
  } else {
    r1 = c; g1 = 0; b1 = x;
  }

  const toHex = (n: number): string =>
    Math.round((n + m) * 255)
      .toString(16)
      .padStart(2, '0');

  return `#${toHex(r1)}${toHex(g1)}${toHex(b1)}`;
}
