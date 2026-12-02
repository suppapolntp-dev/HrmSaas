# Work Log — AttendancePageComponent (`/portal/attendance`)

- **Component / Module:** `AttendancePageComponent`
- **Path:** `frontend/src/app/features/portal/pages/attendance/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-03] ปรับระยะห่าง Layout หน้า `/portal/attendance` ให้โปร่งขึ้น

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับ layout ให้โปร่งขึ้น (เดิมชิดไป) | เพิ่ม `<div class="attendance-sections">` (`gap: var(--space-6)`) ใน `attendance-page.component.html`, เพิ่ม grid gap / card padding / list row spacing ใน `attendance-page.component.css` และ `attendance-breakdown-card.component.css` | `ng build` PASS (0 budget warning) และ `ng test` (`attendance-page.component.spec.ts`) PASS 2/2 | ไม่มี — ใช้ API เดิมทั้งหมด | ทดสอบดูบนเบราว์เซอร์จริง |

## [2026-12-03] ปรับโฉมหน้า `/portal/attendance` ตามโครงสร้าง Dribbble 27829681

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับหน้าเวลาทำงานตามโครงสร้าง Reference (Dribbble 27829681) | อัปเดต `attendance-page.component.{ts,html,css,spec.ts}` ให้มี 4 KPI Cards, 2-Column Hero (`Today Profile & Check-in/Check-out` + `<app-attendance-breakdown-card>`), 2-Column (`กะงาน 7 วันข้างหน้า` + `คำขอแก้ไขเวลาล่าสุด`), และ Data Table บันทึกเวลารายวัน + ลบ `border-left` ใน `.feedback-banner` | แก้ TS strict null check (`user.fullName`) แล้ว `ng build` PASS (0 budget warning) และ `ng test` (`attendance-page.component.spec.ts`) PASS 2/2 (รวม `API: OFF`) | ไม่มี — ใช้ API เดิม `/api/v1/attendance/{my-history,my-today,check-in,check-out,time-adjustments}`, `/api/v1/rosters/my-upcoming`, `/api/v1/dashboard/my-summary` | ทดสอบเปิดหน้าจริงบนเบราว์เซอร์ร่วมกับ Backend/Docker |

## [2026-11-20] ย้ายจาก `my-attendance` เป็น `attendance` และเพิ่มปุ่มล้างตัวกรอง

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ทำหน้า my-attendance ให้เสร็จและแก้ my- ออกนะพี่ | เปลี่ยนชื่อโฟลเดอร์ `pages/my-attendance/` เป็น `pages/attendance/` (`AttendancePageComponent`), เปลี่ยน `MyAttendanceService` เป็น `PortalAttendanceService`, เพิ่มปุ่ม `ล้างตัวกรอง` ใน Filter bar, และเปลี่ยน Route `/portal/my-*` เป็น `/portal/{attendance,leaves,overtime,payslips}` ใน `portal.routes.ts`, `navigation.config.ts`, `portal-dashboard-page.component.html`, และ Portal UI cards | `ng build` PASS (0 CSS budget warn สำหรับหน้านี้) และ `ng test` 9 files, 15 passed | ไม่มี — ใช้ API เดิม `GET /api/v1/attendance/my-history` และ `POST /api/v1/attendance/time-adjustments` | ทดสอบเปิด `/portal/attendance` บนเบราว์เซอร์จริงร่วมกับ Docker Backend/Postgres |
