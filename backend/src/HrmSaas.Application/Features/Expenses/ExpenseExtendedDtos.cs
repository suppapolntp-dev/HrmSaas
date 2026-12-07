namespace HrmSaas.Application.Features.Expenses;

public sealed record MileagePerDiemRateDto(
    Guid Id,
    string Code,
    string Name,
    string RateType,
    decimal RateAmount,
    string Currency,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool IsActive);

public sealed record CreateMileagePerDiemRateRequest(
    string Code,
    string Name,
    string RateType,
    decimal RateAmount,
    string Currency,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool IsActive = true);

public sealed record CashAdvanceSettlementDto(
    Guid Id,
    decimal TotalSpentAmount,
    decimal RefundedToCompanyAmount,
    decimal ReimbursedToEmployeeAmount,
    DateTimeOffset SettledAtUtc,
    string? Notes);

public sealed record CashAdvanceDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string AdvanceNumber,
    string Purpose,
    decimal RequestedAmount,
    string Currency,
    DateOnly NeededByDate,
    string Status,
    DateTimeOffset? ApprovedAtUtc,
    DateTimeOffset? DisbursedAtUtc,
    string? RejectionReason,
    CashAdvanceSettlementDto? Settlement);

public sealed record RequestCashAdvanceRequest(
    string Purpose,
    decimal RequestedAmount,
    string Currency,
    DateOnly NeededByDate);

public sealed record DecideCashAdvanceRequest(
    bool Approve,
    string? RejectionReason);

public sealed record SettleCashAdvanceRequest(
    decimal TotalSpentAmount,
    string? Notes);
