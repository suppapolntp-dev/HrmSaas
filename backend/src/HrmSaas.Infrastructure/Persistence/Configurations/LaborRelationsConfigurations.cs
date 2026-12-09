using HrmSaas.Domain.Employees;
using HrmSaas.Domain.LaborRelations;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class DisciplinaryCaseConfiguration : IEntityTypeConfiguration<DisciplinaryCase>
{
    public void Configure(EntityTypeBuilder<DisciplinaryCase> builder)
    {
        builder.ToTable("disciplinary_cases", table =>
        {
            table.HasCheckConstraint(
                "ck_disciplinary_cases_category",
                "category IN ('ATTENDANCE', 'CONDUCT', 'POLICY_VIOLATION', 'PERFORMANCE', 'SAFETY', 'OTHER')");
            table.HasCheckConstraint(
                "ck_disciplinary_cases_severity",
                "severity IN ('LOW', 'MEDIUM', 'HIGH', 'CRITICAL')");
            table.HasCheckConstraint(
                "ck_disciplinary_cases_status",
                "status IN ('OPEN', 'UNDER_INVESTIGATION', 'ACTION_TAKEN', 'CLOSED', 'DISMISSED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_disciplinary_cases");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CaseNumber).HasColumnName("case_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ReportedByEmployeeId).HasColumnName("reported_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Severity).HasColumnName("severity").HasMaxLength(20).IsRequired();
        builder.Property(x => x.IncidentDate).HasColumnName("incident_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Summary).HasColumnName("summary").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Details).HasColumnName("details").HasColumnType("text").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ResolutionNotes).HasColumnName("resolution_notes").HasColumnType("text");
        builder.Property(x => x.ClosedAt).HasColumnName("closed_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_disciplinary_cases_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_disciplinary_cases_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.CaseNumber }).IsUnique().HasDatabaseName("uq_disciplinary_cases_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_disciplinary_cases_tenant_company_status");
    }
}

internal sealed class WarningLetterConfiguration : IEntityTypeConfiguration<WarningLetter>
{
    public void Configure(EntityTypeBuilder<WarningLetter> builder)
    {
        builder.ToTable("warning_letters", table =>
        {
            table.HasCheckConstraint(
                "ck_warning_letters_level",
                "warning_level IN ('VERBAL_RECORD', 'WRITTEN_FIRST', 'WRITTEN_FINAL', 'SUSPENSION_NOTICE')");
            table.HasCheckConstraint(
                "ck_warning_letters_status",
                "status IN ('ISSUED', 'ACKNOWLEDGED', 'EXPIRED', 'REVOKED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_warning_letters");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.DisciplinaryCaseId).HasColumnName("disciplinary_case_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.IssuedByEmployeeId).HasColumnName("issued_by_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.LetterNumber).HasColumnName("letter_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.WarningLevel).HasColumnName("warning_level").HasMaxLength(30).IsRequired();
        builder.Property(x => x.IssuedDate).HasColumnName("issued_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.ExpiresOnDate).HasColumnName("expires_on_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Content).HasColumnName("content").HasColumnType("text").IsRequired();
        builder.Property(x => x.AcknowledgedByEmployee).HasColumnName("acknowledged_by_employee").IsRequired();
        builder.Property(x => x.AcknowledgedAt).HasColumnName("acknowledged_at").HasColumnType("timestamptz");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_warning_letters_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<DisciplinaryCase>().WithMany().HasForeignKey(x => x.DisciplinaryCaseId).HasConstraintName("fk_warning_letters_cases").OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_warning_letters_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.LetterNumber }).IsUnique().HasDatabaseName("uq_warning_letters_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EmployeeId, x.ExpiresOnDate }).HasDatabaseName("ix_warning_letters_tenant_company_emp_exp");
    }
}

internal sealed class GrievanceReportConfiguration : IEntityTypeConfiguration<GrievanceReport>
{
    public void Configure(EntityTypeBuilder<GrievanceReport> builder)
    {
        builder.ToTable("grievance_reports", table =>
        {
            table.HasCheckConstraint(
                "ck_grievance_reports_category",
                "category IN ('HARASSMENT', 'ETHICS', 'SAFETY', 'COMPENSATION', 'MANAGEMENT', 'OTHER')");
            table.HasCheckConstraint(
                "ck_grievance_reports_status",
                "status IN ('SUBMITTED', 'REVIEWING', 'INVESTIGATING', 'RESOLVED', 'CLOSED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_grievance_reports");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.TicketNumber).HasColumnName("ticket_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ReporterEmployeeId).HasColumnName("reporter_employee_id").HasColumnType("uuid");
        builder.Property(x => x.IsAnonymous).HasColumnName("is_anonymous").IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.AssignedHrEmployeeId).HasColumnName("assigned_hr_employee_id").HasColumnType("uuid");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ResolutionSummary).HasColumnName("resolution_summary").HasColumnType("text");
        builder.Property(x => x.ResolvedAt).HasColumnName("resolved_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_grievance_reports_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.TicketNumber }).IsUnique().HasDatabaseName("uq_grievance_reports_company_ticket");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_grievance_reports_tenant_company_status");
    }
}

internal sealed class SeveranceRuleConfigConfiguration : IEntityTypeConfiguration<SeveranceRuleConfig>
{
    public void Configure(EntityTypeBuilder<SeveranceRuleConfig> builder)
    {
        builder.ToTable("severance_rule_configs");
        builder.HasKey(x => x.Id).HasName("pk_severance_rule_configs");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.CountryCode).HasColumnName("country_code").HasMaxLength(5).IsRequired();
        builder.Property(x => x.MinTenureDays).HasColumnName("min_tenure_days").IsRequired();
        builder.Property(x => x.MaxTenureDays).HasColumnName("max_tenure_days");
        builder.Property(x => x.SeveranceDaysPay).HasColumnName("severance_days_pay").IsRequired();
        builder.Property(x => x.AdvanceNoticeDays).HasColumnName("advance_notice_days").IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(250).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_severance_rule_configs_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_severance_rule_configs_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.CountryCode, x.MinTenureDays }).HasDatabaseName("ix_severance_rule_configs_lookup");
    }
}
