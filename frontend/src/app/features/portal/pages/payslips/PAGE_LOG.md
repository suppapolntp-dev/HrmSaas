# Work Log — PayslipsPageComponent (`/portal/payslips`)

- **Component / Module:** `PayslipsPageComponent`
- **Path:** `frontend/src/app/features/portal/pages/payslips/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] ย้ายประวัติสลิปเงินเดือนจาก `<app-data-table>` ไปรวมใน Sidebar ด้านซ้าย

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เปลี่ยนจาก table ด้านล่างไปรวมเป็น sidebar ด้านซ้าย | อัปเดต `payslips-page.component.{ts,html,css,spec.ts}` ลบ `<app-data-table>` ออก แล้วย้าย header/count, search, sort selector (`งวดล่าสุด`, `งวดเก่าสุด`, `เงินสุทธิมาก-น้อย`, `รายได้รวมมาก-น้อย`), period cards และ pagination (`ก่อนหน้า / ถัดไป`) ไปไว้ใน `aside.periods-col` | `ng build` PASS (0 errors, 0 budget warning สำหรับหน้านี้) และ `ng test` (`payslips-page.component.spec.ts`) PASS 2/2 (รวม `API: OFF`) | ไม่มี — ใช้ API เดิม `GET /api/v1/payroll/payslips?mineOnly=true` | ทดสอบเปิดดูบนเบราว์เซอร์จริง |

## [2026-12-03] ร่างโครงสร้าง 3 คอลัมน์หน้า `/portal/payslips` ตามต้นแบบ Dribbble 25442919

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ร่างโครงสร้าง `/portal/payslips` ตามต้นแบบ Dribbble 25442919 | อัปเดต `payslips-page.component.{ts,html,css}` และสร้าง `payslips-page.component.spec.ts` เป็น 3-Column Salary Workspace (Period Selector Cards + Center Hero/Segmented Bar/Line Items + Right Profile/YTD Stats) พร้อมตารางประวัติทั้งหมดและ Slide Drawer | `ng build` PASS (0 errors) และ `ng test` (`payslips-page.component.spec.ts`) PASS 2/2 (รวม `API: OFF`) | ไม่มี — ใช้ API เดิม `GET /api/v1/payroll/payslips?mineOnly=true` | ทดสอบเปิดหน้าจริงบนเบราว์เซอร์ร่วมกับ Backend/Docker และปรับละเอียดรอบหน้า |
