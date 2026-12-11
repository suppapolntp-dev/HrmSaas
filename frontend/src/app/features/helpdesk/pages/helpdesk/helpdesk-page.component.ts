import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin, of } from 'rxjs';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { DataTableComponent } from '../../../../shared/ui/data-table/data-table.component';
import { DataTableColumn } from '../../../../shared/ui/data-table/data-table.models';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { SlideDrawerComponent } from '../../../../shared/ui/slide-drawer/slide-drawer.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import {
  StatusIndicatorComponent,
  StatusTone,
} from '../../../../shared/ui/status-indicator/status-indicator.component';
import { formatThaiDate } from '../../../../shared/utils/format.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { LOOKUP_PAGE_SIZE } from '../../../../shared/utils/pagination.helper';
import { EmployeesService } from '../../../employees/data-access/employees.service';
import { EmployeeListItemDto } from '../../../employees/models/employee.models';
import { HelpdeskService } from '../../data-access/helpdesk.service';
import {
  GeneratedHrLetterDto,
  HrSlaPolicyDto,
  HrTicketCommentDto,
  HrTicketDto,
  KnowledgeArticleDto,
} from '../../models/helpdesk.models';

type HelpdeskTab = 'tickets' | 'letters' | 'knowledge' | 'sla';

