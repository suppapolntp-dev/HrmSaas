import { ChangeDetectionStrategy, Component, OnDestroy, computed, inject, signal } from '@angular/core';
import {
  ThemeAccent,
  ThemeChartColors,
  ThemeDensity,
  ThemeFontSize,
  ThemePreference,
  ThemeService,
  ThemeTextColors,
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
export class ThemeSettingsPageComponent implements OnDestroy {
  protected readonly themeService = inject(ThemeService);

  protected readonly feedbackMessage = signal<string | null>(null);
  protected readonly activeTab = signal<'appearance' | 'gradient' | 'typography'>('appearance');
  protected readonly selectedTextUsageKey = signal<keyof ThemeTextColors>('textPrimary');
  protected readonly selectedChartUsageKey = signal<keyof ThemeChartColors>('series1');

  ngOnDestroy(): void {
    if (this.themeService.hasPendingChanges()) {
      this.themeService.revertUncommittedChanges();
    }
  }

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
      value: 'graphite',
      label: 'Monochrome Graphite',
      description: 'โทนขาว-ดำมินิมอล นิ่ง สุขุม เน้นตัวอักษรและพื้นที่ว่าง (ค่าเริ่มต้น)',
    },
    {
      value: 'blue',
      label: 'Apple Blue',
      description: 'สีน้ำเงินมาตรฐานสไตล์ apple.com คมชัดและสบายตา',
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
      value: 'custom',
      label: 'Custom Gradient',
      description: 'ใช้เฉดสีที่ผสมเองจาก Gradient Editor (สูงสุด 6 เฉดสี)',
    },
  ];

  protected readonly textColorFields: readonly {
    key: keyof ThemeTextColors;
    label: string;
    fallbackHex: string;
    usedInPages: readonly string[];
  }[] = [
    {
      key: 'textPrimary',
      label: 'สีข้อความหลัก (Primary Text)',
      fallbackHex: '#18181b',
      usedInPages: ['หัวข้อหลักทุกหน้า (Page Title)', 'แดชบอร์ดพนักงาน', 'ทำเนียบพนักงาน', 'ตารางข้อมูล (DataTable)'],
    },
    {
      key: 'textSecondary',
      label: 'สีข้อความรอง (Secondary Text)',
      fallbackHex: '#52525b',
      usedInPages: ['คำอธิบายหัวข้อ (Subtitle)', 'ป้ายชื่อฟิลด์ฟอร์ม', 'รายละเอียดสลิปเงินเดือน', 'โปรไฟล์ 360°'],
    },
    {
      key: 'textMuted',
      label: 'สีข้อความรองจาง (Muted / Hint)',
      fallbackHex: '#71717a',
      usedInPages: ['วันที่/เวลาในตาราง', 'Placeholder ช่องค้นหา', 'ข้อความ Empty State', 'Footer แบ่งหน้า'],
    },
    {
      key: 'textBrand',
      label: 'สีข้อความลิงก์ / แบรนด์ (Brand)',
      fallbackHex: '#0071e3',
      usedInPages: ['ลิงก์โปรไฟล์ 360°', 'รหัสพนักงาน/สาขาที่เน้น', 'แถบไฮไลต์เมนูที่เลือก'],
    },
    {
      key: 'statusSuccess',
      label: 'สถานะ: อนุมัติแล้ว / ปกติ (Success)',
      fallbackHex: '#15803d',
      usedInPages: ['การลาของฉัน', 'เวลาทำงาน (เข้างานปกติ)', 'กล่องอนุมัติ', 'สลิปเงินเดือน (จ่ายแล้ว)'],
    },
    {
      key: 'statusWarning',
      label: 'สถานะ: รออนุมัติ / มาสาย (Warning)',
      fallbackHex: '#b45309',
      usedInPages: ['คำขอรออนุมัติ (แดชบอร์ด/กล่องอนุมัติ)', 'เวลาทำงาน (มาสาย)', 'วันลาคงเหลือที่รออนุมัติ'],
    },
    {
      key: 'statusDanger',
      label: 'สถานะ: ไม่อนุมัติ / ขาดงาน (Danger)',
      fallbackHex: '#dc2626',
      usedInPages: ['คำขอถูกปฏิเสธ', 'ลืมลงเวลา / ขาดงาน', 'วันหยุดราชการในปฏิทินบริษัท'],
    },
    {
      key: 'statusInfo',
      label: 'สถานะ: กำลังดำเนินการ (Info)',
      fallbackHex: '#0284c7',
      usedInPages: ['ทรัพย์สินที่มอบหมาย (ASSIGNED)', 'หลักสูตรที่เปิดสอน', 'ปฏิทินกิจกรรมบริษัท'],
    },
    {
      key: 'statusNeutral',
      label: 'สถานะ: ทั่วไป / ร่าง (Neutral)',
      fallbackHex: '#52525b',
      usedInPages: ['ร่างงวดเงินเดือน', 'นโยบายปิดใช้งาน', 'รายการประวัติทั่วไป'],
    },
  ];

  protected readonly chartColorFields: readonly {
    key: keyof ThemeChartColors;
    label: string;
    fallbackHex: string;
    usedInPages: readonly string[];
  }[] = [
    {
      key: 'series1',
      label: 'กราฟชุดที่ 1 (Primary Series)',
      fallbackHex: '#18181b',
      usedInPages: ['Donut วันลาคงเหลือ (ลำดับ 1)', 'กราฟมาทำงานตรงเวลา (30 วัน)', 'Workforce Intelligence & Analytics'],
    },
    {
      key: 'series2',
      label: 'กราฟชุดที่ 2 (Secondary Series)',
      fallbackHex: '#0284c7',
      usedInPages: ['Donut วันลาคงเหลือ (ลำดับ 2)', 'กราฟแท่งเงินเดือนย้อนหลัง', 'ปฏิทินวันทำงานปกติ'],
    },
    {
      key: 'series3',
      label: 'กราฟชุดที่ 3 (Success Series)',
      fallbackHex: '#15803d',
      usedInPages: ['Donut วันลาคงเหลือ (ลำดับ 3)', 'สัดส่วนพนักงานประจำ', 'อัตราเข้าเรียนจบหลักสูตร'],
    },
    {
      key: 'series4',
      label: 'กราฟชุดที่ 4 (Warning Series)',
      fallbackHex: '#b45309',
      usedInPages: ['Donut วันลาคงเหลือ (ลำดับ 4)', 'กราฟมาสาย / OT', 'วันหยุดบริษัทใน Donut ปฏิทิน'],
    },
    {
      key: 'series5',
      label: 'กราฟชุดที่ 5 (Neutral Series)',
      fallbackHex: '#71717a',
      usedInPages: ['Donut วันลาคงเหลือ (ลำดับ 5)', 'วันหยุดประจำสัปดาห์', 'หมวดหมู่สำรองใน Analytics'],
    },
  ];

  protected readonly selectedTextUsage = computed(() => {
    const key = this.selectedTextUsageKey();
    return this.textColorFields.find((f) => f.key === key) ?? this.textColorFields[0];
  });

  protected readonly selectedChartUsage = computed(() => {
    const key = this.selectedChartUsageKey();
    return this.chartColorFields.find((f) => f.key === key) ?? this.chartColorFields[0];
  });

  protected readonly fontSizeOptions: readonly {
    value: ThemeFontSize;
    px: number;
    label: string;
  }[] = [
    { value: 'xs', px: 13, label: 'เล็ก' },
    { value: 'sm', px: 14, label: 'กระชับ' },
    { value: 'md', px: 15, label: 'มาตรฐาน' },
    { value: 'lg', px: 16, label: 'ใหญ่' },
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

  protected getTextColorValue(key: keyof ThemeTextColors, fallbackHex: string): string {
    return this.themeService.textColors()[key] ?? fallbackHex;
  }

  protected selectTextUsage(key: keyof ThemeTextColors): void {
    this.selectedTextUsageKey.set(key);
  }

  protected onTextColorChange(key: keyof ThemeTextColors, event: Event): void {
    const val = (event.target as HTMLInputElement).value;
    this.selectedTextUsageKey.set(key);
    this.themeService.setTextColor(key, val);
    this.feedbackMessage.set('แสดงตัวอย่างสีตัวอักษรแล้ว — กด "ยืนยันการใช้งาน" เพื่อบันทึกถาวร');
  }

  protected resetTextColors(): void {
    this.themeService.resetTextColors();
    this.feedbackMessage.set('คืนค่าสีตัวอักษรและสีสถานะเริ่มต้นแล้ว (กดยืนยันการใช้งานเพื่อบันทึก)');
  }

  protected getChartColorValue(key: keyof ThemeChartColors, fallbackHex: string): string {
    return this.themeService.chartColors()[key] ?? fallbackHex;
  }

  protected selectChartUsage(key: keyof ThemeChartColors): void {
    this.selectedChartUsageKey.set(key);
  }

  protected onChartColorChange(key: keyof ThemeChartColors, event: Event): void {
    const val = (event.target as HTMLInputElement).value;
    this.selectedChartUsageKey.set(key);
    this.themeService.setChartColor(key, val);
    this.feedbackMessage.set('แสดงตัวอย่างสีกราฟแล้ว — กด "ยืนยันการใช้งาน" เพื่อบันทึกถาวร');
  }

  protected resetChartColors(): void {
    this.themeService.resetChartColors();
    this.feedbackMessage.set('คืนค่าสีกราฟเริ่มต้นแล้ว (กดยืนยันการใช้งานเพื่อบันทึก)');
  }

  protected confirmChanges(): void {
    this.themeService.confirmThemeChanges();
    this.feedbackMessage.set('ยืนยันและบันทึกการตั้งค่าธีมเรียบร้อยแล้ว');
  }

  protected selectFontSize(size: ThemeFontSize): void {
    this.themeService.setFontSize(size);
    this.feedbackMessage.set('บันทึกขนาดตัวอักษรแล้ว');
  }

  protected selectDensity(density: ThemeDensity): void {
    this.themeService.setDensity(density);
    this.feedbackMessage.set('บันทึกความหนาแน่นหน้าจอแล้ว');
  }

  protected selectTab(tab: 'appearance' | 'gradient' | 'typography'): void {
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
