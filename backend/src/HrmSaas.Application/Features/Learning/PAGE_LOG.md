# Work Log — Learning

- **Component / Module:** `LearningService` & `LearningDtos`
- **Path:** `backend/src/HrmSaas.Application/Features/Learning/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] สร้างโมดูล Skill & Learning Management (Skill Matrix & LMS)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| สาดไปครับพี่ทำ backend ไว้เลย (ต่อจาก Gap Analysis empeo HRM) | สร้าง `SkillDefinition.cs`, `EmployeeSkill.cs`, `LearningCourse.cs`, `CourseEnrollment.cs`, `LearningConfigurations.cs`, `LearningDtos.cs`, `LearningService.cs` (เพิ่มสิทธิ์ `portal.learning.read`, `learning.manage` และข้อมูล Seed) | `dotnet build HrmSaas.sln`: PASS (0 errors) \| Migration + RLS (`rowsecurity = t`): PASS \| Live HTTP GET (`HR` + `USER` `/my-enrollments` 200): PASS | เพิ่มตาราง `skill_definitions`, `employee_skills`, `learning_courses`, `course_enrollments` + RLS + Migration `20261203180410_AddExtendedEmpeoHrmModules` | พัฒนาหน้าจอ Angular เมื่อเริ่มเฟส Frontend |
