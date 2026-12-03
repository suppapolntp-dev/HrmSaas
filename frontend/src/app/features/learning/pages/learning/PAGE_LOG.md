# Work Log — LearningPageComponent (`/learning`)

- **Component / Module:** `LearningPageComponent`
- **Path:** `Frontend/src/app/features/learning/pages/learning/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] สร้างหน้าพัฒนาทักษะและหลักสูตรอบรม (`/learning`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| งั้นทำ | สร้าง `learning.models.ts`, `learning.service.ts`, `learning.routes.ts`, และ `LearningPageComponent` (3 แท็บ: หลักสูตร, การเรียนของฉัน, ทักษะของฉัน) | `ng build` PASS · `all-pages-killswitch.spec.ts` `API: OFF` PASS | ไม่มี — ใช้ API เดิม `/api/v1/learning/*` | ทดสอบบนเบราว์เซอร์จริงร่วมกับ Docker |
