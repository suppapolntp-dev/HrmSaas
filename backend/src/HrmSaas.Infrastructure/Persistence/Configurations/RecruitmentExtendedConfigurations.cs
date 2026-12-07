using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HrmSaas.Infrastructure.Persistence.Configurations;

internal sealed class HeadcountRequisitionConfiguration : IEntityTypeConfiguration<HeadcountRequisition>
{
    public void Configure(EntityTypeBuilder<HeadcountRequisition> builder)
    {
        builder.ToTable("headcount_requisitions", table =>
        {
            table.HasCheckConstraint(
                "ck_headcount_requisitions_status",
                "status IN ('DRAFT', 'PENDING_APPROVAL', 'APPROVED', 'REJECTED', 'FILLED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_headcount_requisitions");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.RequisitionNumber).HasColumnName("requisition_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.DepartmentId).HasColumnName("department_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.PositionId).HasColumnName("position_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.RequestedByEmployeeId).HasColumnName("requested_by_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.HeadcountCount).HasColumnName("headcount_count").IsRequired();
        builder.Property(x => x.EmploymentType).HasColumnName("employment_type").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Justification).HasColumnName("justification").HasColumnType("text").IsRequired();
        builder.Property(x => x.TargetStartDate).HasColumnName("target_start_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ApprovedByEmployeeId).HasColumnName("approved_by_employee_id").HasColumnType("uuid");
        builder.Property(x => x.ApprovedAt).HasColumnName("approved_at").HasColumnType("timestamptz");
        builder.Property(x => x.RejectionReason).HasColumnName("rejection_reason").HasColumnType("text");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).HasConstraintName("fk_headcount_requisitions_companies").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).HasConstraintName("fk_headcount_requisitions_departments").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Position>().WithMany().HasForeignKey(x => x.PositionId).HasConstraintName("fk_headcount_requisitions_positions").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.RequestedByEmployeeId).HasConstraintName("fk_headcount_requisitions_requested_by").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.RequisitionNumber }).IsUnique().HasDatabaseName("uq_headcount_requisitions_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_headcount_requisitions_tenant_company_status");
    }
}

internal sealed class InterviewScheduleConfiguration : IEntityTypeConfiguration<InterviewSchedule>
{
    public void Configure(EntityTypeBuilder<InterviewSchedule> builder)
    {
        builder.ToTable("interview_schedules", table =>
        {
            table.HasCheckConstraint(
                "ck_interview_schedules_type",
                "interview_type IN ('PHONE_SCREEN', 'TECHNICAL', 'CULTURAL', 'FINAL')");
            table.HasCheckConstraint(
                "ck_interview_schedules_status",
                "status IN ('SCHEDULED', 'COMPLETED', 'CANCELLED', 'NO_SHOW')");
        });

        builder.HasKey(x => x.Id).HasName("pk_interview_schedules");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.JobApplicationId).HasColumnName("job_application_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.RoundNumber).HasColumnName("round_number").IsRequired();
        builder.Property(x => x.Type).HasColumnName("interview_type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ScheduledAtUtc).HasColumnName("scheduled_at_utc").HasColumnType("timestamptz").IsRequired();
        builder.Property(x => x.DurationMinutes).HasColumnName("duration_minutes").IsRequired();
        builder.Property(x => x.LocationOrLink).HasColumnName("location_or_link").HasMaxLength(500).IsRequired();
        builder.Property(x => x.InterviewerEmployeeIdsJson).HasColumnName("interviewer_employee_ids_json").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");

        builder.HasOne<JobApplication>().WithMany().HasForeignKey(x => x.JobApplicationId).HasConstraintName("fk_interview_schedules_applications").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.JobApplicationId }).HasDatabaseName("ix_interview_schedules_tenant_company_app");
    }
}

internal sealed class InterviewScorecardConfiguration : IEntityTypeConfiguration<InterviewScorecard>
{
    public void Configure(EntityTypeBuilder<InterviewScorecard> builder)
    {
        builder.ToTable("interview_scorecards", table =>
        {
            table.HasCheckConstraint(
                "ck_interview_scorecards_recommendation",
                "overall_recommendation IN ('STRONG_HIRE', 'HIRE', 'NO_HIRE', 'STRONG_NO_HIRE')");
        });

        builder.HasKey(x => x.Id).HasName("pk_interview_scorecards");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.InterviewScheduleId).HasColumnName("interview_schedule_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.InterviewerEmployeeId).HasColumnName("interviewer_employee_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.TechnicalScore).HasColumnName("technical_score").IsRequired();
        builder.Property(x => x.CommunicationScore).HasColumnName("communication_score").IsRequired();
        builder.Property(x => x.CultureFitScore).HasColumnName("culture_fit_score").IsRequired();
        builder.Property(x => x.OverallRecommendation).HasColumnName("overall_recommendation").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Comments).HasColumnName("comments").HasColumnType("text").IsRequired();
        builder.Property(x => x.SubmittedAtUtc).HasColumnName("submitted_at_utc").HasColumnType("timestamptz").IsRequired();

        builder.HasOne<InterviewSchedule>().WithMany().HasForeignKey(x => x.InterviewScheduleId).HasConstraintName("fk_interview_scorecards_schedules").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Employee>().WithMany().HasForeignKey(x => x.InterviewerEmployeeId).HasConstraintName("fk_interview_scorecards_interviewers").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.InterviewScheduleId, x.InterviewerEmployeeId }).IsUnique().HasDatabaseName("uq_interview_scorecards_schedule_interviewer");
    }
}

internal sealed class JobOfferConfiguration : IEntityTypeConfiguration<JobOffer>
{
    public void Configure(EntityTypeBuilder<JobOffer> builder)
    {
        builder.ToTable("job_offers", table =>
        {
            table.HasCheckConstraint(
                "ck_job_offers_status",
                "status IN ('DRAFT', 'SENT', 'ACCEPTED', 'DECLINED', 'EXPIRED')");
        });

        builder.HasKey(x => x.Id).HasName("pk_job_offers");
        builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.ConfigureTenantCompanyColumns();

        builder.Property(x => x.JobApplicationId).HasColumnName("job_application_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.OfferNumber).HasColumnName("offer_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.PositionId).HasColumnName("position_id").HasColumnType("uuid").IsRequired();
        builder.Property(x => x.OfferedBaseSalary).HasColumnName("offered_base_salary").HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.ProposedStartDate).HasColumnName("proposed_start_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.ExpiresAtDate).HasColumnName("expires_at_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.PreboardingToken).HasColumnName("preboarding_token").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.SentAtUtc).HasColumnName("sent_at_utc").HasColumnType("timestamptz");
        builder.Property(x => x.RespondedAtUtc).HasColumnName("responded_at_utc").HasColumnType("timestamptz");
        builder.Property(x => x.CandidateNotes).HasColumnName("candidate_notes").HasColumnType("text");
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne<JobApplication>().WithMany().HasForeignKey(x => x.JobApplicationId).HasConstraintName("fk_job_offers_applications").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Position>().WithMany().HasForeignKey(x => x.PositionId).HasConstraintName("fk_job_offers_positions").OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.CompanyId, x.OfferNumber }).IsUnique().HasDatabaseName("uq_job_offers_company_number");
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Status }).HasDatabaseName("ix_job_offers_tenant_company_status");
    }
}
