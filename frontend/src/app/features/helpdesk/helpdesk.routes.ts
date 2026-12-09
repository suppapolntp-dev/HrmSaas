import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { HelpdeskPageComponent } from './pages/helpdesk/helpdesk-page.component';

export const HELPDESK_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['helpdesk.read', 'helpdesk.manage'])],
    component: HelpdeskPageComponent,
    data: { title: 'ศูนย์บริการ HR และออกหนังสือรับรอง' },
  },
];
