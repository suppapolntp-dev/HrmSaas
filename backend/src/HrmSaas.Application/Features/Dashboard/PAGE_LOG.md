# PAGE_LOG — `backend/src/HrmSaas.Application/Features/Dashboard/`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-11-24] เพิ่ม `GetEmployeeCareAsync` และ `EmployeeCareDashboardDto` สำหรับแท็บ HR รายบุคคล

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เพิ่ม Dashboard พนักงานรายบุคคลที่ HR ดูแล (Nixtio 27676367) | เพิ่ม `EmployeeCareDashboardDto` ใน `DashboardDtos.cs`, `GetEmployeeCareAsync(Guid? employeeId)` ใน `DashboardService.cs`, และ `GET /api/v1/dashboard/employee-care` ใน `DashboardController.cs` (สิทธิ์ `dashboard.hr_overview.read`) | `dotnet build HrmSaas.sln` PASS (0 errors) และ Rebuild `hrmsaas-backend` บนพอร์ต `5153` สำเร็จ (`401` when unauthenticated) | `DashboardDtos.cs`, `DashboardService.cs`, `DashboardController.cs` (อ่านตารางเดิม, ไม่แก้ DB Schema) | ไม่มี |

## [2026-11-24] เพิ่ม `DailyAttendanceTrend` (14 วัน) และ `EmploymentTypeBreakdown` ใน `HrOverviewDto`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| รองรับกราฟแนวโน้ม 14 วันและสัดส่วนบุคลากรตามแบบ Dribbble 27341078 | เพิ่ม `DailyAttendanceTrendPointDto` และ `EmploymentTypeCountDto` ใน `DashboardDtos.cs` และ Query 14-day `AttendanceDailySummaries` + `Employees` ใน `DashboardService.GetHrOverviewAsync` | `dotnet build HrmSaas.sln` PASS (0 errors) และ Rebuild `hrmsaas-backend` บนพอร์ต `5153` สำเร็จ | `DashboardDtos.cs`, `DashboardService.cs` (อ่าน `AttendanceDailySummaries`, `Employees`, ไม่แก้ DB Schema) | ไม่มี |

## [2026-11-21] ขยาย `HrOverviewDto` และ `GetHrOverviewAsync` รองรับ Planned Absences และ Onboarding

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เพิ่มข้อมูลแผนการลาและพนักงานใหม่/ทดลองงานสำหรับ HR Dashboard | แก้ไข `DashboardDtos.cs` (เพิ่ม `PlannedAbsenceItemDto`, `OnboardingEmployeeItemDto` และขยาย `HrOverviewDto`) และ `DashboardService.cs` (Query `ApprovalRequests` ประเภท Leave และ `Employees` ที่อยู่ช่วง Probation หรือเริ่มงานไม่เกิน 45 วัน) + Rebuild `hrmsaas-backend` | `dotnet build HrmSaas.sln` PASS (0 errors) และ Rebuild Docker `hrmsaas-backend` สำเร็จ | `DashboardDtos.cs`, `DashboardService.cs` (อ่านตารางเดิม `ApprovalRequests`, `Employees`, `Departments`, ไม่แก้ DB Schema) | ไม่มี |
