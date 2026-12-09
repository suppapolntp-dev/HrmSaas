using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Offboarding;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class OffboardingCaseConfiguration : IEntityTypeConfiguration<OffboardingCase>
{
    public void Configure(EntityTypeBuilder<OffboardingCase> builder)
    {
        builder.ToTable("offboarding_cases", table =>
        {
            table.HasCheckConstraint(
                "ck_offboarding_cases_type",
                "offboarding_type IN ('RESIGNATION', 'RETIREMENT', 'TERMINATION', 'CONTRACT_END')");
            table.HasCheckConstraint(
                "ck_offboarding_cases_status",
                "status IN ('INITIATED', 'CLEARANCE_IN_PROGRESS', 'READY_FOR_SETTLEMENT', 'COMPLETED', 'CANCELLED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_offboarding_cases");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CaseNumber).HasColumnName("case_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.OffboardingType).HasColumnName("offboarding_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.NoticeDate).HasColumnName("notice_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.LastWorkingDate).HasColumnName("last_working_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EffectiveDate).HasColumnName("effective_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Reason).HasColumnName("reason").HasColumnType("text").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ExitInterviewNotes).HasColumnName("exit_interview_notes").HasColumnType("text");
        builder.Property(x => x.FinalSettlementAmount).HasColumnName("final_settlement_amount").HasColumnType("numeric(18,4)");
        builder.Property(x => x.AccessRevokedAt).HasColumnName("access_revoked_at").HasColumnType("timestamptz");
        builder.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamptz");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_offboarding_cases_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_offboarding_cases_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.CaseNumber }).IsUnique().HasDatabaseName("uq_offboarding_cases_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_offboarding_cases_tenant_company_status");
    }
}

internal sealed class OffboardingClearanceItemConfiguration : IEntityTypeConfiguration<OffboardingClearanceItem>
{
    public void Configure(EntityTypeBuilder<OffboardingClearanceItem> builder)
    {
        builder.ToTable("offboarding_clearance_items", table =>
        {
            table.HasCheckConstraint(
                "ck_offboarding_clearance_items_dept",
                "department_code IN ('HR', 'IT', 'FINANCE', 'ADMIN', 'MANAGER')");
            table.HasCheckConstraint(
                "ck_offboarding_clearance_items_status",
                "status IN ('PENDING', 'CLEARED', 'WAIVED', 'ISSUE_REPORTED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_offboarding_clearance_items");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.OffboardingCaseId).HasColumnName("offboarding_case_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.DepartmentCode).HasColumnName("department_code").HasMaxLength(40).IsRequired();
        builder.Property(x => x.ItemTitle).HasColumnName("item_title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.AssetAssignmentId).HasColumnName("asset_assignment_id").HasColumnType("uuid");
        builder.Property(x => x.AssignedToEmployeeId).HasColumnName("assigned_to_employee_id").HasColumnType("uuid");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ClearedByEmployeeId).HasColumnName("cleared_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.ClearedAt).HasColumnName("cleared_at").HasColumnType("timestamptz");
        builder.Property(x => x.Remarks).HasColumnName("remarks").HasColumnType("text");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_offboarding_clearance_items_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OffboardingCase>().WithMany().HasForeignKey(x => x.OffboardingCaseId).HasConstraintName("fk_offboarding_clearance_items_cases").OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.OffboardingCaseId }).HasDatabaseName("ix_offboarding_clearance_items_case");
    }
}

internal sealed class RetirementPolicyConfiguration : IEntityTypeConfiguration<RetirementPolicy>
{
    public void Configure(EntityTypeBuilder<RetirementPolicy> builder)
    {
        builder.ToTable("retirement_policies");
        builder.HasKey(x => x.Id).HasName("pk_retirement_policies");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.RetirementAgeYears).HasColumnName("retirement_age_years").IsRequired();
        builder.Property(x => x.NoticeLeadDays).HasColumnName("notice_lead_days").IsRequired();
        builder.Property(x => x.SeveranceEligible).HasColumnName("severance_eligible").IsRequired();
        builder.Property(x => x.PvdSettlementRule).HasColumnName("pvd_settlement_rule").HasMaxLength(100).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_retirement_policies_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_retirement_policies_company_code");
    }
}

internal sealed class RetirementScheduleConfiguration : IEntityTypeConfiguration<RetirementSchedule>
{
    public void Configure(EntityTypeBuilder<RetirementSchedule> builder)
    {
        builder.ToTable("retirement_schedules", table =>
        {
            table.HasCheckConstraint(
                "ck_retirement_schedules_status",
                "status IN ('UPCOMING', 'NOTIFIED', 'IN_TRANSITION', 'RETIRED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_retirement_schedules");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.RetirementPolicyId).HasColumnName("retirement_policy_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ScheduledRetirementDate).HasColumnName("scheduled_retirement_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EstimatedSeveranceAmount).HasColumnName("estimated_severance_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.PvdBalanceSnapshot).HasColumnName("pvd_balance_snapshot").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.SuccessorEmployeeId).HasColumnName("successor_employee_id").HasColumnType("uuid");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.NotifiedAt).HasColumnName("notified_at").HasColumnType("timestamptz");
        builder.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_retirement_schedules_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_retirement_schedules_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RetirementPolicy>().WithMany().HasForeignKey(x => x.RetirementPolicyId).HasConstraintName("fk_retirement_schedules_policies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.ScheduledRetirementDate }).HasDatabaseName("ix_retirement_schedules_tenant_company_date");
    }
}
