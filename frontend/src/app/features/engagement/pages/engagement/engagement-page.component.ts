import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { ProblemDetails } from '../../../../shared/models/api-response.model';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { SlideDrawerComponent } from '../../../../shared/ui/slide-drawer/slide-drawer.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { StatusIndicatorComponent } from '../../../../shared/ui/status-indicator/status-indicator.component';
import { applyProblemDetailsErrors } from '../../../../shared/utils/form-error.helper';
import { formatThaiDateTime } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { EmployeesService } from '../../../employees/data-access/employees.service';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { EngagementService } from '../../data-access/engagement.service';
import {
  EmployeeRecognitionDto,
  MyEngagementSummaryDto,
  RecognitionBadgeDto,
} from '../../models/engagement.models';

type DrawerKind = 'send' | 'badge' | null;

@Component({
  selector: 'app-engagement-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    StateContainerComponent,
    StatusIndicatorComponent,
    SlideDrawerComponent,
    FormFieldComponent,
    SelectDropdownComponent,
  ],
  templateUrl: './engagement-page.component.html',
  styleUrl: './engagement-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EngagementPageComponent implements OnInit {
  private readonly engagementService = inject(EngagementService);
  private readonly employeesService = inject(EmployeesService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly summary = signal<MyEngagementSummaryDto | null>(null);
  readonly feed = signal<EmployeeRecognitionDto[]>([]);
  readonly badges = signal<RecognitionBadgeDto[]>([]);
  readonly employees = signal<EmployeeListItemDto[]>([]);

  readonly recipientOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'เลือกพนักงาน' },
    ...this.employees().map((emp) => ({
      value: emp.id,
      label: `${emp.employeeCode} - ${emp.firstName} ${emp.lastName}`,
    })),
  ]);

  readonly badgeOptions = computed<SelectDropdownOption[]>(() =>
    this.badges().map((b) => ({
      value: b.id,
      label: `${b.name} (+${b.pointsReward} คะแนน)`,
    })),
  );

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly activeDrawer = signal<DrawerKind>(null);
  readonly isSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('engagement.manage'));

  readonly coreValueStats = computed(() => {
    const items = this.feed();
    if (items.length === 0) return [];
    const counts = new Map<string, number>();
    for (const item of items) {
      const key = item.coreValue.trim() || 'ทั่วไป';
      counts.set(key, (counts.get(key) ?? 0) + 1);
    }
    const list: { coreValue: string; count: number; percent: number }[] = [];
    counts.forEach((count, coreValue) => {
      list.push({
        coreValue,
        count,
        percent: Math.round((count / items.length) * 100),
      });
    });
    return list.sort((a, b) => b.count - a.count);
  });

  readonly topRecipients = computed(() => {
    const items = this.feed();
    const map = new Map<string, { name: string; points: number; count: number }>();
    for (const item of items) {
      const existing = map.get(item.recipientName);
      if (existing) {
        existing.points += item.pointsAwarded;
        existing.count += 1;
      } else {
        map.set(item.recipientName, {
          name: item.recipientName,
          points: item.pointsAwarded,
          count: 1,
        });
      }
    }
    return Array.from(map.values())
      .sort((a, b) => b.points - a.points)
      .slice(0, 5)
      .map((r) => ({ ...r, initials: this.getInitials(r.name) }));
  });

  readonly sendForm = this.formBuilder.nonNullable.group({
    recipientEmployeeId: ['', [Validators.required]],
    badgeId: ['', [Validators.required]],
    message: ['', [Validators.required, Validators.maxLength(500)]],
    isPublic: [true],
  });

  readonly badgeForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    coreValue: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.required, Validators.maxLength(300)]],
    pointsReward: [50, [Validators.required, Validators.min(1)]],
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      summary: this.engagementService.getMySummary(),
      feed: this.engagementService.getFeed(25),
      badges: this.engagementService.getBadges(this.canManage()),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.summary.set(res.summary);
          this.feed.set(res.feed);
          this.badges.set(res.badges);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลการชื่นชมพนักงานได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  openSendDrawer(): void {
    this.formError.set(null);
    this.sendForm.reset({
      recipientEmployeeId: '',
      badgeId: this.badges()[0]?.id ?? '',
      message: '',
      isPublic: true,
    });
    this.loadEmployees();
    this.activeDrawer.set('send');
  }

  openBadgeDrawer(): void {
    this.formError.set(null);
    this.badgeForm.reset({
      code: '',
      name: '',
      coreValue: '',
      description: '',
      pointsReward: 50,
    });
    this.activeDrawer.set('badge');
  }

  submitRecognition(): void {
    if (this.sendForm.invalid) {
      this.sendForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.sendForm.getRawValue();
    this.engagementService
      .sendRecognition({
        recipientEmployeeId: raw.recipientEmployeeId,
        badgeId: raw.badgeId,
        message: raw.message.trim(),
        isPublic: raw.isPublic,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('ส่งคำชื่นชมให้เพื่อนร่วมงานเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.sendForm);
        },
      });
  }

  submitBadge(): void {
    if (this.badgeForm.invalid) {
      this.badgeForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.badgeForm.getRawValue();
    this.engagementService
      .createBadge({
        code: raw.code.trim(),
        name: raw.name.trim(),
        coreValue: raw.coreValue.trim(),
        description: raw.description.trim(),
        pointsReward: Number(raw.pointsReward),
        isActive: true,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างการ์ดความสำเร็จเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.badgeForm);
        },
      });
  }

  formatDateTime(value: string): string {
    return formatThaiDateTime(value);
  }

  getInitials(name: string): string {
    const parts = name.trim().split(/\s+/);
    if (parts.length === 0 || !parts[0]) return '?';
    if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
    return `${parts[0].charAt(0)}${parts[1].charAt(0)}`.toUpperCase();
  }

  private loadEmployees(): void {
    if (this.employees().length > 0) {
      return;
    }
    this.employeesService
      .getEmployees({ page: 1, pageSize: 100 })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.employees.set(res.items),
      });
  }

  private handleFormError(err: unknown, form: FormGroup): void {
    if (err instanceof HttpErrorResponse && err.error) {
      applyProblemDetailsErrors(err.error as ProblemDetails, form);
    }
    this.formError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกข้อมูลได้'));
  }
}
