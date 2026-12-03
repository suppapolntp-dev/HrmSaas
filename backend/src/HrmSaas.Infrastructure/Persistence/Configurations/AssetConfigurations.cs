using HrmSaas.Domain.Assets;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class CompanyAssetConfiguration : IEntityTypeConfiguration<CompanyAsset>
{
    public void Configure(EntityTypeBuilder<CompanyAsset> builder)
    {
        builder.ToTable("company_assets", table =>
        {
            table.HasCheckConstraint(
                "ck_company_assets_category",
                "category IN ('IT_EQUIPMENT', 'VEHICLE', 'ACCESS_CARD', 'OFFICE_GEAR', 'UNIFORM')");
            table.HasCheckConstraint(
                "ck_company_assets_status",
                "status IN ('AVAILABLE', 'ASSIGNED', 'MAINTENANCE', 'RETIRED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_company_assets");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.AssetTag).HasColumnName("asset_tag").HasMaxLength(60).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(30).IsRequired();
        builder.Property(x => x.SerialNumber).HasColumnName("serial_number").HasMaxLength(120);
        builder.Property(x => x.PurchaseDate).HasColumnName("purchase_date").HasColumnType("date");
        builder.Property(x => x.PurchaseCost).HasColumnName("purchase_cost").HasColumnType("numeric(18,4)");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.CurrentHolderEmployeeId).HasColumnName("current_holder_employee_id").HasColumnType("uuid");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_company_assets_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.CurrentHolderEmployeeId).HasConstraintName("fk_company_assets_holder").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.AssetTag }).IsUnique().HasDatabaseName("uq_company_assets_company_tag");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_company_assets_tenant_company_status");
    }
}

internal sealed class AssetAssignmentConfiguration : IEntityTypeConfiguration<AssetAssignment>
{
    public void Configure(EntityTypeBuilder<AssetAssignment> builder)
    {
        builder.ToTable("asset_assignments");
        builder.HasKey(x => x.Id).HasName("pk_asset_assignments");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.AssetId).HasColumnName("asset_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.AssignedByEmployeeId).HasColumnName("assigned_by_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.AssignedAt).HasColumnName("assigned_at").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.ExpectedReturnDate).HasColumnName("expected_return_date").HasColumnType("date");
        builder.Property(x => x.ReturnedAt).HasColumnName("returned_at").HasColumnType("timestamptz");
        builder.Property(x => x.ConditionOnAssign).HasColumnName("condition_on_assign").HasMaxLength(40).IsRequired();
        builder.Property(x => x.ConditionOnReturn).HasColumnName("condition_on_return").HasMaxLength(40);
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<CompanyAsset>().WithMany().HasForeignKey(x => x.AssetId).HasConstraintName("fk_asset_assignments_assets").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).HasConstraintName("fk_asset_assignments_employees").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.AssignedByEmployeeId).HasConstraintName("fk_asset_assignments_assigned_by").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.AssetId, x.ReturnedAt }).HasDatabaseName("ix_asset_assignments_tenant_company_asset");
    }
}
