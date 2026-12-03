using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Learning;

public static class SkillCategory
{
    public const string Technical = "TECHNICAL";
    public const string Leadership = "LEADERSHIP";
    public const string Compliance = "COMPLIANCE";
    public const string Operation = "OPERATION";
    public const string SoftSkill = "SOFT_SKILL";
}

public sealed class SkillDefinition : TenantCompanyEntity
{
    private SkillDefinition()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = SkillCategory.Technical;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static SkillDefinition Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string name,
        string category,
        string? description = null,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Skill code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Skill name is required.", nameof(name));
        }

        var skill = new SkillDefinition
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Category = string.IsNullOrWhiteSpace(category)
                ? SkillCategory.Technical
                : category.Trim().ToUpperInvariant(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            IsActive = isActive
        };

        if (id.HasValue)
        {
            skill.Id = id.Value;
        }

        return skill;
    }

    public void Update(string name, string category, string? description, bool isActive, DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Skill name is required.", nameof(name));
        }

        Name = name.Trim();
        Category = string.IsNullOrWhiteSpace(category)
            ? SkillCategory.Technical
            : category.Trim().ToUpperInvariant();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        IsActive = isActive;
        UpdatedAt = utcNow;
    }
}
