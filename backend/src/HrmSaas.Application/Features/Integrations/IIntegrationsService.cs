namespace HrmSaas.Application.Features.Integrations;

public interface IIntegrationsService
{
    Task<IntegrationsOptionsDto> GetOptionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SsoProviderConfigDto>> GetSsoConfigsAsync(
        CancellationToken cancellationToken = default);

    Task<SsoProviderConfigDto> UpsertSsoConfigAsync(
        UpsertSsoProviderConfigRequest request,
        CancellationToken cancellationToken = default);

    Task<SsoProviderConfigDto> ToggleSsoConfigAsync(
        Guid id,
        ToggleSsoProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BiometricDeviceDto>> GetBiometricDevicesAsync(
        CancellationToken cancellationToken = default);

    Task<BiometricDeviceDto> CreateBiometricDeviceAsync(
        CreateBiometricDeviceRequest request,
        CancellationToken cancellationToken = default);

    Task<BiometricDeviceDto> SyncBiometricDeviceAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AccountingGlMappingDto>> GetGlMappingsAsync(
        string? targetSystem,
        CancellationToken cancellationToken = default);

    Task<AccountingGlMappingDto> UpsertGlMappingAsync(
        UpsertAccountingGlMappingRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteGlMappingAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AccountingExportLogDto>> GetExportLogsAsync(
        CancellationToken cancellationToken = default);

    Task<AccountingExportLogDto> RunGlExportAsync(
        RunAccountingExportRequest request,
        CancellationToken cancellationToken = default);
}
