using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class JobPostingConfiguration : IEntityTypeConfiguration<JobPosting>
{
    public void Configure(EntityTypeBuilder<JobPosting> builder)
    {
        builder.ToTable("job_postings", table =>
        {
            table.HasCheckConstraint(
                "ck_job_postings_status",
                "status IN ('DRAFT', 'OPEN', 'CLOSED')");
            table.HasCheckConstraint(
                "ck_job_postings_employment_type",
                "employment_type IN ('FULL_TIME', 'PART_TIME', 'CONTRACT', 'INTERN')");
        });

        builder.HasKey(x => x.Id).HasName("pk_job_postings");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.DepartmentId).HasColumnName("department_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.PositionId).HasColumnName("position_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.BranchId).HasColumnName("branch_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmploymentType).HasColumnName("employment_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Headcount).HasColumnName("headcount").IsRequired();
        builder.Property(x => x.MinSalary).HasColumnName("min_salary").HasColumnType("numeric(18,4)");
        builder.Property(x => x.MaxSalary).HasColumnName("max_salary").HasColumnType("numeric(18,4)");
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.PublishedAt).HasColumnName("published_at").HasColumnType("timestamptz");
        builder.Property(x => x.ClosingDate).HasColumnName("closing_date").HasColumnType("date");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_job_postings_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).HasConstraintName("fk_job_postings_departments").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Position>().WithMany().HasForeignKey(x => x.PositionId).HasConstraintName("fk_job_postings_positions").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(x => x.BranchId).HasConstraintName("fk_job_postings_branches").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_job_postings_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_job_postings_tenant_company_status");
    }
}

internal sealed class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.ToTable("job_applications", table =>
        {
            table.HasCheckConstraint(
                "ck_job_applications_stage",
                "stage IN ('APPLIED', 'SCREENING', 'INTERVIEW', 'OFFERED', 'HIRED', 'REJECTED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_job_applications");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.JobPostingId).HasColumnName("job_posting_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.CandidateFullName).HasColumnName("candidate_full_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ResumeUrl).HasColumnName("resume_url").HasMaxLength(500);
        builder.Property(x => x.ExpectedSalary).HasColumnName("expected_salary").HasColumnType("numeric(18,4)");
        builder.Property(x => x.Stage).HasColumnName("stage").HasMaxLength(30).IsRequired();
        builder.Property(x => x.InterviewAt).HasColumnName("interview_at").HasColumnType("timestamptz");
        builder.Property(x => x.InterviewerEmployeeId).HasColumnName("interviewer_employee_id").HasColumnType("uuid");
        builder.Property(x => x.EvaluationScore).HasColumnName("evaluation_score").HasColumnType("numeric(7,4)");
        builder.Property(x => x.EvaluationNotes).HasColumnName("evaluation_notes").HasColumnType("text");
        builder.Property(x => x.AppliedAt).HasColumnName("applied_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.HiredEmployeeId).HasColumnName("hired_employee_id").HasColumnType("uuid");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<JobPosting>().WithMany().HasForeignKey(x => x.JobPostingId).HasConstraintName("fk_job_applications_postings").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.InterviewerEmployeeId).HasConstraintName("fk_job_applications_interviewer").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.HiredEmployeeId).HasConstraintName("fk_job_applications_hired_emp").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.JobPostingId, x.Stage }).HasDatabaseName("ix_job_applications_tenant_company_stage");
    }
}

internal sealed class OnboardingTaskConfiguration : IEntityTypeConfiguration<OnboardingTask>
{
    public void Configure(EntityTypeBuilder<OnboardingTask> builder)
    {
        builder.ToTable("onboarding_tasks", table =>
        {
            table.HasCheckConstraint(
                "ck_onboarding_tasks_category",
                "category IN ('DOCUMENT', 'IT_SETUP', 'ORIENTATION', 'POLICY')");
            table.HasCheckConstraint(
                "ck_onboarding_tasks_status",
                "status IN ('PENDING', 'IN_PROGRESS', 'COMPLETED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_onboarding_tasks");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.AssigneeEmployeeId).HasColumnName("assignee_employee_id").HasColumnType("uuid");
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(30).IsRequired();
        builder.Property(x => x.DueDate).HasColumnName("due_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamptz");
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_onboarding_tasks_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.AssigneeEmployeeId).HasConstraintName("fk_onboarding_tasks_assignee").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EmployeeId, x.Status }).HasDatabaseName("ix_onboarding_tasks_tenant_company_emp");
    }
}
