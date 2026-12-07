using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Performance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class Feedback360RequestConfiguration : IEntityTypeConfiguration<Feedback360Request>
{
    public void Configure(EntityTypeBuilder<Feedback360Request> builder)
    {
        builder.ToTable("feedback_360_requests", table =>
        {
            table.HasCheckConstraint(
                "ck_feedback_360_requests_relationship",
                "relationship IN ('MANAGER', 'PEER', 'DIRECT_REPORT', 'SELF')");
            table.HasCheckConstraint(
                "ck_feedback_360_requests_status",
                "status IN ('PENDING', 'SUBMITTED', 'EXPIRED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_feedback_360_requests");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CycleId).HasColumnName("cycle_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.SubjectEmployeeId).HasColumnName("subject_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ReviewerEmployeeId).HasColumnName("reviewer_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.Relationship).HasColumnName("relationship").HasMaxLength(30).IsRequired();
        builder.Property(x => x.DueDate).HasColumnName("due_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<PerformanceCycle>().WithMany().HasForeignKey(x => x.CycleId).HasConstraintName("fk_feedback_360_requests_cycles").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.SubjectEmployeeId).HasConstraintName("fk_feedback_360_requests_subjects").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.ReviewerEmployeeId).HasConstraintName("fk_feedback_360_requests_reviewers").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.ReviewerEmployeeId, x.Status }).HasDatabaseName("ix_feedback_360_requests_tenant_company_reviewer");
    }
}

internal sealed class Feedback360ResponseConfiguration : IEntityTypeConfiguration<Feedback360Response>
{
    public void Configure(EntityTypeBuilder<Feedback360Response> builder)
    {
        builder.ToTable("feedback_360_responses");
        builder.HasKey(x => x.Id).HasName("pk_feedback_360_responses");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.RequestId).HasColumnName("request_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.Strengths).HasColumnName("strengths").HasColumnType("text").IsRequired();
        builder.Property(x => x.AreasForImprovement).HasColumnName("areas_for_improvement").HasColumnType("text").IsRequired();
        builder.Property(x => x.CollaborationRating).HasColumnName("collaboration_rating").IsRequired();
        builder.Property(x => x.ExecutionRating).HasColumnName("execution_rating").IsRequired();
        builder.Property(x => x.LeadershipRating).HasColumnName("leadership_rating").IsRequired();
        builder.Property(x => x.SubmittedAtUtc).HasColumnName("submitted_at_utc").HasColumnType("timestamptz").IsRequired();

        builder.HasOne<Feedback360Request>().WithMany().HasForeignKey(x => x.RequestId).HasConstraintName("fk_feedback_360_responses_requests").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.RequestId).IsUnique().HasDatabaseName("uq_feedback_360_responses_request");
    }
}

internal sealed class MeritBonusMatrixConfiguration : IEntityTypeConfiguration<MeritBonusMatrix>
{
    public void Configure(EntityTypeBuilder<MeritBonusMatrix> builder)
    {
        builder.ToTable("merit_bonus_matrices");
        builder.HasKey(x => x.Id).HasName("pk_merit_bonus_matrices");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CycleId).HasColumnName("cycle_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.RatingGrade).HasColumnName("rating_grade").HasMaxLength(20).IsRequired();
        builder.Property(x => x.MinScore).HasColumnName("min_score").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.MaxScore).HasColumnName("max_score").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.MeritIncreasePercent).HasColumnName("merit_increase_percent").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.BonusMultiplierPercent).HasColumnName("bonus_multiplier_percent").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<PerformanceCycle>().WithMany().HasForeignKey(x => x.CycleId).HasConstraintName("fk_merit_bonus_matrices_cycles").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CycleId, x.RatingGrade }).IsUnique().HasDatabaseName("uq_merit_bonus_matrices_cycle_grade");
    }
}

internal sealed class PerformanceImprovementPlanConfiguration : IEntityTypeConfiguration<PerformanceImprovementPlan>
{
    public void Configure(EntityTypeBuilder<PerformanceImprovementPlan> builder)
    {
        builder.ToTable("performance_improvement_plans", table =>
        {
            table.HasCheckConstraint(
                "ck_performance_improvement_plans_status",
                "status IN ('ACTIVE', 'EXTENDED', 'COMPLETED_SUCCESS', 'COMPLETED_FAILED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_performance_improvement_plans");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ManagerEmployeeId).HasColumnName("manager_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.CycleId).HasColumnName("cycle_id").HasColumnType("uuid");
        builder.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.FocusAreas).HasColumnName("focus_areas").HasColumnType("text").IsRequired();
        builder.Property(x => x.SuccessCriteria).HasColumnName("success_criteria").HasColumnType("text").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.OutcomeNotes).HasColumnName("outcome_notes").HasColumnType("text");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_pip_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_pip_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.ManagerEmployeeId).HasConstraintName("fk_pip_managers").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PerformanceCycle>().WithMany().HasForeignKey(x => x.CycleId).HasConstraintName("fk_pip_cycles").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EmployeeId, x.Status }).HasDatabaseName("ix_pip_tenant_company_emp_status");
    }
}
