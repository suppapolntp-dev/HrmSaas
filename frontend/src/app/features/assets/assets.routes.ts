import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { AssetsPageComponent } from './pages/assets/assets-page.component';

export const ASSETS_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('portal.asset.read')],
    component: AssetsPageComponent,
  },
];
