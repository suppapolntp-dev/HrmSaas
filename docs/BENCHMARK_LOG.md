# HrmSaas — Implementation Benchmark Log

> **Policy Source:** [`plan/07-implementation-benchmark-rules.md`](../plan/07-implementation-benchmark-rules.md)  
> **Logging Rules:** **Newest First** (insert new entries directly below the start marker below) · **Append-Only** (never overwrite past entries) · **Exact 5 Columns** · **Update co-located `PAGE_LOG.md` for page work** · **Must also display the same table at the end of the chat response**.

<!-- BENCHMARK_ENTRIES_START -->

## [2026-12-03] ร่างโครงสร้างหน้าสลิปเงินเดือน (`/portal/payslips`) ตามต้นแบบ Dribbble 25442919

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `PayslipsPageComponent` (`frontend/src/app/features/portal/pages/payslips/payslips-page.component.{ts,html,css,spec.ts}`) | ร่างโครงสร้างหน้า `/portal/payslips` ตาม Dribbble 25442919 (Salary Workspace 3 คอลัมน์): 1) คอลัมน์ซ้าย (`260px`): ช่องค้นหา + การ์ดเลือกงวดเงินเดือนพร้อมแถบสัดส่วน Net/Gross, 2) คอลัมน์กลาง (`1fr`): ยอดรับสุทธิ Hero + แถบสัดส่วน 3 ส่วน (`--chart-series-1..3`) + ตารางรายการรับ-หักของงวดที่เลือก, 3) คอลัมน์ขวา (`300px`): โปรไฟล์พนักงาน + รายละเอียดงวด + สถิติสะสมทุกงวด (`ytdStats`) + ตารางประวัติทั้งหมดและ Drawer พิมพ์ PDF | `ไม่มี — ใช้ API เดิม GET /api/v1/payroll/payslips?mineOnly=true` | DTO `PayslipDto` มี `grossIncome`, `ssoEmployeeAmount`, `withholdingTaxAmount`, `totalDeductions`, `netPay`, `isLocked` และ `items[]` ครบแล้ว จึงคำนวณสัดส่วนและสถิติสะสมจากข้อมูลจริงโดยไม่ต้องเพิ่ม Endpoint หรือแก้ DB | `FE build (ng build): PASS (0 errors, payslips-page.component.css 0 budget warning) \| ng test (payslips-page.component.spec.ts): PASS (2/2 tests, รวม API: OFF ได้ 0 fallback data) \| No Badge / No Directional Accent Border / CSS Tokens: PASS` |

## [2026-12-03] ปรับโฉมหน้าการลาของฉัน (`/portal/leaves`) ตามโครงสร้าง Dribbble 27910015

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `LeavesPageComponent` (`frontend/src/app/features/portal/pages/leaves/leaves-page.component.{ts,html,css,spec.ts}`) | ปรับโฉมหน้า `/portal/leaves` ตามโครงสร้าง Dribbble 27910015: 1) แถวบน 4 การ์ดโควตาวันลาพร้อม Progress Bar (`--chart-series-1..4`), 2) โครงสร้าง 2 คอลัมน์ (`1fr 340px`): ฝั่งซ้ายมี Quick Action Tiles 3 ช่อง + ตาราง `คำขอลาล่าสุด`, ฝั่งขวามีการ์ด `ความพร้อมทีมวันนี้` (สำหรับผู้มีสิทธิ์ `attendance.log.read`) หรือ `สรุปสายอนุมัติใบลา` (สำหรับพนักงานทั่วไป) คู่กับการ์ด `วันหยุดและกะงานถัดไป` พร้อมลบ `border-left` / `.is-success` / `.is-error` แบบเดิมออก | `ไม่มี — ใช้ API เดิม GET /api/v1/leaves/my-balances, GET /api/v1/leaves/my-requests, POST /api/v1/leaves/requests, POST /api/v1/leaves/requests/{id}/cancel, GET /api/v1/rosters/my-upcoming, และ GET /api/v1/dashboard/team-pulse (เฉพาะผู้มีสิทธิ์)` | Endpoint เดิมมีข้อมูลโควตา, คำขอลา, ตารางกะ/วันหยุด 14 วัน และความพร้อมทีมครบถ้วนแล้ว จึงเชื่อม API จริงโดยไม่เพิ่ม Endpoint หรือแก้ DB และเช็กสิทธิ์ `attendance.log.read` ก่อนเรียก `team-pulse` เพื่อไม่ให้เกิด 403 กับผู้ใช้ทั่วไป | `FE build (ng build): PASS (0 errors, leaves-page.component.css 0 budget warning) \| ng test (leaves-page.component.spec.ts): PASS (2/2 tests, รวม API: OFF ตรวจครบทั้ง 3 endpoints ได้ 0 fallback data) \| No Badge / No Directional Accent Border / CSS Tokens: PASS` |

## [2026-12-03] ปรับระยะห่าง Layout หน้าเวลาทำงาน (`/portal/attendance`) ให้โปร่งขึ้น

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `AttendancePageComponent` (`attendance-page.component.{html,css}`) + `<app-attendance-breakdown-card>` (`attendance-breakdown-card.component.css`) | แก้ปัญหาการ์ดและแถวชิดกันเกินไปโดยเพิ่ม wrapper `.attendance-sections` (`gap: var(--space-6)`) ภายใน `<app-state-container>` (ซึ่งเดิมไม่ได้ใส่ gap ระหว่าง `<ng-content />`), ขยับ grid gap เป็น `var(--space-6)`, เพิ่ม card padding เป็น `var(--space-6)`, และเพิ่มระยะห่างระหว่างแถวรายการ/Progress Bars | `ไม่มี — ใช้ API เดิมทั้งหมด (GET /api/v1/attendance/my-history, my-today, rosters/my-upcoming, dashboard/my-summary)` | ปรับเฉพาะ layout spacing/padding ใน HTML/CSS ด้วย Design Tokens กลาง ไม่กระทบ Logic หรือ API Contract | `FE build (ng build): PASS (0 errors, 0 budget warning สำหรับ attendance-page และ attendance-breakdown-card) \| ng test (attendance-page.component.spec.ts): PASS (2/2 tests, รวม API: OFF) \| CSS Tokens: PASS` |

