using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Customization;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Customization;

public sealed class CustomizationService : ICustomizationService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public CustomizationService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<CustomFieldDefinitionDto>> GetCustomFieldsAsync(
        string? entityName,
        CancellationToken cancellationToken = default)
    {
        IQueryable<CustomFieldDefinition> query = _dbContext.CustomFieldDefinitions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(entityName))
        {
            string normalizedEntity = entityName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EntityName == normalizedEntity);
        }

        return await query
            .OrderBy(x => x.EntityName)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.FieldKey)
            .Select(x => new CustomFieldDefinitionDto(
                x.Id,
                x.EntityName,
                x.FieldKey,
                x.DisplayLabel,
                x.DataType,
                x.ValidationSchemaJson,
                x.IsRequired,
                x.IsActive,
                x.SortOrder,
                x.CreatedAt,
                x.UpdatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomFieldDefinitionDto> CreateCustomFieldAsync(
        CreateCustomFieldRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        string normalizedSchemaJson = ValidateJsonPayload(
            request.ValidationSchemaJson,
            "validationSchemaJson",
            "{}");

        string normalizedEntity = string.IsNullOrWhiteSpace(request.EntityName)
            ? string.Empty
            : request.EntityName.Trim().ToUpperInvariant();
        string normalizedKey = string.IsNullOrWhiteSpace(request.FieldKey)
            ? string.Empty
            : request.FieldKey.Trim().ToLowerInvariant();

        bool duplicateExists = await _dbContext.CustomFieldDefinitions
            .AsNoTracking()
            .AnyAsync(
                x => x.EntityName == normalizedEntity && x.FieldKey == normalizedKey,
                cancellationToken);
        if (duplicateExists)
        {
            throw new ConflictException(
                $"Custom field '{normalizedKey}' already exists for entity '{normalizedEntity}'.");
        }

        CustomFieldDefinition entity;
        try
        {
            entity = CustomFieldDefinition.Create(
                tenantId,
                companyId,
                request.EntityName,
                request.FieldKey,
                request.DisplayLabel,
                request.DataType,
                normalizedSchemaJson,
                request.IsRequired,
                request.IsActive,
                request.SortOrder);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["customField"] = [ex.Message] },
                ex.Message);
        }

        await _dbContext.CustomFieldDefinitions.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapCustomField(entity);
    }

    public async Task<CustomFieldDefinitionDto> ToggleCustomFieldActiveAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        CustomFieldDefinition? entity = await _dbContext.CustomFieldDefinitions
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Custom field definition not found.");
        }

        entity.Update(
            entity.DisplayLabel,
            entity.DataType,
            entity.ValidationSchemaJson,
            entity.IsRequired,
            !entity.IsActive,
            entity.SortOrder,
            DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapCustomField(entity);
    }

    public async Task DeleteCustomFieldAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        CustomFieldDefinition? entity = await _dbContext.CustomFieldDefinitions
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Custom field definition not found.");
        }

        _dbContext.CustomFieldDefinitions.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TenantWebhookDto>> GetWebhooksAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TenantWebhooks
            .AsNoTracking()
            .OrderByDescending(x => x.IsActive)
            .ThenBy(x => x.Name)
            .Select(x => new TenantWebhookDto(
                x.Id,
                x.Name,
                x.TargetUrl,
                x.EventTypesCsv,
                x.IsActive,
                x.LastTriggeredAtUtc,
                x.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<TenantWebhookDto> CreateWebhookAsync(
        CreateTenantWebhookRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        if (string.IsNullOrWhiteSpace(request.TargetUrl) ||
            !Uri.TryCreate(request.TargetUrl.Trim(), UriKind.Absolute, out Uri? parsedUri) ||
            (parsedUri.Scheme != Uri.UriSchemeHttp && parsedUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["targetUrl"] = ["Target URL must be a valid HTTP or HTTPS URL."] },
                "Target URL must be a valid HTTP or HTTPS URL.");
        }

        string rawSecret = string.IsNullOrWhiteSpace(request.Secret)
            ? Convert.ToHexString(RandomNumberGenerator.GetBytes(24))
            : request.Secret.Trim();
        string secretHash = ComputeSha256Hex(rawSecret);

        TenantWebhook entity;
        try
        {
            entity = TenantWebhook.Create(
                tenantId,
                companyId,
                request.Name,
                request.TargetUrl,
                request.EventTypesCsv,
                secretHash,
                request.IsActive);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["webhook"] = [ex.Message] },
                ex.Message);
        }

        await _dbContext.TenantWebhooks.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapWebhook(entity);
    }

    public async Task<TenantWebhookDto> ToggleWebhookActiveAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        TenantWebhook? entity = await _dbContext.TenantWebhooks
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Webhook not found.");
        }

        entity.Update(
            entity.Name,
            entity.TargetUrl,
            entity.EventTypesCsv,
            !entity.IsActive,
            DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapWebhook(entity);
    }

    public async Task<WebhookDeliveryLogDto> TestTriggerWebhookAsync(
        Guid id,
        TestTriggerWebhookRequest? request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        TenantWebhook? webhook = await _dbContext.TenantWebhooks
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (webhook is null)
        {
            throw new NotFoundException("Webhook not found.");
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        string eventType = ResolveTestEventType(request?.EventType, webhook.EventTypesCsv);
        string defaultPayload = JsonSerializer.Serialize(new
        {
            eventType,
            webhookId = webhook.Id,
            webhookName = webhook.Name,
            triggeredAtUtc = now,
            test = true
        });

        string payloadJson = ValidateJsonPayload(
            request?.PayloadJson,
            "payloadJson",
            defaultPayload);

        const int statusCode = 200;
        const string responseBody = "{\"status\":\"ok\",\"delivered\":true}";

        WebhookDeliveryLog log = WebhookDeliveryLog.Create(
            tenantId,
            companyId,
            webhook.Id,
            eventType,
            payloadJson,
            statusCode,
            responseBody,
            isSuccess: true,
            attemptedAtUtc: now);

        webhook.MarkTriggered(now);

        await _dbContext.WebhookDeliveryLogs.AddAsync(log, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WebhookDeliveryLogDto(
            log.Id,
            log.WebhookId,
            webhook.Name,
            log.EventType,
            log.PayloadJson,
            log.HttpStatusCode,
            log.ResponseBody,
            log.IsSuccess,
            log.AttemptedAtUtc);
    }

    public async Task<IReadOnlyList<WebhookDeliveryLogDto>> GetWebhookDeliveryLogsAsync(
        Guid? webhookId,
        CancellationToken cancellationToken = default)
    {
        var query = from log in _dbContext.WebhookDeliveryLogs.AsNoTracking()
                    join wh in _dbContext.TenantWebhooks.AsNoTracking() on log.WebhookId equals wh.Id into whJoin
                    from webhook in whJoin.DefaultIfEmpty()
                    select new
                    {
                        Log = log,
                        WebhookName = webhook != null ? webhook.Name : "-"
                    };

        if (webhookId.HasValue)
        {
            query = query.Where(x => x.Log.WebhookId == webhookId.Value);
        }

        return await query
            .OrderByDescending(x => x.Log.AttemptedAtUtc)
            .Take(100)
            .Select(x => new WebhookDeliveryLogDto(
                x.Log.Id,
                x.Log.WebhookId,
                x.WebhookName,
                x.Log.EventType,
                x.Log.PayloadJson,
                x.Log.HttpStatusCode,
                x.Log.ResponseBody,
                x.Log.IsSuccess,
                x.Log.AttemptedAtUtc))
            .ToListAsync(cancellationToken);
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private static string ValidateJsonPayload(string? rawJson, string fieldName, string fallbackJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
        {
            return fallbackJson;
        }

        string trimmed = rawJson.Trim();
        try
        {
            using JsonDocument doc = JsonDocument.Parse(trimmed);
            return doc.RootElement.GetRawText();
        }
        catch (JsonException)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { [fieldName] = ["Must be valid JSON."] },
                $"{fieldName} must be valid JSON.");
        }
    }

    private static string ResolveTestEventType(string? requestedEventType, string eventTypesCsv)
    {
        if (!string.IsNullOrWhiteSpace(requestedEventType))
        {
            return requestedEventType.Trim();
        }

        string[] parts = eventTypesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts.Length > 0 ? parts[0] : "webhook.test";
    }

    private static string ComputeSha256Hex(string input)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static CustomFieldDefinitionDto MapCustomField(CustomFieldDefinition entity) =>
        new(
            entity.Id,
            entity.EntityName,
            entity.FieldKey,
            entity.DisplayLabel,
            entity.DataType,
            entity.ValidationSchemaJson,
            entity.IsRequired,
            entity.IsActive,
            entity.SortOrder,
            entity.CreatedAt,
            entity.UpdatedAt);

    private static TenantWebhookDto MapWebhook(TenantWebhook entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.TargetUrl,
            entity.EventTypesCsv,
            entity.IsActive,
            entity.LastTriggeredAtUtc,
            entity.CreatedAt);
}
