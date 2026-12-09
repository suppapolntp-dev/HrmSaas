using HrmSaas.Domain.Customization;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class CustomFieldDefinitionConfiguration : IEntityTypeConfiguration<CustomFieldDefinition>
{
    public void Configure(EntityTypeBuilder<CustomFieldDefinition> builder)
    {
        builder.ToTable("custom_field_definitions", table =>
        {
            table.HasCheckConstraint("ck_custom_field_definitions_entity", "entity_name IN ('EMPLOYEE', 'LEAVE', 'EXPENSE')");
            table.HasCheckConstraint("ck_custom_field_definitions_data_type", "data_type IN ('TEXT', 'NUMBER', 'DATE', 'BOOLEAN', 'SELECT')");
        });

        builder.HasKey(x => x.Id).HasName("pk_custom_field_definitions");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.EntityName).HasColumnName("entity_name").HasMaxLength(40).IsRequired();
        builder.Property(x => x.FieldKey).HasColumnName("field_key").HasMaxLength(80).IsRequired();
        builder.Property(x => x.DisplayLabel).HasColumnName("display_label").HasMaxLength(150).IsRequired();
        builder.Property(x => x.DataType).HasColumnName("data_type").HasMaxLength(20).IsRequired();
        builder.Property(x => x.ValidationSchemaJson).HasColumnName("validation_schema_json").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.IsRequired).HasColumnName("is_required").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_custom_field_definitions_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.EntityName, x.FieldKey })
            .IsUnique()
            .HasDatabaseName("uq_custom_field_definitions_company_entity_key");
    }
}

internal sealed class TenantWebhookConfiguration : IEntityTypeConfiguration<TenantWebhook>
{
    public void Configure(EntityTypeBuilder<TenantWebhook> builder)
    {
        builder.ToTable("tenant_webhooks");

        builder.HasKey(x => x.Id).HasName("pk_tenant_webhooks");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.TargetUrl).HasColumnName("target_url").HasMaxLength(500).IsRequired();
        builder.Property(x => x.EventTypesCsv).HasColumnName("event_types_csv").HasMaxLength(500).IsRequired();
        builder.Property(x => x.SecretHash).HasColumnName("secret_hash").HasMaxLength(256).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(x => x.LastTriggeredAtUtc).HasColumnName("last_triggered_at_utc").HasColumnType("timestamptz");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_tenant_webhooks_companies").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.IsActive }).HasDatabaseName("ix_tenant_webhooks_company_active");
    }
}

internal sealed class WebhookDeliveryLogConfiguration : IEntityTypeConfiguration<WebhookDeliveryLog>
{
    public void Configure(EntityTypeBuilder<WebhookDeliveryLog> builder)
    {
        builder.ToTable("webhook_delivery_logs");

        builder.HasKey(x => x.Id).HasName("pk_webhook_delivery_logs");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.WebhookId).HasColumnName("webhook_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(100).IsRequired();
        builder.Property(x => x.PayloadJson).HasColumnName("payload_json").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.HttpStatusCode).HasColumnName("http_status_code").IsRequired();
        builder.Property(x => x.ResponseBody).HasColumnName("response_body").HasColumnType("text");
        builder.Property(x => x.IsSuccess).HasColumnName("is_success").IsRequired();
        builder.Property(x => x.AttemptedAtUtc).HasColumnName("attempted_at_utc").HasColumnType("timestamptz").IsRequired();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_webhook_delivery_logs_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TenantWebhook>().WithMany().HasForeignKey(x => x.WebhookId).HasConstraintName("fk_webhook_delivery_logs_webhooks").OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.WebhookId, x.AttemptedAtUtc }).HasDatabaseName("ix_webhook_delivery_logs_webhook_date");
    }
}
