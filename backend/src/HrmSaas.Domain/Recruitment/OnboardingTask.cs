using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Recruitment;

public static class OnboardingTaskCategory
{
    public const string Document = "DOCUMENT";
    public const string ItSetup = "IT_SETUP";
    public const string Orientation = "ORIENTATION";
    public const string Policy = "POLICY";
}

public static class OnboardingTaskStatus
{
    public const string Pending = "PENDING";
    public const string InProgress = "IN_PROGRESS";
    public const string Completed = "COMPLETED";
}

public sealed class OnboardingTask : TenantCompanyEntity
{
    private OnboardingTask()
    {
    }

    public Guid EmployeeId { get; private set; }
    public Guid? AssigneeEmployeeId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Category { get; private set; } = OnboardingTaskCategory.Document;
    public DateOnly DueDate { get; private set; }
    public string Status { get; private set; } = OnboardingTaskStatus.Pending;
    public DateTimeOffset? CompletedAt { get; private set; }
    public string? Notes { get; private set; }

    public static OnboardingTask Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        Guid? assigneeEmployeeId,
        string title,
        string category,
        DateOnly dueDate,
        string? notes = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title is required.", nameof(title));
        }

        var task = new OnboardingTask
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            AssigneeEmployeeId = assigneeEmployeeId,
            Title = title.Trim(),
            Category = string.IsNullOrWhiteSpace(category)
                ? OnboardingTaskCategory.Document
                : category.Trim().ToUpperInvariant(),
            DueDate = dueDate,
            Status = OnboardingTaskStatus.Pending,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            task.Id = id.Value;
        }

        return task;
    }

    public Result UpdateStatus(string nextStatus, string? notes, DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(nextStatus))
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidTaskTransition);
        }

        string normalized = nextStatus.Trim().ToUpperInvariant();
        if (normalized != OnboardingTaskStatus.Pending &&
            normalized != OnboardingTaskStatus.InProgress &&
            normalized != OnboardingTaskStatus.Completed)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidTaskTransition);
        }

        Status = normalized;
        Notes = string.IsNullOrWhiteSpace(notes) ? Notes : notes.Trim();

        if (normalized == OnboardingTaskStatus.Completed)
        {
            CompletedAt = utcNow;
        }
        else
        {
            CompletedAt = null;
        }

        UpdatedAt = utcNow;
        return Result.Success();
    }
}
