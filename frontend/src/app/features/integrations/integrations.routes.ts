import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { IntegrationsPageComponent } from './pages/integrations/integrations-page.component';

export const INTEGRATIONS_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['integrations.read', 'integrations.manage'])],
    component: IntegrationsPageComponent,
    data: { title: 'การเชื่อมต่อองค์กร (Enterprise Integrations)' },
  },
];