## [2026-12-03] ปรับโฉมหน้าเวลาทำงาน (`/portal/attendance`) ตามโครงสร้าง Dribbble 27829681

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `AttendancePageComponent` (`frontend/src/app/features/portal/pages/attendance/attendance-page.component.{ts,html,css,spec.ts}`) + `<app-attendance-breakdown-card>` (`frontend/src/app/features/portal/ui/attendance-breakdown-card/attendance-breakdown-card.component.{ts,html,css}`) | ปรับหน้า `เวลาทำงานของฉัน` (`/portal/attendance`) ตามโครงสร้าง Dribbble 27829681: 1) แถวบน 4 KPI Cards (`วันทำงานที่มีข้อมูล`, `อัตราตรงเวลา`, `มาสาย / ออกก่อน`, `ลืมลงเวลา / ขาดงาน`) พร้อมไอคอนกรอบเรียบ, 2) แถวกลาง 2 คอลัมน์ (`Today Profile & Check-in/Check-out Card` ซ้าย + `<app-attendance-breakdown-card>` กราฟโดนัท `--chart-series-1..5` คู่ Horizontal Progress Bars ขวา), 3) แถวรอง 2 คอลัมน์ (`กะงาน 7 วันข้างหน้า` + `คำขอแก้ไขเวลาล่าสุด`), และ 4) ตารางบันทึกเวลาเข้า-ออกรายวัน + Drawer ขอแก้ไขเวลา พร้อมลบ `border-left` ที่ `.feedback-banner` ออก | `ไม่มี — ใช้ API เดิม GET /api/v1/attendance/my-history, GET /api/v1/attendance/my-today, POST /api/v1/attendance/check-in, POST /api/v1/attendance/check-out, POST /api/v1/attendance/time-adjustments, GET /api/v1/rosters/my-upcoming, GET /api/v1/dashboard/my-summary` | Endpoint และ DTO ฝั่ง Backend มีข้อมูลครบทุกส่วนแล้ว (ประวัติรายวัน, กะวันนี้/เช็กอิน-เอาท์, ตารางกะล่วงหน้า 7 วัน, คำขอแก้ไขเวลาล่าสุด) จึงเชื่อม API จริงที่มีอยู่โดยไม่เพิ่ม Endpoint หรือแก้ DB เพื่อป้องกัน API บวม และแยก `<app-attendance-breakdown-card>` เป็น Dumb Component เพื่อคุม CSS Budget `<= 4.00 kB` | `FE build (ng build): PASS (0 errors, 0 budget warning สำหรับ attendance-page และ attendance-breakdown-card) \| ng test (attendance-page.component.spec.ts): PASS (2/2 tests, รวม API: OFF ตรวจครบทั้ง 4 endpoints ได้ 0 fallback data) \| No Badge / No Directional Accent Border / CSS Tokens: PASS` |

## [2026-11-25] ปรับโฉมการ์ดแท็บ `ดูแลรายบุคคล` (Donut Dashboard Model โทน Sunset Orange + Salary Data Card + ลบการ์ด Employee 360 ซ้ำ)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-hr-employee-care-board>` (`frontend/src/app/features/portal/ui/hr-employee-care-board/hr-employee-care-board.component.{ts,html,css}`) + `<app-attendance-donut-card>` (`attendance-donut-card/`) + `<app-salary-data-card>` (`salary-data-card/`) + `frontend/src/styles/_tokens.css` (Section 7 Sunset Orange Chart Palette Light/Dark) + `portal-dashboard-page.component.spec.ts` | ลดความซ้ำซ้อนและปรับสมดุล Bento Grid 3 คอลัมน์ในแท็บ `ดูแลรายบุคคล`: 1) ลบการ์ด `Employee 360` ฝั่งขวาที่ซ้ำกับการ์ดโปรไฟล์ฝั่งซ้าย, 2) รวม `รูปแบบการเข้างาน` กับ `ชั่วโมงทำงาน 30 วัน` เป็น `<app-attendance-donut-card>` แบบ Donut Dashboard Model (Dribbble 25742544) โดยปรับเฉดสี `--chart-series-1..5` เป็น Sunset Orange tonal progression ให้กลมกลืนกับธีมระบบ, 3) ปรับ `ประวัติเงินเดือน` เป็น `<app-salary-data-card>` แบบ Data Card Model (Dribbble 25548488) เปรียบเทียบ Net Pay / Gross Income (สลับ Bar/Line) พร้อมคง Privacy Masking เข้มงวด, และ 4) ย้าย `ประวัติล่าสุด / Progress` ไปคอลัมน์ขวาเพื่อให้การ์ดกราฟกลางได้ความกว้างเต็ม `2fr` | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/employee-care` | ข้อมูล `attendanceBreakdown` (`totalDays30d`, `onTimeCount`, `lateCount`, `leaveOrAbsentCount`, `totalWorkedMinutes30d`) และ `salaryHistory` (`periodCode`, `payDate`, `grossIncome`, `netPay`) จาก API เดิมมีครบอยู่แล้ว จึงไม่เพิ่ม Endpoint หรือแก้ DB เพื่อกัน API บวม; แยก `<app-attendance-donut-card>` และ `<app-salary-data-card>` เป็น Dumb Components เพื่อให้ CSS ทุกไฟล์อยู่ใต้ budget `<= 4.00 kB` (0 warning) และรวม Chart Palette โทน Sunset Orange ไว้ใน `_tokens.css` (Light/Dark) แทนการใส่สีดิบใน Component | `FE build: PASS (0 errors; 0 budget warning ทั้ง 3 components: board 4,430 B raw / < 4.00 kB compiled, donut 3,888 B, salary 3,614 B) \| ng test: PASS (10 files, 36/36 tests; dashboard spec 5/5 + all-pages-killswitch 20/20) \| API: OFF: PASS \| Strict Rules Audit (Zero-Hardcode / No Badge / No Directional Accent Border / CSS Tokens / Salary Privacy): PASS \| Live Browser Check: Not run (ไม่มี browser subagent ใน worker toolset)` |

## [2026-11-24] เพิ่มกฎห้ามใช้ Directional Accent Border (ขอบสีด้านซ้าย/ขวา/บน/ล่าง) ใน UX/UI Rules

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `plan/05-ux-ui-design-rules.md`, `AGENTS.md`, `plan/01-frontend-angular.md` | เพิ่มกฎเหล็กห้ามใช้ `border-left`, `border-right`, `border-top`, `border-bottom` แบบแถบสีเน้นบน Card/Row/Banner เพื่อไม่ให้ UI ดูเหมือนเทมเพลต AI และลบคำแนะนำ `Left-Border Accent` เดิมออกทั้งหมด | `ไม่มี — เป็นการปรับปรุงเอกสารกติกา UX/UI และ Agent Rules` | ปรับเฉพาะไฟล์กติกาและแผนงาน Frontend ให้สอดคล้องกันทั้งระบบ โดยให้ใช้กรอบ `1px solid var(--border-subtle)` เสมอกันทั้ง 4 ด้านคู่กับ `<app-status-indicator>` แทน | `Rule Consistency Search: PASS (ไม่เหลือคำแนะนำ Left-Border Accent ใน AGENTS.md และ plan/*.md)` |

