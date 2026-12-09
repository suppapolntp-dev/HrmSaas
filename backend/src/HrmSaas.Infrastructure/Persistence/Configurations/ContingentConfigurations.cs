using HrmSaas.Domain.Contingent;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class ContractorContractConfiguration : IEntityTypeConfiguration<ContractorContract>
{
    public void Configure(EntityTypeBuilder<ContractorContract> builder)
    {
        builder.ToTable("contractor_contracts", table =>
        {
            table.HasCheckConstraint("ck_contractor_contracts_type", "contractor_type IN ('FREELANCE', 'OUTSOURCE', 'CONSULTANT')");
            table.HasCheckConstraint("ck_contractor_contracts_rate_unit", "rate_unit IN ('HOURLY', 'DAILY', 'MONTHLY', 'FIXED')");
            table.HasCheckConstraint("ck_contractor_contracts_status", "status IN ('DRAFT', 'ACTIVE', 'EXPIRED', 'TERMINATED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_contractor_contracts");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.ContractNumber).HasColumnName("contract_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ContractorName).HasColumnName("contractor_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.ContractorType).HasColumnName("contractor_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        builder.Property(x => x.TaxId).HasColumnName("tax_id").HasMaxLength(20);
        builder.Property(x => x.DepartmentId).HasColumnName("department_id").HasColumnType("uuid");
        builder.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.BillingRate).HasColumnName("billing_rate").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.RateUnit).HasColumnName("rate_unit").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.WithholdingTaxRatePercent).HasColumnName("withholding_tax_rate_percent").HasColumnType("numeric(7,4)").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_contractor_contracts_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.ContractNumber }).IsUnique().HasDatabaseName("uq_contractor_contracts_company_number");
    }
}

internal sealed class WithholdingTaxCertificateConfiguration : IEntityTypeConfiguration<WithholdingTaxCertificate>
{
    public void Configure(EntityTypeBuilder<WithholdingTaxCertificate> builder)
    {
        builder.ToTable("withholding_tax_certificates", table =>
        {
            table.HasCheckConstraint("ck_withholding_tax_certificates_form", "tax_form_type IN ('PND3', 'PND53', 'FIFTY_TAWI')");
            table.HasCheckConstraint("ck_withholding_tax_certificates_status", "status IN ('DRAFT', 'ISSUED', 'CANCELLED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_withholding_tax_certificates");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.CertificateNumber).HasColumnName("certificate_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ContractorContractId).HasColumnName("contractor_contract_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.TaxFormType).HasColumnName("tax_form_type").HasMaxLength(20).IsRequired();
        builder.Property(x => x.TaxYear).HasColumnName("tax_year").IsRequired();
        builder.Property(x => x.PaymentDate).HasColumnName("payment_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.GrossAmount).HasColumnName("gross_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.TaxWithheldAmount).HasColumnName("tax_withheld_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.NetPaidAmount).HasColumnName("net_paid_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.IssuedAt).HasColumnName("issued_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_withholding_tax_certs_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ContractorContract>().WithMany().HasForeignKey(x => x.ContractorContractId).HasConstraintName("fk_withholding_tax_certs_contracts").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.CertificateNumber }).IsUnique().HasDatabaseName("uq_withholding_tax_certs_company_number");
    }
}

internal sealed class ForeignWorkPermitConfiguration : IEntityTypeConfiguration<ForeignWorkPermit>
{
    public void Configure(EntityTypeBuilder<ForeignWorkPermit> builder)
    {
        builder.ToTable("foreign_work_permits", table =>
        {
            table.HasCheckConstraint("ck_foreign_work_permits_status", "status IN ('ACTIVE', 'EXPIRING_SOON', 'EXPIRED', 'RENEWING', 'CANCELLED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_foreign_work_permits");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.PassportNumber).HasColumnName("passport_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Nationality).HasColumnName("nationality").HasMaxLength(80).IsRequired();
        builder.Property(x => x.VisaType).HasColumnName("visa_type").HasMaxLength(40).IsRequired();
        builder.Property(x => x.VisaNumber).HasColumnName("visa_number").HasMaxLength(60).IsRequired();
        builder.Property(x => x.VisaExpiryDate).HasColumnName("visa_expiry_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.WorkPermitNumber).HasColumnName("work_permit_number").HasMaxLength(60).IsRequired();
        builder.Property(x => x.WorkPermitExpiryDate).HasColumnName("work_permit_expiry_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.NinetyDayReportDueDate).HasColumnName("ninety_day_report_due_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.LastNinetyDayReportedAt).HasColumnName("last_ninety_day_reported_at").HasColumnType("date");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_foreign_work_permits_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_foreign_work_permits_employees").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.WorkPermitExpiryDate }).HasDatabaseName("ix_foreign_work_permits_expiry");
    }
}

internal sealed class ProjectTimesheetConfiguration : IEntityTypeConfiguration<ProjectTimesheet>
{
    public void Configure(EntityTypeBuilder<ProjectTimesheet> builder)
    {
        builder.ToTable("project_timesheets", table =>
        {
            table.HasCheckConstraint("ck_project_timesheets_status", "status IN ('SUBMITTED', 'APPROVED', 'INVOICED', 'REJECTED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_project_timesheets");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.ContractorContractId).HasColumnName("contractor_contract_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ProjectCode).HasColumnName("project_code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ProjectName).HasColumnName("project_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.WorkDate).HasColumnName("work_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.HoursWorked).HasColumnName("hours_worked").HasColumnType("numeric(10,2)").IsRequired();
        builder.Property(x => x.BillableAmount).HasColumnName("billable_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ApprovedAt).HasColumnName("approved_at").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_project_timesheets_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ContractorContract>().WithMany().HasForeignKey(x => x.ContractorContractId).HasConstraintName("fk_project_timesheets_contracts").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.WorkDate }).HasDatabaseName("ix_project_timesheets_date");
    }
}
