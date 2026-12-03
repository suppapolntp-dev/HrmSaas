using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Expenses;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        builder.ToTable("expense_categories");
        builder.HasKey(x => x.Id).HasName("pk_expense_categories");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.MaxAmountPerClaim).HasColumnName("max_amount_per_claim").HasColumnType("numeric(18,4)");
        builder.Property(x => x.RequiresReceipt).HasColumnName("requires_receipt").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_expense_categories_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_expense_categories_company_code");
    }
}

internal sealed class ExpenseClaimConfiguration : IEntityTypeConfiguration<ExpenseClaim>
{
    public void Configure(EntityTypeBuilder<ExpenseClaim> builder)
    {
        builder.ToTable("expense_claims", table =>
        {
            table.HasCheckConstraint(
                "ck_expense_claims_status",
                "status IN ('PENDING', 'APPROVED', 'REJECTED', 'REIMBURSED', 'CANCELLED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_expense_claims");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ExpenseCategoryId).HasColumnName("expense_category_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ClaimNumber).HasColumnName("claim_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ExpenseDate).HasColumnName("expense_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Amount).HasColumnName("amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.ReceiptReference).HasColumnName("receipt_reference").HasMaxLength(500);
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ApprovalRequestId).HasColumnName("approval_request_id").HasColumnType("uuid");
        builder.Property(x => x.ReimbursedAt).HasColumnName("reimbursed_at").HasColumnType("timestamptz");
        builder.Property(x => x.ReimbursedByEmployeeId).HasColumnName("reimbursed_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_expense_claims_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ExpenseCategory>().WithMany().HasForeignKey(x => x.ExpenseCategoryId).HasConstraintName("fk_expense_claims_categories").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.ReimbursedByEmployeeId).HasConstraintName("fk_expense_claims_reimbursed_by").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.ClaimNumber }).IsUnique().HasDatabaseName("uq_expense_claims_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status, x.ExpenseDate }).HasDatabaseName("ix_expense_claims_tenant_company_status");
    }
}
