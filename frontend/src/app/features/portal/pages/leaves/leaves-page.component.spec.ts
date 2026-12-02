import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { apiToggleInterceptor } from '../../../../core/http/api-toggle.interceptor';
import { ApiToggleService } from '../../../../core/http/api-toggle.service';
import { LeavesPageComponent } from './leaves-page.component';

describe('LeavesPageComponent', () => {
  let httpMock: HttpTestingController;
  let apiToggleService: ApiToggleService;

  beforeEach(async () => {
    sessionStorage.clear();

    await TestBed.configureTestingModule({
      imports: [LeavesPageComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([apiToggleInterceptor])),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    apiToggleService = TestBed.inject(ApiToggleService);
  });

  afterEach(() => {
    httpMock.verify();
    sessionStorage.clear();
  });

  it('loads leave balances, requests, and upcoming rosters from real APIs', () => {
    const fixture = TestBed.createComponent(LeavesPageComponent);
    fixture.detectChanges();

    const balReq = httpMock.expectOne('/api/v1/leaves/my-balances');
    expect(balReq.request.method).toBe('GET');
    balReq.flush([
      {
        id: 'bal-1',
        leaveTypeId: 'lt-1',
        leaveTypeCode: 'ANNUAL',
        leaveTypeName: 'ลาพักร้อน',
        quotaYear: 2026,
        carriedOverDays: 0,
        entitledDays: 12,
        usedDays: 4,
        pendingDays: 0,
        remainingDays: 8,
      },
    ]);

    const reqReq = httpMock.expectOne('/api/v1/leaves/my-requests');
    expect(reqReq.request.method).toBe('GET');
    reqReq.flush([
      {
        id: 'lr-1',
        requesterEmployeeId: 'e-1',
        requesterEmployeeCode: 'EMP-0001',
        requesterFullName: 'สมชาย ใจดี',
        requestType: 'LEAVE',
        referenceId: 'ref-1',
        currentStepOrder: 1,
        status: 'PENDING',
        payloadSummary: '{"startDate":"2026-12-10","endDate":"2026-12-11","reason":"พักผ่อน"}',
        submittedAt: '2026-12-03T02:00:00Z',
        completedAt: null,
      },
    ]);

    const rosterReq = httpMock.expectOne((r) => r.url === '/api/v1/rosters/my-upcoming');
    expect(rosterReq.request.method).toBe('GET');
    rosterReq.flush([
      {
        id: 'r-1',
        workDate: '2026-12-05',
        dayType: 'HOLIDAY',
        shiftDefinitionId: null,
        shiftCode: null,
        shiftName: 'วันพ่อแห่งชาติ',
        startTime: null,
        endTime: null,
        isOvernight: false,
      },
    ]);

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('ลาพักร้อน');
    expect(compiled.textContent).toContain('วันพ่อแห่งชาติ');
    expect(compiled.textContent).toContain('คำขอลาล่าสุด (Recent Leave Requests)');
  });

  it('enters Error State with zero fallback data when API toggle is OFF', () => {
    apiToggleService.toggleApi(); // API: OFF

    const fixture = TestBed.createComponent(LeavesPageComponent);
    fixture.detectChanges();

    httpMock.expectNone('/api/v1/leaves/my-balances');
    httpMock.expectNone('/api/v1/leaves/my-requests');
    httpMock.expectNone('/api/v1/rosters/my-upcoming');
    fixture.detectChanges();

    const component = fixture.componentInstance;
    expect(component.balances().length).toBe(0);
    expect(component.requests().length).toBe(0);
    expect(component.upcomingRosters().length).toBe(0);
    expect(component.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('ไม่สามารถโหลดข้อมูลการลาได้');
  });
});
