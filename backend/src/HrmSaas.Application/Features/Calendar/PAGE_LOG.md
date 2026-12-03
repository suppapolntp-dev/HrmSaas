# Work Log — Calendar

- **Component / Module:** `CalendarService` & `CalendarDtos`
- **Path:** `backend/src/HrmSaas.Application/Features/Calendar/`
- **Status:** `Done`

<!-- PAGE_LOG_ENTRIES_START -->

## [2026-12-04] สร้างโมดูล Company Calendar (วันหยุดนักขัตฤกษ์, วันหยุดบริษัท, กิจกรรม, วันตัดรอบ)

| สิ่งที่สั่ง (Request) | สิ่งที่ทำไปแล้ว / ไฟล์ที่เขียน (Done & Files) | ผลลัพธ์ / Error ที่เจอ (Result & Errors) | Backend / DB ที่แตะ | ค้างทำต่อ / หมายเหตุ (Pending) |
| :--- | :--- | :--- | :--- | :--- |
| นึกออกแล้วขาดอะไร ปฏิทินของบริษัท | สร้าง `CompanyCalendarEvent.cs`, `CalendarConfigurations.cs`, `CalendarDtos.cs`, `CalendarService.cs` และเพิ่มสิทธิ์ `portal.calendar.read`, `org.calendar.manage` + Seed วันหยุด/กิจกรรม 2026–2027 ใน `DatabaseSeeder.cs` | `dotnet build HrmSaas.sln`: PASS (0 errors) \| PG Migration + RLS (`rowsecurity = t`): PASS \| Live HTTP (`HR` GET 5 / POST 201 / DELETE 204, `USER` GET 200 / POST 403): PASS | เพิ่มตาราง `company_calendar_events` + RLS + Migration `20261203181942_AddCompanyCalendar` | พัฒนาหน้าจอ Angular ปฏิทินบริษัทในเฟส Frontend |
