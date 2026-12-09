using System.Security.Cryptography;
using System.Text;
using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Integrations;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Payroll;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Integrations;

public sealed class IntegrationsService : IIntegrationsService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public IntegrationsService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IntegrationsOptionsDto> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        List<IntegrationsBranchOptionDto> branches = await _dbContext.Branches
            .AsNoTracking()
            .OrderBy(x => x.Code)
            .Select(x => new IntegrationsBranchOptionDto(x.Id, x.Code, x.Name))
            .ToListAsync(cancellationToken);

        List<IntegrationsPayrollPeriodOptionDto> payrollPeriods = await _dbContext.PayrollPeriods
            .AsNoTracking()
            .OrderByDescending(x => x.PeriodStart)
            .Select(x => new IntegrationsPayrollPeriodOptionDto(
                x.Id,
                x.PeriodCode,
                x.PeriodStart,
                x.PeriodEnd,
                x.Status))
            .ToListAsync(cancellationToken);

        return new IntegrationsOptionsDto(
            branches,
            payrollPeriods,
            [SsoProviderType.Oidc, SsoProviderType.Saml],
            [BiometricVendor.ZkTeco, BiometricVendor.Hip, BiometricVendor.Other],
            [AccountingTargetSystem.FlowAccount, AccountingTargetSystem.Sap, AccountingTargetSystem.Xero],
            [GlEntrySide.Debit, GlEntrySide.Credit]);
    }

    public async Task<IReadOnlyList<SsoProviderConfigDto>> GetSsoConfigsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SsoProviderConfigs
            .AsNoTracking()
            .OrderBy(x => x.DisplayName)
            .Select(x => new SsoProviderConfigDto(
                x.Id,
                x.ProviderType,
                x.DisplayName,
                x.IssuerUrl,
                x.ClientId,
                x.MetadataUrl,
                x.IsEnabled,
                x.AutoProvisionUsers,
                x.CreatedAt,
                x.UpdatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<SsoProviderConfigDto> UpsertSsoConfigAsync(
        UpsertSsoProviderConfigRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        DateTimeOffset utcNow = DateTimeOffset.UtcNow;

        if (request.Id.HasValue && request.Id.Value != Guid.Empty)
        {
            SsoProviderConfig? existing = await _dbContext.SsoProviderConfigs
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value, cancellationToken);

            if (existing is null)
            {
                throw new NotFoundException($"SSO provider config '{request.Id.Value}' was not found.");
            }

            try
            {
                existing.Update(
                    request.DisplayName,
                    request.IssuerUrl,
                    request.ClientId,
                    request.MetadataUrl,
                    request.IsEnabled,
                    request.AutoProvisionUsers,
                    utcNow);
            }
            catch (ArgumentException ex)
            {
                throw CreateValidationException(nameof(request), ex.Message);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapSsoConfig(existing);
        }

        SsoProviderConfig created;
        try
        {
            created = SsoProviderConfig.Create(
                tenantId,
                companyId,
                request.ProviderType,
                request.DisplayName,
                request.IssuerUrl,
                request.ClientId,
                request.MetadataUrl,
                request.IsEnabled,
                request.AutoProvisionUsers);
        }
        catch (ArgumentException ex)
        {
            throw CreateValidationException(nameof(request), ex.Message);
        }

        _dbContext.SsoProviderConfigs.Add(created);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapSsoConfig(created);
    }

    public async Task<SsoProviderConfigDto> ToggleSsoConfigAsync(
        Guid id,
        ToggleSsoProviderRequest request,
        CancellationToken cancellationToken = default)
    {
        SsoProviderConfig? existing = await _dbContext.SsoProviderConfigs
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (existing is null)
        {
            throw new NotFoundException($"SSO provider config '{id}' was not found.");
        }

        existing.SetEnabled(request.IsEnabled, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapSsoConfig(existing);
    }

    public async Task<IReadOnlyList<BiometricDeviceDto>> GetBiometricDevicesAsync(
        CancellationToken cancellationToken = default)
    {
        return await (
            from d in _dbContext.BiometricDevices.AsNoTracking()
            join b in _dbContext.Branches.AsNoTracking() on d.BranchId equals b.Id into branchJoin
            from branch in branchJoin.DefaultIfEmpty()
            orderby d.DeviceCode
            select new BiometricDeviceDto(
                d.Id,
                d.DeviceCode,
                d.DeviceName,
                d.Vendor,
                d.BranchId,
                branch != null ? branch.Name : null,
                d.IpAddress,
                d.IsActive,
                d.LastSyncAtUtc,
                d.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<BiometricDeviceDto> CreateBiometricDeviceAsync(
        CreateBiometricDeviceRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        string normalizedCode = (request.DeviceCode ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            throw CreateValidationException(nameof(request.DeviceCode), "Device code is required.");
        }

        bool duplicateCode = await _dbContext.BiometricDevices
            .AsNoTracking()
            .AnyAsync(x => x.DeviceCode == normalizedCode, cancellationToken);
        if (duplicateCode)
        {
            throw new ConflictException($"Biometric device code '{normalizedCode}' already exists.");
        }

        string? branchName = null;
        if (request.BranchId.HasValue)
        {
            Branch? branch = await _dbContext.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.BranchId.Value, cancellationToken);
            if (branch is null)
            {
                throw new NotFoundException($"Branch '{request.BranchId.Value}' was not found.");
            }
            branchName = branch.Name;
        }

        string rawSecret = string.IsNullOrWhiteSpace(request.WebhookSecret)
            ? Guid.NewGuid().ToString("N")
            : request.WebhookSecret.Trim();
        string secretHash = ComputeSha256Hex(rawSecret);

        BiometricDevice device;
        try
        {
            device = BiometricDevice.Create(
                tenantId,
                companyId,
                normalizedCode,
                request.DeviceName,
                request.Vendor,
                request.BranchId,
                request.IpAddress,
                secretHash,
                request.IsActive);
        }
        catch (ArgumentException ex)
        {
            throw CreateValidationException(nameof(request), ex.Message);
        }

        _dbContext.BiometricDevices.Add(device);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new BiometricDeviceDto(
            device.Id,
            device.DeviceCode,
            device.DeviceName,
            device.Vendor,
            device.BranchId,
            branchName,
            device.IpAddress,
            device.IsActive,
            device.LastSyncAtUtc,
            device.CreatedAt);
    }

    public async Task<BiometricDeviceDto> SyncBiometricDeviceAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        BiometricDevice? device = await _dbContext.BiometricDevices
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (device is null)
        {
            throw new NotFoundException($"Biometric device '{id}' was not found.");
        }

        device.MarkSynced(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        string? branchName = null;
        if (device.BranchId.HasValue)
        {
            branchName = await _dbContext.Branches
                .AsNoTracking()
                .Where(x => x.Id == device.BranchId.Value)
                .Select(x => x.Name)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return new BiometricDeviceDto(
            device.Id,
            device.DeviceCode,
            device.DeviceName,
            device.Vendor,
            device.BranchId,
            branchName,
            device.IpAddress,
            device.IsActive,
            device.LastSyncAtUtc,
            device.CreatedAt);
    }

    public async Task<IReadOnlyList<AccountingGlMappingDto>> GetGlMappingsAsync(
        string? targetSystem,
        CancellationToken cancellationToken = default)
    {
        IQueryable<AccountingGlMapping> query = _dbContext.AccountingGlMappings.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(targetSystem))
        {
            string normalizedSystem = targetSystem.Trim().ToUpperInvariant();
            query = query.Where(x => x.TargetSystem == normalizedSystem);
        }

        return await query
            .OrderBy(x => x.TargetSystem)
            .ThenBy(x => x.PayrollComponentCode)
            .Select(x => new AccountingGlMappingDto(
                x.Id,
                x.TargetSystem,
                x.PayrollComponentCode,
                x.GlAccountCode,
                x.GlAccountName,
                x.EntrySide,
                x.CostCenterCode,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<AccountingGlMappingDto> UpsertGlMappingAsync(
        UpsertAccountingGlMappingRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        DateTimeOffset utcNow = DateTimeOffset.UtcNow;

        if (request.Id.HasValue && request.Id.Value != Guid.Empty)
        {
            AccountingGlMapping? existing = await _dbContext.AccountingGlMappings
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value, cancellationToken);

            if (existing is null)
            {
                throw new NotFoundException($"Accounting GL mapping '{request.Id.Value}' was not found.");
            }

            try
            {
                existing.Update(
                    request.GlAccountCode,
                    request.GlAccountName,
                    request.EntrySide,
                    request.CostCenterCode,
                    request.IsActive,
                    utcNow);
            }
            catch (ArgumentException ex)
            {
                throw CreateValidationException(nameof(request), ex.Message);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapGlMapping(existing);
        }

        string normalizedSystem = (request.TargetSystem ?? string.Empty).Trim().ToUpperInvariant();
        string normalizedComponent = (request.PayrollComponentCode ?? string.Empty).Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.AccountingGlMappings
            .AsNoTracking()
            .AnyAsync(
                x => x.TargetSystem == normalizedSystem && x.PayrollComponentCode == normalizedComponent,
                cancellationToken);
        if (duplicate)
        {
            throw new ConflictException(
                $"GL mapping for '{normalizedSystem}' and component '{normalizedComponent}' already exists.");
        }

        AccountingGlMapping created;
        try
        {
            created = AccountingGlMapping.Create(
                tenantId,
                companyId,
                normalizedSystem,
                normalizedComponent,
                request.GlAccountCode,
                request.GlAccountName,
                request.EntrySide,
                request.CostCenterCode,
                request.IsActive);
        }
        catch (ArgumentException ex)
        {
            throw CreateValidationException(nameof(request), ex.Message);
        }

        _dbContext.AccountingGlMappings.Add(created);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapGlMapping(created);
    }

    public async Task DeleteGlMappingAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        AccountingGlMapping? existing = await _dbContext.AccountingGlMappings
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (existing is null)
        {
            throw new NotFoundException($"Accounting GL mapping '{id}' was not found.");
        }

        existing.SoftDelete(_tenantContext.CurrentUserId, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AccountingExportLogDto>> GetExportLogsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.AccountingExportLogs
            .AsNoTracking()
            .OrderByDescending(x => x.ExportedAtUtc)
            .Select(x => new AccountingExportLogDto(
                x.Id,
                x.PayrollPeriodId,
                x.TargetSystem,
                x.PeriodCode,
                x.TotalDebit,
                x.TotalCredit,
                x.EntryCount,
                x.Status,
                x.ExportedAtUtc,
                x.ExportedByUserId))
            .ToListAsync(cancellationToken);
    }

    public async Task<AccountingExportLogDto> RunGlExportAsync(
        RunAccountingExportRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        string normalizedSystem = (request.TargetSystem ?? string.Empty).Trim().ToUpperInvariant();
        if (normalizedSystem != AccountingTargetSystem.Sap &&
            normalizedSystem != AccountingTargetSystem.Xero &&
            normalizedSystem != AccountingTargetSystem.FlowAccount)
        {
            throw CreateValidationException(nameof(request.TargetSystem), "Invalid accounting target system.");
        }

        PayrollPeriod? period = await _dbContext.PayrollPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PayrollPeriodId, cancellationToken);
        if (period is null)
        {
            throw new NotFoundException($"Payroll period '{request.PayrollPeriodId}' was not found.");
        }

        List<AccountingGlMapping> activeMappings = await _dbContext.AccountingGlMappings
            .AsNoTracking()
            .Where(x => x.TargetSystem == normalizedSystem && x.IsActive)
            .ToListAsync(cancellationToken);

        if (activeMappings.Count == 0)
        {
            throw CreateValidationException(
                nameof(request.TargetSystem),
                $"No active GL mappings configured for '{normalizedSystem}'.");
        }

        List<Payslip> payslips = await _dbContext.Payslips
            .AsNoTracking()
            .Where(x => x.PayrollPeriodId == period.Id)
            .ToListAsync(cancellationToken);

        decimal totalGross = 0m;
        decimal totalDeductions = 0m;
        decimal totalSso = 0m;
        decimal totalTax = 0m;
        decimal totalNetPay = 0m;

        foreach (Payslip slip in payslips)
        {
            totalGross += slip.GrossIncome;
            totalDeductions += slip.TotalDeductions;
            totalSso += slip.SsoEmployeeAmount;
            totalTax += slip.WithholdingTaxAmount;
            totalNetPay += slip.NetPay;
        }

        decimal totalDebit = 0m;
        decimal totalCredit = 0m;
        int entryCount = 0;

        foreach (AccountingGlMapping mapping in activeMappings)
        {
            decimal amount = ResolveComponentAmount(
                mapping.PayrollComponentCode,
                totalGross,
                totalDeductions,
                totalSso,
                totalTax,
                totalNetPay);

            if (amount <= 0m)
            {
                continue;
            }

            if (mapping.EntrySide == GlEntrySide.Debit)
            {
                totalDebit += amount;
            }
            else
            {
                totalCredit += amount;
            }

            entryCount += payslips.Count;
        }

        string status = payslips.Count > 0 && entryCount > 0
            ? AccountingExportStatus.Exported
            : AccountingExportStatus.Generated;

        AccountingExportLog log = AccountingExportLog.Create(
            tenantId,
            companyId,
            period.Id,
            normalizedSystem,
            period.PeriodCode,
            totalDebit,
            totalCredit,
            entryCount,
            status,
            DateTimeOffset.UtcNow,
            _tenantContext.CurrentUserId);

        _dbContext.AccountingExportLogs.Add(log);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AccountingExportLogDto(
            log.Id,
            log.PayrollPeriodId,
            log.TargetSystem,
            log.PeriodCode,
            log.TotalDebit,
            log.TotalCredit,
            log.EntryCount,
            log.Status,
            log.ExportedAtUtc,
            log.ExportedByUserId);
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private static decimal ResolveComponentAmount(
        string componentCode,
        decimal totalGross,
        decimal totalDeductions,
        decimal totalSso,
        decimal totalTax,
        decimal totalNetPay)
    {
        return componentCode switch
        {
            "BASE_SALARY" or "GROSS_INCOME" => totalGross,
            "TOTAL_DEDUCTIONS" => totalDeductions,
            "SSO_EMPLOYEE" => totalSso,
            "WITHHOLDING_TAX" => totalTax,
            "NET_PAY_PAYABLE" or "NET_PAY" => totalNetPay,
            _ => 0m
        };
    }

    private static string ComputeSha256Hex(string input)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static ValidationAppException CreateValidationException(string key, string message)
    {
        return new ValidationAppException(
            new Dictionary<string, string[]> { { key, [message] } },
            message);
    }

    private static SsoProviderConfigDto MapSsoConfig(SsoProviderConfig entity)
    {
        return new SsoProviderConfigDto(
            entity.Id,
            entity.ProviderType,
            entity.DisplayName,
            entity.IssuerUrl,
            entity.ClientId,
            entity.MetadataUrl,
            entity.IsEnabled,
            entity.AutoProvisionUsers,
            entity.CreatedAt,
            entity.UpdatedAt);
    }

    private static AccountingGlMappingDto MapGlMapping(AccountingGlMapping entity)
    {
        return new AccountingGlMappingDto(
            entity.Id,
            entity.TargetSystem,
            entity.PayrollComponentCode,
            entity.GlAccountCode,
            entity.GlAccountName,
            entity.EntrySide,
            entity.CostCenterCode,
            entity.IsActive);
    }
}
