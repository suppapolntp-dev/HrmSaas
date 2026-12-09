using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class SaasPlanConfiguration : IEntityTypeConfiguration<SaasPlan>
{
    public void Configure(EntityTypeBuilder<SaasPlan> builder)
    {
        builder.ToTable("saas_plans", table =>
        {
            table.HasCheckConstraint("ck_saas_plans_code", "code IN ('STARTER', 'GROWTH', 'ENTERPRISE')");
        });

        builder.HasKey(x => x.Id).HasName("pk_saas_plans");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureAuditableColumns();

        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        builder.Property(x => x.MonthlyPricePerSeat).HasColumnName("monthly_price_per_seat").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.BaseMonthlyFee).HasColumnName("base_monthly_fee").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.MaxEmployees).HasColumnName("max_employees").IsRequired();
        builder.Property(x => x.IncludedModulesCsv).HasColumnName("included_modules_csv").HasMaxLength(500).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasIndex(x => x.Code).IsUnique().HasDatabaseName("uq_saas_plans_code");
    }
}

internal sealed class TenantSubscriptionConfiguration : IEntityTypeConfiguration<TenantSubscription>
{
    public void Configure(EntityTypeBuilder<TenantSubscription> builder)
    {
        builder.ToTable("tenant_subscriptions", table =>
        {
            table.HasCheckConstraint("ck_tenant_subscriptions_status", "status IN ('TRIAL', 'ACTIVE', 'PAST_DUE', 'SUSPENDED')");
            table.HasCheckConstraint("ck_tenant_subscriptions_cycle", "billing_cycle IN ('MONTHLY', 'ANNUAL')");
        });

        builder.HasKey(x => x.Id).HasName("pk_tenant_subscriptions");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureAuditableColumns();

        builder.Property(x => x.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.SaasPlanId).HasColumnName("saas_plan_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.BillingCycle).HasColumnName("billing_cycle").HasMaxLength(20).IsRequired();
        builder.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.NextBillingDate).HasColumnName("next_billing_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.ActiveSeatLimit).HasColumnName("active_seat_limit").IsRequired();

        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).HasConstraintName("fk_tenant_subscriptions_tenants").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SaasPlan>().WithMany().HasForeignKey(x => x.SaasPlanId).HasConstraintName("fk_tenant_subscriptions_plans").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.Status }).HasDatabaseName("ix_tenant_subscriptions_tenant_status");
    }
}

internal sealed class TenantFeatureFlagConfiguration : IEntityTypeConfiguration<TenantFeatureFlag>
{
    public void Configure(EntityTypeBuilder<TenantFeatureFlag> builder)
    {
        builder.ToTable("tenant_feature_flags");

        builder.HasKey(x => x.Id).HasName("pk_tenant_feature_flags");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureAuditableColumns();

        builder.Property(x => x.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.ModuleKey).HasColumnName("module_key").HasMaxLength(80).IsRequired();
        builder.Property(x => x.IsEnabled).HasColumnName("is_enabled").IsRequired();
        builder.Property(x => x.UpdatedReason).HasColumnName("updated_reason").HasMaxLength(300);

        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).HasConstraintName("fk_tenant_feature_flags_tenants").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.ModuleKey }).IsUnique().HasDatabaseName("uq_tenant_feature_flags_tenant_module");
    }
}

internal sealed class TenantBillingSnapshotConfiguration : IEntityTypeConfiguration<TenantBillingSnapshot>
{
    public void Configure(EntityTypeBuilder<TenantBillingSnapshot> builder)
    {
        builder.ToTable("tenant_billing_snapshots", table =>
        {
            table.HasCheckConstraint("ck_tenant_billing_snapshots_status", "status IN ('DRAFT', 'ISSUED', 'PAID')");
        });

        builder.HasKey(x => x.Id).HasName("pk_tenant_billing_snapshots");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureAuditableColumns();

        builder.Property(x => x.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.SaasPlanId).HasColumnName("saas_plan_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.BillingMonth).HasColumnName("billing_month").HasMaxLength(7).IsRequired();
        builder.Property(x => x.ActiveEmployeeCount).HasColumnName("active_employee_count").IsRequired();
        builder.Property(x => x.PricePerSeat).HasColumnName("price_per_seat").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.BaseFee).HasColumnName("base_fee").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
        builder.Property(x => x.GeneratedAtUtc).HasColumnName("generated_at_utc").HasColumnType("timestamptz").IsRequired();

        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).HasConstraintName("fk_tenant_billing_snapshots_tenants").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SaasPlan>().WithMany().HasForeignKey(x => x.SaasPlanId).HasConstraintName("fk_tenant_billing_snapshots_plans").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.BillingMonth }).IsUnique().HasDatabaseName("uq_tenant_billing_snapshots_tenant_month");
    }
}
