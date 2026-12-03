# Work Log — RecruitmentPageComponent (`/recruitment`)

- **Component / Module:** `RecruitmentPageComponent`
- **Path:** `Frontend/src/app/features/recruitment/pages/recruitment/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] เพิ่ม Pipeline Hero Cards & Stage Strip บน `/recruitment`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับ `/recruitment` ตามแบบ Simply AI recruitment | เพิ่ม 3 Hero Cards (ความคืบหน้าคัดกรอง, ตำแหน่งเปิดรับ, ความพร้อม Onboarding) และแถบสรุปผู้สมัคร 5 ขั้นตอนใน `recruitment-page.component.ts/.html/.css` | `ng build` PASS (0 errors, 0 CSS budget warnings) · `RecruitmentPageComponent` `API: OFF` PASS | ไม่มี — ใช้ API เดิม `/api/v1/recruitment/*` | ทดสอบแสดงผลจริงบน `http://localhost:4200/recruitment` |

## [2026-12-04] สร้างหน้าสรรหาบุคลากรและ Onboarding (`/recruitment`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| งั้นทำ | สร้าง `recruitment.models.ts`, `recruitment.service.ts`, `recruitment.routes.ts`, และ `RecruitmentPageComponent` (3 แท็บ: ประกาศงาน, ผู้สมัคร, Onboarding + Slide Drawers) | `ng build` PASS · `all-pages-killswitch.spec.ts` `API: OFF` PASS | ไม่มี — ใช้ API เดิม `/api/v1/recruitment/*` | ทดสอบบนเบราว์เซอร์จริงร่วมกับ Docker |
