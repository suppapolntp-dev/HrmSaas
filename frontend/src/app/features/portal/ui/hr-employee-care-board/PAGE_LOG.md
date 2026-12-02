# PAGE_LOG — `frontend/src/app/features/portal/ui/hr-employee-care-board/`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-11-25] ปรับโฉมการ์ดแท็บ `ดูแลรายบุคคล` (รวม Donut + ชั่วโมงทำงาน โทน Sunset Orange, Data Card ประวัติเงินเดือน, ลบการ์ด Employee 360 ซ้ำ)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับการ์ดแท็บ `ดูแลรายบุคคล`: รวม `รูปแบบการเข้างาน` + `ชั่วโมงทำงาน 30 วัน` เป็น Donut Dashboard Model (Dribbble 25742544) และปรับเฉดสีกราฟโดนัทเป็นธีม Sunset Orange ตามระบบ, ปรับ `ประวัติเงินเดือน` เป็น Data Card Model (Dribbble 25548488), ลบการ์ด `Employee 360` ที่ซ้ำออก | 1) เพิ่ม Section 7 Chart Palette Tokens โทน Sunset Orange tonal progression (Light/Dark: `--chart-series-1..5`, `--chart-compare-primary`, `--chart-compare-secondary`) ใน `frontend/src/styles/_tokens.css`<br>2) สร้าง `<app-attendance-donut-card>` (`attendance-donut-card/attendance-donut-card.component.{ts,html,css}`)<br>3) สร้าง `<app-salary-data-card>` (`salary-data-card/salary-data-card.component.{ts,html,css}`)<br>4) อัปเดต `hr-employee-care-board.component.{ts,html,css}` ลบการ์ด `Employee 360` ซ้ำ, การ์ดชั่วโมงแยก และ markup เก่า; ย้าย `ประวัติล่าสุด / Progress` ไปคอลัมน์ขวา และวางการ์ดใหม่ 2 ใบเต็มคอลัมน์กลาง `2fr`<br>5) ขยาย Unit Test ใน `portal-dashboard-page.component.spec.ts` | - **Error ระหว่างทำ:** `hr-employee-care-board.component.css` เกิน budget `4.00 kB` ชั่วคราว (`5.25 kB` -> `4.40 kB`) → ยุบ utility class ร่วมกันจนเหลือ `4,430 B` raw (`< 4.00 kB` compiled, 0 warning)<br>- **ผลตรวจจริง (`@verifier`):** `npm run build` PASS (0 errors, 0 budget warning ทั้ง 3 components: board `4,430 B`, donut `3,888 B`, salary `3,614 B`); `ng test --watch=false` PASS (10/10 files, 36/36 tests, `portal-dashboard-page.component.spec.ts` 5/5 + `API: OFF` PASS); Rules Audit PASS (0 raw colors, 0 badge, 0 directional accent border, 0 gradient/emoji, strict salary masking)<br>- **Live Browser Check:** `Not run` (ไม่มี `browser` subagent ใน worker toolset) | ไม่มี — ใช้ API เดิม `GET /api/v1/dashboard/employee-care` | ตรวจภาพจริง Light/Dark Mode และสวิตช์ `API: OFF` บนเบราว์เซอร์ที่ `/portal/dashboard` แท็บ `ดูแลรายบุคคล` |

## [2026-11-24] ลบ Left-Border Accent (`border-left`) ออกจาก `.mindful-metric-card`

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ลบขอบสีด้านซ้ายของ card ออก | ลบ `border-left: 3px solid` และ `.tone-border-*` ออกจาก `hr-employee-care-board.component.{html,css}` | `ng build` PASS, `ng test` 10 files / 36 passed | ไม่มี — ใช้ `GET /api/v1/dashboard/employee-care` เดิม | ไม่มี |

## [2026-11-24] ย่อขนาด `.mindful-metric-card` ให้กระชับขึ้น

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ลดขนาด card ลงหน่อย | ลด padding, gap, font-size (`--text-sm`), ความกว้าง/สูงของ pill bars และย่อ selector CSS ใน `hr-employee-care-board.component.{html,css}` | `ng build` PASS (ไม่เกิน 8.00 kB), `ng test` 10 files / 36 passed | ไม่มี — ใช้ `GET /api/v1/dashboard/employee-care` เดิม | ไม่มี |

## [2026-11-24] ปรับรายการ `ประวัติล่าสุด / Progress` เป็น Mindful Metrics Card (Dribbble 25512609)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| ปรับการ์ด `ลงเวลาทำงาน 2026-11-24 · - PRESENT` เป็น Mindful Metrics Card | แก้ไข `hr-employee-care-board.component.{ts,html,css}` เพิ่ม `getActivityStatusLabel`, `getActivityHeadline`, `getActivityBarFillCount` และสไตล์ `.mindful-metric-card` + `.mindful-pill-bars` | `ng build` PASS (CSS `7.99 kB < 8.00 kB`), `ng test` 10 files / 36 passed | ไม่มี — ใช้ `GET /api/v1/dashboard/employee-care` เดิม | ไม่มี |

## [2026-11-24] สร้าง `HrEmployeeCareBoardComponent` ตามแบบ Nixtio (Dribbble 27676367)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| สร้าง UI Dashboard พนักงานรายบุคคลสำหรับ HR | สร้าง `hr-employee-care-board.component.{ts,html,css}` (Bento 3 คอลัมน์, แถบเลือกพนักงานด้านบน, โปรไฟล์ + KPI ย่อย + โควตาวันลา + กิจกรรมล่าสุด + SVG Donut 30 วัน + กราฟเงินเดือน 12 งวด + Milestones, ใช้ `<app-status-indicator>` และ CSS tokens `_tokens.css`) | `ng build` PASS (CSS 6.75 kB < 8 kB), `ng test` 10 files / 36 passed | ใช้ `GET /api/v1/dashboard/employee-care` | ไม่มี |
