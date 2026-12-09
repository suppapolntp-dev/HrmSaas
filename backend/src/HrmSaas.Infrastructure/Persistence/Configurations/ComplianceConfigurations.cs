using HrmSaas.Domain.Compliance;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class PdpaConsentVersionConfiguration : IEntityTypeConfiguration<PdpaConsentVersion>
{
    public void Configure(EntityTypeBuilder<PdpaConsentVersion> builder)
    {
        builder.ToTable("pdpa_consent_versions", table =>
        {
            table.HasCheckConstraint(
                "ck_pdpa_consent_versions_purpose",
                "purpose_category IN ('EMPLOYMENT', 'RECRUITMENT', 'PAYROLL_TAX', 'HEALTH_INSURANCE', 'MARKETING')");
        });

        builder.HasKey(x => x.Id).HasName("pk_pdpa_consent_versions");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.VersionNumber).HasColumnName("version_number").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.ContentMarkdown).HasColumnName("content_markdown").HasColumnType("text").IsRequired();
        builder.Property(x => x.PurposeCategory).HasColumnName("purpose_category").HasMaxLength(40).IsRequired();
        builder.Property(x => x.EffectiveFrom).HasColumnName("effective_from").HasColumnType("date").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_pdpa_consent_versions_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_pdpa_consent_versions_company_code");
    }
}

internal sealed class PdpaConsentRecordConfiguration : IEntityTypeConfiguration<PdpaConsentRecord>
{
    public void Configure(EntityTypeBuilder<PdpaConsentRecord> builder)
    {
        builder.ToTable("pdpa_consent_records", table =>
        {
            table.HasCheckConstraint(
                "ck_pdpa_consent_records_status",
                "status IN ('GRANTED', 'WITHDRAWN', 'EXPIRED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_pdpa_consent_records");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.ConsentVersionId).HasColumnName("consent_version_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid");
        builder.Property(x => x.SubjectEmail).HasColumnName("subject_email").HasMaxLength(255).IsRequired();
        builder.Property(x => x.SubjectName).HasColumnName("subject_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ConsentedAt).HasColumnName("consented_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.WithdrawnAt).HasColumnName("withdrawn_at").HasColumnType("timestamptz");
        builder.Property(x => x.IpAddress).HasColumnName("ip_address").HasMaxLength(64);

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_pdpa_consent_records_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PdpaConsentVersion>().WithMany().HasForeignKey(x => x.ConsentVersionId).HasConstraintName("fk_pdpa_consent_records_versions").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.SubjectEmail }).HasDatabaseName("ix_pdpa_consent_records_tenant_company_email");
    }
}

internal sealed class DataRetentionPolicyConfiguration : IEntityTypeConfiguration<DataRetentionPolicy>
{
    public void Configure(EntityTypeBuilder<DataRetentionPolicy> builder)
    {
        builder.ToTable("data_retention_policies", table =>
        {
            table.HasCheckConstraint(
                "ck_data_retention_policies_category",
                "data_category IN ('CANDIDATE_PROFILE', 'EMPLOYEE_RECORD', 'PAYSLIP_TAX', 'ATTENDANCE_LOG', 'CCTV_ACCESS', 'GRIEVANCE_CASE')");
            table.HasCheckConstraint(
                "ck_data_retention_policies_action",
                "action_on_expiry IN ('ANONYMIZE', 'HARD_DELETE', 'ARCHIVE')");
        });

        builder.HasKey(x => x.Id).HasName("pk_data_retention_policies");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.DataCategory).HasColumnName("data_category").HasMaxLength(60).IsRequired();
        builder.Property(x => x.RetentionDays).HasColumnName("retention_days").IsRequired();
        builder.Property(x => x.ActionOnExpiry).HasColumnName("action_on_expiry").HasMaxLength(30).IsRequired();
        builder.Property(x => x.LegalBasis).HasColumnName("legal_basis").HasMaxLength(250).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(x => x.LastExecutedAt).HasColumnName("last_executed_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_data_retention_policies_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_data_retention_policies_company_code");
    }
}

internal sealed class OhsIncidentConfiguration : IEntityTypeConfiguration<OhsIncident>
{
    public void Configure(EntityTypeBuilder<OhsIncident> builder)
    {
        builder.ToTable("ohs_incidents", table =>
        {
            table.HasCheckConstraint(
                "ck_ohs_incidents_severity",
                "severity IN ('NEAR_MISS', 'MINOR', 'MEDICAL_TREATMENT', 'LOST_TIME', 'FATALITY')");
            table.HasCheckConstraint(
                "ck_ohs_incidents_status",
                "status IN ('REPORTED', 'INVESTIGATING', 'ACTION_PLANNED', 'CLOSED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_ohs_incidents");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.IncidentNumber).HasColumnName("incident_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.AffectedEmployeeId).HasColumnName("affected_employee_id").HasColumnType("uuid");
        builder.Property(x => x.BranchId).HasColumnName("branch_id").HasColumnType("uuid");
        builder.Property(x => x.IncidentDateTime).HasColumnName("incident_date_time").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.Location).HasColumnName("location").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Severity).HasColumnName("severity").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.RootCause).HasColumnName("root_cause").HasColumnType("text");
        builder.Property(x => x.CorrectiveAction).HasColumnName("corrective_action").HasColumnType("text");
        builder.Property(x => x.WorkDaysLost).HasColumnName("work_days_lost").IsRequired();
        builder.Property(x => x.CompensationFundClaimed).HasColumnName("compensation_fund_claimed").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_ohs_incidents_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.IncidentNumber }).IsUnique().HasDatabaseName("uq_ohs_incidents_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_ohs_incidents_tenant_company_status");
    }
}
