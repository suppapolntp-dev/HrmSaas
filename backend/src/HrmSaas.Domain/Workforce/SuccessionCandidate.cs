using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Workforce;

public static class SuccessionReadiness
{
    public const string ReadyNow = "READY_NOW";
    public const string OneToTwoYears = "ONE_TO_TWO_YEARS";
    public const string ThreePlusYears = "THREE_PLUS_YEARS";
}

public static class SuccessionCandidateStatus
{
    public const string Nominated = "NOMINATED";
    public const string Developing = "DEVELOPING";
    public const string Ready = "READY";
    public const string Promoted = "PROMOTED";
    public const string Removed = "REMOVED";
}

public sealed class SuccessionCandidate : TenantCompanyEntity
{
    private SuccessionCandidate()
    {
    }

    public Guid KeyPositionId { get; private set; }
    public Guid CandidateEmployeeId { get; private set; }
    public string ReadinessLevel { get; private set; } = SuccessionReadiness.OneToTwoYears;
    public int RankingOrder { get; private set; }
    public string? DevelopmentNotes { get; private set; }
    public string Status { get; private set; } = SuccessionCandidateStatus.Nominated;

    public static SuccessionCandidate Create(
        Guid tenantId,
        Guid companyId,
        Guid keyPositionId,
        Guid candidateEmployeeId,
        string readinessLevel,
        int rankingOrder,
        string? developmentNotes = null,
        Guid? id = null)
    {
        if (rankingOrder < 1)
        {
            throw new ArgumentException("Ranking order must be >= 1.", nameof(rankingOrder));
        }

        var entity = new SuccessionCandidate
        {
            TenantId = tenantId,
            CompanyId = companyId,
            KeyPositionId = keyPositionId,
            CandidateEmployeeId = candidateEmployeeId,
            ReadinessLevel = readinessLevel.Trim().ToUpperInvariant(),
            RankingOrder = rankingOrder,
            DevelopmentNotes = string.IsNullOrWhiteSpace(developmentNotes) ? null : developmentNotes.Trim(),
            Status = SuccessionCandidateStatus.Nominated
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void UpdateReadiness(string readinessLevel, string status, string? notes, DateTimeOffset utcNow)
    {
        ReadinessLevel = readinessLevel.Trim().ToUpperInvariant();
        Status = status.Trim().ToUpperInvariant();
        DevelopmentNotes = string.IsNullOrWhiteSpace(notes) ? DevelopmentNotes : notes.Trim();
        UpdatedAt = utcNow;
    }
}
