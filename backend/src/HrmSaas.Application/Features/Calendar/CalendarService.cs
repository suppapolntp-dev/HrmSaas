using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Organizations;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Calendar;

public sealed class CalendarService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public CalendarService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<CompanyCalendarEventDto>> GetEventsAsync(
        int? year,
        int? month,
        Guid? branchId,
        string? eventType,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CompanyCalendarEvents.AsNoTracking();

        if (year.HasValue)
        {
            DateOnly rangeStart = month.HasValue
                ? new DateOnly(year.Value, month.Value, 1)
                : new DateOnly(year.Value, 1, 1);

            DateOnly rangeEnd = month.HasValue
                ? rangeStart.AddMonths(1).AddDays(-1)
                : new DateOnly(year.Value, 12, 31);

            query = query.Where(e => e.EndDate >= rangeStart && e.EventDate <= rangeEnd);
        }

        if (branchId.HasValue)
        {
            query = query.Where(e => e.BranchId == null || e.BranchId == branchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(eventType))
        {
            string normalizedType = eventType.Trim().ToUpperInvariant();
            query = query.Where(e => e.EventType == normalizedType);
        }

        List<CompanyCalendarEvent> events = await query
            .OrderBy(e => e.EventDate)
            .ThenBy(e => e.Title)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> branchNames = await _dbContext.Branches
            .AsNoTracking()
            .ToDictionaryAsync(b => b.Id, b => b.Name, cancellationToken);

        var result = new List<CompanyCalendarEventDto>(events.Count);
        foreach (CompanyCalendarEvent ev in events)
        {
            string? branchName = null;
            if (ev.BranchId.HasValue)
            {
                branchNames.TryGetValue(ev.BranchId.Value, out branchName);
            }

            result.Add(new CompanyCalendarEventDto(
                ev.Id,
                ev.BranchId,
                branchName,
                ev.Code,
                ev.Title,
                ev.EventDate,
                ev.EndDate,
                ev.EventType,
                ev.IsWorkingDay,
                ev.Description));
        }

        return result;
    }

    public async Task<CompanyCalendarEventDto> CreateEventAsync(
        CreateCalendarEventRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.CompanyCalendarEvents
            .AnyAsync(e => e.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Calendar event code '{normalizedCode}' already exists.");
        }

        var ev = CompanyCalendarEvent.Create(
            tenantId,
            companyId,
            request.BranchId,
            normalizedCode,
            request.Title,
            request.EventDate,
            request.EndDate,
            request.EventType,
            request.IsWorkingDay,
            request.Description);

        _dbContext.CompanyCalendarEvents.Add(ev);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<CompanyCalendarEventDto> all = await GetEventsAsync(null, null, null, null, cancellationToken);
        return all.First(e => e.Id == ev.Id);
    }

    public async Task<CompanyCalendarEventDto> UpdateEventAsync(
        Guid id,
        UpdateCalendarEventRequest request,
        CancellationToken cancellationToken = default)
    {
        CompanyCalendarEvent ev = await _dbContext.CompanyCalendarEvents
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException("Calendar event not found.");

        ev.Update(
            request.BranchId,
            request.Title,
            request.EventDate,
            request.EndDate,
            request.EventType,
            request.IsWorkingDay,
            request.Description,
            DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<CompanyCalendarEventDto> all = await GetEventsAsync(null, null, null, null, cancellationToken);
        return all.First(e => e.Id == ev.Id);
    }

    public async Task DeleteEventAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        CompanyCalendarEvent ev = await _dbContext.CompanyCalendarEvents
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException("Calendar event not found.");

        ev.SoftDelete(_tenantContext.CurrentUserId, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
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
