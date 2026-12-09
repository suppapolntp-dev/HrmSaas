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

    public async Task<IReadOnlyList<CompanyAnnouncementDto>> GetAnnouncementsAsync(
        CancellationToken cancellationToken = default)
    {
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        List<CompanyAnnouncement> rows = await _dbContext.CompanyAnnouncements
            .AsNoTracking()
            .OrderByDescending(a => a.IsPinned)
            .ThenByDescending(a => a.PublishedAt)
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return [];
        }

        Dictionary<Guid, string> employeeNames = await _dbContext.Employees
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Id, e => $"{e.FirstName} {e.LastName}".Trim(), cancellationToken);

        List<Guid> announcementIds = rows.Select(a => a.Id).ToList();
        List<AnnouncementReadReceipt> receipts = await _dbContext.AnnouncementReadReceipts
            .AsNoTracking()
            .Where(r => announcementIds.Contains(r.AnnouncementId))
            .ToListAsync(cancellationToken);

        Dictionary<Guid, List<AnnouncementReadReceipt>> receiptsByAnnouncement = new();
        foreach (AnnouncementReadReceipt receipt in receipts)
        {
            if (!receiptsByAnnouncement.TryGetValue(receipt.AnnouncementId, out List<AnnouncementReadReceipt>? list))
            {
                list = [];
                receiptsByAnnouncement[receipt.AnnouncementId] = list;
            }
            list.Add(receipt);
        }

        var result = new List<CompanyAnnouncementDto>(rows.Count);
        foreach (CompanyAnnouncement row in rows)
        {
            employeeNames.TryGetValue(row.PublishedByEmployeeId, out string? publisherName);
            receiptsByAnnouncement.TryGetValue(row.Id, out List<AnnouncementReadReceipt>? rowReceipts);

            int readCount = rowReceipts?.Count ?? 0;
            AnnouncementReadReceipt? myReceipt = rowReceipts?.FirstOrDefault(r => r.EmployeeId == currentEmployee.Id);

            result.Add(new CompanyAnnouncementDto(
                row.Id,
                row.Code,
                row.Title,
                row.Category,
                row.ContentMarkdown,
                row.IsPinned,
                row.RequiresAcknowledgement,
                row.TargetBranchId,
                row.PublishedByEmployeeId,
                publisherName ?? string.Empty,
                row.PublishedAt,
                row.ExpiresAt,
                readCount,
                myReceipt is not null,
                myReceipt?.AcknowledgedAt));
        }

        return result;
    }

    public async Task<CompanyAnnouncementDto> CreateAnnouncementAsync(
        CreateAnnouncementRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee publisher = await RequireCurrentEmployeeAsync(cancellationToken);

        string normalizedCode = request.Code.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["code"] = ["Announcement code is required."]
            });
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["title"] = ["Announcement title is required."]
            });
        }

        if (string.IsNullOrWhiteSpace(request.ContentMarkdown))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["contentMarkdown"] = ["Announcement content is required."]
            });
        }

        bool duplicate = await _dbContext.CompanyAnnouncements
            .AnyAsync(a => a.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Announcement code '{normalizedCode}' already exists.");
        }

        string category = NormalizeAnnouncementCategory(request.Category);
        DateTimeOffset publishedAt = request.PublishedAt ?? DateTimeOffset.UtcNow;

        var announcement = CompanyAnnouncement.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Title,
            category,
            request.ContentMarkdown,
            request.IsPinned,
            request.RequiresAcknowledgement,
            request.TargetBranchId,
            publisher.Id,
            publishedAt,
            request.ExpiresAt);

        _dbContext.CompanyAnnouncements.Add(announcement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CompanyAnnouncementDto(
            announcement.Id,
            announcement.Code,
            announcement.Title,
            announcement.Category,
            announcement.ContentMarkdown,
            announcement.IsPinned,
            announcement.RequiresAcknowledgement,
            announcement.TargetBranchId,
            announcement.PublishedByEmployeeId,
            $"{publisher.FirstName} {publisher.LastName}".Trim(),
            announcement.PublishedAt,
            announcement.ExpiresAt,
            0,
            false,
            null);
    }

    public async Task<AnnouncementReadReceiptDto> MarkAnnouncementReadAsync(
        Guid announcementId,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        bool announcementExists = await _dbContext.CompanyAnnouncements
            .AsNoTracking()
            .AnyAsync(a => a.Id == announcementId, cancellationToken);

        if (!announcementExists)
        {
            throw new NotFoundException("Announcement not found.");
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        AnnouncementReadReceipt? receipt = await _dbContext.AnnouncementReadReceipts
            .FirstOrDefaultAsync(
                r => r.AnnouncementId == announcementId && r.EmployeeId == currentEmployee.Id,
                cancellationToken);

        if (receipt is null)
        {
            receipt = AnnouncementReadReceipt.Create(
                tenantId,
                companyId,
                announcementId,
                currentEmployee.Id,
                now,
                now);
            _dbContext.AnnouncementReadReceipts.Add(receipt);
        }
        else if (!receipt.AcknowledgedAt.HasValue)
        {
            receipt.Acknowledge(now);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        int readCount = await _dbContext.AnnouncementReadReceipts
            .AsNoTracking()
            .CountAsync(r => r.AnnouncementId == announcementId, cancellationToken);

        return new AnnouncementReadReceiptDto(
            announcementId,
            currentEmployee.Id,
            receipt.ReadAt,
            receipt.AcknowledgedAt,
            readCount,
            true);
    }

    public async Task<IReadOnlyList<PulseSurveyDto>> GetSurveysAsync(
        CancellationToken cancellationToken = default)
    {
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        List<PulseSurvey> surveys = await _dbContext.PulseSurveys
            .AsNoTracking()
            .OrderByDescending(s => s.StartDate)
            .ThenByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);

        if (surveys.Count == 0)
        {
            return [];
        }

        List<Guid> surveyIds = surveys.Select(s => s.Id).ToList();
        List<PulseSurveyResponse> responses = await _dbContext.PulseSurveyResponses
            .AsNoTracking()
            .Where(r => surveyIds.Contains(r.PulseSurveyId))
            .ToListAsync(cancellationToken);

        Dictionary<Guid, List<PulseSurveyResponse>> responsesBySurvey = new();
        foreach (PulseSurveyResponse response in responses)
        {
            if (!responsesBySurvey.TryGetValue(response.PulseSurveyId, out List<PulseSurveyResponse>? list))
            {
                list = [];
                responsesBySurvey[response.PulseSurveyId] = list;
            }
            list.Add(response);
        }

        var result = new List<PulseSurveyDto>(surveys.Count);
        foreach (PulseSurvey survey in surveys)
        {
            responsesBySurvey.TryGetValue(survey.Id, out List<PulseSurveyResponse>? surveyResponses);
            List<PulseSurveyResponse> list = surveyResponses ?? [];

            bool hasResponded = !survey.IsAnonymous && list.Any(r => r.EmployeeId == currentEmployee.Id);
            PulseSurveyEnpsSummaryDto enpsSummary = ComputeEnpsSummary(list);

            result.Add(new PulseSurveyDto(
                survey.Id,
                survey.Code,
                survey.Title,
                survey.Description,
                survey.QuestionPrompt,
                survey.SurveyType,
                survey.IsAnonymous,
                survey.StartDate,
                survey.EndDate,
                survey.Status,
                hasResponded,
                enpsSummary));
        }

        return result;
    }

    public async Task<PulseSurveyDto> CreateSurveyAsync(
        CreatePulseSurveyRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        string normalizedCode = request.Code.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["code"] = ["Survey code is required."]
            });
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["title"] = ["Survey title is required."]
            });
        }

        if (string.IsNullOrWhiteSpace(request.QuestionPrompt))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["questionPrompt"] = ["Survey question prompt is required."]
            });
        }

        if (request.EndDate < request.StartDate)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["endDate"] = ["End date cannot be earlier than start date."]
            });
        }

        bool duplicate = await _dbContext.PulseSurveys
            .AnyAsync(s => s.Code == normalizedCode, cancellationToken);

        if (duplicate)
        {
            throw new ConflictException($"Survey code '{normalizedCode}' already exists.");
        }

        string surveyType = NormalizeSurveyType(request.SurveyType);
        var survey = PulseSurvey.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Title,
            request.Description,
            request.QuestionPrompt,
            surveyType,
            request.IsAnonymous,
            request.StartDate,
            request.EndDate);

        if (request.PublishImmediately)
        {
            survey.Activate(DateTimeOffset.UtcNow);
        }

        _dbContext.PulseSurveys.Add(survey);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new PulseSurveyDto(
            survey.Id,
            survey.Code,
            survey.Title,
            survey.Description,
            survey.QuestionPrompt,
            survey.SurveyType,
            survey.IsAnonymous,
            survey.StartDate,
            survey.EndDate,
            survey.Status,
            false,
            new PulseSurveyEnpsSummaryDto(0, 0, 0, 0, 0));
    }

    public async Task<PulseSurveyDto> RespondToSurveyAsync(
        Guid surveyId,
        RespondPulseSurveyRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        PulseSurvey survey = await _dbContext.PulseSurveys
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == surveyId, cancellationToken)
            ?? throw new NotFoundException("Pulse survey not found.");

        if (!string.Equals(survey.Status, PulseSurveyStatus.Active, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["surveyId"] = ["This survey is not currently active."]
            });
        }

        if (request.Score < 0 || request.Score > 10)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["score"] = ["Score must be between 0 and 10."]
            });
        }

        if (!survey.IsAnonymous)
        {
            bool alreadyResponded = await _dbContext.PulseSurveyResponses
                .AnyAsync(r => r.PulseSurveyId == surveyId && r.EmployeeId == currentEmployee.Id, cancellationToken);

            if (alreadyResponded)
            {
                throw new ConflictException("You have already responded to this survey.");
            }
        }

        Guid? respondentEmployeeId = survey.IsAnonymous ? null : currentEmployee.Id;
        var response = PulseSurveyResponse.Create(
            tenantId,
            companyId,
            surveyId,
            respondentEmployeeId,
            request.Score,
            request.Comment,
            DateTimeOffset.UtcNow);

        _dbContext.PulseSurveyResponses.Add(response);
        await _dbContext.SaveChangesAsync(cancellationToken);

        List<PulseSurveyResponse> allResponses = await _dbContext.PulseSurveyResponses
            .AsNoTracking()
            .Where(r => r.PulseSurveyId == surveyId)
            .ToListAsync(cancellationToken);

        PulseSurveyEnpsSummaryDto summary = ComputeEnpsSummary(allResponses);
        bool hasResponded = !survey.IsAnonymous && allResponses.Any(r => r.EmployeeId == currentEmployee.Id);

        return new PulseSurveyDto(
            survey.Id,
            survey.Code,
            survey.Title,
            survey.Description,
            survey.QuestionPrompt,
            survey.SurveyType,
            survey.IsAnonymous,
            survey.StartDate,
            survey.EndDate,
            survey.Status,
            hasResponded,
            summary);
    }

    private static PulseSurveyEnpsSummaryDto ComputeEnpsSummary(IReadOnlyList<PulseSurveyResponse> responses)
    {
        int total = responses.Count;
        if (total == 0)
        {
            return new PulseSurveyEnpsSummaryDto(0, 0, 0, 0, 0);
        }

        int promoters = 0;
        int passives = 0;
        int detractors = 0;

        foreach (PulseSurveyResponse response in responses)
        {
            if (response.Score >= 9)
            {
                promoters++;
            }
            else if (response.Score >= 7)
            {
                passives++;
            }
            else
            {
                detractors++;
            }
        }

        double enpsScore = Math.Round((promoters - detractors) * 100.0 / total, 1);
        return new PulseSurveyEnpsSummaryDto(total, promoters, passives, detractors, enpsScore);
    }

    private static string NormalizeAnnouncementCategory(string? rawCategory)
    {
        if (string.IsNullOrWhiteSpace(rawCategory))
        {
            return AnnouncementCategory.General;
        }

        string normalized = rawCategory.Trim().ToUpperInvariant();
        if (normalized == AnnouncementCategory.Policy
            || normalized == AnnouncementCategory.Event
            || normalized == AnnouncementCategory.Urgent
            || normalized == AnnouncementCategory.HrUpdate
            || normalized == AnnouncementCategory.General)
        {
            return normalized;
        }

        return AnnouncementCategory.General;
    }

    private static string NormalizeSurveyType(string? rawType)
    {
        if (string.IsNullOrWhiteSpace(rawType))
        {
            return PulseSurveyType.Enps;
        }

        string normalized = rawType.Trim().ToUpperInvariant();
        if (normalized == PulseSurveyType.Pulse
            || normalized == PulseSurveyType.Onboarding
            || normalized == PulseSurveyType.Exit
            || normalized == PulseSurveyType.Enps)
        {
            return normalized;
        }

        return PulseSurveyType.Enps;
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
