import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { apiToggleInterceptor } from '../../../../core/http/api-toggle.interceptor';
import { ApiToggleService } from '../../../../core/http/api-toggle.service';
import { OvertimePageComponent } from './overtime-page.component';

describe('OvertimePageComponent', () => {
  let httpMock: HttpTestingController;
  let apiToggleService: ApiToggleService;
  let authSessionStore: AuthSessionStore;

  beforeEach(async () => {
    sessionStorage.clear();

    await TestBed.configureTestingModule({
      imports: [OvertimePageComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([apiToggleInterceptor])),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    apiToggleService = TestBed.inject(ApiToggleService);
    authSessionStore = TestBed.inject(AuthSessionStore);
  });

  afterEach(() => {
    httpMock.verify();
    sessionStorage.clear();
  });

  it('defaults to APPROVE tab for approvers and renders Tiimi OT approval cards', () => {
    authSessionStore.permissions.set(['portal.overtime.read', 'workflow.approve']);

    const fixture = TestBed.createComponent(OvertimePageComponent);
    fixture.detectChanges();

    const myReq = httpMock.expectOne('/api/v1/overtime/my-requests');
    myReq.flush([]);

    const pendingReq = httpMock.expectOne('/api/v1/approvals/pending');
    pendingReq.flush([
      {
        id: 'ot-1',
        requesterEmployeeId: 'e-2',
        requesterEmployeeCode: 'EMP-0002',
        requesterFullName: 'สมหญิง รักดี',
        requestType: 'OVERTIME',
        referenceId: 'ref-ot-1',
        currentStepOrder: 1,
        status: 'PENDING',
        payloadSummary:
          '{"workDate":"2026-12-03","startTime":"18:00:00","endTime":"20:00:00","hours":2,"reason":"ปิดยอดประจำเดือน"}',
        submittedAt: '2026-12-03T10:00:00Z',
        completedAt: null,
      },
      {
        id: 'lv-1',
        requesterEmployeeId: 'e-3',
        requesterEmployeeCode: 'EMP-0003',
        requesterFullName: 'สมศักดิ์',
        requestType: 'LEAVE',
        referenceId: 'ref-lv-1',
        currentStepOrder: 1,
        status: 'PENDING',
        payloadSummary: '{"reason":"ลาพักร้อน"}',
        submittedAt: '2026-12-03T09:00:00Z',
        completedAt: null,
      },
    ]);

    const historyReq = httpMock.expectOne('/api/v1/approvals/history');
    historyReq.flush([]);

    fixture.detectChanges();
    const component = fixture.componentInstance;
    expect(component.activeTab()).toBe('APPROVE');
    expect(component.pendingOtRequests().length).toBe(1);

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('อนุมัติคำขอ OT (1)');
    expect(compiled.textContent).toContain('คำขอ OT ของฉัน (0)');
    expect(compiled.textContent).toContain('สมหญิง รักดี');
    expect(compiled.textContent).toContain('ปิดยอดประจำเดือน');
    expect(compiled.textContent).not.toContain('สมศักดิ์');
  });

  it('enters Error State with zero fallback data when API toggle is OFF', () => {
    apiToggleService.toggleApi(); // API: OFF
    authSessionStore.permissions.set(['portal.overtime.read', 'workflow.approve']);

    const fixture = TestBed.createComponent(OvertimePageComponent);
    fixture.detectChanges();

    httpMock.expectNone('/api/v1/overtime/my-requests');
    httpMock.expectNone('/api/v1/approvals/pending');
    httpMock.expectNone('/api/v1/approvals/history');
    fixture.detectChanges();

    const component = fixture.componentInstance;
    expect(component.requests().length).toBe(0);
    expect(component.pendingOtRequests().length).toBe(0);
    expect(component.historyOtRequests().length).toBe(0);
    expect(component.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('ไม่สามารถโหลดข้อมูล OT ได้');
  });
});
