using System.Net;
using System.Security.Cryptography;
using HrmSaas.Domain.Assets;
using HrmSaas.Domain.Attendance;
using HrmSaas.Domain.Compensation;
using HrmSaas.Domain.Compliance;
using HrmSaas.Domain.Contingent;
using HrmSaas.Domain.Customization;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Engagement;
using HrmSaas.Domain.Expenses;
using HrmSaas.Domain.Helpdesk;
using HrmSaas.Domain.Identity;
using HrmSaas.Domain.Integrations;
using HrmSaas.Domain.LaborRelations;
using HrmSaas.Domain.Learning;
using HrmSaas.Domain.Offboarding;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Payroll;
using HrmSaas.Domain.Performance;
using HrmSaas.Domain.Platform;
using HrmSaas.Domain.Recruitment;
using HrmSaas.Domain.Workflows;
using HrmSaas.Domain.Workforce;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Infrastructure.Persistence.Seed;

public sealed class DatabaseSeeder
{
    public static readonly Guid DemoTenantId = Guid.Parse("01930000-0000-7000-8000-000000000001");
    public static readonly Guid DemoCompanyId = Guid.Parse("01930000-0000-7000-8000-000000000002");
    public static readonly Guid DemoBranchId = Guid.Parse("01930000-0000-7000-8000-000000000003");

    public async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        // Step 1: Seed Global Master Permissions
        List<Permission> allPermissions = await SeedPermissionsAsync(dbContext, cancellationToken);

        // Step 2: Seed Global Statutory Tables (Thai Tax Brackets & SSO Configuration)
        await SeedStatutoryTablesAsync(dbContext, cancellationToken);

        // Step 3: Seed Demo Tenant, Company, and Branch
        bool hasTenant = await dbContext.Tenants
            .IgnoreQueryFilters()
            .AnyAsync(x => x.Id == DemoTenantId, cancellationToken);

        if (hasTenant)
        {
            await EnsureHrDashboardPermissionAsync(dbContext, allPermissions, cancellationToken);
            await EnsureDemoLeaveBalancesAsync(dbContext, cancellationToken);
            await EnsureDemoEmployeeContactsAsync(dbContext, cancellationToken);
            await EnsureExtendedHrmModulesSeededAsync(dbContext, allPermissions, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return;
        }

        var tenant = Tenant.Create(
            code: "TENANT-DEMO",
            name: "HrmSaas Demo Group Co., Ltd.",
            subscriptionPlan: "ENTERPRISE",
            status: TenantStatus.Active,
            id: DemoTenantId);
        dbContext.Tenants.Add(tenant);

        var company = Company.Create(
            tenantId: DemoTenantId,
            code: "COMP-HQ",
            legalName: "บริษัท เอชอาร์เอ็ม ซาส เดโม จำกัด",
            taxId: "0105569000123",
            ssoEmployerCode: "1000123456",
            baseCurrency: "THB",
            id: DemoCompanyId);
        dbContext.Companies.Add(company);

        var branch = Branch.Create(
            tenantId: DemoTenantId,
            companyId: DemoCompanyId,
            code: "BR-BKK",
            name: "สำนักงานใหญ่ กรุงเทพฯ",
            timezone: "Asia/Bangkok",
            latitude: 13.7563309m,
            longitude: 100.5017651m,
            geofenceRadiusMeters: 250,
            allowedIps: ["127.0.0.1", "::1"],
            id: DemoBranchId);
        var branchCnx = Branch.Create(
            tenantId: DemoTenantId,
            companyId: DemoCompanyId,
            code: "BR-CNX",
            name: "สาขาเชียงใหม่",
            timezone: "Asia/Bangkok",
            latitude: 18.7883439m,
            longitude: 98.9853008m,
            geofenceRadiusMeters: 200,
            allowedIps: ["127.0.0.1"]);
        var branchHkt = Branch.Create(
            tenantId: DemoTenantId,
            companyId: DemoCompanyId,
            code: "BR-HKT",
            name: "สาขาภูเก็ต",
            timezone: "Asia/Bangkok",
            latitude: 7.8804479m,
            longitude: 98.3922504m,
            geofenceRadiusMeters: 200,
            allowedIps: ["127.0.0.1"]);
        var branchCbi = Branch.Create(
            tenantId: DemoTenantId,
            companyId: DemoCompanyId,
            code: "BR-CBI",
            name: "สาขาชลบุรี",
            timezone: "Asia/Bangkok",
            latitude: 13.3611431m,
            longitude: 100.9846717m,
            geofenceRadiusMeters: 250,
            allowedIps: ["127.0.0.1"]);
        var branchKkn = Branch.Create(
            tenantId: DemoTenantId,
            companyId: DemoCompanyId,
            code: "BR-KKN",
            name: "สาขาขอนแก่น",
            timezone: "Asia/Bangkok",
            latitude: 16.4321938m,
            longitude: 102.8236214m,
            geofenceRadiusMeters: 200,
            allowedIps: ["127.0.0.1"]);
        dbContext.Branches.AddRange(branch, branchCnx, branchHkt, branchCbi, branchKkn);

        // Step 4: Seed Departments, Positions, and Job Grades
        var deptExec = Department.Create(DemoTenantId, DemoCompanyId, "DEPT-EXEC", "ผู้บริหารและปฏิบัติการ");
        var deptHr = Department.Create(DemoTenantId, DemoCompanyId, "DEPT-HR", "ฝ่ายทรัพยากรบุคคล", deptExec.Id);
        var deptAcc = Department.Create(DemoTenantId, DemoCompanyId, "DEPT-ACC", "ฝ่ายบัญชีและการเงิน", deptExec.Id);
        var deptIt = Department.Create(DemoTenantId, DemoCompanyId, "DEPT-IT", "ฝ่ายเทคโนโลยีสารสนเทศ", deptExec.Id);
        var deptOps = Department.Create(DemoTenantId, DemoCompanyId, "DEPT-OPS", "ฝ่ายปฏิบัติการสาขา", deptExec.Id);
        dbContext.Departments.AddRange(deptExec, deptHr, deptAcc, deptIt, deptOps);

        var posStaff = Position.Create(DemoTenantId, DemoCompanyId, "POS-STAFF", "เจ้าหน้าที่ประจำทีม");
        var posLead = Position.Create(DemoTenantId, DemoCompanyId, "POS-LEAD", "หัวหน้าทีมปฏิบัติการ");
        var posHr = Position.Create(DemoTenantId, DemoCompanyId, "POS-HR", "ผู้จัดการฝ่ายบุคคล");
        var posAcc = Position.Create(DemoTenantId, DemoCompanyId, "POS-ACC", "สมุห์บัญชี");
        var posIt = Position.Create(DemoTenantId, DemoCompanyId, "POS-IT", "วิศวกรระบบ");
        dbContext.Positions.AddRange(posStaff, posLead, posHr, posAcc, posIt);

        var grade1 = JobGrade.Create(DemoTenantId, DemoCompanyId, "JG-1", 1, "Staff");
        var grade2 = JobGrade.Create(DemoTenantId, DemoCompanyId, "JG-2", 2, "Senior / Lead");
        var grade3 = JobGrade.Create(DemoTenantId, DemoCompanyId, "JG-3", 3, "Manager / Admin");
        var grade4 = JobGrade.Create(DemoTenantId, DemoCompanyId, "JG-4", 4, "Department Director");
        var grade5 = JobGrade.Create(DemoTenantId, DemoCompanyId, "JG-5", 5, "Executive");
        dbContext.JobGrades.AddRange(grade1, grade2, grade3, grade4, grade5);

        // Step 5: Seed Default 6 Roles & RolePermissions
        Dictionary<string, Role> roles = SeedRolesAndPermissions(dbContext, DemoTenantId, DemoCompanyId, allPermissions);

        // Step 6: Seed Demo Users & Employees for All 6 Profiles
        List<Employee> seededEmployees = await SeedDemoUsersAndEmployeesAsync(
            dbContext,
            DemoTenantId,
            DemoCompanyId,
            DemoBranchId,
            deptOps,
            deptHr,
            deptAcc,
            deptIt,
            deptExec,
            posStaff,
            posLead,
            posHr,
            posAcc,
            posIt,
            grade1,
            grade2,
            grade3,
            roles,
            cancellationToken);

        // Step 7: Seed Shift Definitions, Rosters, Attendance, Leave, Workflows, and Payroll Demo Data (5 each)
        List<ShiftDefinition> seededShifts = SeedShiftDefinitions(dbContext, DemoTenantId, DemoCompanyId);
        SeedRostersAndAttendance(dbContext, DemoTenantId, DemoCompanyId, DemoBranchId, seededEmployees, seededShifts);
        SeedLeaveAndWorkflows(dbContext, DemoTenantId, DemoCompanyId, roles, seededEmployees, deptOps, deptIt);
        List<SalaryComponent> seededComponents = SeedSalaryComponents(dbContext, DemoTenantId, DemoCompanyId);
        SeedPayrollDemoData(dbContext, DemoTenantId, DemoCompanyId, seededEmployees, seededComponents);

        await dbContext.SaveChangesAsync(cancellationToken);
        await EnsureExtendedHrmModulesSeededAsync(dbContext, allPermissions, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task<List<Permission>> SeedPermissionsAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        List<Permission> existing = await dbContext.Permissions
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);

        var permissionSpecs = new (string Code, string Module, string Description)[]
        {
            ("portal.attendance.read", "PORTAL", "ดูประวัติการลงเวลาของตนเองและขอแก้เวลา"),
            ("portal.leave.read", "PORTAL", "ดูโควตาและยื่นใบลาของตนเอง"),
            ("portal.overtime.read", "PORTAL", "ยื่นและดูประวัติคำขอ OT ของตนเอง"),
            ("portal.payslip.read", "PORTAL", "ดูและดาวน์โหลดสลิปเงินเดือนของตนเอง"),
            ("dashboard.hr_overview.read", "PORTAL", "ดูแดชบอร์ดภาพรวมทีมและองค์กร (HR)"),
            ("org.branch.manage", "ORGANIZATION", "จัดการข้อมูลบริษัท สาขา พิกัด GPS และ IP Whitelist"),
            ("org.structure.manage", "ORGANIZATION", "จัดการโครงสร้างแผนก ตำแหน่ง และ Job Grade"),
            ("employee.read", "EMPLOYEE", "ดูรายชื่อและโปรไฟล์พนักงาน"),
            ("employee.create", "EMPLOYEE", "รับพนักงานใหม่ (Onboarding)"),
            ("employee.update", "EMPLOYEE", "แก้ไขข้อมูลพนักงาน สัญญาจ้าง และสายบังคับบัญชา"),
            ("attendance.shift.manage", "ATTENDANCE", "ตั้งค่ารูปแบบกะงานและเวลาพัก"),
            ("attendance.roster.manage", "ATTENDANCE", "จัดตารางกะ Roster Matrix"),
            ("attendance.log.read", "ATTENDANCE", "ตรวจสอบบันทึกเวลาเข้า-ออกงานรายวัน"),
            ("workflow.approve", "WORKFLOW", "อนุมัติหรือปฏิเสธคำขอใน Approval Inbox"),
            ("workflow.policy.manage", "WORKFLOW", "ตั้งค่าประเภทวันลาและนโยบายโควตา"),
            ("workflow.route.manage", "WORKFLOW", "ตั้งค่าสายอนุมัติ Multi-Step Workflow"),
            ("payroll.period.manage", "PAYROLL", "เปิดและจัดการงวดเงินเดือน"),
            ("payroll.calculate", "PAYROLL", "คำนวณเงินเดือน ภาษี และ Lock งวดเงินเดือน"),
            ("settings.rbac.manage", "SETTINGS", "จัดการ Role และ Permission Matrix"),
            ("settings.audit.read", "SETTINGS", "ตรวจสอบ Audit Logs"),
            ("portal.performance.read", "PORTAL", "ดูและประเมินเป้าหมาย KPI/OKR ของตนเอง"),
            ("portal.learning.read", "PORTAL", "ดูทักษะและลงทะเบียนคอร์สเรียนออนไลน์ของตนเอง"),
            ("portal.expense.read", "PORTAL", "ยื่นและติดตามคำขอเบิกค่าใช้จ่ายของตนเอง"),
            ("portal.asset.read", "PORTAL", "ดูทรัพย์สินบริษัทที่ถือครองอยู่"),
            ("portal.engagement.read", "PORTAL", "ดูและส่ง Achievement Card ชื่นชมเพื่อนร่วมงาน"),
            ("recruitment.read", "RECRUITMENT", "ดูประกาศรับสมัครงาน ผู้สมัคร และรายการ Onboarding"),
            ("recruitment.manage", "RECRUITMENT", "จัดการประกาศรับสมัครงาน คัดกรองผู้สมัคร และ Onboarding"),
            ("performance.manage", "PERFORMANCE", "จัดการรอบประเมิน เป้าหมาย KPI/OKR และผลประเมินทีม"),
            ("learning.manage", "LEARNING", "จัดการคลังทักษะและคอร์สเรียน LMS"),
            ("expense.manage", "EXPENSE", "จัดการหมวดหมู่ค่าใช้จ่ายและบันทึกการจ่ายเงินชดเชย"),
            ("asset.manage", "ASSET", "จัดการทะเบียนทรัพย์สินและส่งมอบ/รับคืนทรัพย์สิน"),
            ("engagement.manage", "ENGAGEMENT", "จัดการป้าย Achievement Card"),
            ("analytics.executive.read", "ANALYTICS", "ดูแดชบอร์ดวิเคราะห์ข้อมูล HR เชิงลึกสำหรับผู้บริหาร"),
            ("portal.calendar.read", "PORTAL", "ดูปฏิทินวันหยุดและกิจกรรมของบริษัท"),
            ("org.calendar.manage", "ORGANIZATION", "จัดการปฏิทินวันหยุดนักขัตฤกษ์และกิจกรรมบริษัท"),
            ("portal.welfare.read", "PORTAL", "ดูนโยบายสวัสดิการ ยื่นเบิกสวัสดิการ และขอกู้ยืมสวัสดิการของตนเอง"),
            ("compensation.manage", "COMPENSATION", "จัดการโครงสร้างเงินเดือน สวัสดิการ ประกันกลุ่ม และสินเชื่อพนักงาน"),
            ("offboarding.read", "OFFBOARDING", "ดูรายการพ้นสภาพพนักงาน Clearance และกำหนดการเกษียณอายุ"),
            ("offboarding.manage", "OFFBOARDING", "จัดการการลาออก Clearance คืนทรัพย์สิน และนโยบายเกษียณอายุ"),
            ("labor_relations.read", "LABOR_RELATIONS", "ดูข้อมูลวินัยพนักงาน ใบเตือน และการร้องเรียน"),
            ("labor_relations.manage", "LABOR_RELATIONS", "จัดการคดีวินัย ใบเตือน คำร้องเรียน และเกณฑ์ค่าชดเชย"),
            ("compliance.read", "COMPLIANCE", "ดูสถานะ PDPA นโยบายเก็บข้อมูล และรายงานความปลอดภัย จป."),
            ("compliance.manage", "COMPLIANCE", "จัดการความยินยอม PDPA นโยบายลบข้อมูล และอุบัติเหตุในการทำงาน"),
            ("helpdesk.read", "HELPDESK", "เปิด Ticket สอบถาม HR อ่านคู่มือพนักงาน และขอหนังสือรับรอง"),
            ("helpdesk.manage", "HELPDESK", "จัดการคิว HR Ticket ตั้งค่า SLA คู่มือพนักงาน และออกหนังสือรับรอง"),
            ("engagement.announce.manage", "ENGAGEMENT", "จัดการประกาศข่าวสารบริษัทและแบบสำรวจ eNPS / Pulse Survey"),
            ("workforce.read", "WORKFORCE", "ดูแผนกำลังคน Key Positions, Succession และ 9-Box Grid"),
            ("workforce.manage", "WORKFORCE", "จัดการงบอัตรากำลังคน แผนสืบทอดตำแหน่ง และตำแหน่งงานภายใน"),
            ("contingent.read", "CONTINGENT", "ดูสัญญาฟรีแลนซ์ Outsource ใบรับรอง ภ.ง.ด.3 และ Work Permit"),
            ("contingent.manage", "CONTINGENT", "จัดการสัญญาจ้างภายนอก 50 ทวิ/ภ.ง.ด.3, ใบอนุญาตทำงาน และ Timesheet"),
            ("learning.compliance.manage", "LEARNING", "จัดการงบประมาณอบรมและรายงาน พ.ร.บ. พัฒนาฝีมือแรงงาน"),
            ("integrations.read", "INTEGRATIONS", "ดูการตั้งค่า SSO, เครื่องสแกนนิ้ว/ใบหน้า และผังบัญชี GL"),
            ("integrations.manage", "INTEGRATIONS", "จัดการ SSO, Biometric Devices และการส่งออกบัญชี GL"),
            ("settings.customization.manage", "SETTINGS", "จัดการ Custom Fields และ Tenant Webhooks"),
            ("platform.manage", "PLATFORM", "จัดการแพ็กเกจ SaaS, Subscription, Feature Flags และ Billing")
        };

        var existingByCode = new Dictionary<string, Permission>(StringComparer.OrdinalIgnoreCase);
        foreach (Permission item in existing)
        {
            existingByCode[item.Code] = item;
        }

        foreach (var spec in permissionSpecs)
        {
            if (!existingByCode.ContainsKey(spec.Code))
            {
                var created = Permission.Create(spec.Code, spec.Module, spec.Description);
                dbContext.Permissions.Add(created);
                existingByCode[created.Code] = created;
            }
        }

        return existingByCode.Values.ToList();
    }

