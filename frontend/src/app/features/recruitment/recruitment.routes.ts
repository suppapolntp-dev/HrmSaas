import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { RecruitmentPageComponent } from './pages/recruitment/recruitment-page.component';

export const RECRUITMENT_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('recruitment.read')],
    component: RecruitmentPageComponent,
  },
];
