namespace HrmSaas.Application.Features.Platform;

public sealed record SaasPlanDto(
    Guid Id,
    string Code,
    string Name,
    decimal MonthlyPricePerSeat,
    decimal BaseMonthlyFee,
    string Currency,
    int MaxEmployees,
    string IncludedModulesCsv,
    bool IsActive);

public sealed record CreateSaasPlanRequest(
    string Code,
    string Name,
    decimal MonthlyPricePerSeat,
    decimal BaseMonthlyFee,
    string Currency,
    int MaxEmployees,
    string IncludedModulesCsv,
    bool IsActive = true);

public sealed record UpdateSaasPlanRequest(
    string Name,
    decimal MonthlyPricePerSeat,
    decimal BaseMonthlyFee,
    int MaxEmployees,
    string IncludedModulesCsv,
    bool IsActive);

public sealed record TenantSubscriptionDto(
    Guid Id,
    Guid TenantId,
    string TenantCode,
    string TenantName,
    string TenantStatus,
    Guid SaasPlanId,
    string PlanCode,
    string PlanName,
    string Status,
    string BillingCycle,
    DateOnly StartDate,
    DateOnly NextBillingDate,
    int ActiveSeatLimit,
    int ActiveEmployeeCount,
    decimal MonthlyPricePerSeat,
    decimal BaseMonthlyFee,
    string Currency);

public sealed record ProvisionTenantRequest(
    string TenantCode,
    string TenantName,
    string CompanyCode,
    string CompanyLegalName,
    string? TaxId,
    string? SsoEmployerCode,
    Guid SaasPlanId,
    string BillingCycle,
    string SubscriptionStatus);

public sealed record UpdateTenantSubscriptionRequest(
    Guid SaasPlanId,
    string BillingCycle,
    string Status,
    int ActiveSeatLimit);

public sealed record TenantFeatureFlagDto(
    Guid Id,
    Guid TenantId,
    string TenantCode,
    string TenantName,
    string ModuleKey,
    bool IsEnabled,
    string? UpdatedReason,
    DateTimeOffset? UpdatedAt);

public sealed record UpsertTenantFeatureFlagRequest(
    Guid TenantId,
    string ModuleKey,
    bool IsEnabled,
    string? UpdatedReason);

public sealed record TenantBillingSnapshotDto(
    Guid Id,
    Guid TenantId,
    string TenantCode,
    string TenantName,
    Guid SaasPlanId,
    string PlanCode,
    string PlanName,
    string BillingMonth,
    int ActiveEmployeeCount,
    decimal PricePerSeat,
    decimal BaseFee,
    decimal TotalAmount,
    string Currency,
    string Status,
    DateTimeOffset GeneratedAtUtc);

public sealed record GenerateBillingSnapshotRequest(
    Guid TenantId,
    string BillingMonth);

public sealed record UpdateBillingSnapshotStatusRequest(
    string Status);
