import { Routes } from '@angular/router';
import { permissionGuard } from '../../core/auth/permission.guard';
import { ExpensesPageComponent } from './pages/expenses/expenses-page.component';

export const EXPENSES_ROUTES: Routes = [
  {
    path: '',
    canMatch: [permissionGuard('portal.expense.read')],
    component: ExpensesPageComponent,
  },
];
