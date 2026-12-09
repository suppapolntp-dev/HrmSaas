# HrmSaas

ระบบบริหารจัดการทรัพยากรบุคคลแบบ Multi-Tenant (รองรับหลายบริษัทและหลายสาขาในระบบเดียว) พัฒนาด้วย Angular (Standalone + Signals), ASP.NET Core Clean Architecture และ PostgreSQL 16+ พร้อม Row-Level Security (RLS)

โปรเจกต์นี้ออกแบบมาให้ทำงานด้วยข้อมูลจริงจากฐานข้อมูลทุกหน้า ไม่มี Mock Data ฝั่ง Frontend และมีระบบ Kill-Switch (`API: ON / OFF`) บน Navbar เอาไว้เทสต์ว่าเมื่อหลังบ้านล่ม หน้าเว็บต้องเข้า Error State ได้อย่างเรียบร้อยโดยไม่พัง

## ลิงก์ใช้งานจริง (Live Demo & Repository)

- **Web App (GitHub Pages):** https://suppapolntp-dev.github.io/HrmSaas/
- **Backend API (Render):** https://hrmsaas-api.onrender.com (Health Check: https://hrmsaas-api.onrender.com/health)
- **GitHub Repository:** https://github.com/suppapolntp-dev/HrmSaas

*(หมายเหตุ: Backend รันบน Render Free Tier หากไม่มีการใช้งานเกิน 15 นาที ระบบจะพักเครื่องและใช้เวลาปลุกประมาณ 30-50 วินาทีในการเปิดครั้งแรก)*

---

## ระบบนี้มี Feature อะไรบ้าง

ฝั่ง Backend มี API ระดับองค์กรอยู่ 31 Controllers (`v1`) และฝั่ง Frontend แบ่งเป็น 25 Feature Modules หลัก ครอบคลุมตั้งแต่พนักงานตอกบัตรจนถึงปิดงบบัญชีเงินเดือน

**งานพื้นฐานของพนักงานและเวลาทำงาน (Core HR & Time)**
- **Employee Self-Service Portal (`/portal`):** หน้าหลักของพนักงานสำหรับดูสรุปเวลาเข้า-ออกวันนี้, ลงเวลาเข้า-ออกงาน, ขอลางาน, ขอทำ OT, ดูตารางกะล่วงหน้า, ปฏิทินวันหยุด และเปิดดูสลิปเงินเดือนของตัวเอง
- **Organization & Employees (`/org`, `/employees`):** จัดการโครงสร้างบริษัท สาขา แผนก ตำแหน่ง ระดับงาน (Job Grade) ประวัติพนักงาน และสัญญาจ้าง
- **Attendance, Shifts & Rosters (`/attendance`):** ตั้งค่ากะการทำงาน เวลาสายที่อนุโลม (Grace Period) และจัดตารางเวร/กะรายวันให้พนักงาน

**งานอนุมัติและเงินเดือน (Workflows, Payroll & Compensation)**
- **Leaves, OT & Approvals (`/workflows`):** ตั้งค่านโยบายการลา กำหนดลำดับสายอนุมัติ (Multi-Step Workflow) และจัดการคำขอรออนุมัติทั้งหมด
- **Payroll & Payslips (`/payroll`):** เปิดรอบจ่ายเงินเดือน คำนวณรายได้-รายการหักอัตโนมัติ ออกสลิปเงินเดือน และล็อกงวดบัญชี
- **Compensation (`/compensation`):** บริหารโครงสร้างค่าตอบแทนและสวัสดิการ

**งานบริหารคนและองค์กรเพิ่มเติม (Talent, Operations & Governance)**
- **Recruitment & Offboarding (`/recruitment`, `/offboarding`):** จัดการตำแหน่งงานที่เปิดรับ ผู้สมัคร และกระบวนการลาออก/ส่งมอบงาน
- **Performance & Learning (`/performance`, `/learning`):** ประเมินผลการทำงาน (KPI/OKR) และจัดการหลักสูตรอบรมของพนักงาน
- **Expenses & Assets (`/expenses`, `/assets`):** เบิกค่าใช้จ่ายผ่านสายอนุมัติ และติดตามการเบิก-คืนทรัพย์สินบริษัท
- **Engagement, Helpdesk & Analytics (`/engagement`, `/helpdesk`, `/analytics`):** แบบสำรวจพนักงาน ระบบแจ้งเรื่อง HR/IT และรายงานวิเคราะห์ข้อมูลกำลังคน
- **Workforce, Contingent, Labor Relations & Compliance (`/workforce`, `/contingent`, `/labor-relations`, `/compliance`):** วางแผนอัตรากำลัง พนักงานสัญญาจ้าง/เอาท์ซอร์ส แรงงานสัมพันธ์ และการปฏิบัติตามกฎหมายแรงงาน
- **Settings & Platform (`/settings`, `/platform`):** จัดการ Role/Permission Matrix, Audit Logs, ตั้งค่าธีมระบบ (`/settings/theme` ปรับสีฟอนต์ สีกราฟ 5 ชุด และขนาดตัวอักษรแบบ Real-time) รวมถึงการจัดการ Tenant ระดับ Platform

