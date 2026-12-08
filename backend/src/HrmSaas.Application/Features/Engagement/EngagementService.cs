using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Engagement;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Engagement;

public sealed class EngagementService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public EngagementService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<RecognitionBadgeDto>> GetBadgesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.RecognitionBadges.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(b => b.IsActive);
        }

        return await query
            .OrderByDescending(b => b.PointsReward)
            .ThenBy(b => b.Name)
            .Select(b => new RecognitionBadgeDto(
                b.Id,
                b.Code,
                b.Name,
                b.CoreValue,
                b.Description,
                b.PointsReward,
                b.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<RecognitionBadgeDto> CreateBadgeAsync(
        CreateRecognitionBadgeRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.RecognitionBadges
            .AnyAsync(b => b.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Badge code '{normalizedCode}' already exists.");
        }

        var badge = RecognitionBadge.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Name,
            request.CoreValue,
            request.Description,
            request.PointsReward,
            request.IsActive);

        _dbContext.RecognitionBadges.Add(badge);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RecognitionBadgeDto(
            badge.Id,
            badge.Code,
            badge.Name,
            badge.CoreValue,
            badge.Description,
            badge.PointsReward,
            badge.IsActive);
    }

    public async Task<IReadOnlyList<EmployeeRecognitionDto>> GetFeedAsync(
        int limit = 25,
        CancellationToken cancellationToken = default)
    {
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);
        int boundedLimit = Math.Clamp(limit, 1, 100);

        List<EmployeeRecognition> rows = await _dbContext.EmployeeRecognitions
            .AsNoTracking()
            .Where(r => r.IsPublic || r.SenderEmployeeId == currentEmployee.Id || r.RecipientEmployeeId == currentEmployee.Id)
            .OrderByDescending(r => r.SentAt)
            .Take(boundedLimit)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        Dictionary<Guid, RecognitionBadge> badges = await _dbContext.RecognitionBadges
            .AsNoTracking()
            .ToDictionaryAsync(b => b.Id, cancellationToken);

        var result = new List<EmployeeRecognitionDto>(rows.Count);
        foreach (EmployeeRecognition row in rows)
        {
            bool isCurrentSender = row.SenderEmployeeId == currentEmployee.Id;
            employeeNames.TryGetValue(row.RecipientEmployeeId, out string? recipientName);
            badges.TryGetValue(row.BadgeId, out RecognitionBadge? badge);

            result.Add(new EmployeeRecognitionDto(
                row.Id,
                isCurrentSender ? row.SenderEmployeeId : Guid.Empty,
                isCurrentSender ? "คุณ" : "เพื่อนร่วมงาน (ไม่ระบุชื่อ)",
                row.RecipientEmployeeId,
                recipientName ?? string.Empty,
                row.BadgeId,
                badge?.Name ?? string.Empty,
                badge?.CoreValue ?? string.Empty,
                row.Message,
                row.PointsAwarded,
                row.IsPublic,
                row.SentAt));
        }

        return result;
    }

    public async Task<MyEngagementSummaryDto> GetMySummaryAsync(CancellationToken cancellationToken = default)
    {
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        List<int> receivedPoints = await _dbContext.EmployeeRecognitions
            .AsNoTracking()
            .Where(r => r.RecipientEmployeeId == currentEmployee.Id)
            .Select(r => r.PointsAwarded)
            .ToListAsync(cancellationToken);

        int sentCount = await _dbContext.EmployeeRecognitions
            .AsNoTracking()
            .CountAsync(r => r.SenderEmployeeId == currentEmployee.Id, cancellationToken);

        int totalPoints = 0;
        foreach (int points in receivedPoints)
        {
            totalPoints += points;
        }

        return new MyEngagementSummaryDto(
            totalPoints,
            receivedPoints.Count,
            sentCount);
    }

    public async Task<EmployeeRecognitionDto> SendRecognitionAsync(
        SendRecognitionRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee sender = await RequireCurrentEmployeeAsync(cancellationToken);

        if (sender.Id == request.RecipientEmployeeId)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["recipientEmployeeId"] = ["Employees cannot send an achievement card to themselves."]
            });
        }

        Employee recipient = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.RecipientEmployeeId, cancellationToken)
            ?? throw new NotFoundException("Recipient employee not found.");

        RecognitionBadge badge = await _dbContext.RecognitionBadges
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.BadgeId && b.IsActive, cancellationToken)
            ?? throw new NotFoundException("Active recognition badge not found.");

        var recognition = EmployeeRecognition.Create(
            tenantId,
            companyId,
            sender.Id,
            recipient.Id,
            badge.Id,
            request.Message,
            badge.PointsReward,
            request.IsPublic,
            DateTimeOffset.UtcNow);

        _dbContext.EmployeeRecognitions.Add(recognition);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new EmployeeRecognitionDto(
            recognition.Id,
            sender.Id,
            "คุณ",
            recipient.Id,
            $"{recipient.FirstName} {recipient.LastName}".Trim(),
            badge.Id,
            badge.Name,
            badge.CoreValue,
            recognition.Message,
            recognition.PointsAwarded,
            recognition.IsPublic,
            recognition.SentAt);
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
