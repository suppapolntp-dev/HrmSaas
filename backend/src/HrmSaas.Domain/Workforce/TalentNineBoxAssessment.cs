using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Workforce;

public static class NineBoxTier
{
    public const string Low = "LOW";
    public const string Moderate = "MODERATE";
    public const string High = "HIGH";
}

public sealed class TalentNineBoxAssessment : TenantCompanyEntity
{
    private TalentNineBoxAssessment()
    {
    }

    public string CycleCode { get; private set; } = string.Empty;
    public Guid EmployeeId { get; private set; }
    public decimal PerformanceScore { get; private set; }
    public decimal PotentialScore { get; private set; }
    public string PerformanceTier { get; private set; } = NineBoxTier.Moderate;
    public string PotentialTier { get; private set; } = NineBoxTier.Moderate;
    public string BoxLabel { get; private set; } = string.Empty;
    public Guid? AssessedByEmployeeId { get; private set; }
    public DateTimeOffset AssessedAt { get; private set; }
    public string? Notes { get; private set; }

    public static TalentNineBoxAssessment Create(
        Guid tenantId,
        Guid companyId,
        string cycleCode,
        Guid employeeId,
        decimal performanceScore,
        decimal potentialScore,
        string performanceTier,
        string potentialTier,
        string boxLabel,
        Guid? assessedByEmployeeId,
        DateTimeOffset assessedAt,
        string? notes = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(cycleCode))
        {
            throw new ArgumentException("Cycle code is required.", nameof(cycleCode));
        }

        var entity = new TalentNineBoxAssessment
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CycleCode = cycleCode.Trim().ToUpperInvariant(),
            EmployeeId = employeeId,
            PerformanceScore = performanceScore,
            PotentialScore = potentialScore,
            PerformanceTier = performanceTier.Trim().ToUpperInvariant(),
            PotentialTier = potentialTier.Trim().ToUpperInvariant(),
            BoxLabel = boxLabel.Trim(),
            AssessedByEmployeeId = assessedByEmployeeId,
            AssessedAt = assessedAt,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
