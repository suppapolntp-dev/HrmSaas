import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { ContingentPageComponent } from './pages/contingent/contingent-page.component';

export const CONTINGENT_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['contingent.read', 'contingent.manage'])],
    component: ContingentPageComponent,
    data: { title: 'แรงงานสัญญาจ้างและต่างชาติ' },
  },
];
