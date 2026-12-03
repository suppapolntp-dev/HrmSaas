import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { PerformancePageComponent } from './pages/performance/performance-page.component';

export const PERFORMANCE_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('portal.performance.read')],
    component: PerformancePageComponent,
  },
];
