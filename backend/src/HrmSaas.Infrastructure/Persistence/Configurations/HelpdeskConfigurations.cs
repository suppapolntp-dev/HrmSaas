using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Helpdesk;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class HrSlaPolicyConfiguration : IEntityTypeConfiguration<HrSlaPolicy>
{
    public void Configure(EntityTypeBuilder<HrSlaPolicy> builder)
    {
        builder.ToTable("hr_sla_policies", table =>
        {
            table.HasCheckConstraint(
                "ck_hr_sla_policies_category",
                "category IN ('PAYROLL', 'BENEFITS', 'LEAVE', 'IT_ACCESS', 'DOCUMENT_REQUEST', 'GENERAL')");
            table.HasCheckConstraint(
                "ck_hr_sla_policies_priority",
                "priority IN ('LOW', 'NORMAL', 'HIGH', 'URGENT')");
        });

        builder.HasKey(x => x.Id).HasName("pk_hr_sla_policies");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Priority).HasColumnName("priority").HasMaxLength(20).IsRequired();
        builder.Property(x => x.FirstResponseHours).HasColumnName("first_response_hours").IsRequired();
        builder.Property(x => x.ResolutionHours).HasColumnName("resolution_hours").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_hr_sla_policies_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_hr_sla_policies_company_code");
    }
}

internal sealed class HrTicketConfiguration : IEntityTypeConfiguration<HrTicket>
{
    public void Configure(EntityTypeBuilder<HrTicket> builder)
    {
        builder.ToTable("hr_tickets", table =>
        {
            table.HasCheckConstraint(
                "ck_hr_tickets_category",
                "category IN ('PAYROLL', 'BENEFITS', 'LEAVE', 'IT_ACCESS', 'DOCUMENT_REQUEST', 'GENERAL')");
            table.HasCheckConstraint(
                "ck_hr_tickets_priority",
                "priority IN ('LOW', 'NORMAL', 'HIGH', 'URGENT')");
            table.HasCheckConstraint(
                "ck_hr_tickets_status",
                "status IN ('OPEN', 'IN_PROGRESS', 'WAITING_EMPLOYEE', 'RESOLVED', 'CLOSED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_hr_tickets");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.TicketNumber).HasColumnName("ticket_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.RequesterEmployeeId).HasColumnName("requester_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.AssignedToEmployeeId).HasColumnName("assigned_to_employee_id").HasColumnType("uuid");
        builder.Property(x => x.SlaPolicyId).HasColumnName("sla_policy_id").HasColumnType("uuid");
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Priority).HasColumnName("priority").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.SlaDueAt).HasColumnName("sla_due_at").HasColumnType("timestamptz");
        builder.Property(x => x.FirstRespondedAt).HasColumnName("first_responded_at").HasColumnType("timestamptz");
        builder.Property(x => x.ResolvedAt).HasColumnName("resolved_at").HasColumnType("timestamptz");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_hr_tickets_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.RequesterEmployeeId).HasConstraintName("fk_hr_tickets_requester").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<HrSlaPolicy>().WithMany().HasForeignKey(x => x.SlaPolicyId).HasConstraintName("fk_hr_tickets_sla").OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.CompanyId, x.TicketNumber }).IsUnique().HasDatabaseName("uq_hr_tickets_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_hr_tickets_tenant_company_status");
    }
}

internal sealed class HrTicketCommentConfiguration : IEntityTypeConfiguration<HrTicketComment>
{
    public void Configure(EntityTypeBuilder<HrTicketComment> builder)
    {
        builder.ToTable("hr_ticket_comments");
        builder.HasKey(x => x.Id).HasName("pk_hr_ticket_comments");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.TicketId).HasColumnName("ticket_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.AuthorEmployeeId).HasColumnName("author_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.CommentText).HasColumnName("comment_text").HasColumnType("text").IsRequired();
        builder.Property(x => x.IsInternalNote).HasColumnName("is_internal_note").IsRequired();
        builder.Property(x => x.PostedAt).HasColumnName("posted_at").HasColumnType("timestamptz").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_hr_ticket_comments_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<HrTicket>().WithMany().HasForeignKey(x => x.TicketId).HasConstraintName("fk_hr_ticket_comments_tickets").OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.AuthorEmployeeId).HasConstraintName("fk_hr_ticket_comments_authors").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.TicketId, x.PostedAt }).HasDatabaseName("ix_hr_ticket_comments_ticket_posted");
    }
}

internal sealed class KnowledgeArticleConfiguration : IEntityTypeConfiguration<KnowledgeArticle>
{
    public void Configure(EntityTypeBuilder<KnowledgeArticle> builder)
    {
        builder.ToTable("knowledge_articles");
        builder.HasKey(x => x.Id).HasName("pk_knowledge_articles");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Summary).HasColumnName("summary").HasMaxLength(500).IsRequired();
        builder.Property(x => x.ContentMarkdown).HasColumnName("content_markdown").HasColumnType("text").IsRequired();
        builder.Property(x => x.IsPublished).HasColumnName("is_published").IsRequired();
        builder.Property(x => x.PublishedAt).HasColumnName("published_at").HasColumnType("timestamptz");
        builder.Property(x => x.ViewCount).HasColumnName("view_count").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_knowledge_articles_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_knowledge_articles_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Category }).HasDatabaseName("ix_knowledge_articles_tenant_company_cat");
    }
}

internal sealed class GeneratedHrLetterConfiguration : IEntityTypeConfiguration<GeneratedHrLetter>
{
    public void Configure(EntityTypeBuilder<GeneratedHrLetter> builder)
    {
        builder.ToTable("generated_hr_letters", table =>
        {
            table.HasCheckConstraint(
                "ck_generated_hr_letters_type",
                "letter_type IN ('SALARY_CERTIFICATE', 'EMPLOYMENT_VERIFICATION', 'EXPERIENCE_CERTIFICATE', 'VISA_SUPPORT')");
            table.HasCheckConstraint(
                "ck_generated_hr_letters_status",
                "status IN ('DRAFT', 'ISSUED', 'SIGNED', 'REVOKED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_generated_hr_letters");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.LetterNumber).HasColumnName("letter_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.LetterType).HasColumnName("letter_type").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Purpose).HasColumnName("purpose").HasMaxLength(250).IsRequired();
        builder.Property(x => x.LanguageCode).HasColumnName("language_code").HasMaxLength(5).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.IssuedByEmployeeId).HasColumnName("issued_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.IssuedAt).HasColumnName("issued_at").HasColumnType("timestamptz");
        builder.Property(x => x.SignatureHash).HasColumnName("signature_hash").HasMaxLength(128);

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_generated_hr_letters_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_generated_hr_letters_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.LetterNumber }).IsUnique().HasDatabaseName("uq_generated_hr_letters_company_number");
    }
}
