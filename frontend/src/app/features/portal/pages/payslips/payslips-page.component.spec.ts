import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { apiToggleInterceptor } from '../../../../core/http/api-toggle.interceptor';
import { ApiToggleService } from '../../../../core/http/api-toggle.service';
import { PayslipsPageComponent } from './payslips-page.component';

describe('PayslipsPageComponent', () => {
  let httpMock: HttpTestingController;
  let apiToggleService: ApiToggleService;

  beforeEach(async () => {
    sessionStorage.clear();

    await TestBed.configureTestingModule({
      imports: [PayslipsPageComponent],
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

  it('loads payslips from /api/v1/payroll/payslips and renders sidebar history without data table', () => {
    const fixture = TestBed.createComponent(PayslipsPageComponent);
    fixture.detectChanges();

    const req = httpMock.expectOne((r) => r.url === '/api/v1/payroll/payslips');
    expect(req.request.method).toBe('GET');
    req.flush([
      {
        id: 'ps-1',
        payrollPeriodId: 'pp-1',
        periodCode: '2026-11',
        employeeId: 'e-1',
        employeeCode: 'EMP-0001',
        employeeName: 'สมชาย ใจดี',
        grossIncome: 50000,
        totalDeductions: 2750,
        ssoEmployeeAmount: 750,
        withholdingTaxAmount: 2000,
        netPay: 47250,
        isLocked: true,
        items: [
          {
            id: 'pi-1',
            componentName: 'เงินเดือนประจำ',
            units: 1,
            amount: 50000,
          },
        ],
      },
    ]);

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('app-data-table')).toBeNull();
    expect(compiled.querySelector('aside[aria-label="งวดเงินเดือนทั้งหมด"]')).not.toBeNull();
    expect(compiled.textContent).toContain('งวดเงินเดือนทั้งหมด');
    expect(compiled.textContent).toContain('หน้า 1 / 1');
    expect(compiled.textContent).toContain('2026-11');
    expect(compiled.textContent).toContain('สมชาย ใจดี');
    expect(compiled.textContent).toContain('เงินเดือนประจำ');
    expect(compiled.textContent).toContain('47,250.00');
  });

  it('enters Error State with zero fallback data when API toggle is OFF', () => {
    apiToggleService.toggleApi(); // API: OFF

    const fixture = TestBed.createComponent(PayslipsPageComponent);
    fixture.detectChanges();

    httpMock.expectNone('/api/v1/payroll/payslips');
    fixture.detectChanges();

    const component = fixture.componentInstance;
    expect(component.payslips().length).toBe(0);
    expect(component.activePayslip()).toBeNull();
    expect(component.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('ไม่สามารถโหลดข้อมูลสลิปเงินเดือนได้');
  });
});
