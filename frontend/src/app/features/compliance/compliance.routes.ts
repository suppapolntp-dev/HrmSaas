import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { CompliancePageComponent } from './pages/compliance/compliance-page.component';

export const COMPLIANCE_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['compliance.read', 'compliance.manage'])],
    component: CompliancePageComponent,
    data: { title: 'PDPA และความปลอดภัยในการทำงาน' },
  },
];
