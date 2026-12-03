import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { EngagementPageComponent } from './pages/engagement/engagement-page.component';

export const ENGAGEMENT_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('portal.engagement.read')],
    component: EngagementPageComponent,
  },
];
