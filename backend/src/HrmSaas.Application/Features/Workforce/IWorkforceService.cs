namespace HrmSaas.Application.Features.Workforce;

public interface IWorkforceService
{
    Task<WorkforceOptionsDto> GetOptionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HeadcountBudgetDto>> GetHeadcountBudgetsAsync(
        int? fiscalYear,
        CancellationToken cancellationToken = default);

    Task<HeadcountBudgetDto> CreateHeadcountBudgetAsync(
        CreateHeadcountBudgetRequest request,
        CancellationToken cancellationToken = default);

    Task<HeadcountBudgetDto> ApproveHeadcountBudgetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task DeleteHeadcountBudgetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KeyPositionDto>> GetKeyPositionsAsync(
        CancellationToken cancellationToken = default);

    Task<KeyPositionDto> CreateKeyPositionAsync(
        CreateKeyPositionRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteKeyPositionAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SuccessionCandidateDto>> GetSuccessionCandidatesAsync(
        Guid? keyPositionId,
        CancellationToken cancellationToken = default);

    Task<SuccessionCandidateDto> CreateSuccessionCandidateAsync(
        CreateSuccessionCandidateRequest request,
        CancellationToken cancellationToken = default);

    Task<SuccessionCandidateDto> UpdateSuccessionCandidateReadinessAsync(
        Guid id,
        UpdateSuccessionCandidateReadinessRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteSuccessionCandidateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TalentNineBoxAssessmentDto>> GetNineBoxAssessmentsAsync(
        string? cycleCode,
        CancellationToken cancellationToken = default);

    Task<TalentNineBoxAssessmentDto> CreateNineBoxAssessmentAsync(
        CreateTalentNineBoxAssessmentRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteNineBoxAssessmentAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InternalJobApplicationDto>> GetInternalJobApplicationsAsync(
        string? status,
        CancellationToken cancellationToken = default);

    Task<InternalJobApplicationDto> CreateInternalJobApplicationAsync(
        CreateInternalJobApplicationRequest request,
        CancellationToken cancellationToken = default);

    Task<InternalJobApplicationDto> UpdateInternalJobApplicationStatusAsync(
        Guid id,
        UpdateInternalJobApplicationStatusRequest request,
        CancellationToken cancellationToken = default);
}
