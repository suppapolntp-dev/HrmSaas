using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrmSaas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase3WorkforceAndContingent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "contractor_contracts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    contract_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    contractor_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    contractor_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    tax_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    billing_rate = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    rate_unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    withholding_tax_rate_percent = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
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
                    table.PrimaryKey("pk_contractor_contracts", x => x.id);
                    table.CheckConstraint("ck_contractor_contracts_rate_unit", "rate_unit IN ('HOURLY', 'DAILY', 'MONTHLY', 'FIXED')");
                    table.CheckConstraint("ck_contractor_contracts_status", "status IN ('DRAFT', 'ACTIVE', 'EXPIRED', 'TERMINATED')");
                    table.CheckConstraint("ck_contractor_contracts_type", "contractor_type IN ('FREELANCE', 'OUTSOURCE', 'CONSULTANT')");
                    table.ForeignKey(
                        name: "fk_contractor_contracts_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "foreign_work_permits",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    passport_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nationality = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    visa_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    visa_number = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    visa_expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    work_permit_number = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    work_permit_expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    ninety_day_report_due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    last_ninety_day_reported_at = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("pk_foreign_work_permits", x => x.id);
                    table.CheckConstraint("ck_foreign_work_permits_status", "status IN ('ACTIVE', 'EXPIRING_SOON', 'EXPIRED', 'RENEWING', 'CANCELLED')");
                    table.ForeignKey(
                        name: "fk_foreign_work_permits_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_foreign_work_permits_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "headcount_budgets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year = table.Column<int>(type: "integer", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position_id = table.Column<Guid>(type: "uuid", nullable: true),
                    planned_headcount = table.Column<int>(type: "integer", nullable: false),
                    filled_headcount = table.Column<int>(type: "integer", nullable: false),
                    annual_payroll_budget = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_headcount_budgets", x => x.id);
                    table.CheckConstraint("ck_headcount_budgets_status", "status IN ('DRAFT', 'APPROVED', 'LOCKED')");
                    table.ForeignKey(
                        name: "fk_headcount_budgets_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_headcount_budgets_departments",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "internal_job_applications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_posting_id = table.Column<Guid>(type: "uuid", nullable: false),
                    applicant_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cover_note = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    applied_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    reviewed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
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
                    table.PrimaryKey("pk_internal_job_applications", x => x.id);
                    table.CheckConstraint("ck_internal_job_applications_status", "status IN ('SUBMITTED', 'SHORTLISTED', 'INTERVIEWING', 'SELECTED', 'WITHDRAWN', 'REJECTED')");
                    table.ForeignKey(
                        name: "fk_internal_job_applications_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_internal_job_applications_employees",
                        column: x => x.applicant_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_internal_job_applications_postings",
                        column: x => x.job_posting_id,
                        principalTable: "job_postings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "key_positions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    position_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    incumbent_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    criticality_level = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    vacancy_risk = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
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
                    table.PrimaryKey("pk_key_positions", x => x.id);
                    table.CheckConstraint("ck_key_positions_criticality", "criticality_level IN ('CRITICAL', 'HIGH', 'MEDIUM')");
                    table.CheckConstraint("ck_key_positions_risk", "vacancy_risk IN ('LOW', 'MEDIUM', 'HIGH')");
                    table.ForeignKey(
                        name: "fk_key_positions_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_key_positions_departments",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_key_positions_positions",
                        column: x => x.position_id,
                        principalTable: "positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "talent_nine_box_assessments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cycle_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performance_score = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    potential_score = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    performance_tier = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    potential_tier = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    box_label = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    assessed_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assessed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_talent_nine_box_assessments", x => x.id);
                    table.CheckConstraint("ck_talent_nine_box_perf_tier", "performance_tier IN ('LOW', 'MODERATE', 'HIGH')");
                    table.CheckConstraint("ck_talent_nine_box_pot_tier", "potential_tier IN ('LOW', 'MODERATE', 'HIGH')");
                    table.ForeignKey(
                        name: "fk_talent_nine_box_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_talent_nine_box_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "training_budgets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year = table.Column<int>(type: "integer", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    allocated_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    committed_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    spent_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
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
                    table.PrimaryKey("pk_training_budgets", x => x.id);
                    table.ForeignKey(
                        name: "fk_training_budgets_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "training_compliance_reports",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reporting_year = table.Column<int>(type: "integer", nullable: false),
                    total_employees_count = table.Column<int>(type: "integer", nullable: false),
                    trained_employees_count = table.Column<int>(type: "integer", nullable: false),
                    total_training_hours = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    total_training_spend = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    compliance_rate_percent = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    submission_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_training_compliance_reports", x => x.id);
                    table.CheckConstraint("ck_training_compliance_reports_status", "submission_status IN ('DRAFT', 'SUBMITTED', 'APPROVED')");
                    table.ForeignKey(
                        name: "fk_training_compliance_reports_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "project_timesheets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    contractor_contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    project_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    project_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    work_date = table.Column<DateOnly>(type: "date", nullable: false),
                    hours_worked = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    billable_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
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
                    table.PrimaryKey("pk_project_timesheets", x => x.id);
                    table.CheckConstraint("ck_project_timesheets_status", "status IN ('SUBMITTED', 'APPROVED', 'INVOICED', 'REJECTED')");
                    table.ForeignKey(
                        name: "fk_project_timesheets_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_project_timesheets_contracts",
                        column: x => x.contractor_contract_id,
                        principalTable: "contractor_contracts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "withholding_tax_certificates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    certificate_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    contractor_contract_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tax_form_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tax_year = table.Column<int>(type: "integer", nullable: false),
                    payment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    gross_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    tax_withheld_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    net_paid_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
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
                    table.PrimaryKey("pk_withholding_tax_certificates", x => x.id);
                    table.CheckConstraint("ck_withholding_tax_certificates_form", "tax_form_type IN ('PND3', 'PND53', 'FIFTY_TAWI')");
                    table.CheckConstraint("ck_withholding_tax_certificates_status", "status IN ('DRAFT', 'ISSUED', 'CANCELLED')");
                    table.ForeignKey(
                        name: "fk_withholding_tax_certs_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_withholding_tax_certs_contracts",
                        column: x => x.contractor_contract_id,
                        principalTable: "contractor_contracts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "succession_candidates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key_position_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidate_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    readiness_level = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ranking_order = table.Column<int>(type: "integer", nullable: false),
                    development_notes = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_succession_candidates", x => x.id);
                    table.CheckConstraint("ck_succession_candidates_readiness", "readiness_level IN ('READY_NOW', 'ONE_TO_TWO_YEARS', 'THREE_PLUS_YEARS')");
                    table.CheckConstraint("ck_succession_candidates_status", "status IN ('NOMINATED', 'DEVELOPING', 'READY', 'PROMOTED', 'REMOVED')");
                    table.ForeignKey(
                        name: "fk_succession_candidates_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_succession_candidates_employees",
                        column: x => x.candidate_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_succession_candidates_key_positions",
                        column: x => x.key_position_id,
                        principalTable: "key_positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "uq_contractor_contracts_company_number",
                table: "contractor_contracts",
                columns: new[] { "company_id", "contract_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_foreign_work_permits_company_id",
                table: "foreign_work_permits",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_foreign_work_permits_employee_id",
                table: "foreign_work_permits",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_foreign_work_permits_expiry",
                table: "foreign_work_permits",
                columns: new[] { "tenant_id", "company_id", "work_permit_expiry_date" });

            migrationBuilder.CreateIndex(
                name: "IX_headcount_budgets_company_id",
                table: "headcount_budgets",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_headcount_budgets_department_id",
                table: "headcount_budgets",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_headcount_budgets_year_dept",
                table: "headcount_budgets",
                columns: new[] { "tenant_id", "company_id", "fiscal_year", "department_id" });

            migrationBuilder.CreateIndex(
                name: "IX_internal_job_applications_applicant_employee_id",
                table: "internal_job_applications",
                column: "applicant_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_internal_job_applications_company_id",
                table: "internal_job_applications",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_internal_job_applications_job_posting_id",
                table: "internal_job_applications",
                column: "job_posting_id");

            migrationBuilder.CreateIndex(
                name: "ix_internal_job_applications_posting",
                table: "internal_job_applications",
                columns: new[] { "tenant_id", "company_id", "job_posting_id" });

            migrationBuilder.CreateIndex(
                name: "IX_key_positions_department_id",
                table: "key_positions",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_key_positions_position_id",
                table: "key_positions",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "uq_key_positions_company_code",
                table: "key_positions",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_project_timesheets_company_id",
                table: "project_timesheets",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_timesheets_contractor_contract_id",
                table: "project_timesheets",
                column: "contractor_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_project_timesheets_date",
                table: "project_timesheets",
                columns: new[] { "tenant_id", "company_id", "work_date" });

            migrationBuilder.CreateIndex(
                name: "IX_succession_candidates_candidate_employee_id",
                table: "succession_candidates",
                column: "candidate_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_succession_candidates_company_id",
                table: "succession_candidates",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_succession_candidates_key_pos",
                table: "succession_candidates",
                columns: new[] { "tenant_id", "company_id", "key_position_id" });

            migrationBuilder.CreateIndex(
                name: "IX_succession_candidates_key_position_id",
                table: "succession_candidates",
                column: "key_position_id");

            migrationBuilder.CreateIndex(
                name: "IX_talent_nine_box_assessments_company_id",
                table: "talent_nine_box_assessments",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_talent_nine_box_assessments_employee_id",
                table: "talent_nine_box_assessments",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_talent_nine_box_cycle",
                table: "talent_nine_box_assessments",
                columns: new[] { "tenant_id", "company_id", "cycle_code" });

            migrationBuilder.CreateIndex(
                name: "uq_training_budgets_company_code",
                table: "training_budgets",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_training_compliance_reports_company_number",
                table: "training_compliance_reports",
                columns: new[] { "company_id", "report_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_withholding_tax_certificates_contractor_contract_id",
                table: "withholding_tax_certificates",
                column: "contractor_contract_id");

            migrationBuilder.CreateIndex(
                name: "uq_withholding_tax_certs_company_number",
                table: "withholding_tax_certificates",
                columns: new[] { "company_id", "certificate_number" },
                unique: true);

            migrationBuilder.Sql(RlsMigrationSql.GetEnablePhase3RlsSql());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(RlsMigrationSql.GetDisablePhase3RlsSql());

            migrationBuilder.DropTable(
                name: "foreign_work_permits");

            migrationBuilder.DropTable(
                name: "headcount_budgets");

            migrationBuilder.DropTable(
                name: "internal_job_applications");

            migrationBuilder.DropTable(
                name: "project_timesheets");

            migrationBuilder.DropTable(
                name: "succession_candidates");

            migrationBuilder.DropTable(
                name: "talent_nine_box_assessments");

            migrationBuilder.DropTable(
                name: "training_budgets");

            migrationBuilder.DropTable(
                name: "training_compliance_reports");

            migrationBuilder.DropTable(
                name: "withholding_tax_certificates");

            migrationBuilder.DropTable(
                name: "key_positions");

            migrationBuilder.DropTable(
                name: "contractor_contracts");
        }
    }
}
