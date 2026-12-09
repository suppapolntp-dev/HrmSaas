
import { Routes } from '@angular/router';
import { sessionGuard } from './core/auth/auth.guard';
import { AppShellComponent } from './core/layout/app-shell.component';
import { AuthShellComponent } from './core/layout/auth-shell.component';

export const routes: Routes = [
  {
    path: 'auth',
    component: AuthShellComponent,
    loadChildren: () => import('./features/auth/auth.routes').then((m) => m.AUTH_ROUTES),
  },
  {
    path: '',
    component: AppShellComponent,
    canMatch: [sessionGuard],
    children: [
      {
        path: 'portal',
        loadChildren: () => import('./features/portal/portal.routes').then((m) => m.PORTAL_ROUTES),
      },
      {
        path: 'org',
        loadChildren: () =>
          import('./features/organization/organization.routes').then((m) => m.ORGANIZATION_ROUTES),
      },
      {
        path: 'employees',
        loadChildren: () =>
          import('./features/employees/employees.routes').then((m) => m.EMPLOYEES_ROUTES),
      },
      {
        path: 'attendance',
        loadChildren: () =>
          import('./features/attendance/attendance.routes').then((m) => m.ATTENDANCE_ROUTES),
      },
      {
        path: 'workflows',
        loadChildren: () =>
          import('./features/workflows/workflows.routes').then((m) => m.WORKFLOWS_ROUTES),
      },
      {
        path: 'payroll',
        loadChildren: () =>
          import('./features/payroll/payroll.routes').then((m) => m.PAYROLL_ROUTES),
      },
      {
        path: 'compensation',
        loadChildren: () =>
          import('./features/compensation/compensation.routes').then((m) => m.COMPENSATION_ROUTES),
      },
      {
        path: 'recruitment',
        loadChildren: () =>
          import('./features/recruitment/recruitment.routes').then((m) => m.RECRUITMENT_ROUTES),
      },
      {
        path: 'performance',
        loadChildren: () =>
          import('./features/performance/performance.routes').then((m) => m.PERFORMANCE_ROUTES),
      },
      {
        path: 'learning',
        loadChildren: () =>
          import('./features/learning/learning.routes').then((m) => m.LEARNING_ROUTES),
      },
      {
        path: 'expenses',
        loadChildren: () =>
          import('./features/expenses/expenses.routes').then((m) => m.EXPENSES_ROUTES),
      },
      {
        path: 'assets',
        loadChildren: () =>
          import('./features/assets/assets.routes').then((m) => m.ASSETS_ROUTES),
      },
      {
        path: 'engagement',
        loadChildren: () =>
          import('./features/engagement/engagement.routes').then((m) => m.ENGAGEMENT_ROUTES),
      },
      {
        path: 'analytics',
        loadChildren: () =>
          import('./features/analytics/analytics.routes').then((m) => m.ANALYTICS_ROUTES),
      },
      {
        path: 'labor-relations',
        loadChildren: () =>
          import('./features/labor-relations/labor-relations.routes').then(
            (m) => m.LABOR_RELATIONS_ROUTES,
          ),
      },
      {
        path: 'compliance',
        loadChildren: () =>
          import('./features/compliance/compliance.routes').then((m) => m.COMPLIANCE_ROUTES),
      },
      {
        path: 'helpdesk',
        loadChildren: () =>
          import('./features/helpdesk/helpdesk.routes').then((m) => m.HELPDESK_ROUTES),
      },
      {
        path: 'workforce',
        loadChildren: () =>
          import('./features/workforce/workforce.routes').then((m) => m.WORKFORCE_ROUTES),
      },
      {
        path: 'contingent',
        loadChildren: () =>
          import('./features/contingent/contingent.routes').then((m) => m.CONTINGENT_ROUTES),
      },
      {
        path: 'settings',
        loadChildren: () =>
          import('./features/settings/settings.routes').then((m) => m.SETTINGS_ROUTES),
      },
      {
        path: 'platform',
        loadChildren: () =>
          import('./features/platform/platform.routes').then((m) => m.PLATFORM_ROUTES),
      },
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'portal/dashboard',
      },
    ],
  },
  {
    path: '**',
    redirectTo: 'portal/dashboard',
  },
];
