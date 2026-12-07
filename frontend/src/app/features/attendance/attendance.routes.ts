import { Routes } from '@angular/router';
import { anyPermissionGuard, permissionGuard } from '../../core/auth/permission.guard';
import { DailyAttendanceLogsPageComponent } from './pages/daily-logs/daily-logs-page.component';
import { ShiftPatternsPageComponent } from './pages/shift-patterns/shift-patterns-page.component';

export const ATTENDANCE_ROUTES: Routes = [
  {
    path: 'shift-patterns',
    canMatch: [anyPermissionGuard(['attendance.shift.manage', 'attendance.roster.manage'])],
    component: ShiftPatternsPageComponent,
    data: { title: 'ตารางกะและรูปแบบกะงาน' },
  },
  {
    path: 'roster-matrix',
    redirectTo: 'shift-patterns',
    pathMatch: 'full',
  },
  {
    path: 'daily-logs',
    canMatch: [permissionGuard('attendance.log.read')],
    component: DailyAttendanceLogsPageComponent,
    data: { title: 'บันทึกเวลาประจำวัน' },
  },
];