## [2026-11-24] ลบ Left-Border Accent ออกจาก `.mindful-metric-card` (`hr-employee-care-board`)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-hr-employee-care-board>` (`frontend/src/app/features/portal/ui/hr-employee-care-board/hr-employee-care-board.component.{html,css}`) | ลบ `border-left: 3px solid` (Left-Border Accent) ออกจาก `.mindful-metric-card` ให้ขอบการ์ดเป็นสีเรียบเสมอกันทั้ง 4 ด้าน ไม่ดูเหมือนแพตเทิร์น AI template | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/employee-care` | ปรับเฉพาะ CSS/HTML ของ Presentation layer โดยยังคงใช้ `<app-status-indicator>` และ Pill Bars แสดงสถานะแทน | `ng build: PASS \| ng test: 10 files, 36 passed \| No Badge & CSS Tokens: PASS` |

## [2026-11-24] ย่อขนาดการ์ด Mindful Metrics ในแท็บ `ดูแลรายบุคคล` ให้กระชับขึ้น

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-hr-employee-care-board>` (`frontend/src/app/features/portal/ui/hr-employee-care-board/hr-employee-care-board.component.{html,css}`) | ลดขนาด `.mindful-metric-card` (ลด padding, gap, font-size และความสูงของ pill bars) ให้การ์ดดูพอดีตา ไม่เทอะทะ และคุม CSS ให้อยู่ใน Budget `<= 8.00 kB` | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/employee-care` | ปรับเฉพาะ CSS/HTML ของ Presentation layer โดยไม่กระทบข้อมูลหรือ Contract จาก Backend | `ng build: PASS (CSS <= 8.00 kB) \| ng test: 10 files, 36 passed \| No Badge & CSS Tokens: PASS` |

## [2026-11-24] ปรับการ์ดกิจกรรมล่าสุดในแท็บ `ดูแลรายบุคคล` เป็น Mindful Metrics Card (Dribbble 25512609)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-hr-employee-care-board>` (`frontend/src/app/features/portal/ui/hr-employee-care-board/hr-employee-care-board.component.{ts,html,css}`) | เปลี่ยนรายการ `ประวัติล่าสุด / Progress` จากแถวลิสต์เรียบๆ เป็นการ์ด Mindful Metrics Card (Dribbble 25512609) ที่มี Header (Icon dot + Title + Date), Metric เด่น + `<app-status-indicator>`, และ Vertical Pill Bars ฝั่งขวาด้วย CSS Tokens | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/employee-care` | ข้อมูล `recentActivities` (`title`, `dateText`, `metricText`, `status`, `toneHint`) จาก Backend มีครบแล้ว จึงปรับเฉพาะ Presentation layer โดยคุม CSS ให้ไม่เกิน 8.00 kB และไร้ Badge/Raw colors | `ng build: PASS (CSS 7.99 kB < 8.00 kB) \| ng test: 10 files, 36 passed \| No Badge & CSS Tokens: PASS` |

## [2026-11-24] เพิ่มสิทธิ์ `dashboard.hr_overview.read` ให้ Role `ADMIN` ตามลำดับขั้น

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `DatabaseSeeder.cs` + `role_permissions` (`hrmsaas-postgres`) | Role `ADMIN` เป็นผู้ดูแลระดับบริษัทจึงควรดูแท็บ `ภาพรวมทีมและองค์กร` และ `ดูแลรายบุคคล` ของ HR ได้ตามลำดับขั้น โดยยังคงคุมด้วย Permission Key แบบ Zero-Hardcode | **แก้ Backend Seeder & DB `role_permissions` (ไม่แก้ DB Schema):** เพิ่ม `dashboard.hr_overview.read` ให้ Role `ADMIN` ใน `DatabaseSeeder.cs` และ `INSERT INTO role_permissions` ใน `hrmsaas-postgres` | ไม่ต้องแก้โค้ด Frontend เพราะ `PortalDashboardPageComponent` เช็ก Permission `dashboard.hr_overview.read` อยู่แล้ว เพียงเปิดสิทธิ์ให้ Role `ADMIN` ใน Seeder/DB | `dotnet build HrmSaas.sln: PASS (0 errors) \| DB role_permissions: ADMIN + HR (2 rows)` |

## [2026-11-24] แก้ `403 Forbidden` ของ `GET /api/v1/dashboard/employee-care` (Permission Sync + Frontend Guard)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `/portal/dashboard` (`portal-dashboard-page.component.ts`, `portal-dashboard-page.component.spec.ts`) | แก้ `canReadEmployeeCare()` และ `hasTeamOrOrgView()` ให้เช็กเฉพาะ `dashboard.hr_overview.read` (ไม่หลุดไปรับ `employee.read`) เพื่อไม่ให้ Role `Admin` เห็นแท็บ HR แล้วยิง API จนเกิด `403 Forbidden` | **รัน Seeder เข้า DB จริง (ไม่แก้โค้ด Backend/Schema):** รัน `docker exec hrmsaas-backend dotnet HrmSaas.WebApi.dll --seed` เพื่อเพิ่ม Permission `dashboard.hr_overview.read` ให้ Role `HR` ใน `hrmsaas-postgres` | `Program.cs` รัน `DatabaseSeeder` เฉพาะตอนส่ง `--seed` จึงต้องรัน Seeder 1 ครั้งหลังเพิ่ม Permission ใหม่ และปรับ Frontend Guard ให้ตรงกับ `[RequirePermission("dashboard.hr_overview.read")]` บน Controller | `ng build: PASS \| ng test: 10 files, 36 passed \| DB permissions & role_permissions seeded: PASS` |

## [2026-11-24] เพิ่มแท็บ `ดูแลรายบุคคล` (`EMPLOYEE_CARE`) สำหรับ HR ตามแบบ Nixtio (Dribbble 27676367)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `/portal/dashboard` (`PortalDashboardPageComponent`) + `<app-hr-employee-care-board>` (`frontend/src/app/features/portal/ui/hr-employee-care-board/`) + `portal-dashboard.models.ts` + `portal-dashboard.service.ts` | เพิ่มแท็บที่ 3 `ดูแลรายบุคคล` ให้ HR เลือกดู Dashboard พนักงานรายบุคคลที่ดูแลได้ในหน้าเดียว (แถบสลับพนักงาน + โปรไฟล์/KPI ย่อย/โควตาวันลา + กิจกรรมล่าสุด/Donut การเข้างาน 30 วัน/กราฟเงินเดือน 12 งวด + Milestones ทดลองงาน) ตามแบบ Nixtio (Dribbble 27676367) โดยคุมกฎ No Badge และ CSS Tokens | **เพิ่ม Backend Endpoint (ไม่แก้ DB Schema):** เพิ่ม `GET /api/v1/dashboard/employee-care?employeeId={guid?}` ใน `DashboardController.cs`, `DashboardService.GetEmployeeCareAsync`, และ `EmployeeCareDashboardDto` ใน `DashboardDtos.cs` (สิทธิ์ `dashboard.hr_overview.read`) + Rebuild `hrmsaas-backend` บนพอร์ต `5153` | ข้อมูลรายบุคคลกระจายอยู่หลายตาราง (`Employees`, `AttendanceDailySummaries`, `EmployeeLeaveBalances`, `ApprovalRequests`, `Payslips`) จึงรวมเป็น Projection เดียวใน `DashboardService` เพื่อลด Round-trip ของหน้าจอ HR และไม่แตะ Schema DB | `dotnet build HrmSaas.sln: PASS (0 errors) \| docker backend rebuild (5153): PASS \| ng build: PASS (CSS 6.75 kB < 8 kB) \| ng test: 10 files, 36 passed (5/5 dashboard spec + API: OFF)` |

