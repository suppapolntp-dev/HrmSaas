using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrmSaas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyCalendar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "company_calendar_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    event_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    event_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_working_day = table.Column<bool>(type: "boolean", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_company_calendar_events", x => x.id);
                    table.CheckConstraint("ck_company_calendar_events_type", "event_type IN ('PUBLIC_HOLIDAY', 'COMPANY_HOLIDAY', 'COMPANY_EVENT', 'PAYROLL_CUTOFF')");
                    table.ForeignKey(
                        name: "fk_company_calendar_events_branches",
                        column: x => x.branch_id,
                        principalTable: "branches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_company_calendar_events_companies",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_company_calendar_events_branch_id",
                table: "company_calendar_events",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_company_calendar_events_tenant_company_date",
                table: "company_calendar_events",
                columns: new[] { "tenant_id", "company_id", "event_date" });

            migrationBuilder.CreateIndex(
                name: "uq_company_calendar_events_company_code",
                table: "company_calendar_events",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.Sql(RlsMigrationSql.GetEnableCalendarRlsSql());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(RlsMigrationSql.GetDisableCalendarRlsSql());

            migrationBuilder.DropTable(
                name: "company_calendar_events");
        }
    }
}
