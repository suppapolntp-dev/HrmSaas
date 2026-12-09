using System.Text;

namespace HrmSaas.Infrastructure.Persistence;

public static class RlsMigrationSql
{
    public static readonly string[] TenantScopedTables =
    [
        "companies",
        "branches",
        "departments",
        "positions",
        "job_grades",
        "users",
        "user_sessions",
        "roles",
        "user_company_roles",
        "employees",
        "employment_contracts",
        "employee_reporting_lines",
        "shift_definitions",
        "shift_break_rules",
        "employee_shift_rosters",
        "attendance_logs",
        "attendance_daily_summaries",
        "leave_types",
        "leave_entitlement_policies",
        "employee_leave_balances",
        "workflow_definitions",
        "workflow_steps",
        "approval_requests",
        "approval_action_logs",
        "payroll_periods",
        "salary_components",
        "payslips",
        "payslip_items",
        "audit_logs"
    ];

    public static readonly string[] ExtendedHrmTables =
    [
        "job_postings",
        "job_applications",
        "onboarding_tasks",
        "performance_cycles",
        "employee_goals",
        "performance_reviews",
        "skill_definitions",
        "employee_skills",
        "learning_courses",
        "course_enrollments",
        "expense_categories",
        "expense_claims",
        "company_assets",
        "asset_assignments",
        "recognition_badges",
        "employee_recognitions"
    ];

    public static readonly string[] CalendarTables =
    [
        "company_calendar_events"
    ];

    public static readonly string[] Phase2ATables =
    [
        "salary_structures",
        "welfare_policies",
        "welfare_claims",
        "group_insurance_policies",
        "group_insurance_members",
        "employee_loans",
        "headcount_requisitions",
        "interview_schedules",
        "interview_scorecards",
        "job_offers",
        "feedback_360_requests",
        "feedback_360_responses",
        "merit_bonus_matrices",
        "performance_improvement_plans",
        "mileage_per_diem_rates",
        "cash_advances",
        "cash_advance_settlements"
    ];

    public static readonly string[] Phase2BTables =
    [
        "offboarding_cases",
        "offboarding_clearance_items",
        "retirement_policies",
        "retirement_schedules",
        "disciplinary_cases",
        "warning_letters",
        "grievance_reports",
        "severance_rule_configs",
        "pdpa_consent_versions",
        "pdpa_consent_records",
        "data_retention_policies",
        "ohs_incidents",
        "hr_sla_policies",
        "hr_tickets",
        "hr_ticket_comments",
        "knowledge_articles",
        "generated_hr_letters",
        "company_announcements",
        "announcement_read_receipts",
        "pulse_surveys",
        "pulse_survey_responses"
    ];

    public static readonly string[] Phase3Tables =
    [
        "headcount_budgets",
        "key_positions",
        "succession_candidates",
        "talent_nine_box_assessments",
        "internal_job_applications",
        "contractor_contracts",
        "withholding_tax_certificates",
        "foreign_work_permits",
        "project_timesheets",
        "training_budgets",
        "training_compliance_reports"
    ];

    public static readonly string[] Phase4Tables =
    [
        "sso_provider_configs",
        "biometric_devices",
        "accounting_gl_mappings",
        "accounting_export_logs",
        "custom_field_definitions",
        "tenant_webhooks",
        "webhook_delivery_logs"
    ];