---

## Algorithm และกลไกสำคัญเบื้องหลัง

### 1. การคำนวณเงินเดือน ภาษี และประกันสังคม (`PayrollService.cs`)
เวลาสั่งคำนวณงวดเงินเดือน (`CalculatePeriodAsync`) ระบบจะดึงข้อมูลจริงจากสัญญาจ้าง (`EmploymentContract`) กับสรุปเวลาทำงานรายวัน (`AttendanceDailySummary`) ในช่วงวันที่ของงวดนั้นมาคำนวณเป็นขั้นตอน:

1. **อัตราค่าแรงต่อชั่วโมง:** คิดจาก `BaseSalary / 240`
2. **ค่าล่วงเวลาและหักมาสาย:**
   - ค่า OT คิด 1.5 เท่า: `(TotalOtMinutes / 60) * HourlyRate * 1.5`
   - หักมาสายตามนาทีจริง: `(TotalLateMinutes / 60) * HourlyRate`
3. **ประกันสังคม (`CalculateSsoEmployee`):** นำฐานเงินเดือนมาบีบให้อยู่ในช่วง `[MinWageBase, MaxWageBase]` ตามค่าตั้งต้นของระบบ แล้วคูณด้วยเปอร์เซ็นต์ฝั่งลูกจ้าง
4. **ภาษีหัก ณ ที่จ่ายแบบขั้นบันไดของไทย (`CalculateMonthlyWithholdingTax`):**
   - เอารายได้รวมหลังหักประกันสังคมมาคูณ 12 เพื่อแปลงเป็นรายได้ทั้งปี แล้วหักค่าใช้จ่ายและค่าลดหย่อนตั้งต้น `160,000` บาท
   - นำยอดสุทธิที่ได้ไปไล่เทียบกับตาราง `TaxBrackets` (`CountryCode = "TH"`) ทีละขั้น (`MinNetIncome` ถึง `MaxNetIncome`) คูณอัตราภาษีของแต่ละขั้น แล้วค่อยหาร 12 กลับมาเป็นภาษีที่ต้องหักในงวดเดือนนั้น
5. **ล็อกงวด (`LockPeriodAsync`):** เมื่อตรวจทานเสร็จและกดล็อกงวด สลิปทั้งหมดในงวดจะถูกปิดไม่ให้แก้ไขหรือคำนวณทับได้อีก

### 2. การคำนวณเวลาสายตาม Timezone ของสาขา (`AttendanceService.cs`)
บริษัทที่มีหลายสาขาอาจไม่ได้อยู่ Timezone เดียวกัน เวลาพนักงานกดลงเวลาเข้างาน ระบบจะรับเวลาแบบ `UTC` เข้ามาก่อน จากนั้นฟังก์ชัน `CalculateLateMinutes` จะดึง `Timezone` ของสาขาที่พนักงานสังกัด (`TimeZoneInfo.FindSystemTimeZoneById`) มาแปลงเวลาเริ่มกะของวันนั้นให้เป็น `UTC` เพื่อเทียบส่วนต่าง ถ้ามาช้าเกินกว่า `GracePeriodMinutes` ที่ตั้งไว้ในกะ ถึงจะบันทึก `LateMinutes` และเปลี่ยนสถานะวันนั้นเป็น `LATE` ถ้าไม่เกินก็นับเป็น `PRESENT`

### 3. สายอนุมัติหลายขั้นและการกันยอดวันลา (`LeaveAndWorkflowService.cs`)
คำขอลา ขอทำ OT และเบิกค่าใช้จ่าย จะถูกจับคู่กับ `WorkflowDefinition` ตามประเภทคำขอและแผนกของพนักงานคนนั้นๆ

