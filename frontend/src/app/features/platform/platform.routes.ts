import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { PlatformPageComponent } from './pages/platform/platform-page.component';

export const PLATFORM_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['platform.manage'])],
    component: PlatformPageComponent,
    data: { title: 'จัดการแพลตฟอร์ม SaaS (SuperAdmin)' },
  },
];
