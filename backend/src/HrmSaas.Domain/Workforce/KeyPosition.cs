using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Workforce;

public static class KeyPositionCriticality
{
    public const string Critical = "CRITICAL";
    public const string High = "HIGH";
    public const string Medium = "MEDIUM";
}

public static class VacancyRiskLevel
{
    public const string Low = "LOW";
    public const string Medium = "MEDIUM";
    public const string High = "HIGH";
}

public sealed class KeyPosition : TenantCompanyEntity
{
    private KeyPosition()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public Guid PositionId { get; private set; }
    public Guid DepartmentId { get; private set; }
    public Guid? IncumbentEmployeeId { get; private set; }
    public string CriticalityLevel { get; private set; } = KeyPositionCriticality.High;
    public string VacancyRisk { get; private set; } = VacancyRiskLevel.Medium;
    public bool IsActive { get; private set; }

    public static KeyPosition Create(
        Guid tenantId,
        Guid companyId,
        string code,
        Guid positionId,
        Guid departmentId,
        Guid? incumbentEmployeeId,
        string criticalityLevel,
        string vacancyRisk,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Key position code is required.", nameof(code));
        }

        var entity = new KeyPosition
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            PositionId = positionId,
            DepartmentId = departmentId,
            IncumbentEmployeeId = incumbentEmployeeId,
            CriticalityLevel = criticalityLevel.Trim().ToUpperInvariant(),
            VacancyRisk = vacancyRisk.Trim().ToUpperInvariant(),
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }
}
