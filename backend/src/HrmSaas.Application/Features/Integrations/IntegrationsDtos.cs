namespace HrmSaas.Application.Features.Integrations;

public sealed record IntegrationsBranchOptionDto(
    Guid Id,
    string Code,
    string Name);

public sealed record IntegrationsPayrollPeriodOptionDto(
    Guid Id,
    string PeriodCode,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Status);

public sealed record IntegrationsOptionsDto(
    IReadOnlyList<IntegrationsBranchOptionDto> Branches,
    IReadOnlyList<IntegrationsPayrollPeriodOptionDto> PayrollPeriods,
    IReadOnlyList<string> SsoProviderTypes,
    IReadOnlyList<string> BiometricVendors,
    IReadOnlyList<string> AccountingTargetSystems,
    IReadOnlyList<string> GlEntrySides);

public sealed record SsoProviderConfigDto(
    Guid Id,
    string ProviderType,
    string DisplayName,
    string IssuerUrl,
    string ClientId,
    string? MetadataUrl,
    bool IsEnabled,
    bool AutoProvisionUsers,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record UpsertSsoProviderConfigRequest(
    Guid? Id,
    string ProviderType,
    string DisplayName,
    string IssuerUrl,
    string ClientId,
    string? MetadataUrl,
    bool IsEnabled,
    bool AutoProvisionUsers);

public sealed record ToggleSsoProviderRequest(
    bool IsEnabled);

public sealed record BiometricDeviceDto(
    Guid Id,
    string DeviceCode,
    string DeviceName,
    string Vendor,
    Guid? BranchId,
    string? BranchName,
    string? IpAddress,
    bool IsActive,
    DateTimeOffset? LastSyncAtUtc,
    DateTimeOffset CreatedAt);

public sealed record CreateBiometricDeviceRequest(
    string DeviceCode,
    string DeviceName,
    string Vendor,
    Guid? BranchId,
    string? IpAddress,
    string? WebhookSecret,
    bool IsActive);

public sealed record AccountingGlMappingDto(
    Guid Id,
    string TargetSystem,
    string PayrollComponentCode,
    string GlAccountCode,
    string GlAccountName,
    string EntrySide,
    string? CostCenterCode,
    bool IsActive);

public sealed record UpsertAccountingGlMappingRequest(
    Guid? Id,
    string TargetSystem,
    string PayrollComponentCode,
    string GlAccountCode,
    string GlAccountName,
    string EntrySide,
    string? CostCenterCode,
    bool IsActive);

public sealed record AccountingExportLogDto(
    Guid Id,
    Guid? PayrollPeriodId,
    string TargetSystem,
    string PeriodCode,
    decimal TotalDebit,
    decimal TotalCredit,
    int EntryCount,
    string Status,
    DateTimeOffset ExportedAtUtc,
    Guid? ExportedByUserId);

public sealed record RunAccountingExportRequest(
    Guid PayrollPeriodId,
    string TargetSystem);
