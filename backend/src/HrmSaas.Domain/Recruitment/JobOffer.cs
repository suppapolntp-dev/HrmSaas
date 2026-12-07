using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Recruitment;

public static class JobOfferStatus
{
    public const string Draft = "DRAFT";
    public const string Sent = "SENT";
    public const string Accepted = "ACCEPTED";
    public const string Declined = "DECLINED";
    public const string Expired = "EXPIRED";
}

public sealed class JobOffer : TenantCompanyEntity
{
    private JobOffer()
    {
    }

    public Guid JobApplicationId { get; private set; }
    public string OfferNumber { get; private set; } = string.Empty;
    public Guid PositionId { get; private set; }
    public decimal OfferedBaseSalary { get; private set; }
    public string Currency { get; private set; } = "THB";
    public DateOnly ProposedStartDate { get; private set; }
    public DateOnly ExpiresAtDate { get; private set; }
    public string PreboardingToken { get; private set; } = string.Empty;
    public string Status { get; private set; } = JobOfferStatus.Draft;
    public DateTimeOffset? SentAtUtc { get; private set; }
    public DateTimeOffset? RespondedAtUtc { get; private set; }
    public string? CandidateNotes { get; private set; }
    public uint RowVersion { get; private set; }

    public static JobOffer Create(
        Guid tenantId,
        Guid companyId,
        Guid jobApplicationId,
        string offerNumber,
        Guid positionId,
        decimal offeredBaseSalary,
        string currency,
        DateOnly proposedStartDate,
        DateOnly expiresAtDate,
        string preboardingToken,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(offerNumber))
        {
            throw new ArgumentException("Offer number is required.", nameof(offerNumber));
        }

        if (offeredBaseSalary <= 0m)
        {
            throw new ArgumentException("Offered salary must be greater than zero.", nameof(offeredBaseSalary));
        }

        if (expiresAtDate > proposedStartDate)
        {
            // Allowed or not, just ensure valid non-empty token
        }

        var offer = new JobOffer
        {
            TenantId = tenantId,
            CompanyId = companyId,
            JobApplicationId = jobApplicationId,
            OfferNumber = offerNumber.Trim().ToUpperInvariant(),
            PositionId = positionId,
            OfferedBaseSalary = offeredBaseSalary,
            Currency = string.IsNullOrWhiteSpace(currency) ? "THB" : currency.Trim().ToUpperInvariant(),
            ProposedStartDate = proposedStartDate,
            ExpiresAtDate = expiresAtDate,
            PreboardingToken = string.IsNullOrWhiteSpace(preboardingToken)
                ? Guid.NewGuid().ToString("N")
                : preboardingToken.Trim(),
            Status = JobOfferStatus.Draft
        };

        if (id.HasValue)
        {
            offer.Id = id.Value;
        }

        return offer;
    }

    public Result Send(DateTimeOffset utcNow)
    {
        if (Status != JobOfferStatus.Draft)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidOfferTransition);
        }

        Status = JobOfferStatus.Sent;
        SentAtUtc = utcNow;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Respond(bool accept, string? notes, DateTimeOffset utcNow)
    {
        if (Status != JobOfferStatus.Sent)
        {
            return Result.Failure(DomainErrors.Recruitment.InvalidOfferTransition);
        }

        Status = accept ? JobOfferStatus.Accepted : JobOfferStatus.Declined;
        RespondedAtUtc = utcNow;
        CandidateNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
