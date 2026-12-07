using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrmSaas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase2AExtendedHrmModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cash_advances",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    advance_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: false),
                    requested_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    needed_by_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approved_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    disbursed_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    rejection_reason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_cash_advances", x => x.id);
                    table.CheckConstraint("ck_cash_advances_status", "status IN ('PENDING', 'APPROVED', 'DISBURSED', 'SETTLED', 'REJECTED')");
                    table.ForeignKey(
                        name: "fk_cash_advances_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cash_advances_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "employee_loans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    principal_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    interest_rate_percent = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    installment_months = table.Column<int>(type: "integer", nullable: false),
                    monthly_deduction_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    remaining_balance = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    start_period_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approved_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    rejection_reason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_employee_loans", x => x.id);
                    table.CheckConstraint("ck_employee_loans_status", "status IN ('PENDING', 'ACTIVE', 'COMPLETED', 'REJECTED')");
                    table.CheckConstraint("ck_employee_loans_type", "loan_type IN ('WELFARE_LOAN', 'EWA_ADVANCE', 'EMERGENCY')");
                    table.ForeignKey(
                        name: "fk_employee_loans_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_employee_loans_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "feedback_360_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cycle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reviewer_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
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
                    table.PrimaryKey("pk_feedback_360_requests", x => x.id);
                    table.CheckConstraint("ck_feedback_360_requests_relationship", "relationship IN ('MANAGER', 'PEER', 'DIRECT_REPORT', 'SELF')");
                    table.CheckConstraint("ck_feedback_360_requests_status", "status IN ('PENDING', 'SUBMITTED', 'EXPIRED')");
                    table.ForeignKey(
                        name: "fk_feedback_360_requests_cycles",
                        column: x => x.cycle_id,
                        principalTable: "performance_cycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_feedback_360_requests_reviewers",
                        column: x => x.reviewer_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_feedback_360_requests_subjects",
                        column: x => x.subject_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "group_insurance_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    policy_number = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    provider_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    plan_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    coverage_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    coverage_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    employer_premium_monthly = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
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
                    table.PrimaryKey("pk_group_insurance_policies", x => x.id);
                    table.ForeignKey(
                        name: "fk_group_insurance_policies_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "headcount_requisitions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    requisition_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requested_by_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    headcount_count = table.Column<int>(type: "integer", nullable: false),
                    employment_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    justification = table.Column<string>(type: "text", nullable: false),
                    target_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approved_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    rejection_reason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_headcount_requisitions", x => x.id);
                    table.CheckConstraint("ck_headcount_requisitions_status", "status IN ('DRAFT', 'PENDING_APPROVAL', 'APPROVED', 'REJECTED', 'FILLED')");
                    table.ForeignKey(
                        name: "fk_headcount_requisitions_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_headcount_requisitions_departments",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_headcount_requisitions_positions",
                        column: x => x.position_id,
                        principalTable: "positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_headcount_requisitions_requested_by",
                        column: x => x.requested_by_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "interview_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_application_id = table.Column<Guid>(type: "uuid", nullable: false),
                    round_number = table.Column<int>(type: "integer", nullable: false),
                    interview_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    scheduled_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    duration_minutes = table.Column<int>(type: "integer", nullable: false),
                    location_or_link = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    interviewer_employee_ids_json = table.Column<string>(type: "jsonb", nullable: false),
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
                    table.PrimaryKey("pk_interview_schedules", x => x.id);
                    table.CheckConstraint("ck_interview_schedules_status", "status IN ('SCHEDULED', 'COMPLETED', 'CANCELLED', 'NO_SHOW')");
                    table.CheckConstraint("ck_interview_schedules_type", "interview_type IN ('PHONE_SCREEN', 'TECHNICAL', 'CULTURAL', 'FINAL')");
                    table.ForeignKey(
                        name: "fk_interview_schedules_applications",
                        column: x => x.job_application_id,
                        principalTable: "job_applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "job_offers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_application_id = table.Column<Guid>(type: "uuid", nullable: false),
                    offer_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    position_id = table.Column<Guid>(type: "uuid", nullable: false),
                    offered_base_salary = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    proposed_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expires_at_date = table.Column<DateOnly>(type: "date", nullable: false),
                    preboarding_token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    sent_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    responded_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    candidate_notes = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_job_offers", x => x.id);
                    table.CheckConstraint("ck_job_offers_status", "status IN ('DRAFT', 'SENT', 'ACCEPTED', 'DECLINED', 'EXPIRED')");
                    table.ForeignKey(
                        name: "fk_job_offers_applications",
                        column: x => x.job_application_id,
                        principalTable: "job_applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_job_offers_positions",
                        column: x => x.position_id,
                        principalTable: "positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "merit_bonus_matrices",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cycle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rating_grade = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    min_score = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    max_score = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    merit_increase_percent = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    bonus_multiplier_percent = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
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
                    table.PrimaryKey("pk_merit_bonus_matrices", x => x.id);
                    table.ForeignKey(
                        name: "fk_merit_bonus_matrices_cycles",
                        column: x => x.cycle_id,
                        principalTable: "performance_cycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "mileage_per_diem_rates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    rate_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    rate_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("pk_mileage_per_diem_rates", x => x.id);
                    table.CheckConstraint("ck_mileage_per_diem_rates_type", "rate_type IN ('MILEAGE_PER_KM', 'PER_DIEM_DOMESTIC', 'PER_DIEM_INTERNATIONAL')");
                    table.ForeignKey(
                        name: "fk_mileage_per_diem_rates_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "performance_improvement_plans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    manager_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cycle_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    focus_areas = table.Column<string>(type: "text", nullable: false),
                    success_criteria = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    outcome_notes = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_performance_improvement_plans", x => x.id);
                    table.CheckConstraint("ck_performance_improvement_plans_status", "status IN ('ACTIVE', 'EXTENDED', 'COMPLETED_SUCCESS', 'COMPLETED_FAILED')");
                    table.ForeignKey(
                        name: "fk_pip_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pip_cycles",
                        column: x => x.cycle_id,
                        principalTable: "performance_cycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pip_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pip_managers",
                        column: x => x.manager_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "salary_structures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_grade_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    min_salary = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    mid_salary = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    max_salary = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("pk_salary_structures", x => x.id);
                    table.ForeignKey(
                        name: "fk_salary_structures_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_salary_structures_job_grades",
                        column: x => x.job_grade_id,
                        principalTable: "job_grades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "welfare_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    annual_limit_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    job_grade_id = table.Column<Guid>(type: "uuid", nullable: true),
                    min_tenure_months = table.Column<int>(type: "integer", nullable: false),
                    requires_receipt = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_welfare_policies", x => x.id);
                    table.CheckConstraint("ck_welfare_policies_category", "category IN ('MEDICAL_OPD', 'MEDICAL_IPD', 'DENTAL', 'OPTICAL', 'MATERNITY', 'OTHER')");
                    table.ForeignKey(
                        name: "fk_welfare_policies_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_welfare_policies_job_grades",
                        column: x => x.job_grade_id,
                        principalTable: "job_grades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cash_advance_settlements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cash_advance_id = table.Column<Guid>(type: "uuid", nullable: false),
                    total_spent_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    refunded_to_company_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    reimbursed_to_employee_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    settled_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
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
                    table.PrimaryKey("pk_cash_advance_settlements", x => x.id);
                    table.ForeignKey(
                        name: "fk_cash_advance_settlements_advances",
                        column: x => x.cash_advance_id,
                        principalTable: "cash_advances",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "feedback_360_responses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    strengths = table.Column<string>(type: "text", nullable: false),
                    areas_for_improvement = table.Column<string>(type: "text", nullable: false),
                    collaboration_rating = table.Column<int>(type: "integer", nullable: false),
                    execution_rating = table.Column<int>(type: "integer", nullable: false),
                    leadership_rating = table.Column<int>(type: "integer", nullable: false),
                    submitted_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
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
                    table.PrimaryKey("pk_feedback_360_responses", x => x.id);
                    table.ForeignKey(
                        name: "fk_feedback_360_responses_requests",
                        column: x => x.request_id,
                        principalTable: "feedback_360_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "group_insurance_members",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    member_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    member_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    national_id_last4 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    enrolled_date = table.Column<DateOnly>(type: "date", nullable: false),
                    terminated_date = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("pk_group_insurance_members", x => x.id);
                    table.CheckConstraint("ck_group_insurance_members_status", "status IN ('ACTIVE', 'TERMINATED')");
                    table.CheckConstraint("ck_group_insurance_members_type", "member_type IN ('EMPLOYEE', 'SPOUSE', 'CHILD')");
                    table.ForeignKey(
                        name: "fk_group_insurance_members_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_group_insurance_members_policies",
                        column: x => x.policy_id,
                        principalTable: "group_insurance_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "interview_scorecards",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    interview_schedule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    interviewer_employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    technical_score = table.Column<int>(type: "integer", nullable: false),
                    communication_score = table.Column<int>(type: "integer", nullable: false),
                    culture_fit_score = table.Column<int>(type: "integer", nullable: false),
                    overall_recommendation = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    comments = table.Column<string>(type: "text", nullable: false),
                    submitted_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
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
                    table.PrimaryKey("pk_interview_scorecards", x => x.id);
                    table.CheckConstraint("ck_interview_scorecards_recommendation", "overall_recommendation IN ('STRONG_HIRE', 'HIRE', 'NO_HIRE', 'STRONG_NO_HIRE')");
                    table.ForeignKey(
                        name: "fk_interview_scorecards_interviewers",
                        column: x => x.interviewer_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_interview_scorecards_schedules",
                        column: x => x.interview_schedule_id,
                        principalTable: "interview_schedules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "welfare_claims",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    welfare_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_date = table.Column<DateOnly>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    receipt_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approved_by_employee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    paid_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    rejection_reason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_welfare_claims", x => x.id);
                    table.CheckConstraint("ck_welfare_claims_status", "status IN ('SUBMITTED', 'APPROVED', 'REJECTED', 'PAID')");
                    table.ForeignKey(
                        name: "fk_welfare_claims_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_welfare_claims_employees",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_welfare_claims_policies",
                        column: x => x.welfare_policy_id,
                        principalTable: "welfare_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cash_advances_employee_id",
                table: "cash_advances",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_cash_advances_tenant_company_emp_status",
                table: "cash_advances",
                columns: new[] { "tenant_id", "company_id", "employee_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_cash_advances_company_number",
                table: "cash_advances",
                columns: new[] { "company_id", "advance_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_cash_advance_settlements_advance",
                table: "cash_advance_settlements",
                column: "cash_advance_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employee_loans_company_id",
                table: "employee_loans",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_employee_loans_employee_id",
                table: "employee_loans",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_loans_tenant_company_emp_status",
                table: "employee_loans",
                columns: new[] { "tenant_id", "company_id", "employee_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_feedback_360_requests_cycle_id",
                table: "feedback_360_requests",
                column: "cycle_id");

            migrationBuilder.CreateIndex(
                name: "IX_feedback_360_requests_reviewer_employee_id",
                table: "feedback_360_requests",
                column: "reviewer_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_feedback_360_requests_subject_employee_id",
                table: "feedback_360_requests",
                column: "subject_employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_feedback_360_requests_tenant_company_reviewer",
                table: "feedback_360_requests",
                columns: new[] { "tenant_id", "company_id", "reviewer_employee_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_feedback_360_responses_request",
                table: "feedback_360_responses",
                column: "request_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_group_insurance_members_employee_id",
                table: "group_insurance_members",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_group_insurance_members_policy_id",
                table: "group_insurance_members",
                column: "policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_group_insurance_members_tenant_company_policy",
                table: "group_insurance_members",
                columns: new[] { "tenant_id", "company_id", "policy_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_group_insurance_policies_company_number",
                table: "group_insurance_policies",
                columns: new[] { "company_id", "policy_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_headcount_requisitions_department_id",
                table: "headcount_requisitions",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_headcount_requisitions_position_id",
                table: "headcount_requisitions",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "IX_headcount_requisitions_requested_by_employee_id",
                table: "headcount_requisitions",
                column: "requested_by_employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_headcount_requisitions_tenant_company_status",
                table: "headcount_requisitions",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_headcount_requisitions_company_number",
                table: "headcount_requisitions",
                columns: new[] { "company_id", "requisition_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_interview_schedules_job_application_id",
                table: "interview_schedules",
                column: "job_application_id");

            migrationBuilder.CreateIndex(
                name: "ix_interview_schedules_tenant_company_app",
                table: "interview_schedules",
                columns: new[] { "tenant_id", "company_id", "job_application_id" });

            migrationBuilder.CreateIndex(
                name: "IX_interview_scorecards_interviewer_employee_id",
                table: "interview_scorecards",
                column: "interviewer_employee_id");

            migrationBuilder.CreateIndex(
                name: "uq_interview_scorecards_schedule_interviewer",
                table: "interview_scorecards",
                columns: new[] { "interview_schedule_id", "interviewer_employee_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_job_offers_job_application_id",
                table: "job_offers",
                column: "job_application_id");

            migrationBuilder.CreateIndex(
                name: "IX_job_offers_position_id",
                table: "job_offers",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "ix_job_offers_tenant_company_status",
                table: "job_offers",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_job_offers_company_number",
                table: "job_offers",
                columns: new[] { "company_id", "offer_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_merit_bonus_matrices_cycle_grade",
                table: "merit_bonus_matrices",
                columns: new[] { "cycle_id", "rating_grade" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_mileage_per_diem_rates_tenant_company_type",
                table: "mileage_per_diem_rates",
                columns: new[] { "tenant_id", "company_id", "rate_type", "is_active" });

            migrationBuilder.CreateIndex(
                name: "uq_mileage_per_diem_rates_company_code",
                table: "mileage_per_diem_rates",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_performance_improvement_plans_company_id",
                table: "performance_improvement_plans",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_performance_improvement_plans_cycle_id",
                table: "performance_improvement_plans",
                column: "cycle_id");

            migrationBuilder.CreateIndex(
                name: "IX_performance_improvement_plans_employee_id",
                table: "performance_improvement_plans",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_performance_improvement_plans_manager_employee_id",
                table: "performance_improvement_plans",
                column: "manager_employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_pip_tenant_company_emp_status",
                table: "performance_improvement_plans",
                columns: new[] { "tenant_id", "company_id", "employee_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_salary_structures_job_grade_id",
                table: "salary_structures",
                column: "job_grade_id");

            migrationBuilder.CreateIndex(
                name: "ix_salary_structures_tenant_company_grade",
                table: "salary_structures",
                columns: new[] { "tenant_id", "company_id", "job_grade_id" });

            migrationBuilder.CreateIndex(
                name: "uq_salary_structures_company_code",
                table: "salary_structures",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_welfare_claims_company_id",
                table: "welfare_claims",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_welfare_claims_employee_id",
                table: "welfare_claims",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_welfare_claims_tenant_company_emp_date",
                table: "welfare_claims",
                columns: new[] { "tenant_id", "company_id", "employee_id", "claim_date" });

            migrationBuilder.CreateIndex(
                name: "ix_welfare_claims_tenant_company_status",
                table: "welfare_claims",
                columns: new[] { "tenant_id", "company_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_welfare_claims_welfare_policy_id",
                table: "welfare_claims",
                column: "welfare_policy_id");

            migrationBuilder.CreateIndex(
                name: "IX_welfare_policies_job_grade_id",
                table: "welfare_policies",
                column: "job_grade_id");

            migrationBuilder.CreateIndex(
                name: "ix_welfare_policies_tenant_company_category",
                table: "welfare_policies",
                columns: new[] { "tenant_id", "company_id", "category" });

            migrationBuilder.CreateIndex(
                name: "uq_welfare_policies_company_code",
                table: "welfare_policies",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.Sql(RlsMigrationSql.GetEnablePhase2ARlsSql());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(RlsMigrationSql.GetDisablePhase2ARlsSql());

            migrationBuilder.DropTable(
                name: "cash_advance_settlements");

            migrationBuilder.DropTable(
                name: "employee_loans");

            migrationBuilder.DropTable(
                name: "feedback_360_responses");

            migrationBuilder.DropTable(
                name: "group_insurance_members");

            migrationBuilder.DropTable(
                name: "headcount_requisitions");

            migrationBuilder.DropTable(
                name: "interview_scorecards");

            migrationBuilder.DropTable(
                name: "job_offers");

            migrationBuilder.DropTable(
                name: "merit_bonus_matrices");

            migrationBuilder.DropTable(
                name: "mileage_per_diem_rates");

            migrationBuilder.DropTable(
                name: "performance_improvement_plans");

            migrationBuilder.DropTable(
                name: "salary_structures");

            migrationBuilder.DropTable(
                name: "welfare_claims");

            migrationBuilder.DropTable(
                name: "cash_advances");

            migrationBuilder.DropTable(
                name: "feedback_360_requests");

            migrationBuilder.DropTable(
                name: "group_insurance_policies");

            migrationBuilder.DropTable(
                name: "interview_schedules");

            migrationBuilder.DropTable(
                name: "welfare_policies");
        }
    }
}