    public static string GetEnableCalendarRlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in CalendarTables)
        {
            sql.AppendLine($"ALTER TABLE \"{tableName}\" ENABLE ROW LEVEL SECURITY;");
            sql.AppendLine(BuildStrictTenantPolicySql(tableName));
        }

        return sql.ToString();
    }

    public static string GetDisableCalendarRlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in CalendarTables)
        {
            sql.AppendLine($"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";");
            sql.AppendLine($"ALTER TABLE \"{tableName}\" DISABLE ROW LEVEL SECURITY;");
        }

        return sql.ToString();
    }

    public static string GetEnablePhase2ARlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase2ATables)
        {
            sql.AppendLine($"ALTER TABLE \"{tableName}\" ENABLE ROW LEVEL SECURITY;");
            sql.AppendLine(BuildStrictTenantPolicySql(tableName));
        }

        return sql.ToString();
    }

    public static string GetDisablePhase2ARlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase2ATables)
        {
            sql.AppendLine($"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";");
            sql.AppendLine($"ALTER TABLE \"{tableName}\" DISABLE ROW LEVEL SECURITY;");
        }

        return sql.ToString();
    }

    public static string GetEnablePhase2BRlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase2BTables)
        {
            sql.AppendLine($"ALTER TABLE \"{tableName}\" ENABLE ROW LEVEL SECURITY;");
            sql.AppendLine(BuildStrictTenantPolicySql(tableName));
        }

        return sql.ToString();
    }

    public static string GetDisablePhase2BRlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase2BTables)
        {
            sql.AppendLine($"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";");
            sql.AppendLine($"ALTER TABLE \"{tableName}\" DISABLE ROW LEVEL SECURITY;");
        }

        return sql.ToString();
    }

    public static string GetEnablePhase3RlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase3Tables)
        {
            sql.AppendLine($"ALTER TABLE \"{tableName}\" ENABLE ROW LEVEL SECURITY;");
            sql.AppendLine(BuildStrictTenantPolicySql(tableName));
        }

        return sql.ToString();
    }

    public static string GetDisablePhase3RlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase3Tables)
        {
            sql.AppendLine($"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";");
            sql.AppendLine($"ALTER TABLE \"{tableName}\" DISABLE ROW LEVEL SECURITY;");
        }

        return sql.ToString();
    }

    public static string GetEnablePhase4RlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase4Tables)
        {
            sql.AppendLine($"ALTER TABLE \"{tableName}\" ENABLE ROW LEVEL SECURITY;");
            sql.AppendLine(BuildStrictTenantPolicySql(tableName));
        }

        return sql.ToString();
    }

    public static string GetDisablePhase4RlsSql()
    {
        var sql = new StringBuilder();
        foreach (string tableName in Phase4Tables)
        {
            sql.AppendLine($"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";");
            sql.AppendLine($"ALTER TABLE \"{tableName}\" DISABLE ROW LEVEL SECURITY;");
        }

        return sql.ToString();
    }

    public static string GetEnableRlsSql()
    {
        var sql = new StringBuilder();

        foreach (string tableName in TenantScopedTables)
        {
            sql.AppendLine($"ALTER TABLE \"{tableName}\" ENABLE ROW LEVEL SECURITY;");
            sql.AppendLine(BuildCreatePolicySql(tableName));
        }

        return sql.ToString();
    }

    public static string GetEnableExtendedHrmRlsSql()
    {
        var sql = new StringBuilder();

        foreach (string tableName in ExtendedHrmTables)
        {
            sql.AppendLine($"ALTER TABLE \"{tableName}\" ENABLE ROW LEVEL SECURITY;");
            sql.AppendLine(BuildStrictTenantPolicySql(tableName));
        }

        return sql.ToString();
    }

    public static string GetDisableExtendedHrmRlsSql()
    {
        var sql = new StringBuilder();

        foreach (string tableName in ExtendedHrmTables)
        {
            sql.AppendLine($"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";");
            sql.AppendLine($"ALTER TABLE \"{tableName}\" DISABLE ROW LEVEL SECURITY;");
        }

        return sql.ToString();
    }

    public static string GetAuthLookupRlsUpdateSql()
    {
        var sql = new StringBuilder();
        sql.AppendLine(BuildCreatePolicySql("users"));
        sql.AppendLine(BuildCreatePolicySql("user_sessions"));
        return sql.ToString();
    }

    public static string GetAuthLookupRlsRollbackSql()
    {
        var sql = new StringBuilder();
        sql.AppendLine(BuildStrictTenantPolicySql("users"));
        sql.AppendLine(BuildStrictTenantPolicySql("user_sessions"));
        return sql.ToString();
    }

    private static string BuildCreatePolicySql(string tableName)
    {
        if (tableName == "users")
        {
            return
                "DROP POLICY IF EXISTS tenant_isolation_policy ON \"users\";\n" +
                "CREATE POLICY tenant_isolation_policy ON \"users\" " +
                "USING (" +
                "tenant_id = NULLIF(current_setting('app.current_tenant_id', true), '')::uuid " +
                "OR email = NULLIF(current_setting('app.auth_lookup_email', true), '')" +
                ") " +
                "WITH CHECK (tenant_id = NULLIF(current_setting('app.current_tenant_id', true), '')::uuid);";
        }

        if (tableName == "user_sessions")
        {
            return
                "DROP POLICY IF EXISTS tenant_isolation_policy ON \"user_sessions\";\n" +
                "CREATE POLICY tenant_isolation_policy ON \"user_sessions\" " +
                "USING (" +
                "tenant_id = NULLIF(current_setting('app.current_tenant_id', true), '')::uuid " +
                "OR session_token_hash = NULLIF(current_setting('app.auth_lookup_token_hash', true), '')" +
                ") " +
                "WITH CHECK (tenant_id = NULLIF(current_setting('app.current_tenant_id', true), '')::uuid);";
        }

        return BuildStrictTenantPolicySql(tableName);
    }

    private static string BuildStrictTenantPolicySql(string tableName)
    {
        return
            $"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";\n" +
            $"CREATE POLICY tenant_isolation_policy ON \"{tableName}\" " +
            "USING (tenant_id = NULLIF(current_setting('app.current_tenant_id', true), '')::uuid);";
    }

    public static string GetDisableRlsSql()
    {
        var sql = new StringBuilder();

        foreach (string tableName in TenantScopedTables)
        {
            sql.AppendLine($"DROP POLICY IF EXISTS tenant_isolation_policy ON \"{tableName}\";");
            sql.AppendLine($"ALTER TABLE \"{tableName}\" DISABLE ROW LEVEL SECURITY;");
        }

        return sql.ToString();
    }
}
