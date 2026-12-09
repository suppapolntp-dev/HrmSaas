import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { apiToggleInterceptor } from '../core/http/api-toggle.interceptor';
import { ApiToggleService } from '../core/http/api-toggle.service';
import { DailyAttendanceLogsPageComponent } from './attendance/pages/daily-logs/daily-logs-page.component';
import { RosterMatrixPageComponent } from './attendance/pages/roster-matrix/roster-matrix-page.component';
import { ShiftPatternsPageComponent } from './attendance/pages/shift-patterns/shift-patterns-page.component';
import { EmployeeDetailPageComponent } from './employees/pages/employee-detail/employee-detail-page.component';
import { EmployeeListPageComponent } from './employees/pages/employee-list/employee-list-page.component';
import { EmployeeOnboardingPageComponent } from './employees/pages/employee-onboarding/employee-onboarding-page.component';
import { CompaniesBranchesPageComponent } from './organization/pages/companies-branches/companies-branches-page.component';
import { DepartmentsPositionsPageComponent } from './organization/pages/departments-positions/departments-positions-page.component';
import { PayrollPeriodsPageComponent } from './payroll/pages/payroll-periods/payroll-periods-page.component';
import { PayrollRunPageComponent } from './payroll/pages/payroll-run/payroll-run-page.component';
import { LoginPageComponent } from './auth/pages/login/login-page.component';
import { SelectCompanyPageComponent } from './auth/pages/select-company/select-company-page.component';
import { AttendancePageComponent } from './portal/pages/attendance/attendance-page.component';
import { CalendarPageComponent } from './portal/pages/calendar/calendar-page.component';
import { LeavesPageComponent } from './portal/pages/leaves/leaves-page.component';
import { OvertimePageComponent } from './portal/pages/overtime/overtime-page.component';
import { PayslipsPageComponent } from './portal/pages/payslips/payslips-page.component';
import { PortalDashboardPageComponent } from './portal/pages/portal-dashboard/portal-dashboard-page.component';
import { AuditLogsPageComponent } from './settings/pages/audit-logs/audit-logs-page.component';
import { RolesPermissionsPageComponent } from './settings/pages/roles-permissions/roles-permissions-page.component';
import { ApprovalInboxPageComponent } from './workflows/pages/approval-inbox/approval-inbox-page.component';
import { ApprovalRoutesPageComponent } from './workflows/pages/approval-routes/approval-routes-page.component';
import { LeavePoliciesPageComponent } from './workflows/pages/leave-policies/leave-policies-page.component';
import { AnalyticsPageComponent } from './analytics/pages/analytics/analytics-page.component';
import { AssetsPageComponent } from './assets/pages/assets/assets-page.component';
import { CompensationPageComponent } from './compensation/pages/compensation/compensation-page.component';
import { EngagementPageComponent } from './engagement/pages/engagement/engagement-page.component';
import { ExpensesPageComponent } from './expenses/pages/expenses/expenses-page.component';
import { LearningPageComponent } from './learning/pages/learning/learning-page.component';
import { PerformancePageComponent } from './performance/pages/performance/performance-page.component';
import { RecruitmentPageComponent } from './recruitment/pages/recruitment/recruitment-page.component';
import { OffboardingPageComponent } from './offboarding/pages/offboarding/offboarding-page.component';
import { LaborRelationsPageComponent } from './labor-relations/pages/labor-relations/labor-relations-page.component';
import { CompliancePageComponent } from './compliance/pages/compliance/compliance-page.component';
import { HelpdeskPageComponent } from './helpdesk/pages/helpdesk/helpdesk-page.component';
import { WorkforcePageComponent } from './workforce/pages/workforce/workforce-page.component';
import { ContingentPageComponent } from './contingent/pages/contingent/contingent-page.component';
import { IntegrationsPageComponent } from './integrations/pages/integrations/integrations-page.component';
import { CustomizationPageComponent } from './customization/pages/customization/customization-page.component';
import { PlatformPageComponent } from './platform/pages/platform/platform-page.component';