## [2026-11-24] ปรับโฉมแท็บ `ภาพรวมทีมและองค์กร` (`/portal/dashboard`) ตามแบบ a (Dribbble 27341078) ด้วย `/swarm`

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-workforce-intelligence-board>` + `<app-workforce-charts-band>` + `<app-attendance-trend-chart>` + `<app-hr-modular-widgets>` + `portal-dashboard.models.ts` | ปรับ Layout แท็บ `ภาพรวมทีมและองค์กร` เป็น 2 คอลัมน์ (~74% / ~26%) ตามแบบ Dribbble 27341078 (4 KPI Cards -> SVG Donut & Stacked Bar -> ตารางติดตามงาน -> กราฟแนวโน้ม 14 วัน + Right Rail ปฏิทิน/งวดเงินเดือน/แท็บแผนการลา-พนักงานใหม่) โดยแยก Sub-components เพื่อคุม CSS Budget และแก้ `--accent-primary` เป็น `--text-brand`/`--action-primary-bg` | **แก้ Backend DTO & Service (ไม่แก้ DB Schema):** เพิ่ม `DailyAttendanceTrendPointDto` (14 วันจาก `AttendanceDailySummaries`) และ `EmploymentTypeCountDto` ใน `HrOverviewDto` (`DashboardDtos.cs`, `DashboardService.cs`) + Rebuild `hrmsaas-backend` บนพอร์ต `5153` | กราฟแนวโน้ม 14 วันและสัดส่วนสถานะการจ้างต้องใช้ข้อมูลจริงจาก PostgreSQL จึงขยาย `GET /api/v1/dashboard/hr-overview` โดยไม่สร้าง Endpoint หรือ Migration ใหม่ | `dotnet build HrmSaas.sln: PASS (0 errors) \| docker backend rebuild (5153): PASS \| ng build: PASS (0 CSS budget warn ใหม่) \| ng test: 10 files, 35 passed \| No Badge & CSS Tokens Audit: PASS (0 raw colors, 0 badge)` |

## [2026-11-24] เปลี่ยนชื่อ `latest-payslip-card` เป็น `payslip-card` (`PayslipCardComponent`)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-payslip-card>` (`frontend/src/app/features/portal/ui/payslip-card/`) + `PortalDashboardPageComponent` | ถอดคำนำหน้า `latest-` ออกจากชื่อโฟลเดอร์, ชื่อไฟล์ (`.ts`, `.html`, `.css`), ชื่อคลาส (`PayslipCardComponent`), และ selector (`app-payslip-card`) ให้สื่อความหมายตรงตัวและเข้าใจง่ายขึ้น | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/my-summary (LatestPayslipSnapshotDto)` | เป็นการปรับ Naming & File Structure ฝั่ง Frontend เท่านั้น ไม่กระทบ API Contract หรือโครงสร้าง DB | `ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS (PortalDashboardPageComponent spec) \| Zero-Hardcode: PASS` |

## [2026-11-24] คืนค่า `LatestPayslipCardComponent` (`/portal/dashboard`) เป็นแบบ TimeTracker Stat Cards + SVG Area Sparkline

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-latest-payslip-card>` (`frontend/src/app/features/portal/ui/latest-payslip-card/`) | นำดีไซน์ TimeTracker Stat Cards + SVG Area Sparkline กลับมาใช้กับการ์ดสลิปเงินเดือนงวดล่าสุดตามคำสั่งผู้ใช้ โดยคงโครงสร้าง 2 ฝั่ง (ซ้าย: ตัวเลข + trend icon, ขวา: SVG Sparkline + % peak) และ Privacy Masking | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/my-summary (LatestPayslipSnapshotDto)` | ข้อมูล `netPay`, `grossIncome`, `totalDeductions` จาก DTO เดิมเพียงพอสำหรับคำนวณสัดส่วน % และพิกัดกราฟ SVG ฝั่ง Frontend จึงไม่ต้องเพิ่ม Endpoint หรือแก้ DB | `ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS (PortalDashboardPageComponent spec) \| CSS Tokens & No Badge & Zero-Hardcode: PASS` |

## [2026-11-24] ย้อนกลับสิทธิ์การแสดงแท็บ `/portal/dashboard` (`งานของฉัน` / `ภาพรวมทีมและองค์กร`) เป็นเงื่อนไขเดิม

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `/portal/dashboard` (`PortalDashboardPageComponent`, `.spec.ts`) | ย้อนกลับการจำกัดแท็บ `ภาพรวมทีมและองค์กร` เฉพาะ `dashboard.hr_overview.read` ให้กลับมาใช้สิทธิ์เดิม (`canReadTeamPulse() \|\| canReadHrOverview() \|\| canReadPayrollReadiness()`) เพื่อให้ผู้ที่มีสิทธิ์จัดการทีม/องค์กร (เช่น Admin) เห็นตัวสลับแท็บเหมือนเดิม โดยคง Dialog ยืนยันรหัสผ่านตอน Check-out ไว้ | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/team-pulse, hr-overview, payroll-readiness` | การถอด `canViewHrDashboardTab()` ออกจาก `hasTeamOrOrgView()` เป็นการคืนค่าการแสดงผลแท็บฝั่ง Frontend โดยไม่ต้องแก้ Controller หรือ Schema | `ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS (PortalDashboardPageComponent spec) \| Zero-Hardcode: PASS` |

## [2026-11-24] ย้อนกลับ `LatestPayslipCardComponent` (`/portal/dashboard`) เป็น Layout เดิม

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-latest-payslip-card>` (`frontend/src/app/features/portal/ui/latest-payslip-card/`) | ย้อนกลับ layout ของการ์ดสลิปเงินเดือนล่าสุดตามคำสั่งผู้ใช้ ให้กลับมาใช้แถว `เงินได้สุทธิ (Net Pay)` ด้านบนพร้อม left-border accent และ `รายได้รวม` / `รายการหักรวม` 2 ช่องด้านล่าง | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/my-summary (LatestPayslipSnapshotDto)` | เป็นการคืนค่า UI Layout ฝั่ง Frontend กลับสู่เวอร์ชันเดิมที่ลงตัวกับพื้นที่ `.mid-grid-col` อยู่แล้ว ไม่กระทบ Backend Contract หรือ DB | `ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS (PortalDashboardPageComponent spec) \| CSS Tokens & No Badge & Zero-Hardcode: PASS` |

