using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Learning;

public sealed class EmployeeSkill : TenantCompanyEntity
{
    private EmployeeSkill()
    {
    }

    public Guid EmployeeId { get; private set; }
    public Guid SkillDefinitionId { get; private set; }
    public int ProficiencyLevel { get; private set; } = 1;
    public int TargetLevel { get; private set; } = 3;
    public Guid? VerifiedByEmployeeId { get; private set; }
    public DateTimeOffset? VerifiedAt { get; private set; }
    public string? Notes { get; private set; }

    public static EmployeeSkill Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        Guid skillDefinitionId,
        int proficiencyLevel,
        int targetLevel,
        Guid? verifiedByEmployeeId,
        DateTimeOffset? verifiedAt,
        string? notes = null,
        Guid? id = null)
    {
        if (proficiencyLevel < 1 || proficiencyLevel > 5)
        {
            throw new ArgumentException("Proficiency level must be between 1 and 5.", nameof(proficiencyLevel));
        }

        if (targetLevel < 1 || targetLevel > 5)
        {
            throw new ArgumentException("Target level must be between 1 and 5.", nameof(targetLevel));
        }

        var item = new EmployeeSkill
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            SkillDefinitionId = skillDefinitionId,
            ProficiencyLevel = proficiencyLevel,
            TargetLevel = targetLevel,
            VerifiedByEmployeeId = verifiedByEmployeeId,
            VerifiedAt = verifiedAt,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        if (id.HasValue)
        {
            item.Id = id.Value;
        }

        return item;
    }

    public void UpdateAssessment(
        int proficiencyLevel,
        int targetLevel,
        Guid? verifiedByEmployeeId,
        string? notes,
        DateTimeOffset utcNow)
    {
        if (proficiencyLevel < 1 || proficiencyLevel > 5)
        {
            throw new ArgumentException("Proficiency level must be between 1 and 5.", nameof(proficiencyLevel));
        }

        if (targetLevel < 1 || targetLevel > 5)
        {
            throw new ArgumentException("Target level must be between 1 and 5.", nameof(targetLevel));
        }

        ProficiencyLevel = proficiencyLevel;
        TargetLevel = targetLevel;
        VerifiedByEmployeeId = verifiedByEmployeeId;
        VerifiedAt = verifiedByEmployeeId.HasValue ? utcNow : VerifiedAt;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        UpdatedAt = utcNow;
    }
}