interface KillSwitchTarget {
  name: string;
  component: Type<unknown>;
}

const ALL_NEW_PAGES: readonly KillSwitchTarget[] = [
  { name: 'AttendancePageComponent', component: AttendancePageComponent },
  { name: 'CalendarPageComponent', component: CalendarPageComponent },
  { name: 'LeavesPageComponent', component: LeavesPageComponent },
  { name: 'OvertimePageComponent', component: OvertimePageComponent },
  { name: 'PayslipsPageComponent', component: PayslipsPageComponent },
  { name: 'CompaniesBranchesPageComponent', component: CompaniesBranchesPageComponent },
  { name: 'DepartmentsPositionsPageComponent', component: DepartmentsPositionsPageComponent },
  { name: 'EmployeeListPageComponent', component: EmployeeListPageComponent },
  { name: 'EmployeeDetailPageComponent', component: EmployeeDetailPageComponent },
  { name: 'EmployeeOnboardingPageComponent', component: EmployeeOnboardingPageComponent },
  { name: 'ShiftPatternsPageComponent', component: ShiftPatternsPageComponent },
  { name: 'RosterMatrixPageComponent', component: RosterMatrixPageComponent },
  { name: 'DailyAttendanceLogsPageComponent', component: DailyAttendanceLogsPageComponent },
  { name: 'ApprovalInboxPageComponent', component: ApprovalInboxPageComponent },
  { name: 'LeavePoliciesPageComponent', component: LeavePoliciesPageComponent },
  { name: 'ApprovalRoutesPageComponent', component: ApprovalRoutesPageComponent },
  { name: 'PayrollPeriodsPageComponent', component: PayrollPeriodsPageComponent },
  { name: 'PayrollRunPageComponent', component: PayrollRunPageComponent },
  { name: 'RolesPermissionsPageComponent', component: RolesPermissionsPageComponent },
  { name: 'AuditLogsPageComponent', component: AuditLogsPageComponent },
  { name: 'RecruitmentPageComponent', component: RecruitmentPageComponent },
  { name: 'PerformancePageComponent', component: PerformancePageComponent },
  { name: 'LearningPageComponent', component: LearningPageComponent },
  { name: 'ExpensesPageComponent', component: ExpensesPageComponent },
  { name: 'AssetsPageComponent', component: AssetsPageComponent },
  { name: 'CompensationPageComponent', component: CompensationPageComponent },
  { name: 'EngagementPageComponent', component: EngagementPageComponent },
  { name: 'AnalyticsPageComponent', component: AnalyticsPageComponent },
  { name: 'OffboardingPageComponent', component: OffboardingPageComponent },
  { name: 'LaborRelationsPageComponent', component: LaborRelationsPageComponent },
  { name: 'CompliancePageComponent', component: CompliancePageComponent },
  { name: 'HelpdeskPageComponent', component: HelpdeskPageComponent },
  { name: 'WorkforcePageComponent', component: WorkforcePageComponent },
  { name: 'ContingentPageComponent', component: ContingentPageComponent },
  { name: 'IntegrationsPageComponent', component: IntegrationsPageComponent },
  { name: 'CustomizationPageComponent', component: CustomizationPageComponent },
  { name: 'PlatformPageComponent', component: PlatformPageComponent },
];