## [2026-11-24] ยืนยันรหัสผ่านตอน Check-out และจำกัดแท็บ `ภาพรวมทีมและองค์กร` ให้เฉพาะสิทธิ์ HR (`dashboard.hr_overview.read`)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `/portal/dashboard` (`PortalDashboardPageComponent`, `.html`, `.spec.ts`, `portal-dashboard.models.ts`) | 1) เพิ่ม Dialog กรอกรหัสผ่านยืนยันก่อนส่ง `POST /api/v1/attendance/check-out` เพื่อป้องกันการกดออกงานพลาดหรือสวมรอย 2) จำกัดแท็บ `ภาพรวมทีมและองค์กร` ให้แสดงเฉพาะผู้มีสิทธิ์ HR โดยใช้ Permission Key `dashboard.hr_overview.read` แทนการ Hardcode ชื่อ Role | **แก้ Backend Service & Seeder (ไม่แก้ DB Schema):** เพิ่ม `Password` ใน `CheckInOutRequest` และตรวจ `IPasswordHasher.Verify` ใน `AttendanceService.CheckOutAsync` + เพิ่ม Permission `dashboard.hr_overview.read` ใน `DatabaseSeeder.cs` ให้เฉพาะ Role `HR` (ไม่ให้ `ADMIN`) | การตรวจรหัสผ่านต้องทำฝั่ง Server (`IPasswordHasher`) เพื่อความปลอดภัย และการแยกแท็บด้วย Permission Key ทำให้ปรับสิทธิ์ได้จากหน้า RBAC Matrix โดยไม่ฝัง Role ในโค้ด | `dotnet build HrmSaas.sln: PASS (0 errors) \| docker backend rebuild (5153): PASS \| ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF & Zero-Hardcode: PASS` |

## [2026-11-24] ปรับ Stat Card `LatestPayslipCardComponent` ให้ตรงรูป TimeTracker (Trend Icon + SVG Area Sparkline)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-latest-payslip-card>` (`frontend/src/app/features/portal/ui/latest-payslip-card/`) | ปรับโครงสร้างการ์ดย่อยให้ตรงกับภาพอ้างอิง `Productive Time / Day`: ตัดขอบซ้ายสีส้มออก ใช้พื้น `--surface-card` คลีนๆ วางฝั่งซ้ายเป็นหัวข้อ + ตัวเลขใหญ่ + trend icon กับสัดส่วน % และฝั่งขวาเป็น SVG Area Sparkline พร้อมจุด peak และป้าย % | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/my-summary (LatestPayslipSnapshotDto)` | คำนวณสัดส่วน `netRatioPercent`, `deductionRatioPercent` และพิกัด path ของ SVG Sparkline จากตัวเลขจริงใน `LatestPayslipSnapshotDto` ผ่าน `buildSparklinePoints()` จึงไม่ต้องเพิ่ม Endpoint หรือแก้ DB และคง Privacy Masking (`••••••` / เส้นแบน) | `ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS (PortalDashboardPageComponent spec) \| CSS Tokens & No Badge & Zero-Hardcode: PASS` |

## [2026-11-24] ปรับ `LatestPayslipCardComponent` (`/portal/dashboard`) เป็น Grid Stat Cards แบบ TimeTracker

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-latest-payslip-card>` (`frontend/src/app/features/portal/ui/latest-payslip-card/`) | เปลี่ยน Layout การ์ดสลิปเงินเดือนงวดล่าสุดจากแถวบน+กล่องล่าง 2 ช่อง เป็น Grid Stat Cards 3 การ์ด (`เงินได้สุทธิ`, `รายได้รวม`, `รายการหักรวม`) ตามสไตล์ TimeTracker Data/Stat Cards เพื่อให้อ่านตัวเลขหลักและสัดส่วนเทียบรายได้รวมได้ชัดขึ้น โดยคง Privacy Masking (`••••••` / `••%`), CSS Tokens และ No Badge | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/my-summary (LatestPayslipSnapshotDto)` | ข้อมูล `netPay`, `grossIncome`, `totalDeductions` มีครบใน `LatestPayslipSnapshotDto` อยู่แล้ว จึงคำนวณสัดส่วน % และความกว้าง micro-bar ฝั่ง Frontend ผ่าน `computed()` ได้ทันทีโดยไม่ต้องเพิ่ม Endpoint หรือแก้ DB | `ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS (PortalDashboardPageComponent spec) \| CSS Tokens & No Badge & Zero-Hardcode: PASS` |

## [2026-11-21] ยกระดับแท็บ `ภาพรวมทีมและองค์กร` (`/portal/dashboard`) ด้วย Modular HR Widgets (Quick Actions, Planned Absences, Onboarding)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `<app-hr-modular-widgets>` (`frontend/src/app/features/portal/ui/hr-modular-widgets/`) + `<app-workforce-intelligence-board>` + `portal-dashboard.models.ts` | เพิ่มความสามารถระดับ Employee Management Dashboard (Outcrowd-style): แถบทางลัดทีม HR, การ์ดแผนการลางานและคำขอลาทีม (`Planned Absences`), และการ์ดติดตามพนักงานใหม่/ทดลองงาน (`Onboarding`) บน `/portal/dashboard` แท็บ `ภาพรวมทีมและองค์กร` โดยใช้ CSS Tokens และ `<app-status-indicator>` (No Badge) | **แก้ Backend DTO & Service (ไม่แก้ DB Schema):** เพิ่ม `PlannedAbsenceItemDto`, `OnboardingEmployeeItemDto`, `PlannedAbsences`, `OnboardingEmployees` ใน `HrOverviewDto` (`DashboardDtos.cs`) และ Query จากตาราง `ApprovalRequests` + `Employees` + `Departments` ใน `DashboardService.GetHrOverviewAsync` + Rebuild `hrmsaas-backend` | ข้อมูลคำขอลาและสถานะพนักงานใหม่มีอยู่ในตาราง DB เดิมครบแล้ว จึงขยาย `GET /api/v1/dashboard/hr-overview` โดยไม่ต้องสร้าง Endpoint หรือ Migration ใหม่ และแยก Component `<app-hr-modular-widgets>` เพื่อไม่ให้ CSS เกิน Budget | `dotnet build HrmSaas.sln: PASS (0 errors) \| docker backend rebuild: PASS \| ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS (PortalDashboardPageComponent spec) \| No Badge & Zero-Hardcode: PASS` |

