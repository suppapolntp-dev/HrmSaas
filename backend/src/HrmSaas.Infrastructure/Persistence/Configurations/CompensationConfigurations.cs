using HrmSaas.Domain.Compensation;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class SalaryStructureConfiguration : IEntityTypeConfiguration<SalaryStructure>
{
    public void Configure(EntityTypeBuilder<SalaryStructure> builder)
    {
        builder.ToTable("salary_structures");
        builder.HasKey(x => x.Id).HasName("pk_salary_structures");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.JobGradeId).HasColumnName("job_grade_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.MinSalary).HasColumnName("min_salary").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.MidSalary).HasColumnName("mid_salary").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.MaxSalary).HasColumnName("max_salary").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.EffectiveFrom).HasColumnName("effective_from").HasColumnType("date").IsRequired();
        builder.Property(x => x.EffectiveTo).HasColumnName("effective_to").HasColumnType("date");
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_salary_structures_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<JobGrade>().WithMany().HasForeignKey(x => x.JobGradeId).HasConstraintName("fk_salary_structures_job_grades").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_salary_structures_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.JobGradeId }).HasDatabaseName("ix_salary_structures_tenant_company_grade");
    }
}

internal sealed class WelfarePolicyConfiguration : IEntityTypeConfiguration<WelfarePolicy>
{
    public void Configure(EntityTypeBuilder<WelfarePolicy> builder)
    {
        builder.ToTable("welfare_policies", table =>
        {
            table.HasCheckConstraint(
                "ck_welfare_policies_category",
                "category IN ('MEDICAL_OPD', 'MEDICAL_IPD', 'DENTAL', 'OPTICAL', 'MATERNITY', 'OTHER')");
        });

        builder.HasKey(x => x.Id).HasName("pk_welfare_policies");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(30).IsRequired();
        builder.Property(x => x.AnnualLimitAmount).HasColumnName("annual_limit_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.JobGradeId).HasColumnName("job_grade_id").HasColumnType("uuid");
        builder.Property(x => x.MinTenureMonths).HasColumnName("min_tenure_months").IsRequired();
        builder.Property(x => x.RequiresReceipt).HasColumnName("requires_receipt").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_welfare_policies_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<JobGrade>().WithMany().HasForeignKey(x => x.JobGradeId).HasConstraintName("fk_welfare_policies_job_grades").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_welfare_policies_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Category }).HasDatabaseName("ix_welfare_policies_tenant_company_category");
    }
}

internal sealed class WelfareClaimConfiguration : IEntityTypeConfiguration<WelfareClaim>
{
    public void Configure(EntityTypeBuilder<WelfareClaim> builder)
    {
        builder.ToTable("welfare_claims", table =>
        {
            table.HasCheckConstraint(
                "ck_welfare_claims_status",
                "status IN ('SUBMITTED', 'APPROVED', 'REJECTED', 'PAID')");
        });

        builder.HasKey(x => x.Id).HasName("pk_welfare_claims");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.WelfarePolicyId).HasColumnName("welfare_policy_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ClaimDate).HasColumnName("claim_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Amount).HasColumnName("amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.ReceiptUrl).HasColumnName("receipt_url").HasMaxLength(500);
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ApprovedByEmployeeId).HasColumnName("approved_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.ApprovedAt).HasColumnName("approved_at").HasColumnType("timestamptz");
        builder.Property(x => x.PaidAt).HasColumnName("paid_at").HasColumnType("timestamptz");
        builder.Property(x => x.RejectionReason).HasColumnName("rejection_reason").HasColumnType("text");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_welfare_claims_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_welfare_claims_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WelfarePolicy>().WithMany().HasForeignKey(x => x.WelfarePolicyId).HasConstraintName("fk_welfare_claims_policies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EmployeeId, x.ClaimDate }).HasDatabaseName("ix_welfare_claims_tenant_company_emp_date");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_welfare_claims_tenant_company_status");
    }
}

internal sealed class GroupInsurancePolicyConfiguration : IEntityTypeConfiguration<GroupInsurancePolicy>
{
    public void Configure(EntityTypeBuilder<GroupInsurancePolicy> builder)
    {
        builder.ToTable("group_insurance_policies");
        builder.HasKey(x => x.Id).HasName("pk_group_insurance_policies");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.PolicyNumber).HasColumnName("policy_number").HasMaxLength(80).IsRequired();
        builder.Property(x => x.ProviderName).HasColumnName("provider_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.PlanName).HasColumnName("plan_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.CoverageStartDate).HasColumnName("coverage_start_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.CoverageEndDate).HasColumnName("coverage_end_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EmployerPremiumMonthly).HasColumnName("employer_premium_monthly").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_group_insurance_policies_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.PolicyNumber }).IsUnique().HasDatabaseName("uq_group_insurance_policies_company_number");
    }
}

internal sealed class GroupInsuranceMemberConfiguration : IEntityTypeConfiguration<GroupInsuranceMember>
{
    public void Configure(EntityTypeBuilder<GroupInsuranceMember> builder)
    {
        builder.ToTable("group_insurance_members", table =>
        {
            table.HasCheckConstraint(
                "ck_group_insurance_members_type",
                "member_type IN ('EMPLOYEE', 'SPOUSE', 'CHILD')");
            table.HasCheckConstraint(
                "ck_group_insurance_members_status",
                "status IN ('ACTIVE', 'TERMINATED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_group_insurance_members");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.PolicyId).HasColumnName("policy_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.MemberType).HasColumnName("member_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.MemberName).HasColumnName("member_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.NationalIdLast4).HasColumnName("national_id_last4").HasMaxLength(10);
        builder.Property(x => x.EnrolledDate).HasColumnName("enrolled_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.TerminatedDate).HasColumnName("terminated_date").HasColumnType("date");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<GroupInsurancePolicy>().WithMany().HasForeignKey(x => x.PolicyId).HasConstraintName("fk_group_insurance_members_policies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_group_insurance_members_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.PolicyId, x.Status }).HasDatabaseName("ix_group_insurance_members_tenant_company_policy");
    }
}

internal sealed class EmployeeLoanConfiguration : IEntityTypeConfiguration<EmployeeLoan>
{
    public void Configure(EntityTypeBuilder<EmployeeLoan> builder)
    {
        builder.ToTable("employee_loans", table =>
        {
            table.HasCheckConstraint(
                "ck_employee_loans_type",
                "loan_type IN ('WELFARE_LOAN', 'EWA_ADVANCE', 'EMERGENCY')");
            table.HasCheckConstraint(
                "ck_employee_loans_status",
                "status IN ('PENDING', 'ACTIVE', 'COMPLETED', 'REJECTED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_employee_loans");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.LoanType).HasColumnName("loan_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.PrincipalAmount).HasColumnName("principal_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.InterestRatePercent).HasColumnName("interest_rate_percent").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.InstallmentMonths).HasColumnName("installment_months").IsRequired();
        builder.Property(x => x.MonthlyDeductionAmount).HasColumnName("monthly_deduction_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.RemainingBalance).HasColumnName("remaining_balance").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.StartPeriodCode).HasColumnName("start_period_code").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ApprovedByEmployeeId).HasColumnName("approved_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.ApprovedAt).HasColumnName("approved_at").HasColumnType("timestamptz");
        builder.Property(x => x.RejectionReason).HasColumnName("rejection_reason").HasColumnType("text");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_employee_loans_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_employee_loans_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EmployeeId, x.Status }).HasDatabaseName("ix_employee_loans_tenant_company_emp_status");
    }
}