    private static async Task SeedStatutoryTablesAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        bool hasTaxBrackets = await dbContext.TaxBrackets.AnyAsync(
            x => x.CountryCode == "TH" && x.TaxYear == 2026,
            cancellationToken);

        if (!hasTaxBrackets)
        {
            dbContext.TaxBrackets.AddRange(
                TaxBracket.Create(2026, "TH", 0m, 150000m, 0m),
                TaxBracket.Create(2026, "TH", 150000.0001m, 300000m, 5m),
                TaxBracket.Create(2026, "TH", 300000.0001m, 500000m, 10m),
                TaxBracket.Create(2026, "TH", 500000.0001m, 750000m, 15m),
                TaxBracket.Create(2026, "TH", 750000.0001m, 1000000m, 20m),
                TaxBracket.Create(2026, "TH", 1000000.0001m, 2000000m, 25m),
                TaxBracket.Create(2026, "TH", 2000000.0001m, 5000000m, 30m),
                TaxBracket.Create(2026, "TH", 5000000.0001m, null, 35m));
        }

        bool hasSsoConfig = await dbContext.SsoConfigurations.AnyAsync(
            x => x.CountryCode == "TH",
            cancellationToken);

        if (!hasSsoConfig)
        {
            dbContext.SsoConfigurations.Add(
                SsoConfiguration.Create(
                    countryCode: "TH",
                    effectiveFrom: new DateOnly(2026, 1, 1),
                    effectiveTo: null,
                    employeeRatePercent: 5.0m,
                    employerRatePercent: 5.0m,
                    minWageBase: 1650m,
                    maxWageBase: 15000m));
        }
    }

    private static Dictionary<string, Role> SeedRolesAndPermissions(
        AppDbContext dbContext,
        Guid tenantId,
        Guid companyId,
        List<Permission> allPermissions)
    {
        var permissionMap = new Dictionary<string, Permission>(StringComparer.OrdinalIgnoreCase);
        foreach (Permission permission in allPermissions)
        {
            permissionMap[permission.Code] = permission;
        }

        var roleConfigs = new (string Code, string Name, string[] PermissionCodes)[]
        {
            ("USER", "Employee (User)", [
                "portal.attendance.read", "portal.leave.read", "portal.overtime.read", "portal.payslip.read"
            ]),
            ("OPERATION", "Operation Manager", [
                "portal.attendance.read", "portal.leave.read", "portal.overtime.read", "portal.payslip.read",
                "employee.read", "attendance.shift.manage", "attendance.roster.manage", "attendance.log.read",
                "workflow.approve"
            ]),
            ("HR", "Human Resources", [
                "portal.attendance.read", "portal.leave.read", "portal.overtime.read", "portal.payslip.read",
                "dashboard.hr_overview.read",
                "org.structure.manage", "employee.read", "employee.create", "employee.update",
                "attendance.shift.manage", "attendance.roster.manage", "attendance.log.read",
                "workflow.approve", "workflow.policy.manage", "workflow.route.manage",
                "payroll.period.manage", "payroll.calculate"
            ]),
            ("ACCOUNTING", "Accounting & Payroll", [
                "portal.attendance.read", "portal.leave.read", "portal.overtime.read", "portal.payslip.read",
                "employee.read", "payroll.period.manage", "payroll.calculate", "settings.audit.read"
            ]),
            ("ADMIN", "Company Admin", [
                "portal.attendance.read", "portal.leave.read", "portal.overtime.read", "portal.payslip.read",
                "dashboard.hr_overview.read",
                "org.branch.manage", "org.structure.manage", "employee.read", "employee.create", "employee.update",
                "attendance.shift.manage", "workflow.approve", "workflow.policy.manage", "workflow.route.manage",
                "payroll.period.manage", "settings.rbac.manage", "settings.audit.read"
            ]),
            ("IT", "IT & Security Admin", [
                "portal.attendance.read", "portal.leave.read", "portal.overtime.read", "portal.payslip.read",
                "org.branch.manage", "workflow.route.manage", "settings.rbac.manage", "settings.audit.read"
            ])
        };

        var result = new Dictionary<string, Role>(StringComparer.OrdinalIgnoreCase);

        foreach (var cfg in roleConfigs)
        {
            var role = Role.Create(tenantId, companyId, cfg.Code, cfg.Name, isSystemRole: true);
            dbContext.Roles.Add(role);
            result[cfg.Code] = role;

            foreach (string permCode in cfg.PermissionCodes)
            {
                if (permissionMap.TryGetValue(permCode, out Permission? permission))
                {
                    dbContext.RolePermissions.Add(RolePermission.Create(role.Id, permission.Id));
                }
            }
        }

        return result;
    }

    private static Task<List<Employee>> SeedDemoUsersAndEmployeesAsync(
        AppDbContext dbContext,
        Guid tenantId,
        Guid companyId,
        Guid branchId,
        Department deptOps,
        Department deptHr,
        Department deptAcc,
        Department deptIt,
        Department deptExec,
        Position posStaff,
        Position posLead,
        Position posHr,
        Position posAcc,
        Position posIt,
        JobGrade grade1,
        JobGrade grade2,
        JobGrade grade3,
        Dictionary<string, Role> roles,
        CancellationToken cancellationToken)
    {
        string demoPasswordHash = HashPassword("Demo@123456!");
        var hireDate = new DateOnly(2025, 1, 15);

        var accounts = new (string Email, string Phone, string RoleCode, string EmpCode, string FirstName, string LastName, Department Dept, Position Pos, JobGrade Grade, decimal Salary)[]
        {
            ("admin@demo.hrmsaas.local", "081-234-5671", "ADMIN", "EMP-0001", "สมชาย", "บริหารกิจ", deptExec, posLead, grade3, 95000m),
            ("hr@demo.hrmsaas.local", "081-234-5672", "HR", "EMP-0002", "พิมพ์ชนก", "รักษ์คน", deptHr, posHr, grade3, 65000m),
            ("accounting@demo.hrmsaas.local", "081-234-5673", "ACCOUNTING", "EMP-0003", "สุภาวดี", "ตรวจบัญชี", deptAcc, posAcc, grade2, 58000m),
            ("it@demo.hrmsaas.local", "081-234-5674", "IT", "EMP-0004", "ธนกร", "ดูแลระบบ", deptIt, posIt, grade2, 62000m),
            ("operation@demo.hrmsaas.local", "081-234-5675", "OPERATION", "EMP-0005", "กิตติศักดิ์", "คุมสาขา", deptOps, posLead, grade2, 48000m),
            ("user@demo.hrmsaas.local", "081-234-5676", "USER", "EMP-0006", "ณัฐพงษ์", "ตั้งใจงาน", deptOps, posStaff, grade1, 28000m)
        };

        var seededEmployees = new List<Employee>();
        var employeeByCode = new Dictionary<string, Employee>();

        foreach (var account in accounts)
        {
            var user = User.Create(tenantId, account.Email, demoPasswordHash);
            dbContext.Users.Add(user);

            Role role = roles[account.RoleCode];
            dbContext.UserCompanyRoles.Add(UserCompanyRole.Create(tenantId, user.Id, companyId, role.Id));

            var employee = Employee.Create(
                tenantId,
                companyId,
                branchId,
                account.Dept.Id,
                account.Pos.Id,
                account.Grade.Id,
                user.Id,
                account.EmpCode,
                account.FirstName,
                account.LastName,
                hireDate,
                hireDate.AddDays(119),
                EmploymentStatus.Active,
                email: account.Email,
                phone: account.Phone);
            dbContext.Employees.Add(employee);
            seededEmployees.Add(employee);
            employeeByCode[account.EmpCode] = employee;

            var contract = EmploymentContract.Create(
                tenantId,
                companyId,
                employee.Id,
                ContractType.FullTime,
                hireDate,
                null,
                account.Salary,
                PaymentCycle.Monthly,
                isActive: true);
            dbContext.EmploymentContracts.Add(contract);
        }

        // Reporting lines (5 lines): EMP-0002..EMP-0005 report to EMP-0001, EMP-0006 reports to EMP-0005
        if (employeeByCode.TryGetValue("EMP-0001", out Employee? topAdmin) &&
            employeeByCode.TryGetValue("EMP-0005", out Employee? opsManager) &&
            employeeByCode.TryGetValue("EMP-0006", out Employee? staff))
        {
            string[] directToAdminCodes = ["EMP-0002", "EMP-0003", "EMP-0004", "EMP-0005"];
            foreach (string code in directToAdminCodes)
            {
                if (employeeByCode.TryGetValue(code, out Employee? subordinate))
                {
                    dbContext.EmployeeReportingLines.Add(
                        EmployeeReportingLine.Create(
                            tenantId,
                            companyId,
                            subordinate.Id,
                            topAdmin.Id,
                            ReportingLineType.Direct,
                            1,
                            hireDate));
                }
            }

            dbContext.EmployeeReportingLines.Add(
                EmployeeReportingLine.Create(
                    tenantId,
                    companyId,
                    staff.Id,
                    opsManager.Id,
                    ReportingLineType.Direct,
                    1,
                    hireDate));
        }

        return Task.FromResult(seededEmployees);
    }

    private static List<ShiftDefinition> SeedShiftDefinitions(AppDbContext dbContext, Guid tenantId, Guid companyId)
    {
        var dayShift = ShiftDefinition.Create(
            tenantId,
            companyId,
            "SHIFT-DAY-09",
            "กะปกติ (09:00 - 18:00)",
            ShiftType.Normal,
            new TimeOnly(9, 0),
            new TimeOnly(18, 0),
            isOvernight: false,
            gracePeriodMinutes: 15,
            lateAfterMinutes: 15,
            standardWorkMinutes: 480);

        var nightShift = ShiftDefinition.Create(
            tenantId,
            companyId,
            "SHIFT-NIGHT-22",
            "กะดึกข้ามคืน (22:00 - 07:00)",
            ShiftType.Overnight,
            new TimeOnly(22, 0),
            new TimeOnly(7, 0),
            isOvernight: true,
            gracePeriodMinutes: 10,
            lateAfterMinutes: 10,
            standardWorkMinutes: 480);

        var earlyShift = ShiftDefinition.Create(
            tenantId,
            companyId,
            "SHIFT-EARLY-07",
            "กะเช้า (07:00 - 16:00)",
            ShiftType.Normal,
            new TimeOnly(7, 0),
            new TimeOnly(16, 0),
            isOvernight: false,
            gracePeriodMinutes: 10,
            lateAfterMinutes: 10,
            standardWorkMinutes: 480);

        var midShift = ShiftDefinition.Create(
            tenantId,
            companyId,
            "SHIFT-MID-13",
            "กะบ่าย (13:00 - 22:00)",
            ShiftType.Normal,
            new TimeOnly(13, 0),
            new TimeOnly(22, 0),
            isOvernight: false,
            gracePeriodMinutes: 15,
            lateAfterMinutes: 15,
            standardWorkMinutes: 480);

        var flexShift = ShiftDefinition.Create(
            tenantId,
            companyId,
            "SHIFT-FLEX-10",
            "กะยืดหยุ่น (10:00 - 19:00)",
            ShiftType.Flexible,
            new TimeOnly(10, 0),
            new TimeOnly(19, 0),
            isOvernight: false,
            gracePeriodMinutes: 60,
            lateAfterMinutes: 60,
            standardWorkMinutes: 480);

        var shifts = new List<ShiftDefinition> { dayShift, nightShift, earlyShift, midShift, flexShift };
        dbContext.ShiftDefinitions.AddRange(shifts);

        dbContext.ShiftBreakRules.AddRange(
            ShiftBreakRule.Create(tenantId, dayShift.Id, new TimeOnly(12, 0), new TimeOnly(13, 0), 60, isPaid: false),
            ShiftBreakRule.Create(tenantId, nightShift.Id, new TimeOnly(2, 0), new TimeOnly(3, 0), 60, isPaid: false),
            ShiftBreakRule.Create(tenantId, earlyShift.Id, new TimeOnly(11, 0), new TimeOnly(12, 0), 60, isPaid: false),
            ShiftBreakRule.Create(tenantId, midShift.Id, new TimeOnly(17, 0), new TimeOnly(18, 0), 60, isPaid: false),
            ShiftBreakRule.Create(tenantId, flexShift.Id, new TimeOnly(13, 0), new TimeOnly(14, 0), 60, isPaid: false));

        return shifts;
    }

    private static void SeedRostersAndAttendance(
        AppDbContext dbContext,
        Guid tenantId,
        Guid companyId,
        Guid branchId,
        List<Employee> employees,
        List<ShiftDefinition> shifts)
    {
        if (employees.Count == 0 || shifts.Count == 0)
        {
            return;
        }

        ShiftDefinition defaultShift = shifts[0];
        var workDate = new DateOnly(2026, 11, 16);
        int targetCount = Math.Min(5, employees.Count);

        for (int i = 0; i < targetCount; i++)
        {
            Employee emp = employees[i];
            ShiftDefinition shift = shifts[i % shifts.Count];

            dbContext.EmployeeShiftRosters.Add(
                EmployeeShiftRoster.Create(tenantId, companyId, emp.Id, shift.Id, workDate, RosterDayType.Workday));

            var checkInUtc = new DateTimeOffset(2026, 11, 16, 2, i * 5, 0, TimeSpan.Zero); // 09:00..09:20 BKK
            var checkOutUtc = new DateTimeOffset(2026, 11, 16, 11, 0, 0, TimeSpan.Zero); // 18:00 BKK

            dbContext.AttendanceLogs.Add(
                AttendanceLog.Create(
                    tenantId,
                    companyId,
                    emp.Id,
                    branchId,
                    checkInUtc,
                    PunchType.CheckIn,
                    PunchSource.Web,
                    13.7563309m,
                    100.5017651m,
                    IPAddress.Loopback,
                    isWithinGeofence: true));

            int lateMinutes = i == 4 ? 20 : 0;
            string status = i == 4 ? AttendanceStatus.Late : AttendanceStatus.Present;

            dbContext.AttendanceDailySummaries.Add(
                AttendanceDailySummary.Create(
                    tenantId,
                    companyId,
                    emp.Id,
                    workDate,
                    defaultShift.Id,
                    checkInUtc,
                    checkOutUtc,
                    workedMinutes: 480 - lateMinutes,
                    lateMinutes: lateMinutes,
                    earlyOutMinutes: 0,
                    otMinutes: i == 0 ? 60 : 0,
                    attendanceStatus: status));
        }
    }

    private static void SeedLeaveAndWorkflows(
        AppDbContext dbContext,
        Guid tenantId,
        Guid companyId,
        Dictionary<string, Role> roles,
        List<Employee> employees,
        Department deptOps,
        Department deptIt)
    {
        var annualLeave = LeaveType.Create(tenantId, companyId, "ANNUAL", "ลาพักร้อนประจำปี", true, true, false, false);
        var sickLeave = LeaveType.Create(tenantId, companyId, "SICK", "ลาป่วย", true, true, true, true);
        var personalLeave = LeaveType.Create(tenantId, companyId, "PERSONAL", "ลากิจ", true, true, true, false);
        var maternityLeave = LeaveType.Create(tenantId, companyId, "MATERNITY", "ลาคลอดบุตร", true, false, false, true);
        var ordinationLeave = LeaveType.Create(tenantId, companyId, "ORDINATION", "ลาอุปสมบท", true, false, false, true);
        dbContext.LeaveTypes.AddRange(annualLeave, sickLeave, personalLeave, maternityLeave, ordinationLeave);

        dbContext.LeaveEntitlementPolicies.AddRange(
            LeaveEntitlementPolicy.Create(tenantId, companyId, annualLeave.Id, null, 0, 35, 6.0m, ProrateRule.MonthlyProrate, 3.0m),
            LeaveEntitlementPolicy.Create(tenantId, companyId, annualLeave.Id, null, 36, null, 10.0m, ProrateRule.None, 5.0m),
            LeaveEntitlementPolicy.Create(tenantId, companyId, sickLeave.Id, null, 0, null, 30.0m, ProrateRule.None, 0m),
            LeaveEntitlementPolicy.Create(tenantId, companyId, personalLeave.Id, null, 0, null, 6.0m, ProrateRule.MonthlyProrate, 0m),
            LeaveEntitlementPolicy.Create(tenantId, companyId, maternityLeave.Id, null, 0, null, 98.0m, ProrateRule.None, 0m),
            LeaveEntitlementPolicy.Create(tenantId, companyId, ordinationLeave.Id, null, 12, null, 15.0m, ProrateRule.None, 0m));

        for (int i = 0; i < employees.Count; i++)
        {
            Employee emp = employees[i];
            decimal annualUsed = i < 5 ? i * 0.5m : 0m;

            dbContext.EmployeeLeaveBalances.AddRange(
                EmployeeLeaveBalance.Create(
                    tenantId,
                    companyId,
                    emp.Id,
                    annualLeave.Id,
                    quotaYear: 2026,
                    carriedOverDays: 2.0m,
                    entitledDays: 6.0m,
                    usedDays: annualUsed,
                    pendingDays: 0m),
                EmployeeLeaveBalance.Create(
                    tenantId,
                    companyId,
                    emp.Id,
                    sickLeave.Id,
                    quotaYear: 2026,
                    carriedOverDays: 0m,
                    entitledDays: 30.0m,
                    usedDays: 0m,
                    pendingDays: 0m),
                EmployeeLeaveBalance.Create(
                    tenantId,
                    companyId,
                    emp.Id,
                    personalLeave.Id,
                    quotaYear: 2026,
                    carriedOverDays: 0m,
                    entitledDays: 6.0m,
                    usedDays: 0m,
                    pendingDays: 0m),
                EmployeeLeaveBalance.Create(
                    tenantId,
                    companyId,
                    emp.Id,
                    ordinationLeave.Id,
                    quotaYear: 2026,
                    carriedOverDays: 0m,
                    entitledDays: 15.0m,
                    usedDays: 0m,
                    pendingDays: 0m));
        }

        var leaveFlow = WorkflowDefinition.Create(tenantId, companyId, WorkflowRequestType.Leave, null, "สายอนุมัติใบลามาตรฐาน (หัวหน้า -> HR)");
        var otFlow = WorkflowDefinition.Create(tenantId, companyId, WorkflowRequestType.Overtime, null, "สายอนุมัติ OT มาตรฐาน");
        var adjustFlow = WorkflowDefinition.Create(tenantId, companyId, WorkflowRequestType.TimeAdjustment, null, "สายอนุมัติขอแก้ไขเวลา");
        var opsLeaveFlow = WorkflowDefinition.Create(tenantId, companyId, WorkflowRequestType.Leave, deptOps.Id, "สายอนุมัติใบลาฝ่ายปฏิบัติการ");
        var itOtFlow = WorkflowDefinition.Create(tenantId, companyId, WorkflowRequestType.Overtime, deptIt.Id, "สายอนุมัติ OT ฝ่ายไอที");
        dbContext.WorkflowDefinitions.AddRange(leaveFlow, otFlow, adjustFlow, opsLeaveFlow, itOtFlow);

        Role hrRole = roles["HR"];

        dbContext.WorkflowSteps.AddRange(
            WorkflowStep.Create(tenantId, leaveFlow.Id, 1, ApproverStrategy.DirectManager),
            WorkflowStep.Create(tenantId, leaveFlow.Id, 2, ApproverStrategy.SpecificRole, specificRoleId: hrRole.Id),
            WorkflowStep.Create(tenantId, otFlow.Id, 1, ApproverStrategy.DirectManager),
            WorkflowStep.Create(tenantId, adjustFlow.Id, 1, ApproverStrategy.DirectManager),
            WorkflowStep.Create(tenantId, opsLeaveFlow.Id, 1, ApproverStrategy.DirectManager),
            WorkflowStep.Create(tenantId, itOtFlow.Id, 1, ApproverStrategy.DirectManager));

        if (employees.Count >= 5)
        {
            Employee actor = employees[0];
            var now = new DateTimeOffset(2026, 11, 15, 9, 0, 0, TimeSpan.Zero);

            for (int i = 0; i < 5; i++)
            {
                string reqType = i % 3 == 0
                    ? WorkflowRequestType.Leave
                    : i % 3 == 1
                        ? WorkflowRequestType.Overtime
                        : WorkflowRequestType.TimeAdjustment;

                WorkflowDefinition wf = reqType == WorkflowRequestType.Leave
                    ? leaveFlow
                    : reqType == WorkflowRequestType.Overtime
                        ? otFlow
                        : adjustFlow;

                var req = ApprovalRequest.Create(
                    tenantId,
                    companyId,
                    employees[i].Id,
                    reqType,
                    Guid.NewGuid(),
                    wf.Id,
                    $"{{\"note\":\"Demo request #{i + 1}\"}}",
                    now.AddHours(i));

                if (i < 2)
                {
                    req.AdvanceApproval(1, now.AddHours(i + 1));
                }

                dbContext.ApprovalRequests.Add(req);
                dbContext.ApprovalActionLogs.Add(
                    ApprovalActionLog.Create(
                        tenantId,
                        req.Id,
                        stepOrder: 1,
                        actor.Id,
                        ApprovalActionType.Approve,
                        $"Demo action log #{i + 1}",
                        now.AddHours(i + 1)));
            }
        }
    }

    private static List<SalaryComponent> SeedSalaryComponents(AppDbContext dbContext, Guid tenantId, Guid companyId)
    {
        var baseSalary = SalaryComponent.Create(tenantId, companyId, "BASE_SALARY", "เงินเดือนพื้นฐาน", SalaryComponentType.Earning, true, true, CalculationFormulaType.Fixed);
        var ot15 = SalaryComponent.Create(tenantId, companyId, "OT_1_5X", "ค่าล่วงเวลา (OT 1.5x)", SalaryComponentType.Earning, true, false, CalculationFormulaType.OvertimeHourly);
        var posAllowance = SalaryComponent.Create(tenantId, companyId, "POSITION_ALLOWANCE", "ค่าตำแหน่ง", SalaryComponentType.Earning, true, true, CalculationFormulaType.Fixed);
        var bonus = SalaryComponent.Create(tenantId, companyId, "BONUS", "โบนัสประจำปี", SalaryComponentType.Earning, true, false, CalculationFormulaType.Fixed);
        var lateDeduction = SalaryComponent.Create(tenantId, companyId, "LATE_DEDUCTION", "หักมาสาย", SalaryComponentType.Deduction, false, false, CalculationFormulaType.AttendanceDeduction);

        var components = new List<SalaryComponent> { baseSalary, ot15, posAllowance, bonus, lateDeduction };
        dbContext.SalaryComponents.AddRange(components);
        return components;
    }

    private static void SeedPayrollDemoData(
        AppDbContext dbContext,
        Guid tenantId,
        Guid companyId,
        List<Employee> employees,
        List<SalaryComponent> components)
    {
        var periods = new List<PayrollPeriod>();
        for (int month = 7; month <= 11; month++)
        {
            var start = new DateOnly(2026, month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            var cutoff = end.AddDays(-5);
            var payDate = end;

            var period = PayrollPeriod.Create(
                tenantId,
                companyId,
                $"2026-{month:D2}",
                start,
                end,
                cutoff,
                payDate);

            if (month < 11)
            {
                period.MarkCalculated(DateTimeOffset.UtcNow);
            }

            periods.Add(period);
        }

        dbContext.PayrollPeriods.AddRange(periods);

        if (employees.Count == 0 || components.Count == 0)
        {
            return;
        }

        PayrollPeriod targetPeriod = periods[3]; // 2026-10 (Calculated)
        SalaryComponent baseComp = components[0];

        int payslipCount = Math.Min(5, employees.Count);
        for (int i = 0; i < payslipCount; i++)
        {
            decimal gross = 30000m + (i * 10000m);
            decimal sso = 750m;
            decimal tax = i * 500m;
            decimal totalDeductions = sso + tax;
            decimal net = gross - totalDeductions;

            var payslip = Payslip.Create(
                tenantId,
                companyId,
                targetPeriod.Id,
                employees[i].Id,
                gross,
                totalDeductions,
                sso,
                tax,
                net,
                isLocked: false);

            dbContext.Payslips.Add(payslip);
            dbContext.PayslipItems.Add(
                PayslipItem.Create(
                    tenantId,
                    payslip.Id,
                    baseComp.Id,
                    baseComp.Name,
                    gross,
                    units: 1m));
        }
    }

    private static async Task EnsureHrDashboardPermissionAsync(
        AppDbContext dbContext,
        List<Permission> allPermissions,
        CancellationToken cancellationToken)
    {
        Permission? hrDashPerm = allPermissions.FirstOrDefault(
            p => string.Equals(p.Code, "dashboard.hr_overview.read", StringComparison.OrdinalIgnoreCase));

        if (hrDashPerm is null)
        {
            return;
        }

        List<Role> hrRoles = await dbContext.Roles
            .IgnoreQueryFilters()
            .Where(r => r.Code == "HR" || r.Code == "ADMIN")
            .ToListAsync(cancellationToken);

        foreach (Role hrRole in hrRoles)
        {
            bool exists = await dbContext.RolePermissions
                .IgnoreQueryFilters()
                .AnyAsync(rp => rp.RoleId == hrRole.Id && rp.PermissionId == hrDashPerm.Id, cancellationToken);

            if (!exists)
            {
                dbContext.RolePermissions.Add(RolePermission.Create(hrRole.Id, hrDashPerm.Id));
            }
        }
    }

    private static async Task EnsureDemoLeaveBalancesAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        string tenantIdText = DemoTenantId.ToString();
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.current_tenant_id', {tenantIdText}, true);",
            cancellationToken);

        List<LeaveType> leaveTypes = await dbContext.LeaveTypes
            .IgnoreQueryFilters()
            .Where(lt => lt.CompanyId == DemoCompanyId)
            .ToListAsync(cancellationToken);

        if (leaveTypes.Count == 0)
        {
            await transaction.CommitAsync(cancellationToken);
            return;
        }

        List<Employee> employees = await dbContext.Employees
            .IgnoreQueryFilters()
            .Where(e => e.CompanyId == DemoCompanyId)
            .ToListAsync(cancellationToken);

        List<EmployeeLeaveBalance> existingBalances = await dbContext.EmployeeLeaveBalances
            .IgnoreQueryFilters()
            .Where(b => b.CompanyId == DemoCompanyId && b.QuotaYear == 2026)
            .ToListAsync(cancellationToken);

        var existingKeys = new HashSet<string>();
        foreach (EmployeeLeaveBalance balance in existingBalances)
        {
            existingKeys.Add($"{balance.EmployeeId}:{balance.LeaveTypeId}");
        }

        var defaultEntitlements = new Dictionary<string, (decimal CarriedOver, decimal Entitled)>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["ANNUAL"] = (2.0m, 6.0m),
            ["SICK"] = (0m, 30.0m),
            ["PERSONAL"] = (0m, 6.0m),
            ["ORDINATION"] = (0m, 15.0m),
        };

        foreach (Employee emp in employees)
        {
            foreach (LeaveType lt in leaveTypes)
            {
                if (!defaultEntitlements.TryGetValue(lt.Code, out (decimal CarriedOver, decimal Entitled) quota))
                {
                    continue;
                }

                string key = $"{emp.Id}:{lt.Id}";
                if (existingKeys.Contains(key))
                {
                    continue;
                }

                dbContext.EmployeeLeaveBalances.Add(
                    EmployeeLeaveBalance.Create(
                        DemoTenantId,
                        DemoCompanyId,
                        emp.Id,
                        lt.Id,
                        quotaYear: 2026,
                        carriedOverDays: quota.CarriedOver,
                        entitledDays: quota.Entitled,
                        usedDays: 0m,
                        pendingDays: 0m));
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task EnsureExtendedHrmModulesSeededAsync(
        AppDbContext dbContext,
        List<Permission> allPermissions,
        CancellationToken cancellationToken)
    {
        await EnsureExtendedRolePermissionsAsync(dbContext, allPermissions, cancellationToken);
        await EnsureExpenseWorkflowAsync(dbContext, cancellationToken);

        List<Employee> employees = await dbContext.Employees
            .IgnoreQueryFilters()
            .Where(e => e.CompanyId == DemoCompanyId && !e.IsDeleted)
            .OrderBy(e => e.EmployeeCode)
            .ToListAsync(cancellationToken);

        if (employees.Count == 0)
        {
            return;
        }

        await EnsureRecruitmentSeedAsync(dbContext, employees, cancellationToken);
        await EnsurePerformanceSeedAsync(dbContext, employees, cancellationToken);
        await EnsureLearningSeedAsync(dbContext, employees, cancellationToken);
        await EnsureExpenseSeedAsync(dbContext, employees, cancellationToken);
        await EnsureAssetSeedAsync(dbContext, employees, cancellationToken);
        await EnsureEngagementSeedAsync(dbContext, employees, cancellationToken);
        await EnsureCalendarSeedAsync(dbContext, cancellationToken);
        await EnsurePhase2ASeedAsync(dbContext, employees, cancellationToken);
        await EnsurePhase2BSeedAsync(dbContext, employees, cancellationToken);
        await EnsurePhase3SeedAsync(dbContext, employees, cancellationToken);
        await EnsurePhase4SeedAsync(dbContext, cancellationToken);
    }

    private static async Task EnsureExtendedRolePermissionsAsync(
        AppDbContext dbContext,
        List<Permission> allPermissions,
        CancellationToken cancellationToken)
    {
        var permissionByCode = new Dictionary<string, Permission>(StringComparer.OrdinalIgnoreCase);
        foreach (Permission p in allPermissions)
        {
            permissionByCode[p.Code] = p;
        }

        var roleMap = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["USER"] = [
                "portal.performance.read", "portal.learning.read", "portal.expense.read",
                "portal.asset.read", "portal.engagement.read", "portal.calendar.read",
                "portal.welfare.read", "helpdesk.read"
            ],
            ["OPERATION"] = [
                "portal.performance.read", "portal.learning.read", "portal.expense.read",
                "portal.asset.read", "portal.engagement.read", "portal.calendar.read",
                "portal.welfare.read",
                "recruitment.read", "performance.manage",
                "offboarding.read", "labor_relations.read", "compliance.read", "helpdesk.read",
                "workforce.read", "contingent.read"
            ],
            ["HR"] = [
                "portal.performance.read", "portal.learning.read", "portal.expense.read",
                "portal.asset.read", "portal.engagement.read", "portal.calendar.read",
                "portal.welfare.read",
                "recruitment.read", "recruitment.manage", "performance.manage",
                "learning.manage", "expense.manage", "asset.manage",
                "engagement.manage", "analytics.executive.read", "org.calendar.manage",
                "compensation.manage",
                "offboarding.read", "offboarding.manage",
                "labor_relations.read", "labor_relations.manage",
                "compliance.read", "compliance.manage",
                "helpdesk.read", "helpdesk.manage",
                "engagement.announce.manage",
                "workforce.read", "workforce.manage",
                "contingent.read", "contingent.manage",
                "learning.compliance.manage"
            ],
            ["ACCOUNTING"] = [
                "portal.performance.read", "portal.learning.read", "portal.expense.read",
                "portal.asset.read", "portal.engagement.read", "portal.calendar.read",
                "portal.welfare.read",
                "expense.manage", "analytics.executive.read", "compensation.manage",
                "offboarding.read", "helpdesk.read",
                "contingent.read", "contingent.manage",
                "integrations.read", "integrations.manage"
            ],
            ["ADMIN"] = [
                "portal.performance.read", "portal.learning.read", "portal.expense.read",
                "portal.asset.read", "portal.engagement.read", "portal.calendar.read",
                "portal.welfare.read",
                "recruitment.read", "recruitment.manage", "performance.manage",
                "learning.manage", "expense.manage", "asset.manage",
                "engagement.manage", "analytics.executive.read", "org.calendar.manage",
                "compensation.manage",
                "offboarding.read", "offboarding.manage",
                "labor_relations.read", "labor_relations.manage",
                "compliance.read", "compliance.manage",
                "helpdesk.read", "helpdesk.manage",
                "engagement.announce.manage",
                "workforce.read", "workforce.manage",
                "contingent.read", "contingent.manage",
                "learning.compliance.manage",
                "integrations.read", "integrations.manage",
                "settings.customization.manage", "platform.manage"
            ],
            ["IT"] = [
                "portal.performance.read", "portal.learning.read", "portal.expense.read",
                "portal.asset.read", "portal.engagement.read", "portal.calendar.read",
                "portal.welfare.read",
                "asset.manage",
                "offboarding.read", "compliance.read", "helpdesk.read", "helpdesk.manage",
                "integrations.read", "integrations.manage", "settings.customization.manage"
            ]
        };

        List<Role> roles = await dbContext.Roles
            .IgnoreQueryFilters()
            .Where(r => r.CompanyId == DemoCompanyId && !r.IsDeleted)
            .ToListAsync(cancellationToken);

        List<RolePermission> existingPairs = await dbContext.RolePermissions
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);

        var existingSet = new HashSet<string>();
        foreach (RolePermission rp in existingPairs)
        {
            existingSet.Add($"{rp.RoleId}:{rp.PermissionId}");
        }

        foreach (Role role in roles)
        {
            if (!roleMap.TryGetValue(role.Code, out string[]? permCodes))
            {
                continue;
            }

            foreach (string code in permCodes)
            {
                if (!permissionByCode.TryGetValue(code, out Permission? perm))
                {
                    continue;
                }

                string key = $"{role.Id}:{perm.Id}";
                if (existingSet.Add(key))
                {
                    dbContext.RolePermissions.Add(RolePermission.Create(role.Id, perm.Id));
                }
            }
        }
    }

    private static async Task EnsureExpenseWorkflowAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        bool exists = await dbContext.WorkflowDefinitions
            .IgnoreQueryFilters()
            .AnyAsync(w => w.CompanyId == DemoCompanyId && w.RequestType == WorkflowRequestType.Expense && !w.IsDeleted, cancellationToken);

        if (exists)
        {
            return;
        }

        Role? hrRole = await dbContext.Roles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == DemoCompanyId && r.Code == "HR" && !r.IsDeleted, cancellationToken);

        var expenseFlow = WorkflowDefinition.Create(
            DemoTenantId,
            DemoCompanyId,
            WorkflowRequestType.Expense,
            null,
            "สายอนุมัติเบิกค่าใช้จ่ายมาตรฐาน (หัวหน้า -> HR/บัญชี)");
        dbContext.WorkflowDefinitions.Add(expenseFlow);

        dbContext.WorkflowSteps.Add(WorkflowStep.Create(DemoTenantId, expenseFlow.Id, 1, ApproverStrategy.DirectManager));
        if (hrRole is not null)
        {
            dbContext.WorkflowSteps.Add(WorkflowStep.Create(DemoTenantId, expenseFlow.Id, 2, ApproverStrategy.SpecificRole, specificRoleId: hrRole.Id));
        }
    }

    private static async Task EnsureRecruitmentSeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        bool hasPostings = await dbContext.JobPostings
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (hasPostings)
        {
            return;
        }

        List<Department> departments = await dbContext.Departments
            .IgnoreQueryFilters()
            .Where(d => d.CompanyId == DemoCompanyId && !d.IsDeleted)
            .ToListAsync(cancellationToken);
        List<Position> positions = await dbContext.Positions
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == DemoCompanyId && !p.IsDeleted)
            .ToListAsync(cancellationToken);

        if (departments.Count == 0 || positions.Count == 0)
        {
            return;
        }

        Guid deptId = departments[0].Id;
        Guid posId = positions[0].Id;
        DateTimeOffset now = DateTimeOffset.UtcNow;

        var posting1 = JobPosting.Create(DemoTenantId, DemoCompanyId, "JOB-2026-01", "Senior Full-Stack Engineer", deptId, posId, DemoBranchId, JobEmploymentType.FullTime, 2, 55000m, 85000m, "พัฒนาแพลตฟอร์ม Cloud HRMS (.NET + Angular)", new DateOnly(2026, 12, 31));
        posting1.Publish(now);
        var posting2 = JobPosting.Create(DemoTenantId, DemoCompanyId, "JOB-2026-02", "HR Operations Specialist", deptId, posId, DemoBranchId, JobEmploymentType.FullTime, 1, 30000m, 42000m, "ดูแลงานสรรหา สัญญาจ้าง และสวัสดิการพนักงาน", new DateOnly(2026, 12, 31));
        posting2.Publish(now);
        var posting3 = JobPosting.Create(DemoTenantId, DemoCompanyId, "JOB-2026-03", "Branch Operations Supervisor", deptId, posId, DemoBranchId, JobEmploymentType.FullTime, 1, 35000m, 48000m, "บริหารจัดการตารางกะและทีมปฏิบัติการประจำสาขา", new DateOnly(2026, 12, 31));
        dbContext.JobPostings.AddRange(posting1, posting2, posting3);

        var app1 = JobApplication.Create(DemoTenantId, DemoCompanyId, posting1.Id, "ปิยวัฒน์ วัฒนากูล", "piyawat.dev@example.com", "081-234-5678", null, 72000m, now.AddDays(-5));
        app1.UpdateStage(ApplicationStage.Interview, now.AddDays(2), employees[0].Id, 4.5m, "พื้นฐาน .NET และ PostgreSQL แข็งแรง", null, now);
        var app2 = JobApplication.Create(DemoTenantId, DemoCompanyId, posting1.Id, "ชนาภา ศรีสุวรรณ", "chanapa.fe@example.com", "089-888-1122", null, 65000m, now.AddDays(-3));
        app2.UpdateStage(ApplicationStage.Screening, null, null, 4.0m, "ผ่านการคัดกรองเรซูเม่เบื้องต้น", null, now);
        var app3 = JobApplication.Create(DemoTenantId, DemoCompanyId, posting2.Id, "กมลชนก ทองดี", "kamonchanok.hr@example.com", "086-555-3344", null, 36000m, now.AddDays(-2));
        dbContext.JobApplications.AddRange(app1, app2, app3);

        Employee targetEmp = employees[employees.Count - 1];
        Employee mentorEmp = employees[0];
        var task1 = OnboardingTask.Create(DemoTenantId, DemoCompanyId, targetEmp.Id, mentorEmp.Id, "ส่งสำเนาบัตรประชาชนและบัญชีธนาคารรับเงินเดือน", OnboardingTaskCategory.Document, new DateOnly(2026, 12, 10));
        task1.UpdateStatus(OnboardingTaskStatus.Completed, "ตรวจสอบเอกสารเรียบร้อย", now);
        var task2 = OnboardingTask.Create(DemoTenantId, DemoCompanyId, targetEmp.Id, mentorEmp.Id, "ตั้งค่าบัญชีอีเมลบริษัทและสิทธิ์เข้าถึงระบบ HRM", OnboardingTaskCategory.ItSetup, new DateOnly(2026, 12, 12));
        var task3 = OnboardingTask.Create(DemoTenantId, DemoCompanyId, targetEmp.Id, mentorEmp.Id, "ปฐมนิเทศวัฒนธรรมองค์กรและคู่มือพนักงาน", OnboardingTaskCategory.Orientation, new DateOnly(2026, 12, 15));
        dbContext.OnboardingTasks.AddRange(task1, task2, task3);
    }

    private static async Task EnsurePerformanceSeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        bool hasCycles = await dbContext.PerformanceCycles
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (hasCycles)
        {
            return;
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        var cycle = PerformanceCycle.Create(
            DemoTenantId,
            DemoCompanyId,
            "PERF-2026-H2",
            "รอบประเมินผลประจำครึ่งปีหลัง 2026",
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 12, 31),
            new DateOnly(2026, 12, 15),
            new DateOnly(2026, 12, 25));
        cycle.ChangeStatus(PerformanceCycleStatus.Open, now);
        dbContext.PerformanceCycles.Add(cycle);

        Employee manager = employees[0];
        int count = Math.Min(4, employees.Count);
        for (int i = 0; i < count; i++)
        {
            Employee emp = employees[i];
            dbContext.EmployeeGoals.Add(EmployeeGoal.Create(
                DemoTenantId,
                DemoCompanyId,
                cycle.Id,
                emp.Id,
                i % 2 == 0 ? GoalFrameworkType.Kpi : GoalFrameworkType.Okr,
                $"ส่งมอบงานสำคัญประจำไตรมาส #{i + 1}",
                "%",
                100m,
                65m + (i * 10m),
                50m,
                new DateOnly(2026, 12, 20)));

            var review = PerformanceReview.Create(
                DemoTenantId,
                DemoCompanyId,
                cycle.Id,
                emp.Id,
                manager.Id,
                i == 0 ? ReviewType.Self : ReviewType.Manager);

            if (i < 2)
            {
                review.Submit(4.2m, "ทำงานเป็นระบบและสื่อสารกับทีมได้ดี", "เพิ่มความเร็วในการปิดงานรายสัปดาห์", now);
            }

            dbContext.PerformanceReviews.Add(review);
        }
    }

    private static async Task EnsureLearningSeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        bool hasSkills = await dbContext.SkillDefinitions
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (hasSkills)
        {
            return;
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        var s1 = SkillDefinition.Create(DemoTenantId, DemoCompanyId, "SK-PDPA", "PDPA & Data Privacy Compliance", SkillCategory.Compliance, "ความเข้าใจกฎหมายคุ้มครองข้อมูลส่วนบุคคล");
        var s2 = SkillDefinition.Create(DemoTenantId, DemoCompanyId, "SK-LEAD", "People Leadership & Coaching", SkillCategory.Leadership, "การบริหารทีมและให้ Feedback อย่างสร้างสรรค์");
        var s3 = SkillDefinition.Create(DemoTenantId, DemoCompanyId, "SK-SQL", "PostgreSQL & Data Analytics", SkillCategory.Technical, "การวิเคราะห์ข้อมูลและเขียนคิวรีระดับองค์กร");
        dbContext.SkillDefinitions.AddRange(s1, s2, s3);

        var c1 = LearningCourse.Create(DemoTenantId, DemoCompanyId, "CRS-PDPA-101", "PDPA สำหรับพนักงานองค์กรยุคใหม่", SkillCategory.Compliance, s1.Id, 45, true, "https://learn.hrmsaas.local/pdpa-101", 80m);
        c1.ChangeStatus(CourseStatus.Published, now);
        var c2 = LearningCourse.Create(DemoTenantId, DemoCompanyId, "CRS-LEAD-201", "Coaching & 1-on-1 Feedback for Managers", SkillCategory.Leadership, s2.Id, 90, false, "https://learn.hrmsaas.local/lead-201", 75m);
        c2.ChangeStatus(CourseStatus.Published, now);
        var c3 = LearningCourse.Create(DemoTenantId, DemoCompanyId, "CRS-SEC-101", "Cybersecurity Awareness 2026", SkillCategory.Compliance, null, 30, true, "https://learn.hrmsaas.local/sec-101", 80m);
        c3.ChangeStatus(CourseStatus.Published, now);
        dbContext.LearningCourses.AddRange(c1, c2, c3);

        Employee verifier = employees[0];
        int count = Math.Min(4, employees.Count);
        for (int i = 0; i < count; i++)
        {
            Employee emp = employees[i];
            dbContext.EmployeeSkills.Add(EmployeeSkill.Create(
                DemoTenantId,
                DemoCompanyId,
                emp.Id,
                s1.Id,
                proficiencyLevel: 3 + (i % 2),
                targetLevel: 4,
                verifier.Id,
                now));

            var enrollment = CourseEnrollment.Create(DemoTenantId, DemoCompanyId, c1.Id, emp.Id, now.AddDays(-7));
            if (i < 2)
            {
                enrollment.UpdateProgress(100m, 92m, c1.PassingScore, now.AddDays(-1));
            }
            else
            {
                enrollment.UpdateProgress(50m, null, c1.PassingScore, now);
            }

            dbContext.CourseEnrollments.Add(enrollment);
        }
    }

    private static async Task EnsureExpenseSeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        bool hasCategories = await dbContext.ExpenseCategories
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (hasCategories)
        {
            return;
        }

        var catTravel = ExpenseCategory.Create(DemoTenantId, DemoCompanyId, "TRAVEL", "ค่าเดินทางและที่พักปฏิบัติงาน", 15000m, true);
        var catMeal = ExpenseCategory.Create(DemoTenantId, DemoCompanyId, "MEAL", "ค่ารับรองและอาหารทีม", 5000m, true);
        var catSupply = ExpenseCategory.Create(DemoTenantId, DemoCompanyId, "OFFICE_SUPPLY", "อุปกรณ์สำนักงานและซอฟต์แวร์", 8000m, true);
        dbContext.ExpenseCategories.AddRange(catTravel, catMeal, catSupply);

        var claim1 = ExpenseClaim.Create(DemoTenantId, DemoCompanyId, employees[employees.Count - 1].Id, catTravel.Id, "EXP-2026-0001", new DateOnly(2026, 11, 20), 1450m, "THB", "ค่าเดินทางไปพบลูกค้าสาขาชลบุรี", "REC-2026-1120-A");
        var claim2 = ExpenseClaim.Create(DemoTenantId, DemoCompanyId, employees[0].Id, catMeal.Id, "EXP-2026-0002", new DateOnly(2026, 11, 22), 2200m, "THB", "ค่าอาหารประชุมวางแผนประจำเดือน", "REC-2026-1122-B");
        claim2.Approve(DateTimeOffset.UtcNow.AddDays(-1));
        dbContext.ExpenseClaims.AddRange(claim1, claim2);
    }

    private static async Task EnsureAssetSeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        bool hasAssets = await dbContext.CompanyAssets
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (hasAssets)
        {
            return;
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Employee issuer = employees[0];
        Employee holder = employees[employees.Count - 1];

        var a1 = CompanyAsset.Create(DemoTenantId, DemoCompanyId, "AST-IT-001", "MacBook Pro 14 M4", AssetCategory.ItEquipment, "SN-MBP-2026-001", new DateOnly(2026, 1, 10), 69900m);
        a1.AssignTo(holder.Id, now.AddDays(-30));
        var a2 = CompanyAsset.Create(DemoTenantId, DemoCompanyId, "AST-IT-002", "Dell Latitude 7450", AssetCategory.ItEquipment, "SN-DELL-2026-002", new DateOnly(2026, 2, 15), 42500m);
        var a3 = CompanyAsset.Create(DemoTenantId, DemoCompanyId, "AST-CARD-015", "บัตรเข้า-ออกอาคารสำนักงานใหญ่", AssetCategory.AccessCard, "RFID-015", new DateOnly(2026, 1, 10), 350m);
        a3.AssignTo(holder.Id, now.AddDays(-30));
        dbContext.CompanyAssets.AddRange(a1, a2, a3);

        dbContext.AssetAssignments.AddRange(
            AssetAssignment.Create(DemoTenantId, DemoCompanyId, a1.Id, holder.Id, issuer.Id, now.AddDays(-30), null, "NEW", "ส่งมอบเครื่องทำงานประจำตำแหน่ง"),
            AssetAssignment.Create(DemoTenantId, DemoCompanyId, a3.Id, holder.Id, issuer.Id, now.AddDays(-30), null, "GOOD", "บัตรคีย์การ์ดชั้น 12-15"));
    }

    private static async Task EnsureEngagementSeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        bool hasBadges = await dbContext.RecognitionBadges
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (hasBadges)
        {
            return;
        }

        var b1 = RecognitionBadge.Create(DemoTenantId, DemoCompanyId, "TEAM_PLAYER", "สุดยอดทีมเวิร์ก", "Collaboration", "ช่วยเหลือเพื่อนร่วมทีมให้บรรลุเป้าหมายร่วมกัน", 50);
        var b2 = RecognitionBadge.Create(DemoTenantId, DemoCompanyId, "OWNERSHIP", "รับผิดชอบเป็นเลิศ", "Ownership", "ส่งมอบงานคุณภาพสูงและรับผิดชอบจนสำเร็จ", 75);
        var b3 = RecognitionBadge.Create(DemoTenantId, DemoCompanyId, "INNOVATOR", "นักคิดสร้างสรรค์", "Innovation", "เสนอไอเดียปรับปรุงกระบวนการทำงานให้ดีขึ้น", 100);
        dbContext.RecognitionBadges.AddRange(b1, b2, b3);

        if (employees.Count >= 2)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            dbContext.EmployeeRecognitions.AddRange(
                EmployeeRecognition.Create(DemoTenantId, DemoCompanyId, employees[0].Id, employees[1].Id, b2.Id, "ขอบคุณที่ช่วยสรุปแผนสรรหาและประสานงาน Onboarding ได้รวดเร็วมากครับ", b2.PointsReward, true, now.AddDays(-2)),
                EmployeeRecognition.Create(DemoTenantId, DemoCompanyId, employees[1].Id, employees[employees.Count - 1].Id, b1.Id, "ขอบคุณที่ช่วยซัพพอร์ตงานสาขาในช่วงปิดรอบเดือนอย่างเต็มที่ค่ะ", b1.PointsReward, true, now.AddDays(-1)));
        }
    }

    private static async Task EnsureCalendarSeedAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        bool hasEvents = await dbContext.CompanyCalendarEvents
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (hasEvents)
        {
            return;
        }

        dbContext.CompanyCalendarEvents.AddRange(
            CompanyCalendarEvent.Create(DemoTenantId, DemoCompanyId, null, "HOL-2026-1205", "วันคล้ายวันพระบรมราชสมภพ ร.9 / วันพ่อแห่งชาติ", new DateOnly(2026, 12, 5), new DateOnly(2026, 12, 5), CalendarEventType.PublicHoliday, false, "วันหยุดนักขัตฤกษ์ประจำปี"),
            CompanyCalendarEvent.Create(DemoTenantId, DemoCompanyId, null, "HOL-2026-1210", "วันรัฐธรรมนูญ", new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 10), CalendarEventType.PublicHoliday, false, "วันหยุดนักขัตฤกษ์ประจำปี"),
            CompanyCalendarEvent.Create(DemoTenantId, DemoCompanyId, DemoBranchId, "EVT-2026-TOWN", "Company Town Hall & New Year Party", new DateOnly(2026, 12, 25), new DateOnly(2026, 12, 25), CalendarEventType.CompanyEvent, true, "งานประชุมใหญ่ประจำปีและงานเลี้ยงขอบคุณพนักงาน"),
            CompanyCalendarEvent.Create(DemoTenantId, DemoCompanyId, null, "PAY-2026-1225", "วันตัดรอบเงินเดือนประจำเดือนธันวาคม", new DateOnly(2026, 12, 25), new DateOnly(2026, 12, 25), CalendarEventType.PayrollCutoff, true, "ตัดรอบบันทึกเวลา OT และคำขอเบิกค่าใช้จ่าย"),
            CompanyCalendarEvent.Create(DemoTenantId, DemoCompanyId, null, "HOL-2026-1231", "วันสิ้นปี (วันหยุดพิเศษบริษัท)", new DateOnly(2026, 12, 31), new DateOnly(2026, 12, 31), CalendarEventType.CompanyHoliday, false, "วันหยุดต่อเนื่องเทศกาลปีใหม่"),
            CompanyCalendarEvent.Create(DemoTenantId, DemoCompanyId, null, "HOL-2027-0101", "วันขึ้นปีใหม่", new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 1), CalendarEventType.PublicHoliday, false, "วันหยุดนักขัตฤกษ์ประจำปี"));
    }

    private static async Task EnsurePhase2ASeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        bool hasWelfarePolicies = await dbContext.WelfarePolicies
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasWelfarePolicies)
        {
            List<JobGrade> grades = await dbContext.JobGrades
                .IgnoreQueryFilters()
                .Where(x => x.CompanyId == DemoCompanyId && !x.IsDeleted)
                .OrderBy(x => x.LevelOrder)
                .ToListAsync(cancellationToken);

            var effectiveFrom = new DateOnly(2026, 1, 1);
            foreach (JobGrade grade in grades)
            {
                decimal min = 22000m * grade.LevelOrder;
                decimal mid = 32000m * grade.LevelOrder;
                decimal max = 45000m * grade.LevelOrder;

                dbContext.SalaryStructures.Add(SalaryStructure.Create(
                    DemoTenantId,
                    DemoCompanyId,
                    grade.Id,
                    $"BAND-{grade.Code}",
                    $"โครงสร้างเงินเดือนระดับ {grade.Name}",
                    "THB",
                    min,
                    mid,
                    max,
                    effectiveFrom,
                    null));
            }

            var polOpd = WelfarePolicy.Create(DemoTenantId, DemoCompanyId, "MED_OPD", "ค่ารักษาพยาบาลผู้ป่วยนอก (OPD)", WelfareCategory.MedicalOpd, 15000m, null, 3, true);
            var polDental = WelfarePolicy.Create(DemoTenantId, DemoCompanyId, "DENTAL", "สวัสดิการทำฟันประจำปี", WelfareCategory.Dental, 5000m, null, 3, true);
            var polOptical = WelfarePolicy.Create(DemoTenantId, DemoCompanyId, "OPTICAL", "ค่าตัดแว่นสายตา", WelfareCategory.Optical, 4000m, null, 6, true);
            dbContext.WelfarePolicies.AddRange(polOpd, polDental, polOptical);

            var insurance = GroupInsurancePolicy.Create(
                DemoTenantId,
                DemoCompanyId,
                "GRP-2026-AIA-01",
                "AIA Thailand",
                "Executive & Staff Group Health Plan",
                new DateOnly(2026, 1, 1),
                new DateOnly(2026, 12, 31),
                1250m);
            dbContext.GroupInsurancePolicies.Add(insurance);

            foreach (Employee emp in employees.Take(3))
            {
                dbContext.GroupInsuranceMembers.Add(GroupInsuranceMember.Create(
                    DemoTenantId,
                    DemoCompanyId,
                    insurance.Id,
                    emp.Id,
                    InsuranceMemberType.Employee,
                    $"{emp.FirstName} {emp.LastName}",
                    "1234",
                    new DateOnly(2026, 1, 1)));
            }
        }

        bool hasExpenseRates = await dbContext.MileagePerDiemRates
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasExpenseRates)
        {
            var effectiveFrom = new DateOnly(2026, 1, 1);
            dbContext.MileagePerDiemRates.AddRange(
                MileagePerDiemRate.Create(DemoTenantId, DemoCompanyId, "MILEAGE_CAR", "ค่าเดินทางรถยนต์ส่วนตัว (บาท/กม.)", ExpenseRateType.MileagePerKm, 8.00m, "THB", effectiveFrom, null),
                MileagePerDiemRate.Create(DemoTenantId, DemoCompanyId, "PERDIEM_DOM", "เบี้ยเลี้ยงเดินทางในประเทศ (ต่อวัน)", ExpenseRateType.PerDiemDomestic, 600.00m, "THB", effectiveFrom, null),
                MileagePerDiemRate.Create(DemoTenantId, DemoCompanyId, "PERDIEM_INTL", "เบี้ยเลี้ยงเดินทางต่างประเทศ (ต่อวัน)", ExpenseRateType.PerDiemInternational, 2500.00m, "THB", effectiveFrom, null));
        }

        bool hasMeritMatrix = await dbContext.MeritBonusMatrices
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasMeritMatrix)
        {
            PerformanceCycle? cycle = await dbContext.PerformanceCycles
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

            if (cycle is not null)
            {
                dbContext.MeritBonusMatrices.AddRange(
                    MeritBonusMatrix.Create(DemoTenantId, DemoCompanyId, cycle.Id, "A", 4.50m, 5.00m, 8.00m, 250.00m, "Outstanding"),
                    MeritBonusMatrix.Create(DemoTenantId, DemoCompanyId, cycle.Id, "B", 3.50m, 4.49m, 5.50m, 150.00m, "Exceeds Expectations"),
                    MeritBonusMatrix.Create(DemoTenantId, DemoCompanyId, cycle.Id, "C", 2.50m, 3.49m, 3.50m, 100.00m, "Meets Expectations"),
                    MeritBonusMatrix.Create(DemoTenantId, DemoCompanyId, cycle.Id, "D", 0.00m, 2.49m, 0.00m, 0.00m, "Needs Improvement (PIP Eligible)"));
            }
        }
    }

    private static async Task EnsurePhase2BSeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Employee leadEmp = employees[0];
        Employee hrEmp = employees.Count > 1 ? employees[1] : employees[0];
        Employee targetEmp = employees[employees.Count - 1];

        // 1. Offboarding & Retirement
        bool hasRetirementPolicies = await dbContext.RetirementPolicies
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasRetirementPolicies)
        {
            var pol60 = RetirementPolicy.Create(DemoTenantId, DemoCompanyId, "RET-TH-60", "เกษียณอายุตามเกณฑ์มาตรฐาน (60 ปี)", 60, 180, true, "จ่ายเงินกองทุน PVD 100% + ค่าชดเชย ม.118/1");
            var pol55 = RetirementPolicy.Create(DemoTenantId, DemoCompanyId, "RET-EARLY-55", "โครงการเกษียณอายุก่อนกำหนด (55 ปี)", 55, 90, true, "จ่ายเงินกองทุน PVD 100% ตามเงื่อนไขโครงการ");
            dbContext.RetirementPolicies.AddRange(pol60, pol55);

            var sched = RetirementSchedule.Create(DemoTenantId, DemoCompanyId, leadEmp.Id, pol60.Id, new DateOnly(2028, 12, 31), 950000m, 1250000m, hrEmp.Id);
            sched.MarkNotified(now.AddDays(-10));
            dbContext.RetirementSchedules.Add(sched);

            var offCase = OffboardingCase.Create(DemoTenantId, DemoCompanyId, "OFF-2026-0001", targetEmp.Id, OffboardingType.Resignation, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31), new DateOnly(2027, 1, 1), "ศึกษาต่อระดับปริญญาโทต่างประเทศ");
            offCase.StartClearance(now.AddDays(-5));
            dbContext.OffboardingCases.Add(offCase);

            var itemIt = OffboardingClearanceItem.Create(DemoTenantId, DemoCompanyId, offCase.Id, ClearanceDepartmentCode.It, "ส่งคืนโน้ตบุ๊ก MacBook Pro และคีย์การ์ดเข้าอาคาร", null, leadEmp.Id);
            var itemHr = OffboardingClearanceItem.Create(DemoTenantId, DemoCompanyId, offCase.Id, ClearanceDepartmentCode.Hr, "สัมภาษณ์ Exit Interview และรับรองเอกสาร 50 ทวิ", null, hrEmp.Id);
            itemHr.Clear(hrEmp.Id, "สัมภาษณ์ Exit Interview เรียบร้อยแล้ว", now.AddDays(-1));
            var itemFin = OffboardingClearanceItem.Create(DemoTenantId, DemoCompanyId, offCase.Id, ClearanceDepartmentCode.Finance, "ตรวจสอบยอดเงินทดรองจ่ายและปิดยอดสินเชื่อพนักงาน", null, hrEmp.Id);
            dbContext.OffboardingClearanceItems.AddRange(itemIt, itemHr, itemFin);
        }

        // 2. Disciplinary & Labor Relations
        bool hasSeveranceRules = await dbContext.SeveranceRuleConfigs
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasSeveranceRules)
        {
            dbContext.SeveranceRuleConfigs.AddRange(
                SeveranceRuleConfig.Create(DemoTenantId, DemoCompanyId, "TH-SEV-120D", "TH", 120, 364, 30, 30, "อายุงานครบ 120 วัน แต่ไม่ครบ 1 ปี (ค่าชดเชย 30 วัน)"),
                SeveranceRuleConfig.Create(DemoTenantId, DemoCompanyId, "TH-SEV-1Y", "TH", 365, 1094, 90, 30, "อายุงานครบ 1 ปี แต่ไม่ครบ 3 ปี (ค่าชดเชย 90 วัน)"),
                SeveranceRuleConfig.Create(DemoTenantId, DemoCompanyId, "TH-SEV-3Y", "TH", 1095, 2189, 180, 30, "อายุงานครบ 3 ปี แต่ไม่ครบ 6 ปี (ค่าชดเชย 180 วัน)"),
                SeveranceRuleConfig.Create(DemoTenantId, DemoCompanyId, "TH-SEV-6Y", "TH", 2190, 3649, 240, 30, "อายุงานครบ 6 ปี แต่ไม่ครบ 10 ปี (ค่าชดเชย 240 วัน)"),
                SeveranceRuleConfig.Create(DemoTenantId, DemoCompanyId, "TH-SEV-10Y", "TH", 3650, 7299, 300, 30, "อายุงานครบ 10 ปี แต่ไม่ครบ 20 ปี (ค่าชดเชย 300 วัน)"),
                SeveranceRuleConfig.Create(DemoTenantId, DemoCompanyId, "TH-SEV-20Y", "TH", 7300, null, 400, 30, "อายุงานครบ 20 ปีขึ้นไป (ค่าชดเชย 400 วัน)"));

            var discCase = DisciplinaryCase.Create(DemoTenantId, DemoCompanyId, "DISC-2026-0001", targetEmp.Id, leadEmp.Id, DisciplinaryCategory.Attendance, DisciplinarySeverity.Low, new DateOnly(2026, 11, 15), "มาปฏิบัติงานสายเกินเกณฑ์ 3 ครั้งในรอบเดือน", "บันทึกการตักเตือนและติดตามปรับปรุงพฤติกรรมการลงเวลา");
            discCase.RecordAction("ออกหนังสือตักเตือนลายลักษณ์อักษรฉบับที่ 1", now.AddDays(-12));
            dbContext.DisciplinaryCases.Add(discCase);

            var warning = WarningLetter.Create(DemoTenantId, DemoCompanyId, discCase.Id, targetEmp.Id, hrEmp.Id, "WL-2026-0001", WarningLevel.WrittenFirst, new DateOnly(2026, 11, 18), new DateOnly(2027, 11, 18), "หนังสือตักเตือนกรณีมาทำงานสายเกินเกณฑ์", "ขอให้ปรับปรุงการลงเวลาเข้างานให้ตรงตามเวลาที่บริษัทกำหนด มีผลบังคับใช้ 1 ปี");
            warning.Acknowledge(now.AddDays(-10));
            dbContext.WarningLetters.Add(warning);

            var grievance = GrievanceReport.Create(DemoTenantId, DemoCompanyId, "GRV-2026-0001", null, true, GrievanceCategory.Safety, "แสงสว่างบริเวณลานจอดรถชั้นใต้ดินไม่เพียงพอ", "ขอให้ฝ่ายอาคารและ จป. ตรวจสอบและเพิ่มไฟส่องสว่างบริเวณทางเดินโซน B");
            grievance.AssignToHr(hrEmp.Id, now.AddDays(-3));
            dbContext.GrievanceReports.Add(grievance);
        }

        // 3. PDPA & Legal Compliance
        bool hasPdpaVersions = await dbContext.PdpaConsentVersions
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasPdpaVersions)
        {
            var pdpaEmp = PdpaConsentVersion.Create(DemoTenantId, DemoCompanyId, "PDPA-EMP-V1", "1.0", "นโยบายคุ้มครองข้อมูลส่วนบุคคลสำหรับพนักงาน (Employee Privacy Notice)", "บริษัทเก็บรวบรวมและประมวลผลข้อมูลส่วนบุคคลเพื่อการบริหารทรัพยากรบุคคล การจ่ายเงินเดือน และสวัสดิการตามกฎหมายแรงงาน", PdpaPurposeCategory.Employment, new DateOnly(2026, 1, 1));
            var pdpaRec = PdpaConsentVersion.Create(DemoTenantId, DemoCompanyId, "PDPA-REC-V1", "1.0", "นโยบายคุ้มครองข้อมูลส่วนบุคคลสำหรับผู้สมัครงาน (Candidate Privacy Notice)", "บริษัทเก็บรวบรวมประวัติการศึกษาและประสบการณ์ทำงานเพื่อพิจารณาคัดเลือกบุคลากร", PdpaPurposeCategory.Recruitment, new DateOnly(2026, 1, 1));
            dbContext.PdpaConsentVersions.AddRange(pdpaEmp, pdpaRec);

            foreach (Employee emp in employees.Take(3))
            {
                dbContext.PdpaConsentRecords.Add(PdpaConsentRecord.Create(
                    DemoTenantId,
                    DemoCompanyId,
                    pdpaEmp.Id,
                    emp.Id,
                    $"{emp.EmployeeCode.ToLowerInvariant()}@demo.hrmsaas.local",
                    $"{emp.FirstName} {emp.LastName}",
                    now.AddDays(-30),
                    "127.0.0.1"));
            }

            dbContext.DataRetentionPolicies.AddRange(
                DataRetentionPolicy.Create(DemoTenantId, DemoCompanyId, "RET-CANDIDATE-1Y", DataRetentionCategory.CandidateProfile, 365, RetentionActionOnExpiry.Anonymize, "พ.ร.บ. คุ้มครองข้อมูลส่วนบุคคล พ.ศ. 2562 (PDPA)"),
                DataRetentionPolicy.Create(DemoTenantId, DemoCompanyId, "RET-PAYSLIP-10Y", DataRetentionCategory.PayslipTax, 3650, RetentionActionOnExpiry.Archive, "ประมวลรัษฎากร และกฎหมายแรงงาน"));

            var ohs = OhsIncident.Create(DemoTenantId, DemoCompanyId, "OHS-2026-0001", targetEmp.Id, DemoBranchId, now.AddDays(-14), "คลังสินค้าโซน A สำนักงานใหญ่", OhsSeverity.Minor, "พนักงานสะดุดสายไฟบริเวณทางเดิน ได้รับบาดเจ็บเล็กน้อย", 0, false);
            ohs.UpdateInvestigation("จัดเก็บสายไฟไม่เรียบร้อย", "ติดตั้งรางครอบสายไฟและติดป้ายเตือน", OhsIncidentStatus.Closed, now.AddDays(-7));
            dbContext.OhsIncidents.Add(ohs);
        }

        // 4. HR Helpdesk & Case Management
        bool hasSlaPolicies = await dbContext.HrSlaPolicies
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasSlaPolicies)
        {
            var slaPayroll = HrSlaPolicy.Create(DemoTenantId, DemoCompanyId, "SLA-PAYROLL-HIGH", "SLA คำถามเงินเดือนและภาษี (เร่งด่วน)", HelpdeskCategory.Payroll, HelpdeskPriority.High, 4, 24);
            var slaDoc = HrSlaPolicy.Create(DemoTenantId, DemoCompanyId, "SLA-DOC-NORMAL", "SLA คำขอหนังสือรับรองพนักงาน", HelpdeskCategory.DocumentRequest, HelpdeskPriority.Normal, 8, 48);
            dbContext.HrSlaPolicies.AddRange(slaPayroll, slaDoc);

            var tkt1 = HrTicket.Create(DemoTenantId, DemoCompanyId, "TKT-2026-0001", targetEmp.Id, HelpdeskCategory.Payroll, HelpdeskPriority.High, "สอบถามรายละเอียดการหักภาษี ณ ที่จ่ายเดือนพฤศจิกายน", "รบกวนทีม HR/บัญชี ช่วยตรวจสอบรายการลดหย่อนประกันชีวิตในสลิปเดือนล่าสุดครับ", slaPayroll.Id, now.AddHours(24));
            tkt1.Assign(hrEmp.Id, now.AddHours(-2));
            var tkt2 = HrTicket.Create(DemoTenantId, DemoCompanyId, "TKT-2026-0002", targetEmp.Id, HelpdeskCategory.DocumentRequest, HelpdeskPriority.Normal, "ขอหนังสือรับรองเงินเดือนเพื่อยื่นกู้สินเชื่อบ้าน", "ขอเป็นฉบับภาษาไทย ระบุเงินเดือนและอายุงานครับ", slaDoc.Id, now.AddHours(48));
            dbContext.HrTickets.AddRange(tkt1, tkt2);

            dbContext.HrTicketComments.Add(HrTicketComment.Create(DemoTenantId, DemoCompanyId, tkt1.Id, hrEmp.Id, "ได้รับเรื่องแล้ว กำลังประสานงานฝ่ายบัญชีตรวจสอบข้อมูลให้ภายในวันนี้ค่ะ", false, now.AddHours(-1)));

            dbContext.KnowledgeArticles.AddRange(
                KnowledgeArticle.Create(DemoTenantId, DemoCompanyId, "KB-LEAVE-001", "LEAVE", "คู่มือการยื่นใบลาและเกณฑ์วันหยุดประจำปี 2026", "สรุปสิทธิ์วันลาพักร้อน ลาป่วย ลากิจ และขั้นตอนการอนุมัติ", "พนักงานสามารถยื่นใบลาล่วงหน้าผ่านเมนู ESS Portal > Leave Requests โดยระบบจะส่งต่อให้หัวหน้างานอนุมัติอัตโนมัติ", true, now.AddDays(-60)),
                KnowledgeArticle.Create(DemoTenantId, DemoCompanyId, "KB-PAYROLL-001", "PAYROLL", "กำหนดการตัดรอบเงินเดือนและสิทธิลดหย่อนภาษี", "วันตัดรอบเวลาเข้า-ออกงาน วันที่ 25 ของทุกเดือน", "การคำนวณเงินเดือนและค่าล่วงเวลา (OT) จะตัดรอบทุกวันที่ 25 และจ่ายเข้าบัญชีในวันทำการสุดท้ายของเดือน", true, now.AddDays(-45)));

            var letter = GeneratedHrLetter.Create(DemoTenantId, DemoCompanyId, "LTR-2026-0001", targetEmp.Id, HrLetterType.SalaryCertificate, "ยื่นประกอบการขอสินเชื่อที่อยู่อาศัย ธนาคารอาคารสงเคราะห์", "TH");
            letter.Issue(hrEmp.Id, "SHA256-DEMO-SIG-20260001", now.AddDays(-4));
            dbContext.GeneratedHrLetters.Add(letter);
        }

        // 5. Engagement Additions (Announcements & Pulse Surveys)
        bool hasAnnouncements = await dbContext.CompanyAnnouncements
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasAnnouncements)
        {
            var ann1 = CompanyAnnouncement.Create(DemoTenantId, DemoCompanyId, "ANN-2026-001", "ประกาศวันหยุดพิเศษช่วงเทศกาลปีใหม่ 2027", AnnouncementCategory.Policy, "บริษัทกำหนดให้วันที่ 31 ธันวาคม 2026 - 3 มกราคม 2027 เป็นวันหยุดต่อเนื่องช่วงเทศกาลปีใหม่ ขอให้พนักงานทุกคนส่งมอบงานให้เรียบร้อยก่อนวันหยุด", true, true, null, hrEmp.Id, now.AddDays(-7));
            var ann2 = CompanyAnnouncement.Create(DemoTenantId, DemoCompanyId, "ANN-2026-002", "อัปเดตสิทธิ์ประกันสุขภาพกลุ่ม AIA ประจำปี 2026", AnnouncementCategory.HrUpdate, "พนักงานทุกท่านสามารถตรวจสอบวงเงิน OPD/IPD และรายชื่อโรงพยาบาลคู่สัญญาได้ในเมนูสวัสดิการและประกันกลุ่ม", false, false, null, hrEmp.Id, now.AddDays(-3));
            dbContext.CompanyAnnouncements.AddRange(ann1, ann2);

            dbContext.AnnouncementReadReceipts.Add(AnnouncementReadReceipt.Create(DemoTenantId, DemoCompanyId, ann1.Id, leadEmp.Id, now.AddDays(-6), now.AddDays(-6)));

            var survey = PulseSurvey.Create(DemoTenantId, DemoCompanyId, "SRV-2026-Q4", "แบบสำรวจความผูกพันองค์กร Q4/2026 (eNPS)", "สำรวจความพึงพอใจในการทำงานและข้อเสนอแนะเพื่อพัฒนาสภาพแวดล้อมการทำงาน", "คุณมีแนวโน้มที่จะแนะนำให้เพื่อนมาร่วมงานกับบริษัทนี้มากน้อยเพียงใด (0-10)?", PulseSurveyType.Enps, true, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31));
            survey.Activate(now.AddDays(-8));
            dbContext.PulseSurveys.Add(survey);

            dbContext.PulseSurveyResponses.AddRange(
                PulseSurveyResponse.Create(DemoTenantId, DemoCompanyId, survey.Id, null, 9, "ทีมงานช่วยเหลือกันดีมากและระบบ HRM ใช้งานสะดวก", now.AddDays(-5)),
                PulseSurveyResponse.Create(DemoTenantId, DemoCompanyId, survey.Id, null, 8, "สวัสดิการดี อยากให้เพิ่มคอร์สเรียนออนไลน์ด้าน AI", now.AddDays(-2)));
        }
    }

    private static async Task EnsurePhase3SeedAsync(
        AppDbContext dbContext,
        List<Employee> employees,
        CancellationToken cancellationToken)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Employee leadEmp = employees[0];
        Employee hrEmp = employees.Count > 1 ? employees[1] : employees[0];
        Employee targetEmp = employees[employees.Count - 1];

        // 1. Workforce & Succession
        bool hasBudgets = await dbContext.HeadcountBudgets
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasBudgets)
        {
            List<Department> departments = await dbContext.Departments
                .IgnoreQueryFilters()
                .Where(d => d.CompanyId == DemoCompanyId && !d.IsDeleted)
                .ToListAsync(cancellationToken);
            List<Position> positions = await dbContext.Positions
                .IgnoreQueryFilters()
                .Where(p => p.CompanyId == DemoCompanyId && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            if (departments.Count > 0 && positions.Count > 0)
            {
                var hb1 = HeadcountBudget.Create(DemoTenantId, DemoCompanyId, 2026, departments[0].Id, positions[0].Id, 12, 10, 7200000m, "THB", "แผนอัตรากำลังคนประจำปี 2026");
                hb1.Approve(now.AddDays(-20));
                dbContext.HeadcountBudgets.Add(hb1);

                var kp = KeyPosition.Create(DemoTenantId, DemoCompanyId, "KP-OPS-LEAD", positions[0].Id, departments[0].Id, leadEmp.Id, KeyPositionCriticality.Critical, VacancyRiskLevel.Medium);
                dbContext.KeyPositions.Add(kp);

                var sc = SuccessionCandidate.Create(DemoTenantId, DemoCompanyId, kp.Id, hrEmp.Id, SuccessionReadiness.ReadyNow, 1, "พร้อมรับตำแหน่งทันที ผ่านการประเมินภาวะผู้นำแล้ว");
                dbContext.SuccessionCandidates.Add(sc);
            }

            dbContext.TalentNineBoxAssessments.AddRange(
                TalentNineBoxAssessment.Create(DemoTenantId, DemoCompanyId, "2026-H2", leadEmp.Id, 4.75m, 4.60m, NineBoxTier.High, NineBoxTier.High, "Star (High Perf / High Pot)", leadEmp.Id, now.AddDays(-10)),
                TalentNineBoxAssessment.Create(DemoTenantId, DemoCompanyId, "2026-H2", hrEmp.Id, 4.20m, 4.50m, NineBoxTier.High, NineBoxTier.High, "Star (High Perf / High Pot)", leadEmp.Id, now.AddDays(-10)),
                TalentNineBoxAssessment.Create(DemoTenantId, DemoCompanyId, "2026-H2", targetEmp.Id, 3.60m, 3.80m, NineBoxTier.Moderate, NineBoxTier.Moderate, "Core Player", leadEmp.Id, now.AddDays(-10)));

            JobPosting? posting = await dbContext.JobPostings
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.CompanyId == DemoCompanyId && !p.IsDeleted, cancellationToken);
            if (posting is not null)
            {
                dbContext.InternalJobApplications.Add(InternalJobApplication.Create(DemoTenantId, DemoCompanyId, posting.Id, targetEmp.Id, "สนใจขอย้ายสายงานเพื่อพัฒนาทักษะ Full-Stack", now.AddDays(-3)));
            }
        }

        // 2. Contingent & Foreign Workforce
        bool hasContractors = await dbContext.ContractorContracts
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasContractors)
        {
            var c1 = ContractorContract.Create(DemoTenantId, DemoCompanyId, "CTR-2026-0001", "ธนพล ปรีชา (UX Consultant)", ContractorType.Consultant, "thanapol.ux@example.com", "3100900123456", null, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), 1500m, ContractorRateUnit.Hourly, "THB", 3.00m);
            dbContext.ContractorContracts.Add(c1);

            dbContext.WithholdingTaxCertificates.Add(WithholdingTaxCertificate.Create(DemoTenantId, DemoCompanyId, "WHT-2026-0001", c1.Id, TaxFormType.Pnd3, 2026, new DateOnly(2026, 11, 30), 60000m, 1800m, now.AddDays(-5)));

            dbContext.ForeignWorkPermits.Add(ForeignWorkPermit.Create(DemoTenantId, DemoCompanyId, targetEmp.Id, "P88991234", "Singapore", "NON_IMMIGRANT_B", "VISA-2026-8812", new DateOnly(2027, 6, 30), "WP-2026-4410", new DateOnly(2027, 6, 30), new DateOnly(2027, 1, 15)));

            var ts = ProjectTimesheet.Create(DemoTenantId, DemoCompanyId, c1.Id, "PRJ-HRM-UX", "ออกแบบระบบ HRM Model 01", new DateOnly(2026, 12, 1), 40.00m, 60000m, "ออกแบบ UI/UX และ Design System Token");
            ts.Approve(now.AddDays(-2));
            dbContext.ProjectTimesheets.Add(ts);
        }

        // 3. Learning Budgets & Thai Skill Dev Compliance
        bool hasTrainingBudgets = await dbContext.TrainingBudgets
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);

        if (!hasTrainingBudgets)
        {
            dbContext.TrainingBudgets.Add(TrainingBudget.Create(DemoTenantId, DemoCompanyId, 2026, null, "TRN-BUD-2026", "งบประมาณอบรมและพัฒนาบุคลากรประจำปี 2026", 500000m, 120000m, 185000m));
            dbContext.TrainingComplianceReports.Add(TrainingComplianceReport.Create(DemoTenantId, DemoCompanyId, "DSD-2026-001", 2026, 120, 96, 1152m, 185000m, "รายงานสรุปผลฝึกอบรมตาม พ.ร.บ. ส่งเสริมการพัฒนาฝีมือแรงงาน พ.ศ. 2545"));
        }
    }

    private static async Task EnsurePhase4SeedAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;

        // 1. SaaS Platform Plans, Subscription, Feature Flags, Billing Snapshot
        bool hasPlans = await dbContext.SaasPlans
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted, cancellationToken);

        if (!hasPlans)
        {
            var starter = SaasPlan.Create(
                SaasPlanCode.Starter,
                "Starter Plan",
                49m,
                990m,
                "THB",
                50,
                "core_hrm,attendance,leave,ess_portal");
            var growth = SaasPlan.Create(
                SaasPlanCode.Growth,
                "Growth Plan",
                79m,
                2490m,
                "THB",
                250,
                "core_hrm,attendance,leave,ess_portal,payroll,recruitment,performance,expenses");
            var enterprise = SaasPlan.Create(
                SaasPlanCode.Enterprise,
                "Enterprise Plan",
                119m,
                5900m,
                "THB",
                5000,
                "all_modules,sso,biometric_sync,accounting_gl_export,custom_fields,webhooks");

            dbContext.SaasPlans.AddRange(starter, growth, enterprise);

            bool hasSub = await dbContext.TenantSubscriptions
                .IgnoreQueryFilters()
                .AnyAsync(x => x.TenantId == DemoTenantId && !x.IsDeleted, cancellationToken);
            if (!hasSub)
            {
                dbContext.TenantSubscriptions.Add(TenantSubscription.Create(
                    DemoTenantId,
                    enterprise.Id,
                    SubscriptionStatus.Active,
                    BillingCycleType.Monthly,
                    new DateOnly(2026, 1, 1),
                    new DateOnly(2027, 1, 1),
                    500));
            }

            bool hasFlags = await dbContext.TenantFeatureFlags
                .IgnoreQueryFilters()
                .AnyAsync(x => x.TenantId == DemoTenantId && !x.IsDeleted, cancellationToken);
            if (!hasFlags)
            {
                dbContext.TenantFeatureFlags.AddRange(
                    TenantFeatureFlag.Create(DemoTenantId, "sso", true, "Enterprise plan entitlement"),
                    TenantFeatureFlag.Create(DemoTenantId, "biometric_sync", true, "Enterprise plan entitlement"),
                    TenantFeatureFlag.Create(DemoTenantId, "accounting_gl_export", true, "Enterprise plan entitlement"),
                    TenantFeatureFlag.Create(DemoTenantId, "custom_fields", true, "Enterprise plan entitlement"),
                    TenantFeatureFlag.Create(DemoTenantId, "webhooks", true, "Enterprise plan entitlement"));
            }

            bool hasSnapshot = await dbContext.TenantBillingSnapshots
                .IgnoreQueryFilters()
                .AnyAsync(x => x.TenantId == DemoTenantId && !x.IsDeleted, cancellationToken);
            if (!hasSnapshot)
            {
                dbContext.TenantBillingSnapshots.Add(TenantBillingSnapshot.Create(
                    DemoTenantId,
                    enterprise.Id,
                    "2026-12",
                    120,
                    119m,
                    5900m,
                    "THB",
                    BillingSnapshotStatus.Issued,
                    now.AddDays(-1)));
            }
        }

        // 2. Enterprise Integrations (SSO, Biometric, GL Mapping & Export Log)
        bool hasSso = await dbContext.SsoProviderConfigs
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);
        if (!hasSso)
        {
            dbContext.SsoProviderConfigs.Add(SsoProviderConfig.Create(
                DemoTenantId,
                DemoCompanyId,
                SsoProviderType.Oidc,
                "Microsoft Entra ID (Demo)",
                "https://login.microsoftonline.com/demo-tenant/v2.0",
                "hrmsaas-entra-client-01",
                "https://login.microsoftonline.com/demo-tenant/v2.0/.well-known/openid-configuration",
                isEnabled: true,
                autoProvisionUsers: false));
        }

        bool hasDevices = await dbContext.BiometricDevices
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);
        if (!hasDevices)
        {
            dbContext.BiometricDevices.Add(BiometricDevice.Create(
                DemoTenantId,
                DemoCompanyId,
                "BIO-HQ-01",
                "เครื่องสแกนใบหน้าประตูหลัก สำนักงานใหญ่",
                BiometricVendor.ZkTeco,
                DemoBranchId,
                "192.168.10.201",
                "demo-biometric-secret-hash",
                isActive: true,
                lastSyncAtUtc: now.AddMinutes(-15)));
        }

        bool hasGlMappings = await dbContext.AccountingGlMappings
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);
        if (!hasGlMappings)
        {
            dbContext.AccountingGlMappings.AddRange(
                AccountingGlMapping.Create(
                    DemoTenantId,
                    DemoCompanyId,
                    AccountingTargetSystem.FlowAccount,
                    "BASE_SALARY",
                    "5100-01",
                    "เงินเดือนและค่าจ้างพนักงาน",
                    GlEntrySide.Debit,
                    "CC-HQ-01"),
                AccountingGlMapping.Create(
                    DemoTenantId,
                    DemoCompanyId,
                    AccountingTargetSystem.FlowAccount,
                    "NET_PAY_PAYABLE",
                    "2120-01",
                    "เงินเดือนค้างจ่าย",
                    GlEntrySide.Credit,
                    "CC-HQ-01"));

            dbContext.AccountingExportLogs.Add(AccountingExportLog.Create(
                DemoTenantId,
                DemoCompanyId,
                null,
                AccountingTargetSystem.FlowAccount,
                "2026-11",
                1450000m,
                1450000m,
                24,
                AccountingExportStatus.Exported,
                now.AddDays(-5),
                null));
        }

        // 3. Tenant Customization (Custom Fields & Webhooks)
        bool hasCustomFields = await dbContext.CustomFieldDefinitions
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);
        if (!hasCustomFields)
        {
            dbContext.CustomFieldDefinitions.AddRange(
                CustomFieldDefinition.Create(
                    DemoTenantId,
                    DemoCompanyId,
                    CustomFieldEntityName.Employee,
                    "tshirt_size",
                    "ขนาดเสื้อยูนิฟอร์ม",
                    CustomFieldDataType.Select,
                    "{\"options\":[\"S\",\"M\",\"L\",\"XL\",\"2XL\"]}",
                    isRequired: false,
                    isActive: true,
                    sortOrder: 1),
                CustomFieldDefinition.Create(
                    DemoTenantId,
                    DemoCompanyId,
                    CustomFieldEntityName.Employee,
                    "emergency_line_id",
                    "LINE ID ผู้ติดต่อฉุกเฉิน",
                    CustomFieldDataType.Text,
                    "{\"maxLength\":60}",
                    isRequired: false,
                    isActive: true,
                    sortOrder: 2));
        }

        bool hasWebhooks = await dbContext.TenantWebhooks
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == DemoCompanyId && !x.IsDeleted, cancellationToken);
        if (!hasWebhooks)
        {
            var webhook = TenantWebhook.Create(
                DemoTenantId,
                DemoCompanyId,
                "ERP Payroll Sync Webhook",
                "https://erp.example.internal/webhooks/hrm-events",
                "payroll.locked,employee.hired,leave.approved",
                "demo-webhook-secret-hash",
                isActive: true,
                lastTriggeredAtUtc: now.AddHours(-2));
            dbContext.TenantWebhooks.Add(webhook);

            dbContext.WebhookDeliveryLogs.Add(WebhookDeliveryLog.Create(
                DemoTenantId,
                DemoCompanyId,
                webhook.Id,
                "payroll.locked",
                "{\"periodCode\":\"2026-11\",\"status\":\"LOCKED\"}",
                200,
                "{\"ok\":true}",
                true,
                now.AddHours(-2)));
        }
    }

    private static async Task EnsureDemoEmployeeContactsAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var contactMap = new Dictionary<string, (string Email, string Phone)>
        {
            ["EMP-0001"] = ("admin@demo.hrmsaas.local", "081-234-5671"),
            ["EMP-0002"] = ("hr@demo.hrmsaas.local", "081-234-5672"),
            ["EMP-0003"] = ("accounting@demo.hrmsaas.local", "081-234-5673"),
            ["EMP-0004"] = ("it@demo.hrmsaas.local", "081-234-5674"),
            ["EMP-0005"] = ("operation@demo.hrmsaas.local", "081-234-5675"),
            ["EMP-0006"] = ("user@demo.hrmsaas.local", "081-234-5676"),
        };

        List<Employee> employees = await dbContext.Employees
            .IgnoreQueryFilters()
            .Where(e => e.CompanyId == DemoCompanyId && contactMap.Keys.Contains(e.EmployeeCode))
            .ToListAsync(cancellationToken);

        foreach (Employee emp in employees)
        {
            if ((string.IsNullOrWhiteSpace(emp.Email) || string.IsNullOrWhiteSpace(emp.Phone)) &&
                contactMap.TryGetValue(emp.EmployeeCode, out (string Email, string Phone) contact))
            {
                emp.SetContactInfo(
                    string.IsNullOrWhiteSpace(emp.Email) ? contact.Email : null,
                    string.IsNullOrWhiteSpace(emp.Phone) ? contact.Phone : null);
            }
        }
    }

    private static string HashPassword(string plainPassword)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] subkey = Rfc2898DeriveBytes.Pbkdf2(
            plainPassword,
            salt,
            iterations: 100_000,
            HashAlgorithmName.SHA256,
            outputLength: 32);

        return $"PBKDF2$100000${Convert.ToBase64String(salt)}${Convert.ToBase64String(subkey)}";
    }
}