## [2026-11-20] Rebuild Stale `hrmsaas-backend` Container & Add Error Diagnostic Logging (`docs/ERROR_LOG.md`)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `problemDetailsInterceptor` (`frontend/src/app/core/http/problem-details.interceptor.ts`) + `docs/ERROR_LOG.md` + Docker `hrmsaas-backend` | แก้ปัญหาหน้าเว็บ UI ไม่ขึ้นเพราะ Proxy (`localhost:5153`) ยิงเข้าคอนเทนเนอร์ `hrmsaas-backend` ตัวเก่าที่ค้างอยู่ 10 ชม. จนได้ `404` ทุก Endpoint ใหม่ พร้อมเพิ่ม Structured Error Log ใน Console และไฟล์ `docs/ERROR_LOG.md` เพื่อไล่สาเหตุได้ทันที | `ไม่มีการแก้โค้ด Backend / DB — Rebuild Docker Image ของ hrmsaas-backend บนพอร์ต 5153 (--no-deps) เพื่อให้ Endpoint ใหม่ที่สร้างไว้รันจริง` | โค้ด Controller/Service ฝั่ง Backend มีอยู่ครบแล้วใน Repo แต่ Runtime container บนพอร์ต `5153` ยังเป็น Image เก่า จึงต้อง Rebuild เฉพาะ Service `backend` โดยไม่แตะ `postgres` และเพิ่ม Diagnostic Hint ฝั่ง Interceptor | `docker ps & logs: PASS (Up, Application started) \| 10 API probes: HTTP 401 (0x 404) \| ng build: PASS \| ng test: 10 files, 35 passed \| API: OFF: PASS` |

## [2026-11-20] Complete All Remaining 18 Angular Pages (22/22 Screens) + Backend Workflow Endpoints

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| ทั้ง 18 หน้าที่เหลือ (`portal/{leaves,overtime,payslips}`, `org/{companies-branches,departments-positions}`, `employees/{list,:id,onboarding}`, `attendance/{shift-patterns,roster-matrix,daily-logs}`, `workflows/{inbox,leave-policies,approval-routes}`, `payroll/{periods,run/:periodId}`, `settings/{roles-permissions,audit-logs}`) + lazy routes ใน `app.routes.ts` + `_page-patterns.css` + `http-error.helper.ts` | ปิด Placeholder ทั้งหมดให้ครบทั้ง 22 หน้าจอตาม `plan/01-frontend-angular.md` โดยทุกหน้าเชื่อม API จริง ใช้ Shared UI (`app-data-table`, `app-state-container`, `app-status-indicator`, `app-slide-drawer`, `app-confirm-dialog`, `app-form-field`) และแยก global page layout ออกใน `_page-patterns.css` เพื่อไม่ให้ Component CSS เกิน budget | **เพิ่ม Backend Endpoint (ไม่แก้ DB Schema):** เพิ่ม `GET /api/v1/leaves/my-requests`, `GET /api/v1/overtime/my-requests`, `GET /api/v1/approvals/history`, `GET/POST/PUT /api/v1/approvals/routes`, เพิ่ม `mineOnly` ใน `PayrollController.GetPayslips`, เพิ่ม `WorkflowDefinition.Update()` และ Query/Command ใน `LeaveAndWorkflowService` | เดิมยังขาด Endpoint สำหรับดึงรายการคำขอของตนเอง, ประวัติอนุมัติ, และ CRUD สายอนุมัติ จึงเติมเฉพาะส่วนที่ขาดโดยใช้ตาราง DB และ Entity เดิมที่มีอยู่แล้วทั้งหมด | `dotnet build HrmSaas.sln: PASS (0 errors) \| ng build: PASS (0 new CSS budget warn) \| ng test: 10 files, 35 passed \| API: OFF: PASS (all 18 new pages verified via all-pages-killswitch.spec.ts, zero fallback) \| CSS Tokens & No Badge: PASS` |

## [2026-11-20] Rename `/portal/my-*` Routes & Finalize `/portal/attendance` (`AttendancePageComponent`)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `/portal/attendance` (`AttendancePageComponent`, `PortalAttendanceService`, `portal.routes.ts`, `navigation.config.ts`, Portal links) | ถอดคำนำหน้า `my-` ออกจาก Route กลุ่ม Portal (`attendance`, `leaves`, `overtime`, `payslips`) ชื่อโฟลเดอร์/Component และเพิ่มปุ่ม `ล้างตัวกรอง` ในหน้า `/portal/attendance` ให้ใช้งานครบจบ | `ไม่มี — ใช้ API เดิม GET /api/v1/attendance/my-history และ POST /api/v1/attendance/time-adjustments` | เป็นการปรับ Naming & Routing ฝั่ง Frontend ให้สั้นตรงตามคำสั่ง โดยไม่ต้องแก้ Contract ของ Backend API หรือโครงสร้าง DB | `ng build: PASS \| ng test: 9 files, 15 passed \| API: OFF: PASS (unit spec 503 ProblemDetails, zero fallback) \| CSS Tokens & No Badge: PASS` |

## [2026-11-20] Build `/portal/my-attendance` (`MyAttendancePageComponent`) + `GET /api/v1/attendance/my-history`

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `/portal/my-attendance` (`MyAttendancePageComponent`, `MyAttendanceService`, `portal.routes.ts`) + `AttendanceController` / `AttendanceService` | สร้างหน้าเวลาทำงานของฉันตามลำดับ `plan/01` เพื่อดูประวัติการลงเวลาเข้า-ออกรายวัน กรองช่วงวันที่/สถานะ/ค้นหา เรียงลำดับ ใช้ `app-data-table` ที่เพิ่งอัปเกรด พร้อมยื่นคำขอแก้ไขเวลาผ่าน `app-slide-drawer` | **เพิ่ม Backend Endpoint:** `GET /api/v1/attendance/my-history` (`[RequirePermission("portal.attendance.read")]`) ใน `AttendanceController` + `GetMyAttendanceHistoryAsync` ใน `AttendanceService` และใช้ `POST /api/v1/attendance/time-adjustments` เดิม (ไม่แก้ DB Schema) | `GET /api/v1/attendance/daily-summary` เดิมล็อกสิทธิ์ `attendance.log.read` สำหรับ HR/Operation เท่านั้น จึงต้องเปิด `my-history` ให้พนักงานทั่วไปดึงเฉพาะข้อมูลตนเอง (`portal.attendance.read`) โดยไม่ต้องสร้างตาราง DB ใหม่ | `dotnet build HrmSaas.sln: PASS (0 errors) \| ng build: PASS \| ng test: 9 files, 15 passed \| API: OFF: PASS (unit spec 503 ProblemDetails, zero fallback) \| CSS Tokens & No Badge: PASS` |

