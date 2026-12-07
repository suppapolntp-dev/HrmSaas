import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { AuthSessionStore } from '../../../../core/auth/auth-session.store';
import { APP_CONFIG } from '../../../../core/config/app-config.token';
import { PortalCalendarService } from '../../data-access/portal-calendar.service';
import { CompanyCalendarEventDto } from '../../models/portal-calendar.models';
import { CalendarPageComponent } from './calendar-page.component';

describe('CalendarPageComponent', () => {
  let fixture: ComponentFixture<CalendarPageComponent>;
  let component: CalendarPageComponent;
  let getEventsMock: ReturnType<typeof vi.fn>;
  let authStore: AuthSessionStore;

  const sampleEvents: CompanyCalendarEventDto[] = [
    {
      id: 'ev-1',
      branchId: null,
      branchName: null,
      code: 'NY-2026',
      title: 'วันขึ้นปีใหม่',
      eventDate: '2026-01-01',
      endDate: '2026-01-01',
      eventType: 'PUBLIC_HOLIDAY',
      isWorkingDay: false,
      description: 'วันหยุดนักขัตฤกษ์',
    },
  ];

  beforeEach(async () => {
    getEventsMock = vi.fn().mockReturnValue(of(sampleEvents));
    const calendarServiceMock = {
      getEvents: getEventsMock,
      createEvent: vi.fn(),
      updateEvent: vi.fn(),
      deleteEvent: vi.fn(),
    };

    await TestBed.configureTestingModule({
      imports: [CalendarPageComponent],
      providers: [
        provideRouter([]),
        { provide: PortalCalendarService, useValue: calendarServiceMock },
        {
          provide: APP_CONFIG,
          useValue: { apiBaseUrl: '/api/v1', defaultPageSize: 10 },
        },
      ],
    }).compileComponents();

    authStore = TestBed.inject(AuthSessionStore);
    authStore.setSession({
      userId: 'u-1',
      tenantId: 't-1',
      email: 'hr@demo.local',
      employeeId: 'emp-1',
      employeeCode: 'EMP001',
      fullName: 'HR Demo',
      activeCompanyId: 'comp-1',
      activeBranchId: null,
      permissions: ['portal.calendar.read', 'org.calendar.manage'],
      companies: [],
    });

    fixture = TestBed.createComponent(CalendarPageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads calendar events on init', () => {
    expect(getEventsMock).toHaveBeenCalled();
    expect(component.events().length).toBe(1);
    expect(component.errorMessage()).toBeNull();
  });

  it('enters clean error state when API is OFF (503)', () => {
    getEventsMock.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 503,
            error: {
              title: 'Service Unavailable',
              detail: 'API simulation is turned OFF.',
            },
          }),
      ),
    );

    component.loadEvents();
    fixture.detectChanges();

    expect(component.events().length).toBe(0);
    expect(component.errorMessage()).toBe('API simulation is turned OFF.');
  });
});
