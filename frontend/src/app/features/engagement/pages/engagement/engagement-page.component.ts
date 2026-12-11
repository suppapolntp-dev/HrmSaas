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
import { StatusIndicatorComponent, StatusTone } from '../../../../shared/ui/status-indicator/status-indicator.component';
import { applyProblemDetailsErrors } from '../../../../shared/utils/form-error.helper';
import { formatThaiDate, formatThaiDateTime } from '../../../../shared/utils/format.helper';
import { LOOKUP_PAGE_SIZE } from '../../../../shared/utils/pagination.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { EmployeesService } from '../../../employees/data-access/employees.service';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { OrganizationService } from '../../../organization/data-access/organization.service';
import { BranchDto } from '../../../organization/models/organization.models';
import { EngagementService } from '../../data-access/engagement.service';
import {
  CompanyAnnouncementDto,
  EmployeeRecognitionDto,
  MyEngagementSummaryDto,
  PulseSurveyDto,
  RecognitionBadgeDto,
} from '../../models/engagement.models';

type EngagementTab = 'feed' | 'announcements' | 'surveys';
type DrawerKind = 'send' | 'badge' | 'announcement' | 'survey' | 'respond' | null;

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
  private readonly organizationService = inject(OrganizationService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly summary = signal<MyEngagementSummaryDto | null>(null);
  readonly feed = signal<EmployeeRecognitionDto[]>([]);
  readonly badges = signal<RecognitionBadgeDto[]>([]);
  readonly announcements = signal<CompanyAnnouncementDto[]>([]);
  readonly surveys = signal<PulseSurveyDto[]>([]);
  readonly employees = signal<EmployeeListItemDto[]>([]);

  readonly activeTab = signal<EngagementTab>('feed');
  readonly selectedSurvey = signal<PulseSurveyDto | null>(null);
  readonly markingReadId = signal<string | null>(null);

  readonly announcementCategoryOptions: SelectDropdownOption[] = [
    { value: 'GENERAL', label: 'ประกาศทั่วไป' },
    { value: 'POLICY', label: 'นโยบายบริษัท' },
    { value: 'HR_UPDATE', label: 'อัปเดตงานบุคคล' },
    { value: 'EVENT', label: 'กิจกรรมองค์กร' },
    { value: 'URGENT', label: 'ประกาศด่วน' },
  ];

  readonly surveyTypeOptions: SelectDropdownOption[] = [
    { value: 'ENPS', label: 'eNPS (ความผูกพันองค์กร)' },
    { value: 'PULSE', label: 'Pulse Survey' },
    { value: 'ONBOARDING', label: 'Onboarding' },
    { value: 'EXIT', label: 'Exit Survey' },
  ];

  readonly enpsScoreOptions: SelectDropdownOption[] = Array.from({ length: 11 }, (_, index) => ({
    value: String(index),
    label: `${index} คะแนน`,
  }));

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
  readonly canManageAnnouncements = computed(() =>
    this.authSessionStore.hasPermission('engagement.announce.manage'),
  );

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

  readonly branches = signal<BranchDto[]>([]);
  readonly branchOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ทุกสาขา (All Branches)' },
    ...this.branches().map((b) => ({ value: b.id, label: b.name })),
  ]);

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
    isActive: [true],
  });

  readonly announcementForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    category: ['GENERAL', [Validators.required]],
    targetBranchId: [''],
    publishedAt: [''],
    expiresAt: [''],
    contentMarkdown: ['', [Validators.required, Validators.maxLength(4000)]],
    isPinned: [false],
    requiresAcknowledgement: [true],
  });

  readonly surveyForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(40)]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(500)]],
    questionPrompt: ['', [Validators.required, Validators.maxLength(500)]],
    surveyType: ['ENPS', [Validators.required]],
    isAnonymous: [true],
    startDate: ['', [Validators.required]],
    endDate: ['', [Validators.required]],
    publishImmediately: [true],
  });

  readonly respondForm = this.formBuilder.nonNullable.group({
    score: ['9', [Validators.required]],
    comment: ['', [Validators.maxLength(1000)]],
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
      announcements: this.engagementService.getAnnouncements(),
      surveys: this.engagementService.getSurveys(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.summary.set(res.summary);
          this.feed.set(res.feed);
          this.badges.set(res.badges);
          this.announcements.set(res.announcements);
          this.surveys.set(res.surveys);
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
      isActive: true,
    });
    this.activeDrawer.set('badge');
  }

  openAnnouncementDrawer(): void {
    this.formError.set(null);
    this.announcementForm.reset({
      code: '',
      title: '',
      category: 'GENERAL',
      targetBranchId: '',
      publishedAt: '',
      expiresAt: '',
      contentMarkdown: '',
      isPinned: false,
      requiresAcknowledgement: true,
    });
    if (this.branches().length === 0) {
      this.organizationService
        .getBranches()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (list) => this.branches.set(list),
          error: () => this.branches.set([]),
        });
    }
    this.activeDrawer.set('announcement');
  }

  openSurveyDrawer(): void {
    this.formError.set(null);
    const today = new Date().toISOString().slice(0, 10);
    this.surveyForm.reset({
      code: '',
      title: '',
      description: '',
      questionPrompt: 'คุณมีแนวโน้มที่จะแนะนำให้เพื่อนมาร่วมงานกับบริษัทนี้มากน้อยเพียงใด (0-10)?',
      surveyType: 'ENPS',
      isAnonymous: true,
      startDate: today,
      endDate: today,
      publishImmediately: true,
    });
    this.activeDrawer.set('survey');
  }

  openRespondDrawer(survey: PulseSurveyDto): void {
    this.formError.set(null);
    this.selectedSurvey.set(survey);
    this.respondForm.reset({
      score: '9',
      comment: '',
    });
    this.activeDrawer.set('respond');
  }

  markAnnouncementRead(announcementId: string): void {
    if (this.markingReadId() !== null) {
      return;
    }
    this.markingReadId.set(announcementId);
    this.engagementService
      .markAnnouncementRead(announcementId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (receipt) => {
          this.markingReadId.set(null);
          this.announcements.update((items) =>
            items.map((item) => {
              if (item.id !== announcementId) {
                return item;
              }
              return {
                ...item,
                readCount: receipt.readCount,
                hasRead: receipt.hasRead,
                acknowledgedAt: receipt.acknowledgedAt,
              };
            }),
          );
          this.feedbackSuccess.set('บันทึกการรับทราบประกาศเรียบร้อยแล้ว');
        },
        error: (err: unknown) => {
          this.markingReadId.set(null);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกการรับทราบประกาศได้'),
          );
        },
      });
  }

  submitAnnouncement(): void {
    if (this.announcementForm.invalid) {
      this.announcementForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.announcementForm.getRawValue();
    this.engagementService
      .createAnnouncement({
        code: raw.code.trim(),
        title: raw.title.trim(),
        category: raw.category,
        contentMarkdown: raw.contentMarkdown.trim(),
        isPinned: raw.isPinned,
        requiresAcknowledgement: raw.requiresAcknowledgement,
        targetBranchId: raw.targetBranchId || null,
        publishedAt: raw.publishedAt ? new Date(raw.publishedAt).toISOString() : null,
        expiresAt: raw.expiresAt ? new Date(raw.expiresAt).toISOString() : null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('เผยแพร่ประกาศบริษัทเรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.announcementForm);
        },
      });
  }

  submitSurvey(): void {
    if (this.surveyForm.invalid) {
      this.surveyForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.surveyForm.getRawValue();
    this.engagementService
      .createSurvey({
        code: raw.code.trim(),
        title: raw.title.trim(),
        description: raw.description.trim(),
        questionPrompt: raw.questionPrompt.trim(),
        surveyType: raw.surveyType,
        isAnonymous: raw.isAnonymous,
        startDate: raw.startDate,
        endDate: raw.endDate,
        publishImmediately: raw.publishImmediately,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.feedbackSuccess.set('สร้างแบบสำรวจ eNPS เรียบร้อยแล้ว');
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.surveyForm);
        },
      });
  }

  submitSurveyResponse(): void {
    const survey = this.selectedSurvey();
    if (!survey) {
      return;
    }
    if (this.respondForm.invalid) {
      this.respondForm.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.formError.set(null);

    const raw = this.respondForm.getRawValue();
    this.engagementService
      .respondToSurvey(survey.id, {
        score: Number(raw.score),
        comment: raw.comment.trim() || null,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.isSubmitting.set(false);
          this.activeDrawer.set(null);
          this.surveys.update((items) =>
            items.map((item) => (item.id === updated.id ? updated : item)),
          );
          this.feedbackSuccess.set('ส่งคำตอบแบบสำรวจเรียบร้อยแล้ว');
        },
        error: (err: unknown) => {
          this.isSubmitting.set(false);
          this.handleFormError(err, this.respondForm);
        },
      });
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
        isActive: raw.isActive,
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

  formatDate(value: string): string {
    return formatThaiDate(value);
  }

  getAnnouncementCategoryLabel(category: string): string {
    switch (category) {
      case 'POLICY':
        return 'นโยบายบริษัท';
      case 'HR_UPDATE':
        return 'อัปเดตงานบุคคล';
      case 'EVENT':
        return 'กิจกรรมองค์กร';
      case 'URGENT':
        return 'ประกาศด่วน';
      default:
        return 'ประกาศทั่วไป';
    }
  }

  getAnnouncementTone(category: string): StatusTone {
    switch (category) {
      case 'URGENT':
        return 'danger';
      case 'POLICY':
        return 'info';
      case 'HR_UPDATE':
        return 'warning';
      case 'EVENT':
        return 'success';
      default:
        return 'neutral';
    }
  }

  getSurveyStatusLabel(status: string): string {
    switch (status) {
      case 'ACTIVE':
        return 'กำลังเปิดรับคำตอบ';
      case 'CLOSED':
        return 'ปิดรับคำตอบแล้ว';
      default:
        return 'ฉบับร่าง';
    }
  }

  getSurveyStatusTone(status: string): StatusTone {
    switch (status) {
      case 'ACTIVE':
        return 'success';
      case 'CLOSED':
        return 'neutral';
      default:
        return 'warning';
    }
  }

  getSurveyTypeLabel(surveyType: string): string {
    switch (surveyType) {
      case 'ENPS':
        return 'eNPS';
      case 'PULSE':
        return 'Pulse';
      case 'ONBOARDING':
        return 'Onboarding';
      case 'EXIT':
        return 'Exit';
      default:
        return surveyType;
    }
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
      .getEmployees({ page: 1, pageSize: LOOKUP_PAGE_SIZE })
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
