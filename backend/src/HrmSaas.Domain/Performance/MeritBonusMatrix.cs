using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Performance;

public sealed class MeritBonusMatrix : TenantCompanyEntity
{
    private MeritBonusMatrix()
    {
    }

    public Guid CycleId { get; private set; }
    public string RatingGrade { get; private set; } = string.Empty;
    public decimal MinScore { get; private set; }
    public decimal MaxScore { get; private set; }
    public decimal MeritIncreasePercent { get; private set; }
    public decimal BonusMultiplierPercent { get; private set; }
    public string? Notes { get; private set; }

    public static MeritBonusMatrix Create(
        Guid tenantId,
        Guid companyId,
        Guid cycleId,
        string ratingGrade,
        decimal minScore,
        decimal maxScore,
        decimal meritIncreasePercent,
        decimal bonusMultiplierPercent,
        string? notes,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(ratingGrade))
        {
            throw new ArgumentException("Rating grade is required.", nameof(ratingGrade));
        }

        if (maxScore < minScore)
        {
            throw new ArgumentException("MaxScore cannot be less than MinScore.");
        }

        if (meritIncreasePercent < 0m || bonusMultiplierPercent < 0m)
        {
            throw new ArgumentException("Percentages cannot be negative.");
        }

        var matrix = new MeritBonusMatrix
        {
            TenantId = tenantId,
            CompanyId = companyId,
            CycleId = cycleId,
            RatingGrade = ratingGrade.Trim().ToUpperInvariant(),
            MinScore = minScore,
            MaxScore = maxScore,
            MeritIncreasePercent = meritIncreasePercent,
            BonusMultiplierPercent = bonusMultiplierPercent,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            matrix.Id = id.Value;
        }

        return matrix;
    }
}
