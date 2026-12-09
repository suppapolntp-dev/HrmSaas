import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { WorkforcePageComponent } from './pages/workforce/workforce-page.component';

export const WORKFORCE_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['workforce.read', 'workforce.manage'])],
    component: WorkforcePageComponent,
    data: { title: 'วางแผนกำลังคนและผู้สืบทอดตำแหน่ง' },
  },
];
