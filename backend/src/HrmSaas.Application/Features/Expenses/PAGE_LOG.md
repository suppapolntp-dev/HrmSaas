# Work Log — Expenses

- **Component / Module:** `ExpenseService` & `ExpenseDtos`
- **Path:** `backend/src/HrmSaas.Application/Features/Expenses/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] สร้างโมดูล Expense Reimbursement เชื่อม Unified Approval Workflow

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| สาดไปครับพี่ทำ backend ไว้เลย (ต่อจาก Gap Analysis empeo HRM) | สร้าง `ExpenseCategory.cs`, `ExpenseClaim.cs`, `ExpenseConfigurations.cs`, `ExpenseDtos.cs`, `ExpenseService.cs` (เพิ่มสิทธิ์ `portal.expense.read`, `expense.manage`, Workflow `EXPENSE` และข้อมูล Seed) | `dotnet build HrmSaas.sln`: PASS (0 errors) \| Live E2E (`POST /claims` 202 -> Step 1 Admin Approve -> Step 2 HR Approve -> `APPROVED` -> `REIMBURSED`): PASS | เพิ่มตาราง `expense_categories`, `expense_claims` + RLS + Migration `20261203180410_AddExtendedEmpeoHrmModules` | พัฒนาหน้าจอ Angular เมื่อเริ่มเฟส Frontend |