## [2026-11-20] Upgrade Shared `DataTableComponent` (`app-data-table`) from `Satifaction2` Pattern

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `DataTableComponent` (`frontend/src/app/shared/ui/data-table/*`) | อัปเกรดตารางกลางของระบบให้รองรับ Head Section (`title`, `subtitle`, `statusLabel`, Search + Clear, `slot-header-actions`), Filter Bar (`slot-filters` + Sort Dropdown), 3-state sort (`asc -> desc -> reset`), Row Actions Dropdown (`DataTableAction`), Zebra rows, Empty row และ Jump-to-Page input ตามแบบ `Satifaction2` โดยคุมตาม CSS Tokens และกฎ No-Badge | `ไม่มี — เป็น Shared Presentational UI Component ไม่แตะ Backend/DB` | ขยาย `app-data-table` ตัวเดิมแบบ Backward-compatible ด้วย optional `input()`/`output()` signals แทนการสร้างตารางใหม่ซ้ำซ้อน และเลี่ยง `<span class="badge">` โดยใช้ `<app-status-indicator>` แทน | `ng build: PASS (CSS budget warn 6.64 kB) \| ng test: 8 files, 13 passed \| API: OFF: N/A \| CSS Tokens & No Badge: PASS` |

## [2026-11-19] Dual-Track Logging: Separate `docs/CHAT_LOG.md` for All Prompts

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `docs/CHAT_LOG.md`, `plan/07-implementation-benchmark-rules.md`, `AGENTS.md` | เก็บทุกคำสั่งและคำถามของผู้ใช้ในแชท (รวมรอบถาม-ตอบ/Read-only ที่เดิมถูกยกเว้น) ไว้ในไฟล์แยก โดยไม่ทำให้ `BENCHMARK_LOG.md` และ `PAGE_LOG.md` บวม | `ไม่มี — เป็นไฟล์เอกสาร Markdown (.md) ไม่กระทบโค้ดหรือ DB` | แยก Channel ของ Chat Prompt History (`CHAT_LOG.md`) ออกจาก Code/Architecture Traceability (`BENCHMARK_LOG.md`, `PAGE_LOG.md`) เพื่อให้ได้ทั้งประวัติแชทครบถ้วนและ Log โค้ดที่สะอาด | `Build: N/A (Docs/Rules only) \| API: OFF: N/A \| Rules & Markers Verified` |

## [2026-11-19] Extract TopNavbarComponent (`app-top-navbar`) from AppShellComponent

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `TopNavbarComponent` (`frontend/src/app/core/layout/top-navbar.component.*`) + `AppShellComponent` | แยกส่วน Top Navbar (Mobile menu toggle, Company/Branch context switchers, `API: ON/OFF`, Theme toggle, Logout) ออกเป็น Presentational Component เฉพาะทาง เพื่อลดความหนาแน่นของ `AppShellComponent` และลดขนาด CSS ของ `app-shell.component.css` | `ไม่มี — ใช้ API เดิม POST /api/v1/auth/switch-context และ /api/v1/auth/logout ผ่าน AppShellComponent` | ย้ายเฉพาะ View/Template ของ Topbar มาเป็น Dumb Component (`input()`/`output()` signals) โดยให้ `AppShellComponent` คุม State และ Service call ตามเดิม ไม่ต้องเพิ่ม Endpoint หรือแก้ DB | `ng build: PASS \| ng test: 8 files, 13 passed \| API: OFF: N/A (Layout Presentational) \| CSS Tokens & No Badge: PASS` |

## [2026-11-19] Per-Folder Work Log (`PAGE_LOG.md`) Standard & Backfill

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `AGENTS.md`, `plan/07-implementation-benchmark-rules.md` + `PAGE_LOG.md` ใน 10 โฟลเดอร์ที่ทำงานจริง (`Dashboard`, `Controllers/v1`, `core/layout`, `portal-dashboard`, และ 6 UI cards) | ขยายกฎ Per-Page Log ให้ครอบคลุมทุกโฟลเดอร์ที่สร้าง/แก้ไฟล์จริง พร้อมเพิ่มคอลัมน์ `ผลลัพธ์ / Error ที่เจอ` เพื่อเก็บประวัติคำสั่ง, ไฟล์ที่เขียน, Error ที่เกิดจริง และวิธีแก้ครบถ้วนในทุกโฟลเดอร์ | `ไม่มี — เป็นไฟล์เอกสาร Markdown (.md) ไม่กระทบโค้ดหรือ DB` | ไฟล์ `.md` ไม่ถูก Angular CLI หรือ .NET SDK นำไป compile จึงไม่เพิ่มขนาด Bundle และช่วยให้ไล่ประวัติระดับโฟลเดอร์ได้ทันที | `Docs & Rules Updated \| FE/BE Build: Unchanged (PASS prior)` |

## [2026-11-19] WorkPulse Dribbble Template Alignment (`27170104` Layout)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `WorkforceIntelligenceBoardComponent` (`portal-dashboard-page.component.spec.ts`) | ปรับโครง `WorkforceIntelligenceBoardComponent` ให้ตรงตามสัดส่วนหน้า Dribbble `27170104` (ฝั่งซ้าย 8-col: 3 KPI Cards + Summary Card, ฝั่งขวา 4-col: Payroll Priority + Work Calendar 7-day strip + Alerts, ด้านล่าง Full-Width 3-Tab Work Assignment Table) โดยใช้ข้อมูลจริงจาก DB ทั้งหมด | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/{team-pulse,hr-overview,payroll-readiness} และ /api/v1/approvals/pending` | จัดสัดส่วน Layout และตาราง 3 แท็บในฝั่ง Presentational Component โดยอิงข้อมูลจริงชุดเดิม ไม่ต้องเพิ่ม Endpoint หรือแก้ DB | `ng build: PASS \| ng test: 8 files, 13 passed \| Zero-Hardcode` |

## [2026-11-19] Add Per-Page Work Log (PAGE_LOG.md) Rule

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `plan/07-implementation-benchmark-rules.md`, `AGENTS.md`, `README.md`, `plan/01-frontend-angular.md`, `docs/BENCHMARK_LOG.md` | เพิ่มกฎสร้างไฟล์ `PAGE_LOG.md` วางติดในโฟลเดอร์ของแต่ละหน้า เพื่อบันทึกประวัติว่าสั่งอะไรไปแล้วและทำอะไรเสร็จแล้วบ้าง แยกตามรายหน้าให้ตามงานง่าย | `ไม่มี — เป็นเอกสารกฎระดับโปรเจกต์` | วาง `PAGE_LOG.md` ใน `features/<domain>/pages/<page>/` ตามความสะดวกเวลาเปิดแก้โค้ด (ไม่กระทบ Angular bundle เพราะ `tsconfig.app.json` รับเฉพาะ `src/**/*.ts`) และบังคับสร้างแบบ On-Demand เพื่อไม่ให้มีไฟล์เปล่าค้าง 19 หน้า (ยังไม่ย้อนสร้างให้ 3 หน้าเดิมตามคำสั่ง) พร้อมแก้หัวไฟล์ `BENCHMARK_LOG.md` ไม่ให้มี marker ซ้ำสองจุดกัน `edit_file` แทรกซ้ำ | `Build: N/A (Docs/Rules only) \| API: OFF: N/A \| Rules, Templates & Zero-Backfill Verified` |

