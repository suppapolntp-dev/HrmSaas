using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Learning;

public static class TrainingComplianceStatus
{
    public const string Draft = "DRAFT";
    public const string Submitted = "SUBMITTED";
    public const string Approved = "APPROVED";
}

public sealed class TrainingComplianceReport : TenantCompanyEntity
{
    private TrainingComplianceReport()
    {
    }

    public string ReportNumber { get; private set; } = string.Empty;
    public int ReportingYear { get; private set; }
    public int TotalEmployeesCount { get; private set; }
    public int TrainedEmployeesCount { get; private set; }
    public decimal TotalTrainingHours { get; private set; }
    public decimal TotalTrainingSpend { get; private set; }
    public decimal ComplianceRatePercent { get; private set; }
    public string SubmissionStatus { get; private set; } = TrainingComplianceStatus.Draft;
    public DateTimeOffset? SubmittedAt { get; private set; }
    public string? Notes { get; private set; }

    public static TrainingComplianceReport Create(
        Guid tenantId,
        Guid companyId,
        string reportNumber,
        int reportingYear,
        int totalEmployeesCount,
        int trainedEmployeesCount,
        decimal totalTrainingHours,
        decimal totalTrainingSpend,
        string? notes = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(reportNumber))
        {
            throw new ArgumentException("Report number is required.", nameof(reportNumber));
        }

        if (totalEmployeesCount < 0 || trainedEmployeesCount < 0)
        {
            throw new ArgumentException("Employee counts cannot be negative.");
        }

        decimal rate = totalEmployeesCount > 0
            ? Math.Round((decimal)trainedEmployeesCount * 100m / totalEmployeesCount, 2)
            : 0m;

        var entity = new TrainingComplianceReport
        {
            TenantId = tenantId,
            CompanyId = companyId,
            ReportNumber = reportNumber.Trim().ToUpperInvariant(),
            ReportingYear = reportingYear,
            TotalEmployeesCount = totalEmployeesCount,
            TrainedEmployeesCount = trainedEmployeesCount,
            TotalTrainingHours = totalTrainingHours,
            TotalTrainingSpend = totalTrainingSpend,
            ComplianceRatePercent = rate,
            SubmissionStatus = TrainingComplianceStatus.Draft,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Submit(DateTimeOffset utcNow)
    {
        SubmissionStatus = TrainingComplianceStatus.Submitted;
        SubmittedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
