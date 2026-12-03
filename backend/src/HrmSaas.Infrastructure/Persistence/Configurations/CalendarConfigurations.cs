using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class CompanyCalendarEventConfiguration : IEntityTypeConfiguration<CompanyCalendarEvent>
{
    public void Configure(EntityTypeBuilder<CompanyCalendarEvent> builder)
    {
        builder.ToTable("company_calendar_events", table =>
        {
            table.HasCheckConstraint(
                "ck_company_calendar_events_type",
                "event_type IN ('PUBLIC_HOLIDAY', 'COMPANY_HOLIDAY', 'COMPANY_EVENT', 'PAYROLL_CUTOFF')");
        });

        builder.HasKey(x => x.Id).HasName("pk_company_calendar_events");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.BranchId).HasColumnName("branch_id").HasColumnType("uuid");
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.EventDate).HasColumnName("event_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.IsWorkingDay).HasColumnName("is_working_day").IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_company_calendar_events_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(x => x.BranchId).HasConstraintName("fk_company_calendar_events_branches").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasDatabaseName("uq_company_calendar_events_company_code");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.EventDate }).HasDatabaseName("ix_company_calendar_events_tenant_company_date");
    }
}