- ตอนยื่นคำขอ ระบบจะสร้างรายการพร้อมระบุ `CurrentStepOrder` เริ่มที่ขั้นแรก (สำหรับวันลาจะกันยอดคงเหลือไว้เป็น Pending เพื่อกันการยื่นลาซ้ำซ้อนเกินสิทธิ์)
- เมื่อผู้อนุมัติกด `APPROVE` ใน `DecideApprovalAsync` ระบบจะขยับ `CurrentStepOrder` ขึ้นทีละขั้นตามจำนวน `WorkflowSteps` ที่มี ถ้ายังไม่ถึงขั้นสุดท้ายสถานะจะยังรอขั้นถัดไป จนกว่าจะผ่านครบทุกขั้นถึงจะเปลี่ยนเป็น `Approved` และตัดยอดวันลาหรืออนุมัติเบิกจ่ายจริง
- ถ้าถูก `REJECT` ในขั้นใดขั้นหนึ่ง ระบบจะคืนยอดวันลาที่กันไว้ (`ReleaseLeavePendingAsync`) กลับเข้ากระเป๋าพนักงานทันที พร้อมบันทึกประวัติผู้กดและหมายเหตุลง `ApprovalActionLogs` ทุกครั้ง

### 4. การแยกข้อมูล Multi-Tenant และ Security Pipeline
ระบบใช้ HttpOnly Cookie Session คู่กับ XSRF Token (ไม่เก็บ Auth Token ใน `localStorage` หรือ `sessionStorage`) ทุก Request ที่ผ่านเข้ามาจะถูก `TenantAndCompanyContextMiddleware` แกะ `tenant_id`, `company_id`, `branch_id` และ `userId` ออกจาก Claims แล้วส่งต่อให้ **EF Core Global Query Filters** ร่วมกับ **PostgreSQL Row-Level Security (RLS)** เพื่อป้องกันไม่ให้ข้อมูลข้ามบริษัทหลุดปนกันแม้เขียน Query พลาด

---

## การทำงานแยกตาม Role (RBAC)

หลังบ้านตรวจสิทธิ์แบบ Fine-Grained Permission ผ่าน `[RequirePermission("...")]` และ `PermissionAuthorizationHandler` โดยเช็กจาก Claim `"permission"` ของผู้ใช้ ส่วนหน้าบ้านจะมี Route Guards คุมอีกชั้น

ในระบบมี Role ตั้งต้น 6 กลุ่ม (Seeded ใน `DatabaseSeeder.cs`) โดยทุก Role สามารถปรับแก้เพิ่ม-ลดสิทธิ์การเข้าถึงหน้าและปุ่มต่างๆ ได้เองผ่านหน้า **บทบาทและสิทธิ์ (RBAC)**

