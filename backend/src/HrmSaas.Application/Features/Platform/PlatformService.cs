using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Platform;

public sealed class PlatformService : IPlatformService
{
    private readonly IAppDbContext _dbContext;

    public PlatformService(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SaasPlanDto>> GetPlansAsync(CancellationToken cancellationToken = default)
    {
        List<SaasPlan> plans = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.MonthlyPricePerSeat)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        List<SaasPlanDto> result = new(plans.Count);
        foreach (SaasPlan plan in plans)
        {
            result.Add(MapPlanDto(plan));
        }

        return result;
    }

    public async Task<SaasPlanDto> CreatePlanAsync(
        CreateSaasPlanRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedCode = request.Code?.Trim().ToUpperInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["code"] = ["Plan code is required."]
            });
        }

        bool duplicate = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"SaaS plan with code '{normalizedCode}' already exists.");
        }

        SaasPlan entity;
        try
        {
            entity = SaasPlan.Create(
                normalizedCode,
                request.Name,
                request.MonthlyPricePerSeat,
                request.BaseMonthlyFee,
                request.Currency,
                request.MaxEmployees,
                request.IncludedModulesCsv,
                request.IsActive);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["plan"] = [ex.Message]
            });
        }

        _dbContext.SaasPlans.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapPlanDto(entity);
    }

    public async Task<SaasPlanDto> UpdatePlanAsync(
        Guid id,
        UpdateSaasPlanRequest request,
        CancellationToken cancellationToken = default)
    {
        SaasPlan entity = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken)
            ?? throw new NotFoundException($"SaaS plan '{id}' was not found.");

        try
        {
            entity.Update(
                request.Name,
                request.MonthlyPricePerSeat,
                request.BaseMonthlyFee,
                request.MaxEmployees,
                request.IncludedModulesCsv,
                request.IsActive,
                DateTimeOffset.UtcNow);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["plan"] = [ex.Message]
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapPlanDto(entity);
    }

    public async Task<IReadOnlyList<TenantSubscriptionDto>> GetTenantSubscriptionsAsync(
        CancellationToken cancellationToken = default)
    {
        List<TenantSubscription> subscriptions = await _dbContext.TenantSubscriptions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .ToListAsync(cancellationToken);

        List<Tenant> tenants = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        List<SaasPlan> plans = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var employeeCounts = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                        (x.EmploymentStatus == EmploymentStatus.Active ||
                         x.EmploymentStatus == EmploymentStatus.Probation))
            .GroupBy(x => x.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        Dictionary<Guid, Tenant> tenantById = tenants.ToDictionary(t => t.Id);
        Dictionary<Guid, SaasPlan> planById = plans.ToDictionary(p => p.Id);
        Dictionary<Guid, int> countByTenantId = employeeCounts.ToDictionary(c => c.TenantId, c => c.Count);

        List<TenantSubscriptionDto> result = new(subscriptions.Count);
        foreach (TenantSubscription sub in subscriptions)
        {
            tenantById.TryGetValue(sub.TenantId, out Tenant? tenant);
            planById.TryGetValue(sub.SaasPlanId, out SaasPlan? plan);
            countByTenantId.TryGetValue(sub.TenantId, out int activeCount);

            result.Add(new TenantSubscriptionDto(
                sub.Id,
                sub.TenantId,
                tenant?.Code ?? "-",
                tenant?.Name ?? "Unknown Tenant",
                tenant?.Status ?? TenantStatus.Active,
                sub.SaasPlanId,
                plan?.Code ?? "-",
                plan?.Name ?? "Unknown Plan",
                sub.Status,
                sub.BillingCycle,
                sub.StartDate,
                sub.NextBillingDate,
                sub.ActiveSeatLimit,
                activeCount,
                plan?.MonthlyPricePerSeat ?? 0m,
                plan?.BaseMonthlyFee ?? 0m,
                plan?.Currency ?? "THB"));
        }

        return result
            .OrderBy(x => x.TenantName)
            .ToList();
    }

    public async Task<TenantSubscriptionDto> ProvisionTenantAsync(
        ProvisionTenantRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedTenantCode = request.TenantCode?.Trim().ToUpperInvariant() ?? string.Empty;
        string normalizedCompanyCode = request.CompanyCode?.Trim().ToUpperInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedTenantCode) ||
            string.IsNullOrWhiteSpace(request.TenantName) ||
            string.IsNullOrWhiteSpace(normalizedCompanyCode) ||
            string.IsNullOrWhiteSpace(request.CompanyLegalName))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["tenant"] = ["Tenant code, tenant name, company code, and company legal name are required."]
            });
        }

        bool tenantExists = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AnyAsync(x => x.Code == normalizedTenantCode, cancellationToken);
        if (tenantExists)
        {
            throw new ConflictException($"Tenant with code '{normalizedTenantCode}' already exists.");
        }

        SaasPlan plan = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == request.SaasPlanId && !x.IsDeleted, cancellationToken)
            ?? throw new NotFoundException($"SaaS plan '{request.SaasPlanId}' was not found.");

        if (!plan.IsActive)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["saasPlanId"] = ["Selected SaaS plan is inactive."]
            });
        }

        string normalizedSubStatus = string.IsNullOrWhiteSpace(request.SubscriptionStatus)
            ? SubscriptionStatus.Active
            : request.SubscriptionStatus.Trim().ToUpperInvariant();

        string tenantStatus = normalizedSubStatus == SubscriptionStatus.Trial
            ? TenantStatus.Trial
            : normalizedSubStatus == SubscriptionStatus.Suspended
                ? TenantStatus.Suspended
                : TenantStatus.Active;

        string normalizedCycle = string.IsNullOrWhiteSpace(request.BillingCycle)
            ? BillingCycleType.Monthly
            : request.BillingCycle.Trim().ToUpperInvariant();

        DateOnly startDate = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly nextBillingDate = normalizedCycle == BillingCycleType.Annual
            ? startDate.AddYears(1)
            : startDate.AddMonths(1);

        Tenant tenant;
        Company company;
        TenantSubscription subscription;
        List<TenantFeatureFlag> flags = [];

        try
        {
            tenant = Tenant.Create(
                normalizedTenantCode,
                request.TenantName,
                plan.Code,
                tenantStatus);

            company = Company.Create(
                tenant.Id,
                normalizedCompanyCode,
                request.CompanyLegalName,
                request.TaxId ?? string.Empty,
                request.SsoEmployerCode ?? string.Empty,
                plan.Currency);

            subscription = TenantSubscription.Create(
                tenant.Id,
                plan.Id,
                normalizedSubStatus,
                normalizedCycle,
                startDate,
                nextBillingDate,
                plan.MaxEmployees);

            string[] moduleTokens = plan.IncludedModulesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries);
            HashSet<string> seenModules = new(StringComparer.OrdinalIgnoreCase);

            foreach (string rawToken in moduleTokens)
            {
                string moduleKey = rawToken.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(moduleKey) || !seenModules.Add(moduleKey))
                {
                    continue;
                }

                flags.Add(TenantFeatureFlag.Create(
                    tenant.Id,
                    moduleKey,
                    true,
                    $"Provisioned from {plan.Name}"));
            }
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["provision"] = [ex.Message]
            });
        }

        _dbContext.Tenants.Add(tenant);
        _dbContext.Companies.Add(company);
        _dbContext.TenantSubscriptions.Add(subscription);
        if (flags.Count > 0)
        {
            _dbContext.TenantFeatureFlags.AddRange(flags);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new TenantSubscriptionDto(
            subscription.Id,
            tenant.Id,
            tenant.Code,
            tenant.Name,
            tenant.Status,
            plan.Id,
            plan.Code,
            plan.Name,
            subscription.Status,
            subscription.BillingCycle,
            subscription.StartDate,
            subscription.NextBillingDate,
            subscription.ActiveSeatLimit,
            0,
            plan.MonthlyPricePerSeat,
            plan.BaseMonthlyFee,
            plan.Currency);
    }

    public async Task<TenantSubscriptionDto> UpdateTenantSubscriptionAsync(
        Guid id,
        UpdateTenantSubscriptionRequest request,
        CancellationToken cancellationToken = default)
    {
        TenantSubscription subscription = await _dbContext.TenantSubscriptions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken)
            ?? throw new NotFoundException($"Tenant subscription '{id}' was not found.");

        SaasPlan plan = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == request.SaasPlanId && !x.IsDeleted, cancellationToken)
            ?? throw new NotFoundException($"SaaS plan '{request.SaasPlanId}' was not found.");

        Tenant tenant = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == subscription.TenantId, cancellationToken)
            ?? throw new NotFoundException($"Tenant '{subscription.TenantId}' was not found.");

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;

        try
        {
            subscription.ChangePlan(plan.Id, request.ActiveSeatLimit, request.BillingCycle, utcNow);
            subscription.ChangeStatus(request.Status, utcNow);
            tenant.UpdateProfile(tenant.Name, plan.Code);

            if (subscription.Status == SubscriptionStatus.Suspended)
            {
                tenant.ChangeStatus(TenantStatus.Suspended);
            }
            else if (subscription.Status == SubscriptionStatus.Trial)
            {
                tenant.ChangeStatus(TenantStatus.Trial);
            }
            else
            {
                tenant.ChangeStatus(TenantStatus.Active);
            }
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["subscription"] = [ex.Message]
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        int activeCount = await CountActiveEmployeesForTenantAsync(tenant.Id, cancellationToken);

        return new TenantSubscriptionDto(
            subscription.Id,
            tenant.Id,
            tenant.Code,
            tenant.Name,
            tenant.Status,
            plan.Id,
            plan.Code,
            plan.Name,
            subscription.Status,
            subscription.BillingCycle,
            subscription.StartDate,
            subscription.NextBillingDate,
            subscription.ActiveSeatLimit,
            activeCount,
            plan.MonthlyPricePerSeat,
            plan.BaseMonthlyFee,
            plan.Currency);
    }

    public async Task<IReadOnlyList<TenantFeatureFlagDto>> GetFeatureFlagsAsync(
        Guid? tenantId = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TenantFeatureFlag> query = _dbContext.TenantFeatureFlags
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            query = query.Where(x => x.TenantId == tenantId.Value);
        }

        List<TenantFeatureFlag> flags = await query.ToListAsync(cancellationToken);
        List<Tenant> tenants = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        Dictionary<Guid, Tenant> tenantById = tenants.ToDictionary(t => t.Id);

        List<TenantFeatureFlagDto> result = new(flags.Count);
        foreach (TenantFeatureFlag flag in flags)
        {
            tenantById.TryGetValue(flag.TenantId, out Tenant? tenant);
            result.Add(new TenantFeatureFlagDto(
                flag.Id,
                flag.TenantId,
                tenant?.Code ?? "-",
                tenant?.Name ?? "Unknown Tenant",
                flag.ModuleKey,
                flag.IsEnabled,
                flag.UpdatedReason,
                flag.UpdatedAt ?? flag.CreatedAt));
        }

        return result
            .OrderBy(x => x.TenantName)
            .ThenBy(x => x.ModuleKey)
            .ToList();
    }

    public async Task<TenantFeatureFlagDto> UpsertFeatureFlagAsync(
        UpsertTenantFeatureFlagRequest request,
        CancellationToken cancellationToken = default)
    {
        Tenant tenant = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.TenantId, cancellationToken)
            ?? throw new NotFoundException($"Tenant '{request.TenantId}' was not found.");

        string normalizedKey = request.ModuleKey?.Trim().ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedKey))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["moduleKey"] = ["Module key is required."]
            });
        }

        TenantFeatureFlag? existing = await _dbContext.TenantFeatureFlags
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                x => !x.IsDeleted && x.TenantId == request.TenantId && x.ModuleKey == normalizedKey,
                cancellationToken);

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;

        if (existing is not null)
        {
            existing.SetEnabled(request.IsEnabled, request.UpdatedReason, utcNow);
        }
        else
        {
            existing = TenantFeatureFlag.Create(
                request.TenantId,
                normalizedKey,
                request.IsEnabled,
                request.UpdatedReason);
            _dbContext.TenantFeatureFlags.Add(existing);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new TenantFeatureFlagDto(
            existing.Id,
            tenant.Id,
            tenant.Code,
            tenant.Name,
            existing.ModuleKey,
            existing.IsEnabled,
            existing.UpdatedReason,
            existing.UpdatedAt ?? existing.CreatedAt);
    }

    public async Task<IReadOnlyList<TenantBillingSnapshotDto>> GetBillingSnapshotsAsync(
        Guid? tenantId = null,
        string? billingMonth = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TenantBillingSnapshot> query = _dbContext.TenantBillingSnapshots
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            query = query.Where(x => x.TenantId == tenantId.Value);
        }

        if (!string.IsNullOrWhiteSpace(billingMonth))
        {
            string trimmedMonth = billingMonth.Trim();
            query = query.Where(x => x.BillingMonth == trimmedMonth);
        }

        List<TenantBillingSnapshot> snapshots = await query
            .OrderByDescending(x => x.BillingMonth)
            .ThenByDescending(x => x.GeneratedAtUtc)
            .ToListAsync(cancellationToken);

        List<Tenant> tenants = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        List<SaasPlan> plans = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, Tenant> tenantById = tenants.ToDictionary(t => t.Id);
        Dictionary<Guid, SaasPlan> planById = plans.ToDictionary(p => p.Id);

        List<TenantBillingSnapshotDto> result = new(snapshots.Count);
        foreach (TenantBillingSnapshot snap in snapshots)
        {
            tenantById.TryGetValue(snap.TenantId, out Tenant? tenant);
            planById.TryGetValue(snap.SaasPlanId, out SaasPlan? plan);
            result.Add(MapBillingSnapshotDto(snap, tenant, plan));
        }

        return result;
    }

    public async Task<TenantBillingSnapshotDto> GenerateBillingSnapshotAsync(
        GenerateBillingSnapshotRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedMonth = request.BillingMonth?.Trim() ?? string.Empty;
        if (normalizedMonth.Length != 7 || normalizedMonth[4] != '-')
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["billingMonth"] = ["Billing month must be in YYYY-MM format."]
            });
        }

        Tenant tenant = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.TenantId, cancellationToken)
            ?? throw new NotFoundException($"Tenant '{request.TenantId}' was not found.");

        TenantSubscription subscription = await _dbContext.TenantSubscriptions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId == request.TenantId, cancellationToken)
            ?? throw new NotFoundException($"Active subscription for tenant '{tenant.Code}' was not found.");

        SaasPlan plan = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == subscription.SaasPlanId, cancellationToken)
            ?? throw new NotFoundException($"SaaS plan '{subscription.SaasPlanId}' was not found.");

        bool alreadyExists = await _dbContext.TenantBillingSnapshots
            .IgnoreQueryFilters()
            .AnyAsync(
                x => !x.IsDeleted && x.TenantId == request.TenantId && x.BillingMonth == normalizedMonth,
                cancellationToken);
        if (alreadyExists)
        {
            throw new ConflictException($"Billing snapshot for '{tenant.Code}' in '{normalizedMonth}' already exists.");
        }

        int activeCount = await CountActiveEmployeesForTenantAsync(request.TenantId, cancellationToken);

        TenantBillingSnapshot snapshot = TenantBillingSnapshot.Create(
            tenant.Id,
            plan.Id,
            normalizedMonth,
            activeCount,
            plan.MonthlyPricePerSeat,
            plan.BaseMonthlyFee,
            plan.Currency,
            BillingSnapshotStatus.Draft,
            DateTimeOffset.UtcNow);

        _dbContext.TenantBillingSnapshots.Add(snapshot);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapBillingSnapshotDto(snapshot, tenant, plan);
    }

    public async Task<TenantBillingSnapshotDto> UpdateBillingSnapshotStatusAsync(
        Guid id,
        UpdateBillingSnapshotStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        TenantBillingSnapshot snapshot = await _dbContext.TenantBillingSnapshots
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken)
            ?? throw new NotFoundException($"Billing snapshot '{id}' was not found.");

        string normalizedStatus = request.Status?.Trim().ToUpperInvariant() ?? string.Empty;
        DateTimeOffset utcNow = DateTimeOffset.UtcNow;

        if (normalizedStatus == BillingSnapshotStatus.Issued)
        {
            snapshot.MarkIssued(utcNow);
        }
        else if (normalizedStatus == BillingSnapshotStatus.Paid)
        {
            snapshot.MarkPaid(utcNow);
        }
        else
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["status"] = ["Status must be ISSUED or PAID."]
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        Tenant? tenant = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == snapshot.TenantId, cancellationToken);

        SaasPlan? plan = await _dbContext.SaasPlans
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == snapshot.SaasPlanId && !x.IsDeleted, cancellationToken);

        return MapBillingSnapshotDto(snapshot, tenant, plan);
    }

    private async Task<int> CountActiveEmployeesForTenantAsync(
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(
                x => !x.IsDeleted &&
                     x.TenantId == tenantId &&
                     (x.EmploymentStatus == EmploymentStatus.Active ||
                      x.EmploymentStatus == EmploymentStatus.Probation),
                cancellationToken);
    }

    private static SaasPlanDto MapPlanDto(SaasPlan plan) =>
        new(
            plan.Id,
            plan.Code,
            plan.Name,
            plan.MonthlyPricePerSeat,
            plan.BaseMonthlyFee,
            plan.Currency,
            plan.MaxEmployees,
            plan.IncludedModulesCsv,
            plan.IsActive);

    private static TenantBillingSnapshotDto MapBillingSnapshotDto(
        TenantBillingSnapshot snap,
        Tenant? tenant,
        SaasPlan? plan) =>
        new(
            snap.Id,
            snap.TenantId,
            tenant?.Code ?? "-",
            tenant?.Name ?? "Unknown Tenant",
            snap.SaasPlanId,
            plan?.Code ?? "-",
            plan?.Name ?? "Unknown Plan",
            snap.BillingMonth,
            snap.ActiveEmployeeCount,
            snap.PricePerSeat,
            snap.BaseFee,
            snap.TotalAmount,
            snap.Currency,
            snap.Status,
            snap.GeneratedAtUtc);
}
