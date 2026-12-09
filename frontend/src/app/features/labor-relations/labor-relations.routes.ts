import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { LaborRelationsPageComponent } from './pages/labor-relations/labor-relations-page.component';

export const LABOR_RELATIONS_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['labor_relations.read', 'labor_relations.manage'])],
    component: LaborRelationsPageComponent,
    data: { title: 'แรงงานสัมพันธ์และวินัยพนักงาน' },
  },
];
