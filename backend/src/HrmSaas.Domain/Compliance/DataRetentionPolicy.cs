using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compliance;

public static class DataRetentionCategory
{
    public const string CandidateProfile = "CANDIDATE_PROFILE";
    public const string EmployeeRecord = "EMPLOYEE_RECORD";
    public const string PayslipTax = "PAYSLIP_TAX";
    public const string AttendanceLog = "ATTENDANCE_LOG";
    public const string CctvAccess = "CCTV_ACCESS";
    public const string GrievanceCase = "GRIEVANCE_CASE";
}

public static class RetentionActionOnExpiry
{
    public const string Anonymize = "ANONYMIZE";
    public const string HardDelete = "HARD_DELETE";
    public const string Archive = "ARCHIVE";
}

public sealed class DataRetentionPolicy : TenantCompanyEntity
{
    private DataRetentionPolicy()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string DataCategory { get; private set; } = DataRetentionCategory.CandidateProfile;
    public int RetentionDays { get; private set; }
    public string ActionOnExpiry { get; private set; } = RetentionActionOnExpiry.Anonymize;
    public string LegalBasis { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset? LastExecutedAt { get; private set; }

    public static DataRetentionPolicy Create(
        Guid tenantId,
        Guid companyId,
        string code,
        string dataCategory,
        int retentionDays,
        string actionOnExpiry,
        string legalBasis,
        bool isActive = true,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code is required.", nameof(code));
        }

        if (retentionDays <= 0)
        {
            throw new ArgumentException("Retention days must be positive.", nameof(retentionDays));
        }

        var entity = new DataRetentionPolicy
        {
            TenantId = tenantId,
            CompanyId = companyId,
            Code = code.Trim().ToUpperInvariant(),
            DataCategory = dataCategory.Trim().ToUpperInvariant(),
            RetentionDays = retentionDays,
            ActionOnExpiry = actionOnExpiry.Trim().ToUpperInvariant(),
            LegalBasis = legalBasis.Trim(),
            IsActive = isActive
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void MarkExecuted(DateTimeOffset utcNow)
    {
        LastExecutedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
