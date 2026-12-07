import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { CompensationPageComponent } from './pages/compensation/compensation-page.component';

export const COMPENSATION_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['portal.welfare.read', 'compensation.manage'])],
    component: CompensationPageComponent,
    data: { title: 'ค่าตอบแทนและสวัสดิการ' },
  },
];
