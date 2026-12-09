using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrmSaas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase4EnterpriseAndPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "accounting_export_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    payroll_period_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_system = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    period_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    total_debit = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    total_credit = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    entry_count = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    exported_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    exported_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("pk_accounting_export_logs", x => x.id);
                    table.CheckConstraint("ck_accounting_export_logs_status", "status IN ('GENERATED', 'EXPORTED', 'FAILED')");
                    table.CheckConstraint("ck_accounting_export_logs_system", "target_system IN ('SAP', 'XERO', 'FLOWACCOUNT')");
                    table.ForeignKey(
                        name: "fk_accounting_export_logs_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "accounting_gl_mappings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_system = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    payroll_component_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    gl_account_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    gl_account_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    entry_side = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    cost_center_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("pk_accounting_gl_mappings", x => x.id);
                    table.CheckConstraint("ck_accounting_gl_mappings_side", "entry_side IN ('DEBIT', 'CREDIT')");
                    table.CheckConstraint("ck_accounting_gl_mappings_system", "target_system IN ('SAP', 'XERO', 'FLOWACCOUNT')");
                    table.ForeignKey(
                        name: "fk_accounting_gl_mappings_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "biometric_devices",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    device_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    device_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    vendor = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    webhook_secret_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    last_sync_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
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
                    table.PrimaryKey("pk_biometric_devices", x => x.id);
                    table.CheckConstraint("ck_biometric_devices_vendor", "vendor IN ('ZKTECO', 'HIP', 'OTHER')");
                    table.ForeignKey(
                        name: "fk_biometric_devices_branches",
                        column: x => x.branch_id,
                        principalTable: "branches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_biometric_devices_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "custom_field_definitions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    entity_name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    field_key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    display_label = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    data_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    validation_schema_json = table.Column<string>(type: "jsonb", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_custom_field_definitions", x => x.id);
                    table.CheckConstraint("ck_custom_field_definitions_data_type", "data_type IN ('TEXT', 'NUMBER', 'DATE', 'BOOLEAN', 'SELECT')");
                    table.CheckConstraint("ck_custom_field_definitions_entity", "entity_name IN ('EMPLOYEE', 'LEAVE', 'EXPENSE')");
                    table.ForeignKey(
                        name: "fk_custom_field_definitions_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "saas_plans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    monthly_price_per_seat = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    base_monthly_fee = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    max_employees = table.Column<int>(type: "integer", nullable: false),
                    included_modules_csv = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_saas_plans", x => x.id);
                    table.CheckConstraint("ck_saas_plans_code", "code IN ('STARTER', 'GROWTH', 'ENTERPRISE')");
                });

            migrationBuilder.CreateTable(
                name: "sso_provider_configs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    display_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    issuer_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    client_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    metadata_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    auto_provision_users = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_sso_provider_configs", x => x.id);
                    table.CheckConstraint("ck_sso_provider_configs_type", "provider_type IN ('OIDC', 'SAML')");
                    table.ForeignKey(
                        name: "fk_sso_provider_configs_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_feature_flags",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    module_key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    updated_reason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_feature_flags", x => x.id);
                    table.ForeignKey(
                        name: "fk_tenant_feature_flags_tenants",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_webhooks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    target_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    event_types_csv = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    secret_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    last_triggered_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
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
                    table.PrimaryKey("pk_tenant_webhooks", x => x.id);
                    table.ForeignKey(
                        name: "fk_tenant_webhooks_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_billing_snapshots",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    saas_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    billing_month = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    active_employee_count = table.Column<int>(type: "integer", nullable: false),
                    price_per_seat = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    base_fee = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    total_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    generated_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_billing_snapshots", x => x.id);
                    table.CheckConstraint("ck_tenant_billing_snapshots_status", "status IN ('DRAFT', 'ISSUED', 'PAID')");
                    table.ForeignKey(
                        name: "fk_tenant_billing_snapshots_plans",
                        column: x => x.saas_plan_id,
                        principalTable: "saas_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tenant_billing_snapshots_tenants",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_subscriptions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    saas_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    billing_cycle = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    next_billing_date = table.Column<DateOnly>(type: "date", nullable: false),
                    active_seat_limit = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_subscriptions", x => x.id);
                    table.CheckConstraint("ck_tenant_subscriptions_cycle", "billing_cycle IN ('MONTHLY', 'ANNUAL')");
                    table.CheckConstraint("ck_tenant_subscriptions_status", "status IN ('TRIAL', 'ACTIVE', 'PAST_DUE', 'SUSPENDED')");
                    table.ForeignKey(
                        name: "fk_tenant_subscriptions_plans",
                        column: x => x.saas_plan_id,
                        principalTable: "saas_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tenant_subscriptions_tenants",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "webhook_delivery_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    webhook_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    http_status_code = table.Column<int>(type: "integer", nullable: false),
                    response_body = table.Column<string>(type: "text", nullable: true),
                    is_success = table.Column<bool>(type: "boolean", nullable: false),
                    attempted_at_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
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
                    table.PrimaryKey("pk_webhook_delivery_logs", x => x.id);
                    table.ForeignKey(
                        name: "fk_webhook_delivery_logs_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_webhook_delivery_logs_webhooks",
                        column: x => x.webhook_id,
                        principalTable: "tenant_webhooks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_accounting_export_logs_company_date",
                table: "accounting_export_logs",
                columns: new[] { "tenant_id", "company_id", "exported_at_utc" });

            migrationBuilder.CreateIndex(
                name: "IX_accounting_export_logs_company_id",
                table: "accounting_export_logs",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "uq_accounting_gl_mappings_company_sys_comp_side",
                table: "accounting_gl_mappings",
                columns: new[] { "company_id", "target_system", "payroll_component_code", "entry_side" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_biometric_devices_branch_id",
                table: "biometric_devices",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "uq_biometric_devices_company_code",
                table: "biometric_devices",
                columns: new[] { "company_id", "device_code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_custom_field_definitions_company_entity_key",
                table: "custom_field_definitions",
                columns: new[] { "company_id", "entity_name", "field_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_saas_plans_code",
                table: "saas_plans",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sso_provider_configs_company_id",
                table: "sso_provider_configs",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_sso_provider_configs_company_type",
                table: "sso_provider_configs",
                columns: new[] { "tenant_id", "company_id", "provider_type" });

            migrationBuilder.CreateIndex(
                name: "IX_tenant_billing_snapshots_saas_plan_id",
                table: "tenant_billing_snapshots",
                column: "saas_plan_id");

            migrationBuilder.CreateIndex(
                name: "uq_tenant_billing_snapshots_tenant_month",
                table: "tenant_billing_snapshots",
                columns: new[] { "tenant_id", "billing_month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_tenant_feature_flags_tenant_module",
                table: "tenant_feature_flags",
                columns: new[] { "tenant_id", "module_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tenant_subscriptions_saas_plan_id",
                table: "tenant_subscriptions",
                column: "saas_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_subscriptions_tenant_status",
                table: "tenant_subscriptions",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_tenant_webhooks_company_active",
                table: "tenant_webhooks",
                columns: new[] { "tenant_id", "company_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_tenant_webhooks_company_id",
                table: "tenant_webhooks",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_webhook_delivery_logs_company_id",
                table: "webhook_delivery_logs",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_webhook_delivery_logs_webhook_date",
                table: "webhook_delivery_logs",
                columns: new[] { "tenant_id", "company_id", "webhook_id", "attempted_at_utc" });

            migrationBuilder.CreateIndex(
                name: "IX_webhook_delivery_logs_webhook_id",
                table: "webhook_delivery_logs",
                column: "webhook_id");

            migrationBuilder.Sql(RlsMigrationSql.GetEnablePhase4RlsSql());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(RlsMigrationSql.GetDisablePhase4RlsSql());

            migrationBuilder.DropTable(
                name: "accounting_export_logs");

            migrationBuilder.DropTable(
                name: "accounting_gl_mappings");

            migrationBuilder.DropTable(
                name: "biometric_devices");

            migrationBuilder.DropTable(
                name: "custom_field_definitions");

            migrationBuilder.DropTable(
                name: "sso_provider_configs");

            migrationBuilder.DropTable(
                name: "tenant_billing_snapshots");

            migrationBuilder.DropTable(
                name: "tenant_feature_flags");

            migrationBuilder.DropTable(
                name: "tenant_subscriptions");

            migrationBuilder.DropTable(
                name: "webhook_delivery_logs");

            migrationBuilder.DropTable(
                name: "saas_plans");

            migrationBuilder.DropTable(
                name: "tenant_webhooks");
        }
    }
}
