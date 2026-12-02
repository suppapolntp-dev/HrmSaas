# Work Log — AttendanceBreakdownCardComponent

- **Component / Module:** `AttendanceBreakdownCardComponent`
- **Path:** `frontend/src/app/features/portal/ui/attendance-breakdown-card/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-03] สร้าง Dumb Component แสดง Donut Chart + Progress Bars สัดส่วนเวลาทำงาน

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| สร้างการ์ดสรุปสัดส่วนเวลาทำงานคู่กับหน้า `/portal/attendance` ตามโครงสร้าง Dribbble 27829681 | สร้าง `attendance-breakdown-card.component.{ts,html,css}` (Dumb Component รับ `stats` + `periodLabel`, ส่ง `requestAdjustment`) แสดง SVG Donut Chart (`--chart-series-1..5`) และ Horizontal Progress Bars 5 หมวด | `ng build` PASS (0 CSS budget warning) | ไม่มี — รับข้อมูลที่คำนวณจาก `GET /api/v1/attendance/my-history` ผ่าน Parent Page | - |