## [2026-11-19] Workforce Intelligence 3-Tier Dashboard Template (`WorkforceIntelligenceBoardComponent`)

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `WorkforceIntelligenceBoardComponent` + `PortalDashboardPageComponent` | จัดโครงหน้า "ภาพรวมทีมและองค์กร" เป็น 3 ชั้นตามแนวทาง Workforce Intelligence (1: 4-Col KPI Pulse Row, 2: 8+4 Col Department & Alerts Grid, 3: Full-Width Actionable Table) พร้อมคงระบบ No-Badge และ Privacy Mask | `ไม่มี — ใช้ API เดิม GET /api/v1/dashboard/{team-pulse,hr-overview,payroll-readiness}` | นำข้อมูลจริงจาก 3 Endpoint ที่สร้างไว้แล้วมาจัดวาง Layout ใหม่ในฝั่ง Presentational Component ไม่ต้องแก้ Backend หรือเพิ่ม DB | `ng build: PASS \| ng test: 8 files, 13 passed \| Zero-Hardcode` |

## [2026-11-19] Sidebar Collapsed State: Header Collapse Button + Profile Expand

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `AppShellComponent` (`app-shell.component.html`, `app-shell.component.css`) | คงปุ่มย่อ `<` ไว้ด้านขวาของ Header เฉพาะตอน Sidebar เปิดอยู่ และซ่อนปุ่มตอนพับให้เหลือโลโก้ `H` เดี่ยวๆ โดยกดที่ Profile Avatar ด้านล่างเพื่อขยายกลับได้ | `ไม่มี — เป็นการปรับ Layout/UI ฝั่ง Frontend เท่านั้น` | ไม่ให้ปุ่มเบียดโลโก้ `H` ในความกว้าง `72px` ตอนพับ และยังคงปุ่มย่อในจุดที่กดง่ายตอน Sidebar กางอยู่ | `ng build: PASS \| ng test: 8 files, 13 passed \| Zero-Hardcode` |

## [2026-11-19] Sidebar Collapse Toggle Moved to Profile Footer

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `AppShellComponent` (`app-shell.component.html`, `app-shell.component.css`) | ย้ายปุ่มย่อ/ขยาย Sidebar จากข้างโลโก้ `H` (ที่เบียดกันตอน Sidebar ย่อเหลือ 72px) มาไว้ที่ Profile Footer ด้านล่างแทน ให้หัว Sidebar โล่งสะอาดตา | `ไม่มี — เป็นการปรับ Layout/UI ฝั่ง Frontend เท่านั้น` | แก้ปัญหาปุ่มเบียดโลโก้ตอนยุบเมนูโดยใช้ฟังก์ชัน `toggleSidebarCollapse()` เดิม ไม่ต้องแตะ Backend หรือ DB | `ng build: PASS \| ng test: 8 files, 13 passed \| Zero-Hardcode` |

## [2026-11-19] Portal Dashboard (ESS + Team/Org) & Ticky Sidebar + Mindful Metrics Cards

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `AppShellComponent` (`navigation.config.ts`, `_tokens.css`, `_utilities.css`) | ยกระดับ Sidebar ให้ย่อ-ขยายได้ มีช่องค้นหาเมนู ไอคอน SVG เส้นเน้นซ้าย 3px และ Profile Footer ตามแนวทาง Ticky Admin UX พร้อมเพิ่ม Token `--radius-xl` / `--text-2xl` | `ไม่มี — ใช้โครง Session และ Dynamic Permissions เดิม (/api/v1/auth/me)` | จัดการ Layout, ไอคอน และตัวกรองเมนูฝั่ง UI โดยอิงสิทธิ์จาก Session Store เพื่อไม่ให้ต้องเพิ่ม Endpoint ฝั่ง Backend | `ng build: PASS \| ng test: 8 files, 13 passed \| Zero-Hardcode` |
| `PortalDashboardPageComponent` + 5 Cards (`LatestPayslipCard`, `MyRecentRequestsPanel`, `TeamPulseCard`, `HrOverviewCard`, `PayrollReadinessCard`) | เพิ่มมุมมอง 2 ชั้น (งานของฉัน / ภาพรวมทีมและองค์กร), สลิปเงินเดือนล่าสุดพร้อม Privacy Mask Toggle, วงแหวน % เข้างานทีม, แจ้งเตือนครบโปร/หมดสัญญา 30 วัน และความพร้อมตัดรอบเงินเดือน | `เพิ่ม Backend — DashboardController (4 Endpoints: my-summary, team-pulse, hr-overview, payroll-readiness), DashboardService, DashboardDtos (ไม่แก้ DB Schema)` | งาน Dashboard ต้องการ Aggregate Count/Summary จากหลายตารางใน SQL โดยตรงเพื่อไม่ให้ Angular ยิง Paged API ดึงข้อมูลทั้งบริษัทมาคำนวณฝั่งหน้าบ้าน; ใช้ตารางเดิมครบจึงไม่ต้องทำ DB Migration | `dotnet build: PASS (0 Errors) \| ng build: PASS \| ng test: 4/4 PASS (รวมเคส API: OFF 503)` |

## [2026-11-19] Setup Implementation Benchmark Rule & Root AGENTS.md

| หน้า / Component ที่ทำ | ทำทำไม | เพิ่ม/แก้ Backend / DB ไหม | เหตุผลที่ต้องใส่ / ไม่ใส่ | ผลตรวจ (Build / API: OFF / Zero-Hardcode) |
| :--- | :--- | :--- | :--- | :--- |
| `plan/07-implementation-benchmark-rules.md`, `docs/BENCHMARK_LOG.md`, `AGENTS.md`, `README.md`, `plan/06-testing-and-api-toggle.md` | ตั้งกฎ Benchmark Traceability ให้ทุกงานบันทึกหน้า/Component เหตุผล การแตะ Backend/DB และผลตรวจจริง เพื่อกัน Bloat และย้อนตรวจสอบได้ทั้งโปรเจกต์ | `ไม่มี — เป็นเอกสารกฎระดับโปรเจกต์และ Root Agent Rule` | แยกเป็นไฟล์กฎที่ 7 (`plan/07-*`) + `AGENTS.md` ที่ root เพื่อให้ Antigravity และ Agent อื่นโหลดอัตโนมัติทันทีโดยไม่ซ้ำซ้อน token กับ `GEMINI.md` และไม่กระทบ global plugin `sister` | `Build: N/A (Docs/Rules only) \| API: OFF: N/A \| Rules & Links Verified` |
