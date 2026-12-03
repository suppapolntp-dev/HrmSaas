using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Recruitment;

public static class JobPostingStatus
{
    public const string Draft = "DRAFT";
    public const string Open = "OPEN";
    public const string Closed = "CLOSED";
}

public static class JobEmploymentType
{
    public const string FullTime = "FULL_TIME";
    public const string PartTime = "PART_TIME";
    public const string Contract = "CONTRACT";
    public const string Intern = "INTERN";
}

public sealed class JobPosting : TenantCompanyEntity
{
    private JobPosting()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public Guid DepartmentId { get; private set; }
    public Guid PositionId { get; private set; }
    public Guid BranchId { get; private set; }
    public string EmploymentType { get; private set; } = JobEmploymentType.FullTime;
    public int Headcount { get; private set; } = 1;
    public decimal? MinSalary { get; private set; }
    public decimal? MaxSalary { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string Status { get; private set; } = JobPostingStatus.Draft;
    public DateTimeOffset? PublishedAt { get; private set; }
    public DateOnly? ClosingDate { get; private set; }

    public static JobPosting Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string title,
        Guid departmentId,
        Guid positionId,
        Guid branchId,
        string employmentType,
        int headcount,
        decimal? minSalary,
        decimal? maxSalary,
        string description,
        DateOnly? closingDate,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Job posting code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Job posting title is required.", nameof(title));
        }

        if (headcount < 1)
        {
            throw new ArgumentException("Headcount must be at least 1.", nameof(headcount));
        }

        if (minSalary.HasValue && maxSalary.HasValue && minSalary.Value > maxSalary.Value)
        {
            throw new ArgumentException("Minimum salary cannot exceed maximum salary.", nameof(minSalary));
        }

        var posting = new JobPosting
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            DepartmentId = departmentId,
            PositionId = positionId,
            BranchId = branchId,
            EmploymentType = string.IsNullOrWhiteSpace(employmentType)
                ? JobEmploymentType.FullTime
                : employmentType.Trim().ToUpperInvariant(),
            Headcount = headcount,
            MinSalary = minSalary,
            MaxSalary = maxSalary,
            Description = description?.Trim() ?? string.Empty,
            Status = JobPostingStatus.Draft,
            ClosingDate = closingDate
        };

        if (id.HasValue)
        {
            posting.Id = id.Value;
        }

        return posting;
    }

    public void Update(
        string title,
        Guid departmentId,
        Guid positionId,
        Guid branchId,
        string employmentType,
        int headcount,
        decimal? minSalary,
        decimal? maxSalary,
        string description,
        DateOnly? closingDate,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Job posting title is required.", nameof(title));
        }

        if (headcount < 1)
        {
            throw new ArgumentException("Headcount must be at least 1.", nameof(headcount));
        }

        if (minSalary.HasValue && maxSalary.HasValue && minSalary.Value > maxSalary.Value)
        {
            throw new ArgumentException("Minimum salary cannot exceed maximum salary.", nameof(minSalary));
        }

        Title = title.Trim();
        DepartmentId = departmentId;
        PositionId = positionId;
        BranchId = branchId;
        EmploymentType = string.IsNullOrWhiteSpace(employmentType)
            ? JobEmploymentType.FullTime
            : employmentType.Trim().ToUpperInvariant();
        Headcount = headcount;
        MinSalary = minSalary;
        MaxSalary = maxSalary;
        Description = description?.Trim() ?? string.Empty;
        ClosingDate = closingDate;
        UpdatedAt = utcNow;
    }

    public Result Publish(DateTimeOffset utcNow)
    {
        if (Status == JobPostingStatus.Closed)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidPostingTransition);
        }

        if (Status != JobPostingStatus.Open)
        {
            Status = JobPostingStatus.Open;
            PublishedAt = utcNow;
            UpdatedAt = utcNow;
        }

        return Result.Success();
    }

    public Result Close(DateTimeOffset utcNow)
    {
        if (Status == JobPostingStatus.Closed)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidPostingTransition);
        }

        Status = JobPostingStatus.Closed;
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
