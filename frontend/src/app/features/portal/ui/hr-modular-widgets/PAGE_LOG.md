# PAGE_LOG — `frontend/src/app/features/portal/ui/hr-modular-widgets/`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-11-24] ปรับ `HrModularWidgetsComponent` เป็น Tabbed Compact List บน Right Rail

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| จัดวาง `แผนการลา` และ `พนักงานใหม่` ให้เข้ากับ Right Rail แบบ Dribbble 27341078 | ปรับ `hr-modular-widgets.component.{ts,html,css}` เป็น Tabbed Compact List (`แผนการลา` \| `พนักงานใหม่`) และเปลี่ยน `--accent-primary` เป็น `--text-brand` / `--action-primary-bg` | `ng build` PASS, `ng test` 10 files / 35 passed, CSS Tokens Audit PASS (0 raw colors) | ใช้ `GET /api/v1/dashboard/hr-overview` | ไม่มี |

## [2026-11-21] สร้าง Component `HrModularWidgetsComponent` สำหรับแท็บภาพรวมทีมและองค์กร

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เพิ่ม Quick Actions Strip, Planned Absences Card, และ Onboarding Card | สร้าง `hr-modular-widgets.component.ts`, `.html`, `.css` (Standalone, `OnPush`, ใช้ `var(--...)` tokens และ `<app-status-indicator>` ไม่มี Badge) | `ng build` PASS, `ng test` 10 files / 35 passed | ใช้ `GET /api/v1/dashboard/hr-overview` ที่ขยายฟิลด์ `plannedAbsences` และ `onboardingEmployees` | ไม่มี |
