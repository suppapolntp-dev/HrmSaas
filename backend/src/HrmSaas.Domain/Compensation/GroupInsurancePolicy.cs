using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compensation;

public sealed class GroupInsurancePolicy : TenantCompanyEntity
{
    private GroupInsurancePolicy()
    {
    }

    public string PolicyNumber { get; private set; } = string.Empty;
    public string ProviderName { get; private set; } = string.Empty;
    public string PlanName { get; private set; } = string.Empty;
    public DateOnly CoverageStartDate { get; private set; }
    public DateOnly CoverageEndDate { get; private set; }
    public decimal EmployerPremiumMonthly { get; private set; }
    public bool IsActive { get; private set; }

    public static GroupInsurancePolicy Create(
        Guid tenantId,
        Guid companyId,
        string policyNumber,
        string providerName,
        string planName,
        DateOnly coverageStartDate,
        DateOnly coverageEndDate,
        decimal employerPremiumMonthly,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
        {
            throw new ArgumentException("Policy number is required.", nameof(policyNumber));
        }

        if (string.IsNullOrWhiteSpace(providerName))
        {
            throw new ArgumentException("Provider name is required.", nameof(providerName));
        }

        if (coverageEndDate < coverageStartDate)
        {
            throw new ArgumentException("Coverage end date cannot be earlier than start date.");
        }

        if (employerPremiumMonthly < 0m)
        {
            throw new ArgumentException("Employer premium cannot be negative.", nameof(employerPremiumMonthly));
        }

        var policy = new GroupInsurancePolicy
        {
            TenantId = tenantId,
            CompanyId = companyId,
            PolicyNumber = policyNumber.Trim().ToUpperInvariant(),
            ProviderName = providerName.Trim(),
            PlanName = string.IsNullOrWhiteSpace(planName) ? providerName.Trim() : planName.Trim(),
            CoverageStartDate = coverageStartDate,
            CoverageEndDate = coverageEndDate,
            EmployerPremiumMonthly = employerPremiumMonthly,
            IsActive = isActive
        };

        if (id.HasValue)
        {
            policy.Id = id.Value;
        }

        return policy;
    }
}
