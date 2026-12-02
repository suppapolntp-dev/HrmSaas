# PAGE_LOG — `frontend/src/app/features/portal/ui/workforce-intelligence-board/`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-11-24] ปรับโฉม Layout ตามแบบ Dribbble 27341078 + แยก `workforce-charts-band` และ `attendance-trend-chart`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับแท็บ `ภาพรวมทีมและองค์กร` ตามแบบ a (Dribbble 27341078) | ปรับ `workforce-intelligence-board.component.{ts,html,css}` เป็น 74/26 2-col layout + สร้าง `workforce-charts-band/` (SVG Donut + Stacked Bar) และ `attendance-trend-chart/` (14-day SVG stacked bar trend) + อัปเดต `portal-dashboard.models.ts` | `ng build` PASS (0 budget warnings ใหม่), `ng test` 10 files / 35 passed, No Badge & CSS Tokens Audit PASS | ใช้ `GET /api/v1/dashboard/hr-overview` (`dailyAttendanceTrend`, `employmentTypeBreakdown`) | ล็อกอินสิทธิ์ HR เพื่อดูแท็บนี้บนหน้าเว็บจริง |

## [2026-11-21] เชื่อม `<app-hr-modular-widgets>` เข้ากับ `WorkforceIntelligenceBoardComponent`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| แสดง Quick Actions, Planned Absences, และ Onboarding ในหน้า `/portal/dashboard` | แก้ไข `workforce-intelligence-board.component.ts` และ `.html` เพื่อนำเข้าและเรนเดอร์ `<app-hr-modular-widgets>` พร้อมอัปเดต `portal-dashboard.models.ts` | `ng build` PASS (คุม CSS ให้อยู่ใน budget), `ng test` 10 files / 35 passed | ใช้ `GET /api/v1/dashboard/hr-overview` | ไม่มี |
