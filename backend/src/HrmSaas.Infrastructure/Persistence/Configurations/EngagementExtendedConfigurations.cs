using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Engagement;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class CompanyAnnouncementConfiguration : IEntityTypeConfiguration<CompanyAnnouncement>
{
    public void Configure(EntityTypeBuilder<CompanyAnnouncement> builder)
    {
        builder.ToTable("company_announcements", table =>
        {
            table.HasCheckConstraint(
                "ck_company_announcements_category",
                "category IN ('GENERAL', 'POLICY', 'EVENT', 'URGENT', 'HR_UPDATE')");
        });

        builder.HasKey(x => x.Id).HasName("pk_company_announcements");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(40).IsRequired();
        builder.Property(x => x.ContentMarkdown).HasColumnName("content_markdown").HasColumnType("text").IsRequired();
        builder.Property(x => x.IsPinned).HasColumnName("is_pinned").IsRequired();
        builder.Property(x => x.RequiresAcknowledgement).HasColumnName("requires_acknowledgement").IsRequired();
        builder.Property(x => x.TargetBranchId).HasColumnName("target_branch_id").HasColumnType("uuid");
        builder.Property(x => x.PublishedByEmployeeId).HasColumnName("published_by_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.PublishedAt).HasColumnName("published_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.ExpiresAt).HasColumnName("expires_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_company_announcements_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.PublishedByEmployeeId).HasConstraintName("fk_company_announcements_publisher").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_company_announcements_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.PublishedAt }).HasDatabaseName("ix_company_announcements_tenant_company_pub");
    }
}

internal sealed class AnnouncementReadReceiptConfiguration : IEntityTypeConfiguration<AnnouncementReadReceipt>
{
    public void Configure(EntityTypeBuilder<AnnouncementReadReceipt> builder)
    {
        builder.ToTable("announcement_read_receipts");
        builder.HasKey(x => x.Id).HasName("pk_announcement_read_receipts");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.AnnouncementId).HasColumnName("announcement_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ReadAt).HasColumnName("read_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.AcknowledgedAt).HasColumnName("acknowledged_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_announcement_read_receipts_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<CompanyAnnouncement>().WithMany().HasForeignKey(x => x.AnnouncementId).HasConstraintName("fk_announcement_read_receipts_ann").OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_announcement_read_receipts_emp").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.AnnouncementId, x.EmployeeId }).IsUnique().HasDatabaseName("uq_announcement_read_receipts_ann_emp");
    }
}

internal sealed class PulseSurveyConfiguration : IEntityTypeConfiguration<PulseSurvey>
{
    public void Configure(EntityTypeBuilder<PulseSurvey> builder)
    {
        builder.ToTable("pulse_surveys", table =>
        {
            table.HasCheckConstraint(
                "ck_pulse_surveys_type",
                "survey_type IN ('ENPS', 'PULSE', 'ONBOARDING', 'EXIT')");
            table.HasCheckConstraint(
                "ck_pulse_surveys_status",
                "status IN ('DRAFT', 'ACTIVE', 'CLOSED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_pulse_surveys");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.QuestionPrompt).HasColumnName("question_prompt").HasMaxLength(500).IsRequired();
        builder.Property(x => x.SurveyType).HasColumnName("survey_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.IsAnonymous).HasColumnName("is_anonymous").IsRequired();
        builder.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_pulse_surveys_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_pulse_surveys_company_code");
    }
}

internal sealed class PulseSurveyResponseConfiguration : IEntityTypeConfiguration<PulseSurveyResponse>
{
    public void Configure(EntityTypeBuilder<PulseSurveyResponse> builder)
    {
        builder.ToTable("pulse_survey_responses");
        builder.HasKey(x => x.Id).HasName("pk_pulse_survey_responses");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.PulseSurveyId).HasColumnName("pulse_survey_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid");
        builder.Property(x => x.Score).HasColumnName("score").IsRequired();
        builder.Property(x => x.Comment).HasColumnName("comment").HasColumnType("text");
        builder.Property(x => x.SubmittedAt).HasColumnName("submitted_at").HasColumnType("timestamptz").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_pulse_survey_responses_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PulseSurvey>().WithMany().HasForeignKey(x => x.PulseSurveyId).HasConstraintName("fk_pulse_survey_responses_surveys").OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.PulseSurveyId }).HasDatabaseName("ix_pulse_survey_responses_survey");
    }
}
