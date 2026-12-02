# Work Log — Payslip Card

- **Component / Module:** `PayslipCardComponent`
- **Path:** `frontend/src/app/features/portal/ui/payslip-card/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-11-24] เปลี่ยนชื่อจาก `latest-payslip-card` เป็น `payslip-card` (`PayslipCardComponent`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ถอดคำนำหน้า `latest-` ออกจากชื่อไฟล์และคอมโพเนนต์ (`ผมไม่ชอบให้มีชื่อนี้นำหน้าเพราะไม่ค่อยเข้าใจ latest`) | เปลี่ยนชื่อโฟลเดอร์และไฟล์ `latest-payslip-card/*` เป็น `payslip-card/payslip-card.component.ts`, `.html`, `.css`, เปลี่ยนคลาสเป็น `PayslipCardComponent` (`app-payslip-card`), และอัปเดต import/template ใน `PortalDashboardPageComponent` | `ng build`: PASS<br>`ng test`: 10 files, 35 passed | `ไม่มี — ใช้ LatestPayslipSnapshotDto เดิมจาก GET /api/v1/dashboard/my-summary` | `ไม่มี` |

## [2026-11-24] คืนค่าดีไซน์ TimeTracker Stat Cards + SVG Area Sparkline ใน LatestPayslipCardComponent

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เอาการ์ดเงินเดือนแบบ TimeTracker กลับมา (`แล้ว card เงินเดือนก็เอากลับมาด้วย`) | คืนค่า `latest-payslip-card.component.ts`, `.html`, `.css` กลับเป็น Grid Stat Cards แบบ TimeTracker (ซ้าย: หัวข้อ + ตัวเลขใหญ่ + trend icon + %; ขวา: SVG Area Sparkline + peak dot + % label) พร้อม Privacy Masking | `ng build`: PASS (0 CSS budget warn on this component)<br>`ng test`: 10 files, 35 passed | `ไม่มี — ใช้ LatestPayslipSnapshotDto เดิมจาก GET /api/v1/dashboard/my-summary` | `ไม่มี` |

## [2026-11-24] ย้อนกลับ LatestPayslipCardComponent เป็น Layout เดิม (`payslip-net-row` + `payslip-breakdown`)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ย้อนกลับเป็นแบบเดิม (`ผมว่าย้อนกลับแบบเดิมดีกว่า`) | คืนค่า `latest-payslip-card.component.ts`, `.html`, `.css` กลับเป็น layout เดิม (`payslip-net-row` พร้อม left-border `--action-primary-bg` + `payslip-breakdown` 2 ช่อง `รายได้รวม` / `รายการหักรวม` และ Privacy Masking `••••••`) | `ng build`: PASS<br>`ng test`: 10 files, 35 passed | `ไม่มี — ใช้ LatestPayslipSnapshotDto เดิมจาก GET /api/v1/dashboard/my-summary` | `ไม่มี` |

## [2026-11-24] ปรับ Stat Card ภายใน LatestPayslipCardComponent ให้ตรงทรง TimeTracker (ซ้ายตัวเลข+Trend Icon / ขวา SVG Area Sparkline)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับการ์ดย่อยให้ตรงรูปตัวอย่าง `Productive Time / Day` (ซ้ายตัวเลข+trend icon, ขวา area sparkline) | ปรับ `latest-payslip-card.component.ts`, `.html`, `.css`: ตัด border-left สีส้มออก, ใช้ 2-col grid (`stat-card--wide` สำหรับ `Net Pay` + 2 คอลัมน์ `Gross` / `Deductions`), วางซ้าย (title/unit, big value, trend SVG icon + %) และขวา (SVG Area Sparkline + peak dot + % label) พร้อม Privacy Masking (`••••••` / `••%` / เส้นแบน) | `ng build`: PASS (0 CSS budget warn on this component)<br>`ng test`: 10 files, 35 passed | `ไม่มี — ใช้ LatestPayslipSnapshotDto เดิมจาก GET /api/v1/dashboard/my-summary` | `ไม่มี` |

## [2026-11-24] ปรับโฉม LatestPayslipCardComponent เป็น Grid Stat Cards (TimeTracker Style)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับ `section[aria-label="สลิปเงินเดือนงวดล่าสุด"]` ให้ใช้ดีไซน์แบบ Grid Stat Cards (`TimeTracker - Data/Stat Cards`) | ปรับ `latest-payslip-card.component.ts`, `.html`, `.css` แยก 3 Stat Cards (`เงินได้สุทธิ / Net Pay`, `รายได้รวม / Gross`, `รายการหักรวม / Deductions`) ใน `.payslip-stat-grid` (`repeat(auto-fit, minmax(160px, 1fr))`) พร้อม `computed()` คำนวณสัดส่วน % และ micro progress bar จากยอดจริง และคง Privacy Masking (`••••••` / `••%`) | `ng build`: PASS (0 CSS budget warn on this component)<br>`ng test`: 10 files, 35 passed | `ไม่มี — ใช้ข้อมูล LatestPayslipSnapshotDto เดิมจาก GET /api/v1/dashboard/my-summary` | `ไม่มี` |

## [2026-11-19] สร้าง LatestPayslipCardComponent (พร้อม Privacy Mask + Mindful Metrics)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| เพิ่มการ์ดสลิปเงินเดือนล่าสุดพร้อมซ่อนตัวเลข และปรับขอบมนตาม Mindful Metrics (`25512609`) | สร้าง `latest-payslip-card.component.ts`, `.html`, `.css` แสดงยอดสุทธิ, รายได้รวม, รายการหัก, `app-status-indicator` ปิดงวด, และปุ่มซ่อน/แสดงยอด (`••••••`) | `ng build`: PASS<br>`ng test`: 13/13 passed (Zero Errors) | `ไม่มี — รับ LatestPayslipSnapshotDto จาก GET /api/v1/dashboard/my-summary` | `ไม่มี` |
