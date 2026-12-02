# Work Log — Portal Dashboard Page (`/portal/dashboard`)

- **Component / Module:** `PortalDashboardPageComponent`, `portal-dashboard-page.component.spec.ts`
- **Path:** `frontend/src/app/features/portal/pages/portal-dashboard/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-11-24] แก้ Permission Guard ของแท็บ `ดูแลรายบุคคล` และซิงก์ Seeder เข้า PostgreSQL

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| แก้ `403 Forbidden` ที่ `GET /api/v1/dashboard/employee-care` | ปรับ `canReadEmployeeCare()` และ `hasTeamOrOrgView()` ใน `portal-dashboard-page.component.ts` ให้เช็กเฉพาะ `dashboard.hr_overview.read` และอัปเดต `portal-dashboard-page.component.spec.ts` | `ng build` PASS, `ng test` 10 files / 36 passed | รัน `docker exec hrmsaas-backend dotnet HrmSaas.WebApi.dll --seed` เพิ่ม `dashboard.hr_overview.read` ให้ Role `HR` ใน DB | หากล็อกอินเป็น HR ค้างไว้ก่อนหน้าให้ Logout แล้ว Login ใหม่เพื่อรับ Claim ใหม่ |

## [2026-11-24] เพิ่มแท็บที่ 3 `ดูแลรายบุคคล` (`EMPLOYEE_CARE`) เชื่อม `<app-hr-employee-care-board>`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เพิ่มแท็บ HR ดู Dashboard พนักงานรายบุคคลตามแบบ Nixtio | แก้ `portal-dashboard-page.component.{ts,html,spec.ts}`, `portal-dashboard.models.ts`, `portal-dashboard.service.ts` เพื่อเพิ่มแท็บ `ดูแลรายบุคคล` (สิทธิ์ `dashboard.hr_overview.read`) และเชื่อม `<app-hr-employee-care-board>` ผ่าน `<app-state-container>` | `ng build` PASS, `ng test` 10 files / 36 passed (5/5 dashboard spec) | ใช้ `GET /api/v1/dashboard/employee-care?employeeId=` | ไม่มี |

## [2026-11-24] อัปเดตการอ้างอิง `<app-payslip-card>` (`PayslipCardComponent`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เปลี่ยนชื่อไฟล์และ selector ของการ์ดสลิปเงินเดือน (`latest-payslip-card` -> `payslip-card`) | อัปเดต import และ template ใน `portal-dashboard-page.component.ts` และ `.html` ให้ใช้ `PayslipCardComponent` และ `<app-payslip-card>` | `ng build`: PASS<br>`ng test`: 10 files, 35 passed | `ไม่มี` | `ไม่มี` |

## [2026-11-24] ย้อนกลับสิทธิ์การแสดงแท็บ `งานของฉัน` / `ภาพรวมทีมและองค์กร` เป็นเงื่อนไขเดิม

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ย้อนกลับเรื่อง Tab (`ไม่ได้หมายถึง card หมายถึง tab`) | แก้ `portal-dashboard-page.component.ts` และ `portal-dashboard-page.component.spec.ts` นำ `canViewHrDashboardTab()` (`dashboard.hr_overview.read`) ออกจาก `hasTeamOrOrgView()` และการโหลด Section ทีม/องค์กร ให้กลับไปใช้สิทธิ์เดิม (`canReadTeamPulse() \|\| canReadHrOverview() \|\| canReadPayrollReadiness()`) โดยคง Check-out password dialog ไว้ | `ng build`: PASS<br>`ng test`: 10 files, 35 passed | `ไม่มี — ใช้ Endpoint เดิมของ Portal Dashboard` | `ไม่มี` |

## [2026-11-24] เพิ่ม Dialog ยืนยันรหัสผ่านตอน Check-out และจำกัดแท็บ HR ด้วย Permission `dashboard.hr_overview.read`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| 1) Check-out ให้ใส่รหัสผ่านยืนยัน 2) แท็บภาพรวมทีมและองค์กรเก็บให้เฉพาะ HR | แก้ `portal-dashboard-page.component.ts`, `.html`, `portal-dashboard.models.ts`, และ `.spec.ts` ให้ปุ่ม Check-out เปิด `<app-confirm-dialog>` กรอกรหัสผ่าน และจำกัด `hasTeamOrOrgView()` ด้วย Permission `dashboard.hr_overview.read` | `ng build` PASS, `ng test` 10 files / 35 passed (รวม Kill-Switch และ spec แท็บ HR) | `DatabaseSeeder.cs` (เพิ่ม Permission `dashboard.hr_overview.read` ให้เฉพาะ Role `HR`), `AttendanceService.cs` (ตรวจรหัสผ่านใน `CheckOutAsync`) | รอตรวจหน้าเว็บจริงผ่าน Browser |

## [2026-11-19] เชื่อม WorkforceIntelligenceBoardComponent (Template WorkPulse 27170104)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เอา template หน้า Workforce Intelligence (`27170104`) แบบจริงตามหน้าเว็บนั้น | แก้ `portal-dashboard-page.component.ts`, `.html` สลับแท็บ `TEAM_ORG` มาเรียก `<app-workforce-intelligence-board>` และอัปเดต `portal-dashboard-page.component.spec.ts` ให้ตรงกับหัวข้อใหม่ | `ng build`: PASS<br>`ng test`: 4/4 passed (รวมเคส `API: OFF` 503) | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/{team-pulse,hr-overview,payroll-readiness}` | `ไม่มี` |

## [2026-11-19] อัปเกรด Dashboard ครบ 2 มุมมอง (ESS + Team/Org)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ทำ UI หน้า Dashboard ต่อจากข้อมูลจริงที่มีในระบบ | แก้ `portal-dashboard-page.component.ts`, `.html`, `.css`, `.spec.ts` และ `portal-dashboard.models.ts`, `portal-dashboard.service.ts` เพิ่ม View Switcher, แถบแจ้งเตือน Missing Punch, สลิปเงินเดือนล่าสุด, คำขอล่าสุด, และภาพรวมทีม/HR/Payroll | **Error ที่เจอระหว่างทำ:**<br>1) รัน `npx vitest run` ตรงๆ พัง `JIT compilation failed for service [class BrowserXhr]` -> เปลี่ยนมารันผ่าน `npx ng test --watch=false`<br>2) `portal-dashboard-page.component.spec.ts` Test 2 fail เพราะใส่ `httpMock.expectOne('/api/v1/dashboard/my-summary')` ซ้ำ 2 รอบ -> ลบบรรทัดซ้ำออก<br>**ผลลัพธ์สุดท้าย:** `ng build` PASS, `ng test` 4/4 passed | เพิ่ม `DashboardController` + `DashboardService` (4 Endpoints) | อัปเดต Docker container เพื่อดูหน้าเว็บจริงผ่าน browser |
