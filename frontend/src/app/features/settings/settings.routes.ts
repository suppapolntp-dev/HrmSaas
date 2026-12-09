import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { AuditLogsPageComponent } from './pages/audit-logs/audit-logs-page.component';
import { RolesPermissionsPageComponent } from './pages/roles-permissions/roles-permissions-page.component';
import { ThemeSettingsPageComponent } from './pages/theme-settings/theme-settings-page.component';

export const SETTINGS_ROUTES: Routes = [
  {
    path: '',
    component: ThemeSettingsPageComponent,
    data: { title: 'ตั้งค่าธีมและหน้าจอ' },
  },
  {
    path: 'roles-permissions',
    canMatch: [permissionGuard('settings.rbac.manage')],
    component: RolesPermissionsPageComponent,
    data: { title: 'บทบาทและสิทธิ์ (RBAC)' },
  },
  {
    path: 'audit-logs',
    canMatch: [permissionGuard('settings.audit.read')],
    component: AuditLogsPageComponent,
    data: { title: 'ประวัติการใช้งาน (Audit Logs)' },
  },
  {
    path: 'theme',
    component: ThemeSettingsPageComponent,
    data: { title: 'ตั้งค่าธีมและหน้าจอ' },
  },
  {
    path: 'integrations',
    loadChildren: () =>
      import('../integrations/integrations.routes').then((m) => m.INTEGRATIONS_ROUTES),
    data: { title: 'เชื่อมต่อระบบ (SSO / Biometric / GL)' },
  },
  {
    path: 'customization',
    loadChildren: () =>
      import('../customization/customization.routes').then((m) => m.CUSTOMIZATION_ROUTES),
    data: { title: 'ฟิลด์เสริมและ Webhooks' },
  },
];
