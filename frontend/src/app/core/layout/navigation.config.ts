export type NavIconKey =
  | 'dashboard'
  | 'clock'
  | 'calendar-off'
  | 'bolt'
  | 'receipt'
  | 'building'
  | 'sitemap'
  | 'users'
  | 'user-plus'
  | 'inbox'
  | 'clipboard-check'
  | 'grid'
  | 'layers'
  | 'file-text'
  | 'git-branch'
  | 'wallet'
  | 'shield'
  | 'history'
  | 'palette'
  | 'heart-handshake';

export interface NavItem {
  label: string;
  route: string;
  icon: NavIconKey;
  permission?: string;
  permissions?: readonly string[];
  keywords?: readonly string[];
}

export interface NavGroup {
  groupKey: string;
  groupLabel: string;
  items: readonly NavItem[];
}

export const SIDEBAR_NAV_GROUPS: readonly NavGroup[] = [
  {
    groupKey: 'ess',
    groupLabel: 'พื้นที่พนักงาน (ESS)',
    items: [
      { label: 'แดชบอร์ด', route: '/portal/dashboard', icon: 'dashboard', keywords: ['dashboard', 'home', 'หน้าหลัก'] },
      { label: 'เวลาทำงานของฉัน', route: '/portal/attendance', icon: 'clock', permission: 'portal.attendance.read', keywords: ['attendance', 'clock', 'ลงเวลา', 'เข้างาน'] },
      { label: 'การลาของฉัน', route: '/portal/leaves', icon: 'calendar-off', permission: 'portal.leave.read', keywords: ['leave', 'vacation', 'ลาพักร้อน', 'ลางาน'] },
      { label: 'คำขอ OT ของฉัน', route: '/portal/overtime', icon: 'bolt', permission: 'portal.overtime.read', keywords: ['ot', 'overtime', 'ล่วงเวลา'] },
      { label: 'สลิปเงินเดือน', route: '/portal/payslips', icon: 'receipt', permission: 'portal.payslip.read', keywords: ['payslip', 'salary', 'เงินเดือน', 'สลิป'] },
      { label: 'ปฏิทินบริษัท', route: '/portal/calendar', icon: 'calendar-off', permission: 'portal.calendar.read', keywords: ['calendar', 'holiday', 'วันหยุด', 'กิจกรรม'] },
    ],
  },
  {
    groupKey: 'org',
    groupLabel: 'องค์กรและบุคลากร',
    items: [
      { label: 'บริษัทและสาขา', route: '/org/companies-branches', icon: 'building', permission: 'org.branch.manage', keywords: ['company', 'branch', 'map', 'สาขา', 'แผนที่'] },
      { label: 'แผนกและตำแหน่ง', route: '/org/departments-positions', icon: 'sitemap', permission: 'org.structure.manage', keywords: ['department', 'position', 'org', 'แผนก', 'ตำแหน่ง'] },
      { label: 'สรรหาบุคลากร', route: '/recruitment', icon: 'user-plus', permissions: ['recruitment.read', 'recruitment.manage'], keywords: ['recruitment', 'job', 'candidate', 'สรรหา'] },
      { label: 'รับพนักงานใหม่', route: '/employees/onboarding', icon: 'user-plus', permission: 'employee.create', keywords: ['onboarding', 'hire', 'รับพนักงาน'] },
      { label: 'รายชื่อพนักงาน', route: '/employees/list', icon: 'users', permission: 'employee.read', keywords: ['employee', 'staff', 'directory', 'พนักงาน'] },
      { label: 'สัญญาจ้างและแรงงานต่างชาติ', route: '/contingent', icon: 'file-text', permissions: ['contingent.read', 'contingent.manage'], keywords: ['contingent', 'contractor', 'visa', 'work permit', '50 ทวิ', 'ฟรีแลนซ์'] },
      { label: 'การพ้นสภาพและเกษียณ', route: '/employees/offboarding', icon: 'users', permissions: ['offboarding.read', 'offboarding.manage'], keywords: ['offboarding', 'retirement', 'clearance', 'ลาออก', 'เกษียณ'] },
    ],
  },
  {
    groupKey: 'attendance-workflows',
    groupLabel: 'เวลาและสายอนุมัติ',
    items: [
      { label: 'กล่องอนุมัติคำขอ', route: '/workflows/inbox', icon: 'inbox', permission: 'workflow.approve', keywords: ['approval', 'inbox', 'อนุมัติ'] },
      { label: 'บันทึกเวลาประจำวัน', route: '/attendance/daily-logs', icon: 'clipboard-check', permission: 'attendance.log.read', keywords: ['daily', 'log', 'บันทึกเวลา'] },
      { label: 'ตารางกะและรูปแบบกะงาน', route: '/attendance/shift-patterns', icon: 'layers', permissions: ['attendance.shift.manage', 'attendance.roster.manage'], keywords: ['shift', 'roster', 'กะงาน', 'ตารางกะ'] },
      { label: 'นโยบายวันลา', route: '/workflows/leave-policies', icon: 'file-text', permission: 'workflow.policy.manage', keywords: ['policy', 'leave', 'นโยบายวันลา'] },
      { label: 'ตั้งค่าสายอนุมัติ', route: '/workflows/approval-routes', icon: 'git-branch', permission: 'workflow.route.manage', keywords: ['route', 'workflow', 'สายอนุมัติ'] },
    ],
  },
  {
    groupKey: 'payroll-benefits',
    groupLabel: 'เงินเดือนและสวัสดิการ',
    items: [
      { label: 'งวดเงินเดือน', route: '/payroll/periods', icon: 'wallet', permissions: ['payroll.period.manage', 'payroll.calculate'], keywords: ['payroll', 'period', 'งวดเงินเดือน'] },
      {
        label: 'ค่าตอบแทนและสวัสดิการ',
        route: '/compensation',
        icon: 'heart-handshake',
        permissions: ['portal.welfare.read', 'compensation.manage'],
        keywords: ['compensation', 'welfare', 'loan', 'สวัสดิการ', 'ค่าตอบแทน'],
      },
      { label: 'เบิกค่าใช้จ่าย', route: '/expenses', icon: 'receipt', permissions: ['portal.expense.read', 'expense.manage'], keywords: ['expense', 'claim', 'เบิกค่าใช้จ่าย'] },
      { label: 'ทรัพย์สินบริษัท', route: '/assets', icon: 'grid', permissions: ['portal.asset.read', 'asset.manage'], keywords: ['asset', 'equipment', 'ทรัพย์สิน'] },
    ],
  },
  {
    groupKey: 'talent-analytics',
    groupLabel: 'พัฒนาผลงานและวิเคราะห์',
    items: [
      { label: 'ประเมินผลงาน (KPI/OKR)', route: '/performance', icon: 'clipboard-check', permissions: ['portal.performance.read', 'performance.manage'], keywords: ['kpi', 'okr', 'performance', 'ประเมิน'] },
      { label: 'พัฒนาทักษะ (LMS)', route: '/learning', icon: 'layers', permissions: ['portal.learning.read', 'learning.manage'], keywords: ['lms', 'learning', 'course', 'อบรม'] },
      { label: 'ชื่นชมพนักงาน', route: '/engagement', icon: 'bolt', permissions: ['portal.engagement.read', 'engagement.manage'], keywords: ['engagement', 'kudos', 'ชื่นชม'] },
      { label: 'วางแผนกำลังคนและผู้สืบทอด', route: '/workforce', icon: 'sitemap', permissions: ['workforce.read', 'workforce.manage'], keywords: ['workforce', 'succession', '9-box', 'headcount', 'กำลังคน'] },
      { label: 'วิเคราะห์ผู้บริหาร', route: '/analytics', icon: 'dashboard', permission: 'analytics.executive.read', keywords: ['analytics', 'executive', 'report', 'วิเคราะห์'] },
    ],
  },
  {
    groupKey: 'compliance-service',
    groupLabel: 'แรงงานสัมพันธ์และบริการ',
    items: [
      { label: 'วินัยและแรงงานสัมพันธ์', route: '/labor-relations', icon: 'shield', permissions: ['labor_relations.read', 'labor_relations.manage'], keywords: ['disciplinary', 'warning', 'grievance', 'severance', 'วินัย', 'ใบเตือน', 'ค่าชดเชย'] },
      { label: 'PDPA และความปลอดภัย (จป.)', route: '/compliance', icon: 'file-text', permissions: ['compliance.read', 'compliance.manage'], keywords: ['pdpa', 'consent', 'retention', 'ohs', 'safety', 'ความปลอดภัย'] },
      { label: 'บริการพนักงาน (Helpdesk)', route: '/helpdesk', icon: 'inbox', permissions: ['helpdesk.read', 'helpdesk.manage'], keywords: ['helpdesk', 'ticket', 'faq', 'letter', 'หนังสือรับรอง', 'สอบถาม'] },
    ],
  },
  {
    groupKey: 'system-platform',
    groupLabel: 'ตั้งค่าระบบและแพลตฟอร์ม',
    items: [
      { label: 'บทบาทและสิทธิ์ (RBAC)', route: '/settings/roles-permissions', icon: 'shield', permission: 'settings.rbac.manage', keywords: ['rbac', 'role', 'permission', 'สิทธิ์'] },
      { label: 'ประวัติการใช้งาน (Audit)', route: '/settings/audit-logs', icon: 'history', permission: 'settings.audit.read', keywords: ['audit', 'log', 'ประวัติ'] },
      { label: 'เชื่อมต่อระบบ (SSO/GL)', route: '/settings/integrations', icon: 'git-branch', permissions: ['integrations.read', 'integrations.manage'], keywords: ['sso', 'oidc', 'saml', 'biometric', 'gl', 'accounting', 'i18n', 'เชื่อมต่อ'] },
      { label: 'ฟิลด์เสริมและ Webhooks', route: '/settings/customization', icon: 'layers', permission: 'settings.customization.manage', keywords: ['custom', 'field', 'webhook', 'jsonb', 'ฟิลด์เสริม'] },
      { label: 'ธีมและสีระบบ', route: '/settings/theme', icon: 'palette', keywords: ['theme', 'color', 'dark', 'ธีม', 'สี'] },
      { label: 'คอนโซลแพลตฟอร์ม SaaS', route: '/platform', icon: 'grid', permission: 'platform.manage', keywords: ['platform', 'saas', 'plan', 'subscription', 'billing', 'feature flag', 'แพลตฟอร์ม'] },
    ],
  },
];
