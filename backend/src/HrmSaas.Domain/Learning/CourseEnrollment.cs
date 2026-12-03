using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Learning;

public static class EnrollmentStatus
{
    public const string Enrolled = "ENROLLED";
    public const string InProgress = "IN_PROGRESS";
    public const string Completed = "COMPLETED";
    public const string Dropped = "DROPPED";
}

public sealed class CourseEnrollment : TenantCompanyEntity
{
    private CourseEnrollment()
    {
    }

    public Guid CourseId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public decimal ProgressPercent { get; private set; }
    public decimal? AssessmentScore { get; private set; }
    public string Status { get; private set; } = EnrollmentStatus.Enrolled;
    public DateTimeOffset EnrolledAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public static CourseEnrollment Create(
        Guid tenantId,
        Guid companyId,
        Guid courseId,
        Guid employeeId,
        DateTimeOffset enrolledAt,
        Guid? id = null)
    {
        var enrollment = new CourseEnrollment
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CourseId = courseId,
            EmployeeId = employeeId,
            ProgressPercent = 0m,
            Status = EnrollmentStatus.Enrolled,
            EnrolledAt = enrolledAt
        };

        if (id.HasValue)
        {
            enrollment.Id = id.Value;
        }

        return enrollment;
    }

    public Result UpdateProgress(
        decimal progressPercent,
        decimal? assessmentScore,
        decimal passingScore,
        DateTimeOffset utcNow)
    {
        if (Status == EnrollmentStatus.Dropped)
        {
            return Result.Failure(DomainErrors.Learning.InvalidEnrollmentUpdate);
        }

        if (progressPercent < 0m || progressPercent > 100m)
        {
            return Result.Failure(DomainErrors.Learning.InvalidEnrollmentUpdate);
        }

        ProgressPercent = progressPercent;
        AssessmentScore = assessmentScore;

        bool passedScore = !assessmentScore.HasValue || assessmentScore.Value >= passingScore;
        if (progressPercent >= 100m && passedScore)
        {
            Status = EnrollmentStatus.Completed;
            CompletedAt = utcNow;
        }
        else
        {
            Status = EnrollmentStatus.InProgress;
            CompletedAt = null;
        }

        UpdatedAt = utcNow;
        return Result.Success();
    }
}
