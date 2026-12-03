using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Learning;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class SkillDefinitionConfiguration : IEntityTypeConfiguration<SkillDefinition>
{
    public void Configure(EntityTypeBuilder<SkillDefinition> builder)
    {
        builder.ToTable("skill_definitions", table =>
        {
            table.HasCheckConstraint(
                "ck_skill_definitions_category",
                "category IN ('TECHNICAL', 'LEADERSHIP', 'COMPLIANCE', 'OPERATION', 'SOFT_SKILL')");
        });

        builder.HasKey(x => x.Id).HasName("pk_skill_definitions");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_skill_definitions_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_skill_definitions_company_code");
    }
}

internal sealed class EmployeeSkillConfiguration : IEntityTypeConfiguration<EmployeeSkill>
{
    public void Configure(EntityTypeBuilder<EmployeeSkill> builder)
    {
        builder.ToTable("employee_skills");
        builder.HasKey(x => x.Id).HasName("pk_employee_skills");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.SkillDefinitionId).HasColumnName("skill_definition_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ProficiencyLevel).HasColumnName("proficiency_level").IsRequired();
        builder.Property(x => x.TargetLevel).HasColumnName("target_level").IsRequired();
        builder.Property(x => x.VerifiedByEmployeeId).HasColumnName("verified_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("timestamptz");
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_employee_skills_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SkillDefinition>().WithMany().HasForeignKey(x => x.SkillDefinitionId).HasConstraintName("fk_employee_skills_definitions").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.VerifiedByEmployeeId).HasConstraintName("fk_employee_skills_verifier").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.EmployeeId, x.SkillDefinitionId }).IsUnique().HasDatabaseName("uq_employee_skills_emp_skill");
    }
}

internal sealed class LearningCourseConfiguration : IEntityTypeConfiguration<LearningCourse>
{
    public void Configure(EntityTypeBuilder<LearningCourse> builder)
    {
        builder.ToTable("learning_courses", table =>
        {
            table.HasCheckConstraint(
                "ck_learning_courses_status",
                "status IN ('DRAFT', 'PUBLISHED', 'ARCHIVED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_learning_courses");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(30).IsRequired();
        builder.Property(x => x.SkillDefinitionId).HasColumnName("skill_definition_id").HasColumnType("uuid");
        builder.Property(x => x.DurationMinutes).HasColumnName("duration_minutes").IsRequired();
        builder.Property(x => x.IsMandatory).HasColumnName("is_mandatory").IsRequired();
        builder.Property(x => x.ContentUrl).HasColumnName("content_url").HasMaxLength(500);
        builder.Property(x => x.PassingScore).HasColumnName("passing_score").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_learning_courses_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SkillDefinition>().WithMany().HasForeignKey(x => x.SkillDefinitionId).HasConstraintName("fk_learning_courses_skills").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_learning_courses_company_code");
    }
}

internal sealed class CourseEnrollmentConfiguration : IEntityTypeConfiguration<CourseEnrollment>
{
    public void Configure(EntityTypeBuilder<CourseEnrollment> builder)
    {
        builder.ToTable("course_enrollments", table =>
        {
            table.HasCheckConstraint(
                "ck_course_enrollments_status",
                "status IN ('ENROLLED', 'IN_PROGRESS', 'COMPLETED', 'DROPPED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_course_enrollments");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CourseId).HasColumnName("course_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ProgressPercent).HasColumnName("progress_percent").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.AssessmentScore).HasColumnName("assessment_score").HasColumnType("numeric(7,4)");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.EnrolledAt).HasColumnName("enrolled_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamptz");

        builder.HasOne<LearningCourse>().WithMany().HasForeignKey(x => x.CourseId).HasConstraintName("fk_course_enrollments_courses").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_course_enrollments_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CourseId, x.EmployeeId }).IsUnique().HasDatabaseName("uq_course_enrollments_course_emp");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EmployeeId, x.Status }).HasDatabaseName("ix_course_enrollments_tenant_company_emp");
    }
}
