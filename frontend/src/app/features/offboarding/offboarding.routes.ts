import { Routes } from '@angular/router';
import { anyPermissionGuard } from '../../core/auth/permission.guard';
import { OffboardingPageComponent } from './pages/offboarding/offboarding-page.component';

export const OFFBOARDING_ROUTES: Routes = [
  {
    path: '',
    canMatch: [anyPermissionGuard(['offboarding.read', 'offboarding.manage'])],
    component: OffboardingPageComponent,
    data: { title: 'การพ้นสภาพและเกษียณอายุ' },
  },
];
