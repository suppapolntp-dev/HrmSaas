using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Customization;

public static class CustomFieldEntityName
{
    public const string Employee = "EMPLOYEE";
    public const string Leave = "LEAVE";
    public const string Expense = "EXPENSE";
}

public static class CustomFieldDataType
{
    public const string Text = "TEXT";
    public const string Number = "NUMBER";
    public const string Date = "DATE";
    public const string Boolean = "BOOLEAN";
    public const string Select = "SELECT";
}

public sealed class CustomFieldDefinition : TenantCompanyEntity
{
    private CustomFieldDefinition()
    {
    }

    public string EntityName { get; private set; } = CustomFieldEntityName.Employee;
    public string FieldKey { get; private set; } = string.Empty;
    public string DisplayLabel { get; private set; } = string.Empty;
    public string DataType { get; private set; } = CustomFieldDataType.Text;
    public string ValidationSchemaJson { get; private set; } = "{}";
    public bool IsRequired { get; private set; }
    public bool IsActive { get; private set; } = true;
    public int SortOrder { get; private set; }

    public static CustomFieldDefinition Create(
        Guid tenantId,
        Guid companyId,
        string entityName,
        string fieldKey,
        string displayLabel,
        string dataType,
        string? validationSchemaJson = null,
        bool isRequired = false,
        bool isActive = true,
        int sortOrder = 0,
        Guid? id = null)
    {
        string normalizedEntity = entityName.Trim().ToUpperInvariant();
        if (normalizedEntity != CustomFieldEntityName.Employee &&
            normalizedEntity != CustomFieldEntityName.Leave &&
            normalizedEntity != CustomFieldEntityName.Expense)
        {
            throw new ArgumentException("Invalid custom field entity name.", nameof(entityName));
        }

        string normalizedType = dataType.Trim().ToUpperInvariant();
        if (normalizedType != CustomFieldDataType.Text &&
            normalizedType != CustomFieldDataType.Number &&
            normalizedType != CustomFieldDataType.Date &&
            normalizedType != CustomFieldDataType.Boolean &&
            normalizedType != CustomFieldDataType.Select)
        {
            throw new ArgumentException("Invalid custom field data type.", nameof(dataType));
        }

        if (string.IsNullOrWhiteSpace(fieldKey))
        {
            throw new ArgumentException("Field key is required.", nameof(fieldKey));
        }

        if (string.IsNullOrWhiteSpace(displayLabel))
        {
            throw new ArgumentException("Display label is required.", nameof(displayLabel));
        }

        var entity = new CustomFieldDefinition
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EntityName = normalizedEntity,
            FieldKey = fieldKey.Trim().ToLowerInvariant(),
            DisplayLabel = displayLabel.Trim(),
            DataType = normalizedType,
            ValidationSchemaJson = string.IsNullOrWhiteSpace(validationSchemaJson) ? "{}" : validationSchemaJson.Trim(),
            IsRequired = isRequired,
            IsActive = isActive,
            SortOrder = sortOrder
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void Update(
        string displayLabel,
        string dataType,
        string? validationSchemaJson,
        bool isRequired,
        bool isActive,
        int sortOrder,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(displayLabel))
        {
            throw new ArgumentException("Display label is required.", nameof(displayLabel));
        }

        string normalizedType = dataType.Trim().ToUpperInvariant();
        if (normalizedType != CustomFieldDataType.Text &&
            normalizedType != CustomFieldDataType.Number &&
            normalizedType != CustomFieldDataType.Date &&
            normalizedType != CustomFieldDataType.Boolean &&
            normalizedType != CustomFieldDataType.Select)
        {
            throw new ArgumentException("Invalid custom field data type.", nameof(dataType));
        }

        DisplayLabel = displayLabel.Trim();
        DataType = normalizedType;
        ValidationSchemaJson = string.IsNullOrWhiteSpace(validationSchemaJson) ? "{}" : validationSchemaJson.Trim();
        IsRequired = isRequired;
        IsActive = isActive;
        SortOrder = sortOrder;
        UpdatedAt = utcNow;
    }
}