@Component({
  selector: 'app-helpdesk-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    StateContainerComponent,
    DataTableComponent,
    StatusIndicatorComponent,
    SlideDrawerComponent,
    FormFieldComponent,
    SelectDropdownComponent,
  ],
  templateUrl: './helpdesk-page.component.html',
  styleUrl: './helpdesk-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HelpdeskPageComponent implements OnInit {
  private readonly helpdeskService = inject(HelpdeskService);
  private readonly employeesService = inject(EmployeesService);
  private readonly authSessionStore = inject(AuthSessionStore);
  private readonly appConfig = inject(APP_CONFIG);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly activeTab = signal<HelpdeskTab>('tickets');
  readonly viewMode = signal<'CARDS' | 'TABLE'>('CARDS');
  readonly searchQuery = signal('');
  readonly ticketStatusFilter = signal<'ALL' | 'OPEN' | 'RESOLVED'>('ALL');
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);

  readonly tickets = signal<HrTicketDto[]>([]);
  readonly letters = signal<GeneratedHrLetterDto[]>([]);
  readonly articles = signal<KnowledgeArticleDto[]>([]);
  readonly slaPolicies = signal<HrSlaPolicyDto[]>([]);
  readonly employees = signal<EmployeeListItemDto[]>([]);

  readonly employeeOptions = computed<SelectDropdownOption[]>(() => [
    { value: '', label: 'ตัวเอง (พนักงานที่เข้าสู่ระบบ)' },
    ...this.employees().map((e) => ({ value: e.id, label: `${e.employeeCode} · ${e.firstName} ${e.lastName}` })),
  ]);

  readonly pageSize = signal(this.appConfig.defaultPageSize);
  readonly ticketPage = signal(1);
  readonly letterPage = signal(1);
  readonly articlePage = signal(1);
  readonly slaPage = signal(1);

  readonly canManage = computed(() => this.authSessionStore.hasPermission('helpdesk.manage'));

  readonly openTicketsCount = computed(() => {
    let count = 0;
    for (const t of this.tickets()) {
      const s = t.status.toUpperCase();
      if (s === 'OPEN' || s === 'IN_PROGRESS' || s === 'WAITING_EMPLOYEE') {
        count += 1;
      }
    }
    return count;
  });

  readonly issuedLettersCount = computed(() => {
    let count = 0;
    for (const l of this.letters()) {
      const s = l.status.toUpperCase();
      if (s === 'ISSUED' || s === 'SIGNED') {
        count += 1;
      }
    }
    return count;
  });

  readonly isEmpty = computed(() => {
    const tab = this.activeTab();
    if (tab === 'tickets') return this.tickets().length === 0;
    if (tab === 'letters') return this.letters().length === 0;
    if (tab === 'knowledge') return this.articles().length === 0;
    return this.slaPolicies().length === 0;
  });

  readonly filteredTickets = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const statusFilter = this.ticketStatusFilter();
    return this.tickets().filter((t) => {
      const s = t.status.toUpperCase();
      if (statusFilter === 'OPEN' && s !== 'OPEN' && s !== 'IN_PROGRESS' && s !== 'WAITING_EMPLOYEE') {
        return false;
      }
      if (statusFilter === 'RESOLVED' && s !== 'RESOLVED' && s !== 'CLOSED') {
        return false;
      }
      if (!q) return true;
      return (
        t.ticketNumber.toLowerCase().includes(q) ||
        t.subject.toLowerCase().includes(q) ||
        t.requesterEmployeeName.toLowerCase().includes(q) ||
        t.category.toLowerCase().includes(q)
      );
    });
  });

  readonly filteredLetters = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.letters();
    return this.letters().filter(
      (l) =>
        l.letterNumber.toLowerCase().includes(q) ||
        l.letterType.toLowerCase().includes(q) ||
        l.employeeName.toLowerCase().includes(q) ||
        l.purpose.toLowerCase().includes(q),
    );
  });

  readonly filteredArticles = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.articles();
    return this.articles().filter(
      (a) =>
        a.code.toLowerCase().includes(q) ||
        a.title.toLowerCase().includes(q) ||
        a.category.toLowerCase().includes(q) ||
        a.summary.toLowerCase().includes(q),
    );
  });

  readonly filteredSlaPolicies = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    if (!q) return this.slaPolicies();
    return this.slaPolicies().filter(
      (s) =>
        s.code.toLowerCase().includes(q) ||
        s.name.toLowerCase().includes(q) ||
        s.category.toLowerCase().includes(q),
    );
  });

  readonly categoryOptions: readonly SelectDropdownOption[] = [
    { value: 'PAYROLL', label: 'เงินเดือนและภาษี' },
    { value: 'BENEFITS', label: 'สวัสดิการและประกันกลุ่ม' },
    { value: 'LEAVE', label: 'วันลาและเวลาทำงาน' },
    { value: 'IT_ACCESS', label: 'สิทธิ์ระบบและอุปกรณ์ไอที' },
    { value: 'DOCUMENT_REQUEST', label: 'ขอเอกสารและหนังสือรับรอง' },
    { value: 'GENERAL', label: 'คำถามทั่วไป' },
  ];

  readonly priorityOptions: readonly SelectDropdownOption[] = [
    { value: 'LOW', label: 'ต่ำ (Low)' },
    { value: 'NORMAL', label: 'ปกติ (Normal)' },
    { value: 'HIGH', label: 'สูง (High)' },
    { value: 'URGENT', label: 'เร่งด่วน (Urgent)' },
  ];

  readonly letterTypeOptions: readonly SelectDropdownOption[] = [
    { value: 'EMPLOYMENT_VERIFICATION', label: 'หนังสือรับรองการทำงาน' },
    { value: 'SALARY_CERTIFICATE', label: 'หนังสือรับรองเงินเดือน' },
    { value: 'EXPERIENCE_CERTIFICATE', label: 'หนังสือรับรองประสบการณ์ทำงาน' },
    { value: 'VISA_SUPPORT', label: 'หนังสือรับรองเพื่อขอวีซ่า' },
  ];

  readonly languageOptions: readonly SelectDropdownOption[] = [
    { value: 'TH', label: 'ภาษาไทย (TH)' },
    { value: 'EN', label: 'ภาษาอังกฤษ (EN)' },
  ];

  readonly ticketColumns: DataTableColumn[] = [
    { key: 'ticketNumber', label: 'เลขที่คำร้อง', isMono: true },
    { key: 'subject', label: 'หัวข้อ' },
    { key: 'requesterEmployeeName', label: 'ผู้แจ้ง' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'priority', label: 'ความเร่งด่วน' },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly letterColumns: DataTableColumn[] = [
    { key: 'letterNumber', label: 'เลขที่เอกสาร', isMono: true },
    { key: 'employeeName', label: 'พนักงาน' },
    { key: 'letterType', label: 'ประเภทหนังสือรับรอง' },
    { key: 'purpose', label: 'วัตถุประสงค์' },
    { key: 'languageCode', label: 'ภาษา', isMono: true },
    { key: 'status', label: 'สถานะ' },
  ];

  readonly articleColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัส', isMono: true },
    { key: 'title', label: 'หัวข้อบทความ' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'viewCount', label: 'ยอดเข้าชม', align: 'right', isNumeric: true },
  ];

  readonly slaColumns: DataTableColumn[] = [
    { key: 'code', label: 'รหัส SLA', isMono: true },
    { key: 'name', label: 'ชื่อนโยบาย' },
    { key: 'category', label: 'หมวดหมู่' },
    { key: 'priority', label: 'ความเร่งด่วน' },
    { key: 'firstResponseHours', label: 'ตอบกลับ (ชม.)', align: 'right', isNumeric: true },
    { key: 'resolutionHours', label: 'แก้ไขเสร็จ (ชม.)', align: 'right', isNumeric: true },
  ];

  // Drawers
  readonly isTicketDrawerOpen = signal(false);
  readonly isTicketDetailOpen = signal(false);
  readonly isLetterDrawerOpen = signal(false);
  readonly isArticleDrawerOpen = signal(false);
  readonly isArticleViewOpen = signal(false);
  readonly isSlaDrawerOpen = signal(false);

  readonly selectedTicket = signal<HrTicketDto | null>(null);
  readonly ticketComments = signal<HrTicketCommentDto[]>([]);
  readonly selectedArticle = signal<KnowledgeArticleDto | null>(null);

  readonly isSaving = signal(false);
  readonly drawerError = signal<string | null>(null);

  readonly ticketForm = this.formBuilder.nonNullable.group({
    category: ['GENERAL', [Validators.required]],
    priority: ['NORMAL', [Validators.required]],
    subject: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.required]],
  });

  readonly commentForm = this.formBuilder.nonNullable.group({
    commentText: ['', [Validators.required]],
    isInternalNote: [false],
  });

  readonly letterForm = this.formBuilder.nonNullable.group({
    employeeId: [''],
    letterType: ['EMPLOYMENT_VERIFICATION', [Validators.required]],
    purpose: ['', [Validators.required, Validators.maxLength(200)]],
    languageCode: ['TH', [Validators.required]],
    autoIssue: [true],
  });

  readonly articleForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    category: ['GENERAL', [Validators.required]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    summary: ['', [Validators.required, Validators.maxLength(300)]],
    contentMarkdown: ['', [Validators.required]],
    isPublished: [true],
  });

  readonly slaForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    name: ['', [Validators.required, Validators.maxLength(160)]],
    category: ['GENERAL', [Validators.required]],
    priority: ['NORMAL', [Validators.required]],
    firstResponseHours: [4, [Validators.required, Validators.min(1)]],
    resolutionHours: [24, [Validators.required, Validators.min(1)]],
    isActive: [true],
  });

  ngOnInit(): void {
    this.loadData();
  }

  selectTab(tab: HelpdeskTab): void {
    this.activeTab.set(tab);
  }

  formatDate(value: unknown): string {
    return formatThaiDate(String(value ?? ''));
  }

  getStatusTone(status: string): StatusTone {
    const normalized = status.toUpperCase();
    if (
      normalized === 'RESOLVED' ||
      normalized === 'CLOSED' ||
      normalized === 'ISSUED' ||
      normalized === 'SIGNED' ||
      normalized === 'ACTIVE'
    ) {
      return 'success';
    }
    if (normalized === 'REVOKED' || normalized === 'URGENT') {
      return 'danger';
    }
    if (normalized === 'OPEN' || normalized === 'IN_PROGRESS' || normalized === 'DRAFT') {
      return 'warning';
    }
    return 'neutral';
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    const canManage = this.canManage();

    forkJoin({
      tickets: this.helpdeskService.getTickets(undefined, undefined, !canManage),
      letters: this.helpdeskService.getHrLetters(!canManage),
      articles: this.helpdeskService.getKnowledgeArticles(!canManage),
      sla: canManage ? this.helpdeskService.getSlaPolicies(true) : of([]),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.tickets.set(res.tickets);
          this.letters.set(res.letters);
          this.articles.set(res.articles);
          this.slaPolicies.set(res.sla);
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.isLoading.set(false);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลศูนย์บริการ HR ได้'),
          );
        },
      });
  }

  openTicketDrawer(): void {
    this.drawerError.set(null);
    this.ticketForm.reset({
      category: 'GENERAL',
      priority: 'NORMAL',
      subject: '',
      description: '',
    });
    this.isTicketDrawerOpen.set(true);
  }

  submitTicketForm(): void {
    if (this.ticketForm.invalid) {
      this.ticketForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกหัวข้อและรายละเอียดคำร้องให้ครบถ้วน');
      return;
    }

    const raw = this.ticketForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.helpdeskService
      .createTicket({
        category: raw.category,
        priority: raw.priority,
        subject: raw.subject.trim(),
        description: raw.description.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isTicketDrawerOpen.set(false);
          this.feedbackSuccess.set(`เปิดคำร้อง "${created.ticketNumber}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถสร้างคำร้องได้'));
        },
      });
  }

  selectTicketInline(ticket: HrTicketDto): void {
    this.loadTicketDetailData(ticket);
    this.isTicketDetailOpen.set(false);
  }

  openTicketDetail(ticket: HrTicketDto): void {
    this.loadTicketDetailData(ticket);
    this.isTicketDetailOpen.set(true);
  }

  private loadTicketDetailData(ticket: HrTicketDto): void {
    this.selectedTicket.set(ticket);
    this.ticketComments.set([]);
    this.drawerError.set(null);
    this.commentForm.reset({ commentText: '', isInternalNote: false });

    this.helpdeskService
      .getTicketComments(ticket.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (comments) => this.ticketComments.set(comments),
        error: (err: unknown) => {
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถโหลดความคิดเห็นได้'));
        },
      });
  }

  submitCommentForm(): void {
    const ticket = this.selectedTicket();
    if (!ticket || this.commentForm.invalid) {
      return;
    }

    const raw = this.commentForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.helpdeskService
      .addTicketComment(ticket.id, {
        commentText: raw.commentText.trim(),
        isInternalNote: raw.isInternalNote,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (comment) => {
          this.isSaving.set(false);
          this.commentForm.reset({ commentText: '', isInternalNote: false });
          this.ticketComments.update((list) => [...list, comment]);
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถส่งข้อความได้'));
        },
      });
  }

  assignTicketToMe(ticket: HrTicketDto): void {
    this.helpdeskService
      .assignTicketToMe(ticket.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.selectedTicket.set(updated);
          this.feedbackSuccess.set(`รับเรื่องคำร้อง "${updated.ticketNumber}" แล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถรับเรื่องคำร้องได้'));
        },
      });
  }

  updateTicketStatus(ticket: HrTicketDto, status: string): void {
    this.helpdeskService
      .updateTicketStatus(ticket.id, status)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.selectedTicket.set(updated);
          this.feedbackSuccess.set(`อัปเดตสถานะ "${updated.ticketNumber}" เป็น ${updated.status} แล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถอัปเดตสถานะคำร้องได้'));
        },
      });
  }

  openLetterDrawer(): void {
    this.drawerError.set(null);
    this.letterForm.reset({
      employeeId: '',
      letterType: 'EMPLOYMENT_VERIFICATION',
      purpose: '',
      languageCode: 'TH',
      autoIssue: this.canManage(),
    });
    if (this.canManage() && this.employees().length === 0 && this.authSessionStore.hasPermission('employee.read')) {
      this.employeesService
        .getEmployees({ page: 1, pageSize: LOOKUP_PAGE_SIZE })
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => this.employees.set(res.items),
          error: () => this.employees.set([]),
        });
    }
    this.isLetterDrawerOpen.set(true);
  }

  submitLetterForm(): void {
    if (this.letterForm.invalid) {
      this.letterForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกวัตถุประสงค์การขอหนังสือรับรอง');
      return;
    }

    const raw = this.letterForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.helpdeskService
      .generateHrLetter({
        employeeId: this.canManage() && raw.employeeId ? raw.employeeId : null,
        letterType: raw.letterType,
        purpose: raw.purpose.trim(),
        languageCode: raw.languageCode,
        autoIssue: raw.autoIssue,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isLetterDrawerOpen.set(false);
          this.feedbackSuccess.set(`สร้างหนังสือรับรอง "${created.letterNumber}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถออกหนังสือรับรองได้'));
        },
      });
  }

  issueLetter(letter: GeneratedHrLetterDto): void {
    this.helpdeskService
      .issueHrLetter(letter.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.feedbackSuccess.set(`อนุมัติและลงนาม "${letter.letterNumber}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถอนุมัติหนังสือรับรองได้'));
        },
      });
  }

  openArticleView(article: KnowledgeArticleDto): void {
    this.selectedArticle.set(article);
    this.isArticleViewOpen.set(true);
    this.helpdeskService
      .getKnowledgeArticleById(article.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (full) => this.selectedArticle.set(full),
      });
  }

  openArticleDrawer(): void {
    this.drawerError.set(null);
    this.articleForm.reset({
      code: '',
      category: 'GENERAL',
      title: '',
      summary: '',
      contentMarkdown: '',
      isPublished: true,
    });
    this.isArticleDrawerOpen.set(true);
  }

  submitArticleForm(): void {
    if (this.articleForm.invalid) {
      this.articleForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลบทความให้ครบถ้วน');
      return;
    }

    const raw = this.articleForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.helpdeskService
      .createKnowledgeArticle({
        code: raw.code.trim(),
        category: raw.category,
        title: raw.title.trim(),
        summary: raw.summary.trim(),
        contentMarkdown: raw.contentMarkdown.trim(),
        isPublished: raw.isPublished,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isArticleDrawerOpen.set(false);
          this.feedbackSuccess.set(`เพิ่มบทความ "${created.title}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกบทความได้'));
        },
      });
  }

  openSlaDrawer(): void {
    this.drawerError.set(null);
    this.slaForm.reset({
      code: '',
      name: '',
      category: 'GENERAL',
      priority: 'NORMAL',
      firstResponseHours: 4,
      resolutionHours: 24,
      isActive: true,
    });
    this.isSlaDrawerOpen.set(true);
  }

  submitSlaForm(): void {
    if (this.slaForm.invalid) {
      this.slaForm.markAllAsTouched();
      this.drawerError.set('กรุณากรอกข้อมูลนโยบาย SLA ให้ครบถ้วน');
      return;
    }

    const raw = this.slaForm.getRawValue();
    this.isSaving.set(true);
    this.drawerError.set(null);

    this.helpdeskService
      .createSlaPolicy({
        code: raw.code.trim(),
        name: raw.name.trim(),
        category: raw.category,
        priority: raw.priority,
        firstResponseHours: Number(raw.firstResponseHours),
        resolutionHours: Number(raw.resolutionHours),
        isActive: raw.isActive,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.isSlaDrawerOpen.set(false);
          this.feedbackSuccess.set(`เพิ่มนโยบาย SLA "${created.name}" เรียบร้อยแล้ว`);
          this.loadData();
        },
        error: (err: unknown) => {
          this.isSaving.set(false);
          this.drawerError.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกนโยบาย SLA ได้'));
        },
      });
  }
}
