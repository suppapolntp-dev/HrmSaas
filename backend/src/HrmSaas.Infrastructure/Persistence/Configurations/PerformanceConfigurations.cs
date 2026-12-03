using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Performance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class PerformanceCycleConfiguration : IEntityTypeConfiguration<PerformanceCycle>
{
    public void Configure(EntityTypeBuilder<PerformanceCycle> builder)
    {
        builder.ToTable("performance_cycles", table =>
        {
            table.HasCheckConstraint(
                "ck_performance_cycles_status",
                "status IN ('DRAFT', 'OPEN', 'CALIBRATION', 'CLOSED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_performance_cycles");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.PeriodStart).HasColumnName("period_start").HasColumnType("date").IsRequired();
        builder.Property(x => x.PeriodEnd).HasColumnName("period_end").HasColumnType("date").IsRequired();
        builder.Property(x => x.SelfReviewDueDate).HasColumnName("self_review_due_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.ManagerReviewDueDate).HasColumnName("manager_review_due_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_performance_cycles_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_performance_cycles_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_performance_cycles_tenant_company_status");
    }
}

internal sealed class EmployeeGoalConfiguration : IEntityTypeConfiguration<EmployeeGoal>
{
    public void Configure(EntityTypeBuilder<EmployeeGoal> builder)
    {
        builder.ToTable("employee_goals", table =>
        {
            table.HasCheckConstraint(
                "ck_employee_goals_framework",
                "framework_type IN ('KPI', 'OKR')");
            table.HasCheckConstraint(
                "ck_employee_goals_status",
                "status IN ('ON_TRACK', 'AT_RISK', 'COMPLETED', 'CANCELLED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_employee_goals");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CycleId).HasColumnName("cycle_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.FrameworkType).HasColumnName("framework_type").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(250).IsRequired();
        builder.Property(x => x.MetricUnit).HasColumnName("metric_unit").HasMaxLength(40).IsRequired();
        builder.Property(x => x.TargetValue).HasColumnName("target_value").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.CurrentValue).HasColumnName("current_value").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.WeightPercent).HasColumnName("weight_percent").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.DueDate).HasColumnName("due_date").HasColumnType("date").IsRequired();

        builder.Ignore(x => x.AchievementPercent);

        builder.HasOne<PerformanceCycle>().WithMany().HasForeignKey(x => x.CycleId).HasConstraintName("fk_employee_goals_cycles").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_employee_goals_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.CycleId, x.EmployeeId }).HasDatabaseName("ix_employee_goals_tenant_company_cycle_emp");
    }
}

internal sealed class PerformanceReviewConfiguration : IEntityTypeConfiguration<PerformanceReview>
{
    public void Configure(EntityTypeBuilder<PerformanceReview> builder)
    {
        builder.ToTable("performance_reviews", table =>
        {
            table.HasCheckConstraint(
                "ck_performance_reviews_type",
                "review_type IN ('SELF', 'MANAGER', 'PEER_360')");
            table.HasCheckConstraint(
                "ck_performance_reviews_status",
                "status IN ('PENDING', 'SUBMITTED', 'ACKNOWLEDGED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_performance_reviews");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CycleId).HasColumnName("cycle_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ReviewerEmployeeId).HasColumnName("reviewer_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ReviewType).HasColumnName("review_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.OverallScore).HasColumnName("overall_score").HasColumnType("numeric(7,4)");
        builder.Property(x => x.Strengths).HasColumnName("strengths").HasColumnType("text");
        builder.Property(x => x.Improvements).HasColumnName("improvements").HasColumnType("text");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.SubmittedAt).HasColumnName("submitted_at").HasColumnType("timestamptz");
        builder.Property(x => x.AcknowledgedAt).HasColumnName("acknowledged_at").HasColumnType("timestamptz");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<PerformanceCycle>().WithMany().HasForeignKey(x => x.CycleId).HasConstraintName("fk_performance_reviews_cycles").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_performance_reviews_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.ReviewerEmployeeId).HasConstraintName("fk_performance_reviews_reviewers").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.CycleId, x.EmployeeId }).HasDatabaseName("ix_performance_reviews_tenant_company_cycle_emp");
    }
}
