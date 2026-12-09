using HrmSaas.Domain.Integrations;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class SsoProviderConfigConfiguration : IEntityTypeConfiguration<SsoProviderConfig>
{
    public void Configure(EntityTypeBuilder<SsoProviderConfig> builder)
    {
        builder.ToTable("sso_provider_configs", table =>
        {
            table.HasCheckConstraint("ck_sso_provider_configs_type", "provider_type IN ('OIDC', 'SAML')");
        });

        builder.HasKey(x => x.Id).HasName("pk_sso_provider_configs");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.ProviderType).HasColumnName("provider_type").HasMaxLength(20).IsRequired();
        builder.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.IssuerUrl).HasColumnName("issuer_url").HasMaxLength(500).IsRequired();
        builder.Property(x => x.ClientId).HasColumnName("client_id").HasMaxLength(200).IsRequired();
        builder.Property(x => x.MetadataUrl).HasColumnName("metadata_url").HasMaxLength(500);
        builder.Property(x => x.IsEnabled).HasColumnName("is_enabled").IsRequired();
        builder.Property(x => x.AutoProvisionUsers).HasColumnName("auto_provision_users").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_sso_provider_configs_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.ProviderType }).HasDatabaseName("ix_sso_provider_configs_company_type");
    }
}

internal sealed class BiometricDeviceConfiguration : IEntityTypeConfiguration<BiometricDevice>
{
    public void Configure(EntityTypeBuilder<BiometricDevice> builder)
    {
        builder.ToTable("biometric_devices", table =>
        {
            table.HasCheckConstraint("ck_biometric_devices_vendor", "vendor IN ('ZKTECO', 'HIP', 'OTHER')");
        });

        builder.HasKey(x => x.Id).HasName("pk_biometric_devices");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.DeviceCode).HasColumnName("device_code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.DeviceName).HasColumnName("device_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Vendor).HasColumnName("vendor").HasMaxLength(30).IsRequired();
        builder.Property(x => x.BranchId).HasColumnName("branch_id").HasColumnType("uuid");
        builder.Property(x => x.IpAddress).HasColumnName("ip_address").HasMaxLength(64);
        builder.Property(x => x.WebhookSecretHash).HasColumnName("webhook_secret_hash").HasMaxLength(256).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(x => x.LastSyncAtUtc).HasColumnName("last_sync_at_utc").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_biometric_devices_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(x => x.BranchId).HasConstraintName("fk_biometric_devices_branches").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.DeviceCode }).IsUnique().HasDatabaseName("uq_biometric_devices_company_code");
    }
}

internal sealed class AccountingGlMappingConfiguration : IEntityTypeConfiguration<AccountingGlMapping>
{
    public void Configure(EntityTypeBuilder<AccountingGlMapping> builder)
    {
        builder.ToTable("accounting_gl_mappings", table =>
        {
            table.HasCheckConstraint("ck_accounting_gl_mappings_system", "target_system IN ('SAP', 'XERO', 'FLOWACCOUNT')");
            table.HasCheckConstraint("ck_accounting_gl_mappings_side", "entry_side IN ('DEBIT', 'CREDIT')");
        });

        builder.HasKey(x => x.Id).HasName("pk_accounting_gl_mappings");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.TargetSystem).HasColumnName("target_system").HasMaxLength(30).IsRequired();
        builder.Property(x => x.PayrollComponentCode).HasColumnName("payroll_component_code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.GlAccountCode).HasColumnName("gl_account_code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.GlAccountName).HasColumnName("gl_account_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.EntrySide).HasColumnName("entry_side").HasMaxLength(10).IsRequired();
        builder.Property(x => x.CostCenterCode).HasColumnName("cost_center_code").HasMaxLength(50);
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_accounting_gl_mappings_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.TargetSystem, x.PayrollComponentCode, x.EntrySide })
            .IsUnique()
            .HasDatabaseName("uq_accounting_gl_mappings_company_sys_comp_side");
    }
}

internal sealed class AccountingExportLogConfiguration : IEntityTypeConfiguration<AccountingExportLog>
{
    public void Configure(EntityTypeBuilder<AccountingExportLog> builder)
    {
        builder.ToTable("accounting_export_logs", table =>
        {
            table.HasCheckConstraint("ck_accounting_export_logs_system", "target_system IN ('SAP', 'XERO', 'FLOWACCOUNT')");
            table.HasCheckConstraint("ck_accounting_export_logs_status", "status IN ('GENERATED', 'EXPORTED', 'FAILED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_accounting_export_logs");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.PayrollPeriodId).HasColumnName("payroll_period_id").HasColumnType("uuid");
        builder.Property(x => x.TargetSystem).HasColumnName("target_system").HasMaxLength(30).IsRequired();
        builder.Property(x => x.PeriodCode).HasColumnName("period_code").HasMaxLength(30).IsRequired();
        builder.Property(x => x.TotalDebit).HasColumnName("total_debit").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.TotalCredit).HasColumnName("total_credit").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.EntryCount).HasColumnName("entry_count").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ExportedAtUtc).HasColumnName("exported_at_utc").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.ExportedByUserId).HasColumnName("exported_by_user_id").HasColumnType("uuid");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_accounting_export_logs_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.ExportedAtUtc }).HasDatabaseName("ix_accounting_export_logs_company_date");
    }
}
