using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrmSaas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase2BEnterpriseModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "company_announcements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    content_markdown = table.Column<string>(type: "text", nullable: false),
                    is_pinned = table.Column<bool>(type: "boolean", nullable: false),
                    requires_acknowledgement = table.Column<bool>(type: "boolean", nullable: false),
                    target_branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    published_by_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_company_announcements", x => x.id);
                    table.CheckConstraint("ck_company_announcements_category", "category IN ('GENERAL', 'POLICY', 'EVENT', 'URGENT', 'HR_UPDATE')");
                    table.ForeignKey(
                        name: "fk_company_announcements_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_company_announcements_publisher",
                        column: x => x.published_by_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "data_retention_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    data_category = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    retention_days = table.Column<int>(type: "integer", nullable: false),
                    action_on_expiry = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    legal_basis = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    last_executed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_data_retention_policies", x => x.id);
                    table.CheckConstraint("ck_data_retention_policies_action", "action_on_expiry IN ('ANONYMIZE', 'HARD_DELETE', 'ARCHIVE')");
                    table.CheckConstraint("ck_data_retention_policies_category", "data_category IN ('CANDIDATE_PROFILE', 'EMPLOYEE_RECORD', 'PAYSLIP_TAX', 'ATTENDANCE_LOG', 'CCTV_ACCESS', 'GRIEVANCE_CASE')");
                    table.ForeignKey(
                        name: "fk_data_retention_policies_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "disciplinary_cases",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    case_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reported_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    incident_date = table.Column<DateOnly>(type: "date", nullable: false),
                    summary = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    details = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    resolution_notes = table.Column<string>(type: "text", nullable: true),
                    closed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_disciplinary_cases", x => x.id);
                    table.CheckConstraint("ck_disciplinary_cases_category", "category IN ('ATTENDANCE', 'CONDUCT', 'POLICY_VIOLATION', 'PERFORMANCE', 'SAFETY', 'OTHER')");
                    table.CheckConstraint("ck_disciplinary_cases_severity", "severity IN ('LOW', 'MEDIUM', 'HIGH', 'CRITICAL')");
                    table.CheckConstraint("ck_disciplinary_cases_status", "status IN ('OPEN', 'UNDER_INVESTIGATION', 'ACTION_TAKEN', 'CLOSED', 'DISMISSED')");
                    table.ForeignKey(
                        name: "fk_disciplinary_cases_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_disciplinary_cases_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "generated_hr_letters",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    letter_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    letter_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    purpose = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    language_code = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    issued_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    signature_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_generated_hr_letters", x => x.id);
                    table.CheckConstraint("ck_generated_hr_letters_status", "status IN ('DRAFT', 'ISSUED', 'SIGNED', 'REVOKED')");
                    table.CheckConstraint("ck_generated_hr_letters_type", "letter_type IN ('SALARY_CERTIFICATE', 'EMPLOYMENT_VERIFICATION', 'EXPERIENCE_CERTIFICATE', 'VISA_SUPPORT')");
                    table.ForeignKey(
                        name: "fk_generated_hr_letters_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_generated_hr_letters_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "grievance_reports",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ticket_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reporter_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_anonymous = table.Column<bool>(type: "boolean", nullable: false),
                    category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    subject = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    assigned_hr_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    resolution_summary = table.Column<string>(type: "text", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_grievance_reports", x => x.id);
                    table.CheckConstraint("ck_grievance_reports_category", "category IN ('HARASSMENT', 'ETHICS', 'SAFETY', 'COMPENSATION', 'MANAGEMENT', 'OTHER')");
                    table.CheckConstraint("ck_grievance_reports_status", "status IN ('SUBMITTED', 'REVIEWING', 'INVESTIGATING', 'RESOLVED', 'CLOSED')");
                    table.ForeignKey(
                        name: "fk_grievance_reports_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hr_sla_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    priority = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    first_response_hours = table.Column<int>(type: "integer", nullable: false),
                    resolution_hours = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hr_sla_policies", x => x.id);
                    table.CheckConstraint("ck_hr_sla_policies_category", "category IN ('PAYROLL', 'BENEFITS', 'LEAVE', 'IT_ACCESS', 'DOCUMENT_REQUEST', 'GENERAL')");
                    table.CheckConstraint("ck_hr_sla_policies_priority", "priority IN ('LOW', 'NORMAL', 'HIGH', 'URGENT')");
                    table.ForeignKey(
                        name: "fk_hr_sla_policies_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "knowledge_articles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    summary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content_markdown = table.Column<string>(type: "text", nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    view_count = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_knowledge_articles", x => x.id);
                    table.ForeignKey(
                        name: "fk_knowledge_articles_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "offboarding_cases",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    case_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    offboarding_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    notice_date = table.Column<DateOnly>(type: "date", nullable: false),
                    last_working_date = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    exit_interview_notes = table.Column<string>(type: "text", nullable: true),
                    final_settlement_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    access_revoked_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_offboarding_cases", x => x.id);
                    table.CheckConstraint("ck_offboarding_cases_status", "status IN ('INITIATED', 'CLEARANCE_IN_PROGRESS', 'READY_FOR_SETTLEMENT', 'COMPLETED', 'CANCELLED')");
                    table.CheckConstraint("ck_offboarding_cases_type", "offboarding_type IN ('RESIGNATION', 'RETIREMENT', 'TERMINATION', 'CONTRACT_END')");
                    table.ForeignKey(
                        name: "fk_offboarding_cases_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_offboarding_cases_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ohs_incidents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    incident_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    affected_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    incident_date_time = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    severity = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    root_cause = table.Column<string>(type: "text", nullable: true),
                    corrective_action = table.Column<string>(type: "text", nullable: true),
                    work_days_lost = table.Column<int>(type: "integer", nullable: false),
                    compensation_fund_claimed = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ohs_incidents", x => x.id);
                    table.CheckConstraint("ck_ohs_incidents_severity", "severity IN ('NEAR_MISS', 'MINOR', 'MEDICAL_TREATMENT', 'LOST_TIME', 'FATALITY')");
                    table.CheckConstraint("ck_ohs_incidents_status", "status IN ('REPORTED', 'INVESTIGATING', 'ACTION_PLANNED', 'CLOSED')");
                    table.ForeignKey(
                        name: "fk_ohs_incidents_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pdpa_consent_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    version_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    content_markdown = table.Column<string>(type: "text", nullable: false),
                    purpose_category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pdpa_consent_versions", x => x.id);
                    table.CheckConstraint("ck_pdpa_consent_versions_purpose", "purpose_category IN ('EMPLOYMENT', 'RECRUITMENT', 'PAYROLL_TAX', 'HEALTH_INSURANCE', 'MARKETING')");
                    table.ForeignKey(
                        name: "fk_pdpa_consent_versions_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pulse_surveys",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    question_prompt = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    survey_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_anonymous = table.Column<bool>(type: "boolean", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pulse_surveys", x => x.id);
                    table.CheckConstraint("ck_pulse_surveys_status", "status IN ('DRAFT', 'ACTIVE', 'CLOSED')");
                    table.CheckConstraint("ck_pulse_surveys_type", "survey_type IN ('ENPS', 'PULSE', 'ONBOARDING', 'EXIT')");
                    table.ForeignKey(
                        name: "fk_pulse_surveys_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "retirement_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    retirement_age_years = table.Column<int>(type: "integer", nullable: false),
                    notice_lead_days = table.Column<int>(type: "integer", nullable: false),
                    severance_eligible = table.Column<bool>(type: "boolean", nullable: false),
                    pvd_settlement_rule = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_retirement_policies", x => x.id);
                    table.ForeignKey(
                        name: "fk_retirement_policies_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "severance_rule_configs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    country_code = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    min_tenure_days = table.Column<int>(type: "integer", nullable: false),
                    max_tenure_days = table.Column<int>(type: "integer", nullable: true),
                    severance_days_pay = table.Column<int>(type: "integer", nullable: false),
                    advance_notice_days = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_severance_rule_configs", x => x.id);
                    table.ForeignKey(
                        name: "fk_severance_rule_configs_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "announcement_read_receipts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    announcement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    acknowledged_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_announcement_read_receipts", x => x.id);
                    table.ForeignKey(
                        name: "fk_announcement_read_receipts_ann",
                        column: x => x.announcement_id,
                        principalTable: "company_announcements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_announcement_read_receipts_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_announcement_read_receipts_emp",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "warning_letters",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    disciplinary_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issued_by_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    letter_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    warning_level = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    issued_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expires_on_date = table.Column<DateOnly>(type: "date", nullable: false),
                    subject = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    acknowledged_by_employee = table.Column<bool>(type: "boolean", nullable: false),
                    acknowledged_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_warning_letters", x => x.id);
                    table.CheckConstraint("ck_warning_letters_level", "warning_level IN ('VERBAL_RECORD', 'WRITTEN_FIRST', 'WRITTEN_FINAL', 'SUSPENSION_NOTICE')");
                    table.CheckConstraint("ck_warning_letters_status", "status IN ('ISSUED', 'ACKNOWLEDGED', 'EXPIRED', 'REVOKED')");
                    table.ForeignKey(
                        name: "fk_warning_letters_cases",
                        column: x => x.disciplinary_case_id,
                        principalTable: "disciplinary_cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_warning_letters_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_warning_letters_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hr_tickets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ticket_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    requester_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_to_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sla_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    priority = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    subject = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    sla_due_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    first_responded_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hr_tickets", x => x.id);
                    table.CheckConstraint("ck_hr_tickets_category", "category IN ('PAYROLL', 'BENEFITS', 'LEAVE', 'IT_ACCESS', 'DOCUMENT_REQUEST', 'GENERAL')");
                    table.CheckConstraint("ck_hr_tickets_priority", "priority IN ('LOW', 'NORMAL', 'HIGH', 'URGENT')");
                    table.CheckConstraint("ck_hr_tickets_status", "status IN ('OPEN', 'IN_PROGRESS', 'WAITING_EMPLOYEE', 'RESOLVED', 'CLOSED')");
                    table.ForeignKey(
                        name: "fk_hr_tickets_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hr_tickets_requester",
                        column: x => x.requester_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hr_tickets_sla",
                        column: x => x.sla_policy_id,
                        principalTable: "hr_sla_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "offboarding_clearance_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    offboarding_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    item_title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    asset_assignment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assigned_to_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    cleared_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cleared_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_offboarding_clearance_items", x => x.id);
                    table.CheckConstraint("ck_offboarding_clearance_items_dept", "department_code IN ('HR', 'IT', 'FINANCE', 'ADMIN', 'MANAGER')");
                    table.CheckConstraint("ck_offboarding_clearance_items_status", "status IN ('PENDING', 'CLEARED', 'WAIVED', 'ISSUE_REPORTED')");
                    table.ForeignKey(
                        name: "fk_offboarding_clearance_items_cases",
                        column: x => x.offboarding_case_id,
                        principalTable: "offboarding_cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_offboarding_clearance_items_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pdpa_consent_records",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    consent_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    subject_email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    subject_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    consented_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    withdrawn_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pdpa_consent_records", x => x.id);
                    table.CheckConstraint("ck_pdpa_consent_records_status", "status IN ('GRANTED', 'WITHDRAWN', 'EXPIRED')");
                    table.ForeignKey(
                        name: "fk_pdpa_consent_records_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pdpa_consent_records_versions",
                        column: x => x.consent_version_id,
                        principalTable: "pdpa_consent_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pulse_survey_responses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pulse_survey_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    score = table.Column<int>(type: "integer", nullable: false),
                    comment = table.Column<string>(type: "text", nullable: true),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pulse_survey_responses", x => x.id);
                    table.ForeignKey(
                        name: "fk_pulse_survey_responses_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pulse_survey_responses_surveys",
                        column: x => x.pulse_survey_id,
                        principalTable: "pulse_surveys",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "retirement_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    retirement_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheduled_retirement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    estimated_severance_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    pvd_balance_snapshot = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    successor_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    notified_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_retirement_schedules", x => x.id);
                    table.CheckConstraint("ck_retirement_schedules_status", "status IN ('UPCOMING', 'NOTIFIED', 'IN_TRANSITION', 'RETIRED')");
                    table.ForeignKey(
                        name: "fk_retirement_schedules_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_retirement_schedules_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_retirement_schedules_policies",
                        column: x => x.retirement_policy_id,
                        principalTable: "retirement_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hr_ticket_comments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ticket_id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    comment_text = table.Column<string>(type: "text", nullable: false),
                    is_internal_note = table.Column<bool>(type: "boolean", nullable: false),
                    posted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hr_ticket_comments", x => x.id);
                    table.ForeignKey(
                        name: "fk_hr_ticket_comments_authors",
                        column: x => x.author_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hr_ticket_comments_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hr_ticket_comments_tickets",
                        column: x => x.ticket_id,
                        principalTable: "hr_tickets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_announcement_read_receipts_company_id",
                table: "announcement_read_receipts",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_announcement_read_receipts_employee_id",
                table: "announcement_read_receipts",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "uq_announcement_read_receipts_ann_emp",
                table: "announcement_read_receipts",
                columns: new[] { "announcement_id", "employee_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_company_announcements_published_by_employee_id",
                table: "company_announcements",
                column: "published_by_employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_company_announcements_tenant_company_pub",
                table: "company_announcements",
                columns: new[] { "tenant_id", "company_id", "published_at" });

            migrationBuilder.CreateIndex(
                name: "uq_company_announcements_company_code",
                table: "company_announcements",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_data_retention_policies_company_code",
                table: "data_retention_policies",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_disciplinary_cases_employee_id",
                table: "disciplinary_cases",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_disciplinary_cases_tenant_company_status",
                table: "disciplinary_cases",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_disciplinary_cases_company_number",
                table: "disciplinary_cases",
                columns: new[] { "company_id", "case_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_generated_hr_letters_employee_id",
                table: "generated_hr_letters",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "uq_generated_hr_letters_company_number",
                table: "generated_hr_letters",
                columns: new[] { "company_id", "letter_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_grievance_reports_tenant_company_status",
                table: "grievance_reports",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_grievance_reports_company_ticket",
                table: "grievance_reports",
                columns: new[] { "company_id", "ticket_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_hr_sla_policies_company_code",
                table: "hr_sla_policies",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hr_ticket_comments_author_employee_id",
                table: "hr_ticket_comments",
                column: "author_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_hr_ticket_comments_company_id",
                table: "hr_ticket_comments",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_hr_ticket_comments_ticket_id",
                table: "hr_ticket_comments",
                column: "ticket_id");

            migrationBuilder.CreateIndex(
                name: "ix_hr_ticket_comments_ticket_posted",
                table: "hr_ticket_comments",
                columns: new[] { "tenant_id", "company_id", "ticket_id", "posted_at" });

            migrationBuilder.CreateIndex(
                name: "IX_hr_tickets_requester_employee_id",
                table: "hr_tickets",
                column: "requester_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_hr_tickets_sla_policy_id",
                table: "hr_tickets",
                column: "sla_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_hr_tickets_tenant_company_status",
                table: "hr_tickets",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_hr_tickets_company_number",
                table: "hr_tickets",
                columns: new[] { "company_id", "ticket_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_knowledge_articles_tenant_company_cat",
                table: "knowledge_articles",
                columns: new[] { "tenant_id", "company_id", "category" });

            migrationBuilder.CreateIndex(
                name: "uq_knowledge_articles_company_code",
                table: "knowledge_articles",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_cases_employee_id",
                table: "offboarding_cases",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_offboarding_cases_tenant_company_status",
                table: "offboarding_cases",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_offboarding_cases_company_number",
                table: "offboarding_cases",
                columns: new[] { "company_id", "case_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_offboarding_clearance_items_case",
                table: "offboarding_clearance_items",
                columns: new[] { "tenant_id", "company_id", "offboarding_case_id" });

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_clearance_items_company_id",
                table: "offboarding_clearance_items",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_offboarding_clearance_items_offboarding_case_id",
                table: "offboarding_clearance_items",
                column: "offboarding_case_id");

            migrationBuilder.CreateIndex(
                name: "ix_ohs_incidents_tenant_company_status",
                table: "ohs_incidents",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_ohs_incidents_company_number",
                table: "ohs_incidents",
                columns: new[] { "company_id", "incident_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pdpa_consent_records_company_id",
                table: "pdpa_consent_records",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_pdpa_consent_records_consent_version_id",
                table: "pdpa_consent_records",
                column: "consent_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_pdpa_consent_records_tenant_company_email",
                table: "pdpa_consent_records",
                columns: new[] { "tenant_id", "company_id", "subject_email" });

            migrationBuilder.CreateIndex(
                name: "uq_pdpa_consent_versions_company_code",
                table: "pdpa_consent_versions",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pulse_survey_responses_company_id",
                table: "pulse_survey_responses",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_pulse_survey_responses_pulse_survey_id",
                table: "pulse_survey_responses",
                column: "pulse_survey_id");

            migrationBuilder.CreateIndex(
                name: "ix_pulse_survey_responses_survey",
                table: "pulse_survey_responses",
                columns: new[] { "tenant_id", "company_id", "pulse_survey_id" });

            migrationBuilder.CreateIndex(
                name: "uq_pulse_surveys_company_code",
                table: "pulse_surveys",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_retirement_policies_company_code",
                table: "retirement_policies",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_retirement_schedules_company_id",
                table: "retirement_schedules",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_retirement_schedules_employee_id",
                table: "retirement_schedules",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_retirement_schedules_retirement_policy_id",
                table: "retirement_schedules",
                column: "retirement_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_retirement_schedules_tenant_company_date",
                table: "retirement_schedules",
                columns: new[] { "tenant_id", "company_id", "scheduled_retirement_date" });

            migrationBuilder.CreateIndex(
                name: "ix_severance_rule_configs_lookup",
                table: "severance_rule_configs",
                columns: new[] { "tenant_id", "company_id", "country_code", "min_tenure_days" });

            migrationBuilder.CreateIndex(
                name: "uq_severance_rule_configs_company_code",
                table: "severance_rule_configs",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_warning_letters_disciplinary_case_id",
                table: "warning_letters",
                column: "disciplinary_case_id");

            migrationBuilder.CreateIndex(
                name: "IX_warning_letters_employee_id",
                table: "warning_letters",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_warning_letters_tenant_company_emp_exp",
                table: "warning_letters",
                columns: new[] { "tenant_id", "company_id", "employee_id", "expires_on_date" });

            migrationBuilder.CreateIndex(
                name: "uq_warning_letters_company_number",
                table: "warning_letters",
                columns: new[] { "company_id", "letter_number" },
                unique: true);

            migrationBuilder.Sql(RlsMigrationSql.GetEnablePhase2BRlsSql());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(RlsMigrationSql.GetDisablePhase2BRlsSql());

            migrationBuilder.DropTable(
                name: "announcement_read_receipts");

            migrationBuilder.DropTable(
                name: "data_retention_policies");

            migrationBuilder.DropTable(
                name: "generated_hr_letters");

            migrationBuilder.DropTable(
                name: "grievance_reports");

            migrationBuilder.DropTable(
                name: "hr_ticket_comments");

            migrationBuilder.DropTable(
                name: "knowledge_articles");

            migrationBuilder.DropTable(
                name: "offboarding_clearance_items");

            migrationBuilder.DropTable(
                name: "ohs_incidents");

            migrationBuilder.DropTable(
                name: "pdpa_consent_records");

            migrationBuilder.DropTable(
                name: "pulse_survey_responses");

            migrationBuilder.DropTable(
                name: "retirement_schedules");

            migrationBuilder.DropTable(
                name: "severance_rule_configs");

            migrationBuilder.DropTable(
                name: "warning_letters");

            migrationBuilder.DropTable(
                name: "company_announcements");

            migrationBuilder.DropTable(
                name: "hr_tickets");

            migrationBuilder.DropTable(
                name: "offboarding_cases");

            migrationBuilder.DropTable(
                name: "pdpa_consent_versions");

            migrationBuilder.DropTable(
                name: "pulse_surveys");

            migrationBuilder.DropTable(
                name: "retirement_policies");

            migrationBuilder.DropTable(
                name: "disciplinary_cases");

            migrationBuilder.DropTable(
                name: "hr_sla_policies");
        }
    }
}