| Role | หน้าที่หลักในระบบ | สิทธิ์และสิ่งที่ทำได้จริง | เข้าหน้าไหนได้บ้าง (ค่าเริ่มต้น) |
| :--- | :--- | :--- | :--- |
| **USER** (Employee) | พนักงานทั่วไป | เข้าใช้ Portal ส่วนตัว: ดูเวลาเข้า-ออกงาน ขอลางาน ขอทำ OT ดูตารางกะ และเปิดสลิปเงินเดือนของตัวเอง | แดชบอร์ด, เวลาทำงานของฉัน, การลาของฉัน, คำขอ OT ของฉัน, สลิปเงินเดือน, ธีมและสีระบบ |
| **OPERATION** (Operation Manager) | หัวหน้างาน / ผู้จัดการสาขา | ทำได้ทุกอย่างของ `USER` บวกกับดูข้อมูลพนักงานในสายงาน จัดตารางกะ (`attendance.shift.manage`, `attendance.roster.manage`) ดูบันทึกเวลา และกดอนุมัติคำขอของลูกทีม (`workflow.approve`) | ทุกหน้าของ `USER` + รายชื่อพนักงาน, กล่องอนุมัติคำขอ, บันทึกเวลาประจำวัน, ตารางกะและรูปแบบกะงาน |
| **HR** (Human Resources) | ฝ่ายบุคคล | ดูแลภาพรวม HR Dashboard, จัดโครงสร้างแผนก/ตำแหน่ง, เพิ่มและแก้ไขประวัติพนักงาน, จัดการกะและตารางเวร, ตั้งนโยบายการลา/สายอนุมัติ, อนุมัติคำขอ และเปิดรอบ/คำนวณเงินเดือน | ทุกหน้าของ `USER` + แผนกและตำแหน่ง, รายชื่อพนักงาน, รับพนักงานใหม่, กล่องอนุมัติคำขอ, บันทึกเวลาประจำวัน, ตารางกะและรูปแบบกะงาน, นโยบายวันลา, ตั้งค่าสายอนุมัติ, งวดเงินเดือน |
| **ACCOUNTING** (Accounting & Payroll) | ฝ่ายบัญชีและเงินเดือน | ดูข้อมูลพนักงานที่เกี่ยวข้องกับค่าจ้าง เปิดรอบจ่ายเงินเดือน (`payroll.period.manage`) สั่งคำนวณภาษี/ประกันสังคม/สลิป (`payroll.calculate`) และดู Audit Log เพื่อตรวจสอบความถูกต้อง | ทุกหน้าของ `USER` + รายชื่อพนักงาน, งวดเงินเดือน, ประวัติการใช้งาน (Audit) |
| **ADMIN** (Company Admin) | ผู้ดูแลระบบระดับบริษัท | คุมทั้งองค์กร: จัดการสาขา โครงสร้างบริษัท ข้อมูลพนักงาน กะงาน นโยบายและสายอนุมัติ เปิดงวดเงินเดือน รวมถึงจัดการ Role/Permission (`settings.rbac.manage`) และตรวจ Audit Log | ทุกหน้าของ `USER` + บริษัทและสาขา, แผนกและตำแหน่ง, รายชื่อพนักงาน, รับพนักงานใหม่, กล่องอนุมัติคำขอ, ตารางกะและรูปแบบกะงาน, นโยบายวันลา, ตั้งค่าสายอนุมัติ, งวดเงินเดือน, บทบาทและสิทธิ์ (RBAC), ประวัติการใช้งาน (Audit) |
| **IT** (IT & Security Admin) | ผู้ดูแลระบบและความปลอดภัย | โฟกัสงานโครงสร้างพื้นฐานและความปลอดภัย: จัดการสาขา ตั้งค่าเส้นทางสายอนุมัติ จัดการ Role & Permission Matrix (`settings.rbac.manage`) และตรวจสอบ Audit Log (`settings.audit.read`) | ทุกหน้าของ `USER` + บริษัทและสาขา, ตั้งค่าสายอนุมัติ, บทบาทและสิทธิ์ (RBAC), ประวัติการใช้งาน (Audit) |

---

## โครงสร้างโปรเจกต์และวิธีรัน

- `frontend/` : Angular v18/v19+ (Standalone Components, Signals, `OnPush`, Strict TypeScript, CSS Tokens)
- `backend/` : ASP.NET Core (.NET 8/9+ Clean Architecture: `Domain`, `Application`, `Infrastructure`, `WebApi`)
- `docker/` & `docker-compose.yml` : สำหรับรัน PostgreSQL 16+ และบริการต่างๆ ในเครื่อง

### วิธีรันแบบ Local
1. คัดลอกไฟล์ `.env.example` เป็น `.env` (และตั้งค่าความลับใน `.env.local` หากจำเป็น)
2. รันฐานข้อมูล PostgreSQL ด้วย Docker:
   ```bash
   docker compose up -d
   ```
3. รัน Backend API (ระบบจะรัน Migration และ Seed ข้อมูลตัวอย่างให้อัตโนมัติในโหมด Development):
   ```bash
   cd backend/src/HrmSaas.WebApi
   dotnet run
   ```
4. รัน Frontend Angular:
   ```bash
   cd frontend
   npm install
   npx ng serve
   ```

---

## เอกสารอ้างอิงภายในโปรเจกต์ (สำหรับนักพัฒนาและ AI Agent)

- กฎและมาตรฐานสถาปัตยกรรมของโปรเจกต์: [`AGENTS.md`](./AGENTS.md)
- แผนสเปกทั้งหมด 7 ฉบับ: [`plan/01-frontend-angular.md`](./plan/01-frontend-angular.md) ถึง [`plan/07-implementation-benchmark-rules.md`](./plan/07-implementation-benchmark-rules.md)
- พจนานุกรมข้อมูล (Data Dictionary): [`docs/DATA_DICTIONARY.md`](./docs/DATA_DICTIONARY.md)
- ระบบดีไซน์และ CSS Tokens: [`docs/DESIGN_SYSTEM.md`](./docs/DESIGN_SYSTEM.md)
- บันทึกการทำงานและข้อผิดพลาด: [`log.md`](./log.md) และ [`error.md`](./error.md)