describe('All 18 New Pages — API: OFF Kill-Switch Verification', () => {
  let httpMock: HttpTestingController;
  let apiToggleService: ApiToggleService;

  beforeEach(async () => {
    sessionStorage.clear();

    await TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([apiToggleInterceptor])),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              paramMap: convertToParamMap({ id: 'emp-1', periodId: 'period-1' }),
            },
          },
        },
      ],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    apiToggleService = TestBed.inject(ApiToggleService);
    apiToggleService.toggleApi(); // API: OFF
  });

  afterEach(() => {
    httpMock.verify();
    sessionStorage.clear();
  });

  for (const target of ALL_NEW_PAGES) {
    it(`${target.name} enters clean Error State with zero fallback data when API is OFF`, () => {
      const fixture = TestBed.createComponent(target.component);
      fixture.detectChanges();

      const instance = fixture.componentInstance as { errorMessage: () => string | null };
      expect(instance.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');
    });
  }

  it('LeavesPageComponent loads real balances and requests when API is ON', () => {
    apiToggleService.toggleApi(); // back ON

    const fixture = TestBed.createComponent(LeavesPageComponent);
    fixture.detectChanges();

    const balReq = httpMock.expectOne('/api/v1/leaves/my-balances');
    const reqReq = httpMock.expectOne('/api/v1/leaves/my-requests');
    const rosterReq = httpMock.expectOne('/api/v1/rosters/my-upcoming?days=14');

    balReq.flush([
      {
        id: 'b-1',
        leaveTypeId: 'lt-1',
        leaveTypeCode: 'ANNUAL',
        leaveTypeName: 'ลาพักร้อน',
        quotaYear: 2026,
        carriedOverDays: 0,
        entitledDays: 10,
        usedDays: 2,
        pendingDays: 1,
        remainingDays: 7,
      },
    ]);
    reqReq.flush([]);
    rosterReq.flush([]);

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('ลาพักร้อน');
    expect(compiled.textContent).toContain('/ 10 วันคงเหลือ');
  });

  it('AuditLogsPageComponent loads paged audit entries when API is ON', () => {
    apiToggleService.toggleApi(); // back ON

    const fixture = TestBed.createComponent(AuditLogsPageComponent);
    fixture.detectChanges();

    const req = httpMock.expectOne((r) => r.url === '/api/v1/audit-logs');
    req.flush({
      items: [
        {
          id: 'log-1',
          companyId: 'c-1',
          actorUserId: 'u-1',
          entityName: 'Employee',
          entityId: 'e-1',
          action: 'UPDATE',
          oldValues: '{"status":"PROBATION"}',
          newValues: '{"status":"ACTIVE"}',
          ipAddress: '127.0.0.1',
          correlationId: 'corr-1',
          occurredAt: '2026-11-20T02:00:00Z',
        },
      ],
      totalCount: 1,
      page: 1,
      pageSize: 20,
      totalPages: 1,
    });

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Employee');
    expect(compiled.textContent).toContain('UPDATE');
  });

  it('LoginPageComponent displays API: OFF error when submitting login', () => {
    const fixture = TestBed.createComponent(LoginPageComponent);
    fixture.detectChanges();

    const instance = fixture.componentInstance as unknown as {
      loginForm: { setValue: (v: { email: string; password: string }) => void };
      onSubmit: () => void;
      errorMessage: () => string | null;
    };
    instance.loginForm.setValue({ email: 'user@hrmsaas.local', password: 'Password123!' });
    instance.onSubmit();
    fixture.detectChanges();

    expect(instance.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');
  });

  it('SelectCompanyPageComponent enters clean Error State on reload when API is OFF', () => {
    const fixture = TestBed.createComponent(SelectCompanyPageComponent);
    fixture.detectChanges();

    const instance = fixture.componentInstance as unknown as {
      onReloadContext: () => void;
      errorMessage: () => string | null;
    };
    instance.onReloadContext();
    fixture.detectChanges();

    expect(instance.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');
  });

  it('PortalDashboardPageComponent enters clean Error State on load when API is OFF', () => {
    const fixture = TestBed.createComponent(PortalDashboardPageComponent);
    fixture.detectChanges();

    const instance = fixture.componentInstance as unknown as {
      loadTodayAttendance: () => void;
      errorMessage: () => string | null;
    };
    instance.loadTodayAttendance();
    fixture.detectChanges();

    expect(instance.errorMessage()).toContain('ระบบจำลองสถานะขาดการเชื่อมต่อ API');
  });
});
