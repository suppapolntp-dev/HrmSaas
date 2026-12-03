using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Assets;
using HrmSaas.Domain.Employees;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Assets;

public sealed class AssetService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public AssetService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<CompanyAssetDto>> GetMyAssetsAsync(CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);
        return await QueryAssetsAsync(null, employee.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<CompanyAssetDto>> GetAssetsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        return await QueryAssetsAsync(status, null, cancellationToken);
    }

    public async Task<CompanyAssetDto> CreateAssetAsync(
        CreateCompanyAssetRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedTag = request.AssetTag.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.CompanyAssets
            .AnyAsync(a => a.AssetTag == normalizedTag, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Asset tag '{normalizedTag}' already exists.");
        }

        var asset = CompanyAsset.Create(
            tenantId,
            companyId,
            normalizedTag,
            request.Name,
            request.Category,
            request.SerialNumber,
            request.PurchaseDate,
            request.PurchaseCost);

        _dbContext.CompanyAssets.Add(asset);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CompanyAssetDto(
            asset.Id,
            asset.AssetTag,
            asset.Name,
            asset.Category,
            asset.SerialNumber,
            asset.PurchaseDate,
            asset.PurchaseCost,
            asset.Status,
            asset.CurrentHolderEmployeeId,
            null);
    }

    public async Task<CompanyAssetDto> AssignAssetAsync(
        Guid assetId,
        AssignAssetRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee actor = await RequireCurrentEmployeeAsync(cancellationToken);

        CompanyAsset asset = await _dbContext.CompanyAssets
            .FirstOrDefaultAsync(a => a.Id == assetId, cancellationToken)
            ?? throw new NotFoundException("Company asset not found.");

        Employee targetEmployee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken)
            ?? throw new NotFoundException("Target employee not found.");

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        var assignResult = asset.AssignTo(targetEmployee.Id, utcNow);
        if (assignResult.IsFailure)
        {
            throw new ConflictException(assignResult.Error.Message);
        }

        var assignment = AssetAssignment.Create(
            tenantId,
            companyId,
            asset.Id,
            targetEmployee.Id,
            actor.Id,
            utcNow,
            request.ExpectedReturnDate,
            request.ConditionOnAssign,
            request.Notes);

        _dbContext.AssetAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CompanyAssetDto(
            asset.Id,
            asset.AssetTag,
            asset.Name,
            asset.Category,
            asset.SerialNumber,
            asset.PurchaseDate,
            asset.PurchaseCost,
            asset.Status,
            asset.CurrentHolderEmployeeId,
            $"{targetEmployee.FirstName} {targetEmployee.LastName}".Trim());
    }

    public async Task<CompanyAssetDto> ReturnAssetAsync(
        Guid assetId,
        ReturnAssetRequest request,
        CancellationToken cancellationToken = default)
    {
        CompanyAsset asset = await _dbContext.CompanyAssets
            .FirstOrDefaultAsync(a => a.Id == assetId, cancellationToken)
            ?? throw new NotFoundException("Company asset not found.");

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        var returnResult = asset.ReturnFromEmployee(request.SendToMaintenance, utcNow);
        if (returnResult.IsFailure)
        {
            throw new ConflictException(returnResult.Error.Message);
        }

        AssetAssignment? activeAssignment = await _dbContext.AssetAssignments
            .Where(a => a.AssetId == asset.Id && a.ReturnedAt == null)
            .OrderByDescending(a => a.AssignedAt)
            .FirstOrDefaultAsync(cancellationToken);

        activeAssignment?.RecordReturn(request.ConditionOnReturn, request.Notes, utcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CompanyAssetDto(
            asset.Id,
            asset.AssetTag,
            asset.Name,
            asset.Category,
            asset.SerialNumber,
            asset.PurchaseDate,
            asset.PurchaseCost,
            asset.Status,
            asset.CurrentHolderEmployeeId,
            null);
    }

    public async Task<IReadOnlyList<AssetAssignmentDto>> GetAssignmentHistoryAsync(
        Guid? assetId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AssetAssignments.AsNoTracking();
        if (assetId.HasValue)
        {
            query = query.Where(a => a.AssetId == assetId.Value);
        }

        List<AssetAssignment> assignments = await query
            .OrderByDescending(a => a.AssignedAt)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, CompanyAsset> assets = await _dbContext.CompanyAssets
            .AsNoTracking()
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        var result = new List<AssetAssignmentDto>(assignments.Count);
        foreach (AssetAssignment item in assignments)
        {
            assets.TryGetValue(item.AssetId, out CompanyAsset? asset);
            employeeNames.TryGetValue(item.EmployeeId, out string? empName);

            result.Add(new AssetAssignmentDto(
                item.Id,
                item.AssetId,
                asset?.AssetTag ?? string.Empty,
                asset?.Name ?? string.Empty,
                item.EmployeeId,
                empName ?? string.Empty,
                item.AssignedAt,
                item.ExpectedReturnDate,
                item.ReturnedAt,
                item.ConditionOnAssign,
                item.ConditionOnReturn,
                item.Notes));
        }

        return result;
    }

    private async Task<IReadOnlyList<CompanyAssetDto>> QueryAssetsAsync(
        string? status,
        Guid? holderEmployeeId,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.CompanyAssets.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(a => a.Status == normalizedStatus);
        }

        if (holderEmployeeId.HasValue)
        {
            query = query.Where(a => a.CurrentHolderEmployeeId == holderEmployeeId.Value);
        }

        List<CompanyAsset> assets = await query
            .OrderBy(a => a.AssetTag)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        var result = new List<CompanyAssetDto>(assets.Count);
        foreach (CompanyAsset asset in assets)
        {
            string? holderName = null;
            if (asset.CurrentHolderEmployeeId.HasValue)
            {
                employeeNames.TryGetValue(asset.CurrentHolderEmployeeId.Value, out holderName);
            }

            result.Add(new CompanyAssetDto(
                asset.Id,
                asset.AssetTag,
                asset.Name,
                asset.Category,
                asset.SerialNumber,
                asset.PurchaseDate,
                asset.PurchaseCost,
                asset.Status,
                asset.CurrentHolderEmployeeId,
                holderName));
        }

        return result;
    }

    private async Task<Employee> RequireCurrentEmployeeAsync(CancellationToken cancellationToken)
    {
        Guid userId = _tenantContext.CurrentUserId
            ?? throw new UnauthorizedException("Authenticated user context is required.");

        return await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Employee profile not found for the current user.");
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        Guid tenantId = _tenantContext.TenantId
            ?? throw new UnauthorizedException("Tenant context is required.");
        Guid companyId = _tenantContext.ActiveCompanyId
            ?? throw new ForbiddenException("Active company context is required.");
        return (tenantId, companyId);
    }
}
