using HrmSaas.Domain.Learning;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class TrainingBudgetConfiguration : IEntityTypeConfiguration<TrainingBudget>
{
    public void Configure(EntityTypeBuilder<TrainingBudget> builder)
    {
        builder.ToTable("training_budgets");
        builder.HasKey(x => x.Id).HasName("pk_training_budgets");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.FiscalYear).HasColumnName("fiscal_year").IsRequired();
        builder.Property(x => x.DepartmentId).HasColumnName("department_id").HasColumnType("uuid");
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.AllocatedAmount).HasColumnName("allocated_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.CommittedAmount).HasColumnName("committed_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.SpentAmount).HasColumnName("spent_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_training_budgets_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_training_budgets_company_code");
    }
}

internal sealed class TrainingComplianceReportConfiguration : IEntityTypeConfiguration<TrainingComplianceReport>
{
    public void Configure(EntityTypeBuilder<TrainingComplianceReport> builder)
    {
        builder.ToTable("training_compliance_reports", table =>
        {
            table.HasCheckConstraint("ck_training_compliance_reports_status", "submission_status IN ('DRAFT', 'SUBMITTED', 'APPROVED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_training_compliance_reports");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.ReportNumber).HasColumnName("report_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ReportingYear).HasColumnName("reporting_year").IsRequired();
        builder.Property(x => x.TotalEmployeesCount).HasColumnName("total_employees_count").IsRequired();
        builder.Property(x => x.TrainedEmployeesCount).HasColumnName("trained_employees_count").IsRequired();
        builder.Property(x => x.TotalTrainingHours).HasColumnName("total_training_hours").HasColumnType("numeric(10,2)").IsRequired();
        builder.Property(x => x.TotalTrainingSpend).HasColumnName("total_training_spend").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.ComplianceRatePercent).HasColumnName("compliance_rate_percent").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.SubmissionStatus).HasColumnName("submission_status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.SubmittedAt).HasColumnName("submitted_at").HasColumnType("timestamptz");
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_training_compliance_reports_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.ReportNumber }).IsUnique().HasDatabaseName("uq_training_compliance_reports_company_number");
    }
}
