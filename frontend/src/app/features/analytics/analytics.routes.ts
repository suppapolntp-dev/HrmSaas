import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { AnalyticsPageComponent } from './pages/analytics/analytics-page.component';

export const ANALYTICS_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('analytics.executive.read')],
    component: AnalyticsPageComponent,
  },
];
