using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Learning;

public static class CourseStatus
{
    public const string Draft = "DRAFT";
    public const string Published = "PUBLISHED";
    public const string Archived = "ARCHIVED";
}

public sealed class LearningCourse : TenantCompanyEntity
{
    private LearningCourse()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Category { get; private set; } = SkillCategory.Technical;
    public Guid? SkillDefinitionId { get; private set; }
    public int DurationMinutes { get; private set; }
    public bool IsMandatory { get; private set; }
    public string? ContentUrl { get; private set; }
    public decimal PassingScore { get; private set; } = 70m;
    public string Status { get; private set; } = CourseStatus.Draft;

    public static LearningCourse Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string title,
        string category,
        Guid? skillDefinitionId,
        int durationMinutes,
        bool isMandatory,
        string? contentUrl,
        decimal passingScore,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Course code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Course title is required.", nameof(title));
        }

        if (durationMinutes <= 0)
        {
            throw new ArgumentException("Duration must be greater than zero.", nameof(durationMinutes));
        }

        if (passingScore < 0m || passingScore > 100m)
        {
            throw new ArgumentException("Passing score must be between 0 and 100.", nameof(passingScore));
        }

        var course = new LearningCourse
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            Category = string.IsNullOrWhiteSpace(category)
                ? SkillCategory.Technical
                : category.Trim().ToUpperInvariant(),
            SkillDefinitionId = skillDefinitionId,
            DurationMinutes = durationMinutes,
            IsMandatory = isMandatory,
            ContentUrl = string.IsNullOrWhiteSpace(contentUrl) ? null : contentUrl.Trim(),
            PassingScore = passingScore,
            Status = CourseStatus.Draft
        };

        if (id.HasValue)
        {
            course.Id = id.Value;
        }

        return course;
    }

    public void Update(
        string title,
        string category,
        Guid? skillDefinitionId,
        int durationMinutes,
        bool isMandatory,
        string? contentUrl,
        decimal passingScore,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Course title is required.", nameof(title));
        }

        if (durationMinutes <= 0)
        {
            throw new ArgumentException("Duration must be greater than zero.", nameof(durationMinutes));
        }

        Title = title.Trim();
        Category = string.IsNullOrWhiteSpace(category)
            ? SkillCategory.Technical
            : category.Trim().ToUpperInvariant();
        SkillDefinitionId = skillDefinitionId;
        DurationMinutes = durationMinutes;
        IsMandatory = isMandatory;
        ContentUrl = string.IsNullOrWhiteSpace(contentUrl) ? null : contentUrl.Trim();
        PassingScore = passingScore;
        UpdatedAt = utcNow;
    }

    public Result ChangeStatus(string nextStatus, DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(nextStatus))
        {
            return Result.Failure(DomainErrors.Learning.InvalidCourseTransition);
        }

        string normalized = nextStatus.Trim().ToUpperInvariant();
        if (normalized != CourseStatus.Draft &&
            normalized != CourseStatus.Published &&
            normalized != CourseStatus.Archived)
        {
            return Result.Failure(DomainErrors.Learning.InvalidCourseTransition);
        }

        Status = normalized;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
