# Work Log — Recruitment

- **Component / Module:** `RecruitmentService` & `RecruitmentDtos`
- **Path:** `backend/src/HrmSaas.Application/Features/Recruitment/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] สร้างโมดูล Recruitment & Onboarding (Job Postings, Applications, Onboarding Tasks)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| สาดไปครับพี่ทำ backend ไว้เลย (ต่อจาก Gap Analysis empeo HRM) | สร้าง `JobPosting.cs`, `JobApplication.cs`, `OnboardingTask.cs`, `RecruitmentConfigurations.cs`, `RecruitmentDtos.cs`, `RecruitmentService.cs` (เพิ่มสิทธิ์ `recruitment.read`, `recruitment.manage` และข้อมูล Seed ใน `DatabaseSeeder.cs`) | `dotnet build HrmSaas.sln`: PASS (0 errors) \| Migration + RLS (`rowsecurity = t`): PASS \| Live HTTP GET/RBAC (`HR` 200 / `USER` 403): PASS | เพิ่มตาราง `job_postings`, `job_applications`, `onboarding_tasks` + RLS + Migration `20261203180410_AddExtendedEmpeoHrmModules` | พัฒนาหน้าจอ Angular เมื่อเริ่มเฟส Frontend |
