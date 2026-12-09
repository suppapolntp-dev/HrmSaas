using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Recruitment;
using HrmSaas.Domain.Workforce;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class HeadcountBudgetConfiguration : IEntityTypeConfiguration<HeadcountBudget>
{
    public void Configure(EntityTypeBuilder<HeadcountBudget> builder)
    {
        builder.ToTable("headcount_budgets", table =>
        {
            table.HasCheckConstraint("ck_headcount_budgets_status", "status IN ('DRAFT', 'APPROVED', 'LOCKED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_headcount_budgets");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.FiscalYear).HasColumnName("fiscal_year").IsRequired();
        builder.Property(x => x.DepartmentId).HasColumnName("department_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.PositionId).HasColumnName("position_id").HasColumnType("uuid");
        builder.Property(x => x.PlannedHeadcount).HasColumnName("planned_headcount").IsRequired();
        builder.Property(x => x.FilledHeadcount).HasColumnName("filled_headcount").IsRequired();
        builder.Property(x => x.AnnualPayrollBudget).HasColumnName("annual_payroll_budget").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_headcount_budgets_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).HasConstraintName("fk_headcount_budgets_departments").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.FiscalYear, x.DepartmentId }).HasDatabaseName("ix_headcount_budgets_year_dept");
    }
}

internal sealed class KeyPositionConfiguration : IEntityTypeConfiguration<KeyPosition>
{
    public void Configure(EntityTypeBuilder<KeyPosition> builder)
    {
        builder.ToTable("key_positions", table =>
        {
            table.HasCheckConstraint("ck_key_positions_criticality", "criticality_level IN ('CRITICAL', 'HIGH', 'MEDIUM')");
            table.HasCheckConstraint("ck_key_positions_risk", "vacancy_risk IN ('LOW', 'MEDIUM', 'HIGH')");
        });

        builder.HasKey(x => x.Id).HasName("pk_key_positions");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.PositionId).HasColumnName("position_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.DepartmentId).HasColumnName("department_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.IncumbentEmployeeId).HasColumnName("incumbent_employee_id").HasColumnType("uuid");
        builder.Property(x => x.CriticalityLevel).HasColumnName("criticality_level").HasMaxLength(20).IsRequired();
        builder.Property(x => x.VacancyRisk).HasColumnName("vacancy_risk").HasMaxLength(20).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_key_positions_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Position>().WithMany().HasForeignKey(x => x.PositionId).HasConstraintName("fk_key_positions_positions").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).HasConstraintName("fk_key_positions_departments").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_key_positions_company_code");
    }
}

internal sealed class SuccessionCandidateConfiguration : IEntityTypeConfiguration<SuccessionCandidate>
{
    public void Configure(EntityTypeBuilder<SuccessionCandidate> builder)
    {
        builder.ToTable("succession_candidates", table =>
        {
            table.HasCheckConstraint("ck_succession_candidates_readiness", "readiness_level IN ('READY_NOW', 'ONE_TO_TWO_YEARS', 'THREE_PLUS_YEARS')");
            table.HasCheckConstraint("ck_succession_candidates_status", "status IN ('NOMINATED', 'DEVELOPING', 'READY', 'PROMOTED', 'REMOVED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_succession_candidates");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.KeyPositionId).HasColumnName("key_position_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.CandidateEmployeeId).HasColumnName("candidate_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ReadinessLevel).HasColumnName("readiness_level").HasMaxLength(30).IsRequired();
        builder.Property(x => x.RankingOrder).HasColumnName("ranking_order").IsRequired();
        builder.Property(x => x.DevelopmentNotes).HasColumnName("development_notes").HasColumnType("text");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_succession_candidates_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<KeyPosition>().WithMany().HasForeignKey(x => x.KeyPositionId).HasConstraintName("fk_succession_candidates_key_positions").OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.CandidateEmployeeId).HasConstraintName("fk_succession_candidates_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.KeyPositionId }).HasDatabaseName("ix_succession_candidates_key_pos");
    }
}

internal sealed class TalentNineBoxAssessmentConfiguration : IEntityTypeConfiguration<TalentNineBoxAssessment>
{
    public void Configure(EntityTypeBuilder<TalentNineBoxAssessment> builder)
    {
        builder.ToTable("talent_nine_box_assessments", table =>
        {
            table.HasCheckConstraint("ck_talent_nine_box_perf_tier", "performance_tier IN ('LOW', 'MODERATE', 'HIGH')");
            table.HasCheckConstraint("ck_talent_nine_box_pot_tier", "potential_tier IN ('LOW', 'MODERATE', 'HIGH')");
        });

        builder.HasKey(x => x.Id).HasName("pk_talent_nine_box_assessments");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CycleCode).HasColumnName("cycle_code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.PerformanceScore).HasColumnName("performance_score").HasColumnType("numeric(5,2)").IsRequired();
        builder.Property(x => x.PotentialScore).HasColumnName("potential_score").HasColumnType("numeric(5,2)").IsRequired();
        builder.Property(x => x.PerformanceTier).HasColumnName("performance_tier").HasMaxLength(20).IsRequired();
        builder.Property(x => x.PotentialTier).HasColumnName("potential_tier").HasMaxLength(20).IsRequired();
        builder.Property(x => x.BoxLabel).HasColumnName("box_label").HasMaxLength(60).IsRequired();
        builder.Property(x => x.AssessedByEmployeeId).HasColumnName("assessed_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.AssessedAt).HasColumnName("assessed_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_talent_nine_box_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_talent_nine_box_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.CycleCode }).HasDatabaseName("ix_talent_nine_box_cycle");
    }
}

internal sealed class InternalJobApplicationConfiguration : IEntityTypeConfiguration<InternalJobApplication>
{
    public void Configure(EntityTypeBuilder<InternalJobApplication> builder)
    {
        builder.ToTable("internal_job_applications", table =>
        {
            table.HasCheckConstraint("ck_internal_job_applications_status", "status IN ('SUBMITTED', 'SHORTLISTED', 'INTERVIEWING', 'SELECTED', 'WITHDRAWN', 'REJECTED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_internal_job_applications");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.JobPostingId).HasColumnName("job_posting_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ApplicantEmployeeId).HasColumnName("applicant_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.CoverNote).HasColumnName("cover_note").HasColumnType("text");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.AppliedAt).HasColumnName("applied_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.ReviewedAt).HasColumnName("reviewed_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_internal_job_applications_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<JobPosting>().WithMany().HasForeignKey(x => x.JobPostingId).HasConstraintName("fk_internal_job_applications_postings").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.ApplicantEmployeeId).HasConstraintName("fk_internal_job_applications_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.JobPostingId }).HasDatabaseName("ix_internal_job_applications_posting");
    }
}
