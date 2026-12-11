using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrmSaas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeContactAndStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_employees_status",
                table: "employees");

            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "employees",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "phone",
                table: "employees",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_employees_status",
                table: "employees",
                sql: "employment_status IN ('ACTIVE', 'ON_LEAVE', 'PROBATION', 'INTERN', 'FAILED_PROBATION', 'RESIGNED', 'RETIRED', 'SUSPENDED', 'TERMINATED')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_employees_status",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "email",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "phone",
                table: "employees");

            migrationBuilder.AddCheckConstraint(
                name: "ck_employees_status",
                table: "employees",
                sql: "employment_status IN ('PROBATION', 'ACTIVE', 'RESIGNED', 'TERMINATED')");
        }
    }
}
