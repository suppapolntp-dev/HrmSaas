# Work Log — ShiftPatternsPageComponent (`/attendance/shift-patterns`)

- **Component / Module:** `ShiftPatternsPageComponent`
- **Path:** `frontend/src/app/features/attendance/pages/shift-patterns/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] เพิ่มไทม์ไลน์กะเข้างานแบ่งตามแผนก/ฝ่าย (`/attendance/shift-patterns`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับรูปแบบกะเข้างานเป็นโมเดลไทม์ไลน์แบ่งตามแผนกและฝ่าย | สร้าง `DepartmentShiftTimelineComponent` (ไทม์ไลน์ 14 วันแบ่งตามแผนก, แรเงาวันหยุด, แถบกะแนวนอน, ปุ่ม `+ จัดกะ` ทั้งแผนก) และเชื่อมเข้า `ShiftPatternsPageComponent` พร้อมปุ่มสลับ `ไทม์ไลน์ตามแผนก` / `ตารางรูปแบบกะ` | `ng build` PASS (0 errors) · `ShiftPatternsPageComponent` `API: OFF` PASS (มี warning CSS budget บน `department-shift-timeline.component.css` 4.56 kB / 4.00 kB) | ไม่มี — ใช้ API เดิม `/api/v1/shifts`, `/api/v1/rosters`, `/api/v1/rosters/bulk-assign`, `/api/v1/organizations/departments`, `/api/v1/employees` | ทดสอบแสดงผลจริงบน `http://localhost:4200/attendance/shift-patterns` |

## [2026-11-20] สร้างหน้ารูปแบบกะงาน (`/attendance/shift-patterns`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ไม่ไหวละทำทุกหน้ามาเลยเดี๋ยวแก้ที่ละหน้าเอา | สร้าง `ShiftPatternsPageComponent` + `AttendanceAdminService` จัดการรูปแบบกะปกติ/ข้ามคืน/ยืดหยุ่น เวลาพัก และเกณฑ์สายผ่าน SlideDrawer | `ng build` PASS · `all-pages-killswitch.spec.ts` `API: OFF` PASS | ไม่มี — ใช้ API เดิม `GET/POST/PUT /api/v1/shifts` | ทดสอบบนเบราว์เซอร์จริงร่วมกับ Docker |
