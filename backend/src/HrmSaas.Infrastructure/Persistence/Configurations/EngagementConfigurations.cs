using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Engagement;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class RecognitionBadgeConfiguration : IEntityTypeConfiguration<RecognitionBadge>
{
    public void Configure(EntityTypeBuilder<RecognitionBadge> builder)
    {
        builder.ToTable("recognition_badges");
        builder.HasKey(x => x.Id).HasName("pk_recognition_badges");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.CoreValue).HasColumnName("core_value").HasMaxLength(120).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.PointsReward).HasColumnName("points_reward").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_recognition_badges_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_recognition_badges_company_code");
    }
}

internal sealed class EmployeeRecognitionConfiguration : IEntityTypeConfiguration<EmployeeRecognition>
{
    public void Configure(EntityTypeBuilder<EmployeeRecognition> builder)
    {
        builder.ToTable("employee_recognitions");
        builder.HasKey(x => x.Id).HasName("pk_employee_recognitions");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.SenderEmployeeId).HasColumnName("sender_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.RecipientEmployeeId).HasColumnName("recipient_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.BadgeId).HasColumnName("badge_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.Message).HasColumnName("message").HasColumnType("text").IsRequired();
        builder.Property(x => x.PointsAwarded).HasColumnName("points_awarded").IsRequired();
        builder.Property(x => x.IsPublic).HasColumnName("is_public").IsRequired();
        builder.Property(x => x.SentAt).HasColumnName("sent_at").HasColumnType("timestamptz").IsRequired();

        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.SenderEmployeeId).HasConstraintName("fk_employee_recognitions_sender").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.RecipientEmployeeId).HasConstraintName("fk_employee_recognitions_recipient").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RecognitionBadge>().WithMany().HasForeignKey(x => x.BadgeId).HasConstraintName("fk_employee_recognitions_badge").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.SentAt }).HasDatabaseName("ix_employee_recognitions_tenant_company_sent");
    }
}
