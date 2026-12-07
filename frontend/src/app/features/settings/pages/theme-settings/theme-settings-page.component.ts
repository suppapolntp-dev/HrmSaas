import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import {
  ThemeAccent,
  ThemeDensity,
  ThemePreference,
  ThemeService,
} from '../../../../core/theme/theme.service';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import { GradientEditorComponent } from '../../ui/gradient-editor/gradient-editor.component';

interface ThemeModeOption {
  readonly value: ThemePreference;
  readonly label: string;
  readonly description: string;
}

interface ThemeAccentOption {
  readonly value: ThemeAccent;
  readonly label: string;
  readonly description: string;
}

interface ThemeDensityOption {
  readonly value: ThemeDensity;
  readonly label: string;
  readonly description: string;
}

@Component({
  selector: 'app-theme-settings-page',
  standalone: true,
  imports: [StatusIndicatorComponent, GradientEditorComponent],
  templateUrl: './theme-settings-page.component.html',
  styleUrl: './theme-settings-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ThemeSettingsPageComponent {
  protected readonly themeService = inject(ThemeService);

  protected readonly feedbackMessage = signal<string | null>(null);
  protected readonly activeTab = signal<'appearance' | 'gradient'>('appearance');

  protected readonly modeOptions: readonly ThemeModeOption[] = [
    {
      value: 'light',
      label: 'โหมดสว่าง (Light)',
      description: 'พื้นหลังสว่าง คมชัด อ่านง่ายสำหรับงานเอกสารและตารางข้อมูล',
    },
    {
      value: 'dark',
      label: 'โหมดมืด (Dark)',
      description: 'ลดแสงสะท้อน ถนอมสายตาในสภาพแวดล้อมแสงน้อย',
    },
    {
      value: 'system',
      label: 'ตามระบบปฏิบัติการ (System)',
      description: 'ปรับเปลี่ยนโหมดอัตโนมัติตามการตั้งค่าของอุปกรณ์',
    },
  ];

  protected readonly accentOptions: readonly ThemeAccentOption[] = [
    {
      value: 'blue',
      label: 'Apple Blue',
      description: 'สีน้ำเงินมาตรฐานสไตล์ apple.com คมชัดและสบายตา (ค่าเริ่มต้น)',
    },
    {
      value: 'graphite',
      label: 'Monochrome Graphite',
      description: 'โทนขาว-ดำมินิมอล นิ่ง สุขุม เน้นตัวอักษรและพื้นที่ว่าง',
    },
    {
      value: 'orange',
      label: 'Sunset Orange',
      description: 'โทนส้มพลังบวก โดดเด่น ชัดเจนในจุดสำคัญ',
    },
    {
      value: 'emerald',
      label: 'Emerald Green',
      description: 'โทนเขียว สบายตา เหมาะกับงานวิเคราะห์และบัญชี',
    },
    {
      value: 'indigo',
      label: 'Royal Indigo',
      description: 'โทนน้ำเงินคราม ทันสมัย มีมิติ',
    },
    {
      value: 'khaojai',
      label: 'Khaojai IT',
      description: 'ชุดสี Tech Blue & Cyan สำหรับองค์กรสายเทคโนโลยี (3 เฉด Gradient)',
    },
    {
      value: 'custom',
      label: 'Custom Gradient',
      description: 'ใช้เฉดสีที่ผสมเองจาก Gradient Editor (สูงสุด 6 เฉดสี)',
    },
  ];

  protected readonly densityOptions: readonly ThemeDensityOption[] = [
    {
      value: 'comfortable',
      label: 'มาตรฐาน (Comfortable)',
      description: 'ระยะห่างโปร่งสบายตา เหมาะกับการใช้งานทั่วไป',
    },
    {
      value: 'compact',
      label: 'กระชับ (Compact)',
      description: 'ลดช่องไฟเพื่อให้แสดงแถวตารางและข้อมูลได้มากขึ้นในหนึ่งหน้าจอ',
    },
  ];

  protected selectPreference(preference: ThemePreference): void {
    this.themeService.setPreference(preference);
    this.feedbackMessage.set('บันทึกโหมดการแสดงผลแล้ว');
  }

  protected selectAccent(accent: ThemeAccent): void {
    this.themeService.setAccent(accent);
    this.feedbackMessage.set('บันทึกชุดสีหลักแล้ว');
  }

  protected selectDensity(density: ThemeDensity): void {
    this.themeService.setDensity(density);
    this.feedbackMessage.set('บันทึกความหนาแน่นหน้าจอแล้ว');
  }

  protected selectTab(tab: 'appearance' | 'gradient'): void {
    this.activeTab.set(tab);
  }

  protected getActiveAccentLabel(): string {
    const current = this.themeService.accent();
    for (const opt of this.accentOptions) {
      if (opt.value === current) return opt.label;
    }
    return current;
  }

  protected resetDefaults(): void {
    this.themeService.resetToDefaults();
    this.feedbackMessage.set('รีเซ็ตการตั้งค่าธีมเป็นค่าเริ่มต้นแล้ว');
  }
}
