import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { CustomizationPageComponent } from './pages/customization/customization-page.component';

export const CUSTOMIZATION_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('settings.customization.manage')],
    component: CustomizationPageComponent,
    data: { title: 'ฟิลด์เสริมและ Webhooks' },
  },
];
