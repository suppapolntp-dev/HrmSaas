import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { apiToggleInterceptor } from '../../../../core/http/api-toggle.interceptor';
import { ApiToggleService } from '../../../../core/http/api-toggle.service';
import { AttendancePageComponent } from './attendance-page.component';

describe('AttendancePageComponent', () => {
  let httpMock: HttpTestingController;
  let apiToggleService: ApiToggleService;

  beforeEach(async () => {
    sessionStorage.clear();

    await TestBed.configureTestingModule({
      imports: [AttendancePageComponent],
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

  it('loads attendance dashboard sections from real APIs and renders breakdown + table', () => {
    const fixture = TestBed.createComponent(AttendancePageComponent);
    fixture.detectChanges();

    const historyReq = httpMock.expectOne((r) => r.url === '/api/v1/attendance/my-history');
    expect(historyReq.request.method).toBe('GET');
    historyReq.flush([
      {
        id: 'sum-1',
        employeeId: 'e-1',
        employeeCode: 'EMP-0001',
        employeeName: 'สมชาย ใจดี',
        branchId: 'b-1',
        departmentId: 'd-1',
        workDate: '2026-11-19',
        shiftDefinitionId: 's-1',
        shiftName: 'กะเช้า 09:00-18:00',
        actualInUtc: '2026-11-19T02:05:00Z',
        actualOutUtc: '2026-11-19T11:00:00Z',
        workedMinutes: 480,
        lateMinutes: 5,
        earlyOutMinutes: 0,
        otMinutes: 0,
        attendanceStatus: 'LATE',
        isLockedByPayroll: false,
      },
    ]);

    const todayReq = httpMock.expectOne('/api/v1/attendance/my-today');
    expect(todayReq.request.method).toBe('GET');
    todayReq.flush({
      workDate: '2026-12-03',
      branchName: 'สำนักงานใหญ่',
      branchTimezone: 'Asia/Bangkok',
      dayType: 'WORKDAY',
      shiftDefinitionId: 's-1',
      shiftCode: 'DAY-09',
      shiftName: 'กะเช้า 09:00-18:00',
      shiftStartTime: '09:00:00',
      shiftEndTime: '18:00:00',
      isOvernight: false,
      actualInUtc: null,
      actualOutUtc: null,
      workedMinutes: 0,
      lateMinutes: 0,
      earlyOutMinutes: 0,
      otMinutes: 0,
      attendanceStatus: 'NOT_CHECKED_IN',
      isLockedByPayroll: false,
    });

    const rostersReq = httpMock.expectOne((r) => r.url === '/api/v1/rosters/my-upcoming');
    expect(rostersReq.request.method).toBe('GET');
    rostersReq.flush([
      {
        id: 'r-1',
        workDate: '2026-12-04',
        dayType: 'WORKDAY',
        shiftDefinitionId: 's-1',
        shiftCode: 'DAY-09',
        shiftName: 'กะเช้า',
        startTime: '09:00:00',
        endTime: '18:00:00',
        isOvernight: false,
      },
    ]);

    const summaryReq = httpMock.expectOne('/api/v1/dashboard/my-summary');
    expect(summaryReq.request.method).toBe('GET');
    summaryReq.flush({
      todayAttendance: null,
      leaveBalances: [],
      upcomingRosters: [],
      recentRequests: [
        {
          id: 'req-1',
          requestType: 'TIME_ADJUSTMENT',
          currentStepOrder: 1,
          status: 'PENDING',
          payloadSummary: '{"workDate":"2026-11-19","reason":"ลืมสแกนออก"}',
          submittedAt: '2026-11-19T12:00:00Z',
        },
      ],
      latestPayslip: null,
      pendingApprovalCount: 0,
    });

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('กะเช้า 09:00-18:00');
    expect(compiled.textContent).toContain('รายละเอียดเวลาทำงาน');
    expect(compiled.textContent).toContain('กะงาน 7 วันข้างหน้า');
    expect(compiled.textContent).toContain('คำขอแก้ไขเวลาล่าสุด');
    expect(compiled.textContent).toContain('ลงเวลาเข้างาน (Check-in)');
  });

  it('enters Error State with zero fallback data when API toggle is OFF', () => {
    apiToggleService.toggleApi(); // API: OFF

    const fixture = TestBed.createComponent(AttendancePageComponent);
    fixture.detectChanges();

    httpMock.expectNone('/api/v1/attendance/my-history');
    httpMock.expectNone('/api/v1/attendance/my-today');
    httpMock.expectNone('/api/v1/rosters/my-upcoming');
    httpMock.expectNone('/api/v1/dashboard/my-summary');
    fixture.detectChanges();

    const component = fixture.componentInstance;
    expect(component.records().length).toBe(0);
    expect(component.todayAttendance()).toBeNull();
    expect(component.upcomingRosters().length).toBe(0);
    expect(component.recentTimeRequests().length).toBe(0);
    expect(component.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('ไม่สามารถโหลดประวัติการลงเวลาได้');
  });
});
