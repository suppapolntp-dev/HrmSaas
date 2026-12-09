namespace HrmSaas.Application.Features.Offboarding;

public interface IOffboardingService
{
    Task<IReadOnlyList<OffboardingEmployeeOptionDto>> GetEmployeeOptionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OffboardingCaseDto>> GetCasesAsync(string? status, CancellationToken cancellationToken = default);
    Task<OffboardingCaseDto> CreateCaseAsync(CreateOffboardingCaseRequest request, CancellationToken cancellationToken = default);
    Task<OffboardingCaseDto> UpdateCaseStatusAsync(Guid id, UpdateOffboardingCaseStatusRequest request, CancellationToken cancellationToken = default);
    Task<OffboardingClearanceItemDto> AddClearanceItemAsync(Guid caseId, CreateClearanceItemRequest request, CancellationToken cancellationToken = default);
    Task<OffboardingClearanceItemDto> UpdateClearanceItemAsync(Guid itemId, UpdateClearanceItemRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RetirementPolicyDto>> GetRetirementPoliciesAsync(bool includeInactive, CancellationToken cancellationToken = default);
    Task<RetirementPolicyDto> CreateRetirementPolicyAsync(CreateRetirementPolicyRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RetirementScheduleDto>> GetRetirementSchedulesAsync(string? status, CancellationToken cancellationToken = default);
    Task<RetirementScheduleDto> CreateRetirementScheduleAsync(CreateRetirementScheduleRequest request, CancellationToken cancellationToken = default);
    Task<RetirementScheduleDto> UpdateRetirementScheduleAsync(Guid id, UpdateRetirementScheduleRequest request, CancellationToken cancellationToken = default);
    Task<RetirementSeveranceEstimateDto> CalculateRetirementSeveranceAsync(Guid employeeId, Guid policyId, DateOnly? asOfDate, CancellationToken cancellationToken = default);
}
