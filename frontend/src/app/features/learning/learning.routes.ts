import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { LearningPageComponent } from './pages/learning/learning-page.component';

export const LEARNING_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('portal.learning.read')],
    component: LearningPageComponent,
  },
];
