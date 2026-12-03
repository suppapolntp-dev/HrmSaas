# Work Log — ApprovalInboxPageComponent (`/workflows/inbox`)

- **Component / Module:** `ApprovalInboxPageComponent`
- **Path:** `frontend/src/app/features/workflows/pages/approval-inbox/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] ปรับโฉม `/workflows/inbox` เป็นการ์ดคำขอ + แปลง Payload `EXPENSE`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| `remodel ด้วย` บน `/workflows/inbox` | ปรับ `portal-dashboard.models.ts` รองรับ `EXPENSE` JSON payload และปรับ `ApprovalInboxPageComponent` เพิ่ม 3 KPI Strip, การ์ดคำขอพร้อมปุ่ม `อนุมัติ`/`ปฏิเสธ` บนการ์ด, และตัวสลับ `การ์ดคำขอ` / `ตาราง` | `ng build` PASS (0 errors, 0 CSS budget warnings) · `ApprovalInboxPageComponent` `API: OFF` PASS | ไม่มี — ใช้ API เดิม `/api/v1/approvals/{pending,history,decide}` | ทดสอบแสดงผลจริงบน `http://localhost:4200/workflows/inbox` |

## [2026-11-20] สร้างหน้ากล่องอนุมัติคำขอ (`/workflows/inbox`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ไม่ไหวละทำทุกหน้ามาเลยเดี๋ยวแก้ที่ละหน้าเอา | สร้าง `ApprovalInboxPageComponent` + `WorkflowsService` แยกแท็บ รออนุมัติ / ประวัติ พร้อม Drawer กด Approve / Reject และบังคับเหตุผลเมื่อปฏิเสธ | `ng build` PASS · `all-pages-killswitch.spec.ts` `API: OFF` PASS | เพิ่ม `GET /api/v1/approvals/history` ใน `ApprovalsController` / `LeaveAndWorkflowService` และใช้ `pending`, `decide` เดิม | ทดสอบบนเบราว์เซอร์จริงร่วมกับ Docker |
