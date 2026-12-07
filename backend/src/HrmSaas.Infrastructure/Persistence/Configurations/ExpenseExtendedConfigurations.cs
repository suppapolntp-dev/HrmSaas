using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Expenses;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class MileagePerDiemRateConfiguration : IEntityTypeConfiguration<MileagePerDiemRate>
{
    public void Configure(EntityTypeBuilder<MileagePerDiemRate> builder)
    {
        builder.ToTable("mileage_per_diem_rates", table =>
        {
            table.HasCheckConstraint(
                "ck_mileage_per_diem_rates_type",
                "rate_type IN ('MILEAGE_PER_KM', 'PER_DIEM_DOMESTIC', 'PER_DIEM_INTERNATIONAL')");
        });

        builder.HasKey(x => x.Id).HasName("pk_mileage_per_diem_rates");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.RateType).HasColumnName("rate_type").HasMaxLength(40).IsRequired();
        builder.Property(x => x.RateAmount).HasColumnName("rate_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.EffectiveFrom).HasColumnName("effective_from").HasColumnType("date").IsRequired();
        builder.Property(x => x.EffectiveTo).HasColumnName("effective_to").HasColumnType("date");
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_mileage_per_diem_rates_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_mileage_per_diem_rates_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.RateType, x.IsActive }).HasDatabaseName("ix_mileage_per_diem_rates_tenant_company_type");
    }
}

internal sealed class CashAdvanceConfiguration : IEntityTypeConfiguration<CashAdvance>
{
    public void Configure(EntityTypeBuilder<CashAdvance> builder)
    {
        builder.ToTable("cash_advances", table =>
        {
            table.HasCheckConstraint(
                "ck_cash_advances_status",
                "status IN ('PENDING', 'APPROVED', 'DISBURSED', 'SETTLED', 'REJECTED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_cash_advances");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.AdvanceNumber).HasColumnName("advance_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Purpose).HasColumnName("purpose").HasColumnType("text").IsRequired();
        builder.Property(x => x.RequestedAmount).HasColumnName("requested_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.NeededByDate).HasColumnName("needed_by_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ApprovedByEmployeeId).HasColumnName("approved_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.ApprovedAtUtc).HasColumnName("approved_at_utc").HasColumnType("timestamptz");
        builder.Property(x => x.DisbursedAtUtc).HasColumnName("disbursed_at_utc").HasColumnType("timestamptz");
        builder.Property(x => x.RejectionReason).HasColumnName("rejection_reason").HasColumnType("text");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_cash_advances_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_cash_advances_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.AdvanceNumber }).IsUnique().HasDatabaseName("uq_cash_advances_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EmployeeId, x.Status }).HasDatabaseName("ix_cash_advances_tenant_company_emp_status");
    }
}

internal sealed class CashAdvanceSettlementConfiguration : IEntityTypeConfiguration<CashAdvanceSettlement>
{
    public void Configure(EntityTypeBuilder<CashAdvanceSettlement> builder)
    {
        builder.ToTable("cash_advance_settlements");
        builder.HasKey(x => x.Id).HasName("pk_cash_advance_settlements");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CashAdvanceId).HasColumnName("cash_advance_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.TotalSpentAmount).HasColumnName("total_spent_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.RefundedToCompanyAmount).HasColumnName("refunded_to_company_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.ReimbursedToEmployeeAmount).HasColumnName("reimbursed_to_employee_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.SettledAtUtc).HasColumnName("settled_at_utc").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<CashAdvance>().WithMany().HasForeignKey(x => x.CashAdvanceId).HasConstraintName("fk_cash_advance_settlements_advances").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CashAdvanceId).IsUnique().HasDatabaseName("uq_cash_advance_settlements_advance");
    }
}
