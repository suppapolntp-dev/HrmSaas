# Work Log — LeavesPageComponent (`/portal/leaves`)

- **Component / Module:** `LeavesPageComponent`
- **Path:** `frontend/src/app/features/portal/pages/leaves/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-03] ปรับโฉมหน้า `/portal/leaves` ตามโครงสร้าง Dribbble 27910015

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับหน้า `/portal/leaves` ตามต้นแบบ Dribbble 27910015 | อัปเดต `leaves-page.component.{ts,html,css}` และสร้าง `leaves-page.component.spec.ts` เป็น 4 Leave Balance Cards + Progress Bars, Quick Action Tiles 3 ช่อง, ตาราง `คำขอลาล่าสุด`, และ Side Column (`ความพร้อมทีมวันนี้`/`สรุปสายอนุมัติใบลา` + `วันหยุดและกะงานถัดไป`) | `ng build` PASS (0 errors) และ `ng test` (`leaves-page.component.spec.ts`) PASS 2/2 (รวม `API: OFF`) | ไม่มี — ใช้ API เดิม `/api/v1/leaves/*`, `/api/v1/rosters/my-upcoming`, `/api/v1/dashboard/team-pulse` | ทดสอบเปิดหน้าจริงบนเบราว์เซอร์ร่วมกับ Backend/Docker |
