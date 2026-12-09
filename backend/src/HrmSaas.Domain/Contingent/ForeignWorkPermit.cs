using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Contingent;

public static class WorkPermitStatus
{
    public const string Active = "ACTIVE";
    public const string ExpiringSoon = "EXPIRING_SOON";
    public const string Expired = "EXPIRED";
    public const string Renewing = "RENEWING";
    public const string Cancelled = "CANCELLED";
}

public sealed class ForeignWorkPermit : TenantCompanyEntity
{
    private ForeignWorkPermit()
    {
    }

    public Guid EmployeeId { get; private set; }
    public string PassportNumber { get; private set; } = string.Empty;
    public string Nationality { get; private set; } = string.Empty;
    public string VisaType { get; private set; } = "NON_IMMIGRANT_B";
    public string VisaNumber { get; private set; } = string.Empty;
    public DateOnly VisaExpiryDate { get; private set; }
    public string WorkPermitNumber { get; private set; } = string.Empty;
    public DateOnly WorkPermitExpiryDate { get; private set; }
    public DateOnly NinetyDayReportDueDate { get; private set; }
    public DateOnly? LastNinetyDayReportedAt { get; private set; }
    public string Status { get; private set; } = WorkPermitStatus.Active;

    public static ForeignWorkPermit Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        string passportNumber,
        string nationality,
        string visaType,
        string visaNumber,
        DateOnly visaExpiryDate,
        string workPermitNumber,
        DateOnly workPermitExpiryDate,
        DateOnly ninetyDayReportDueDate,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(passportNumber) || string.IsNullOrWhiteSpace(workPermitNumber))
        {
            throw new ArgumentException("Passport and work permit numbers are required.");
        }

        var entity = new ForeignWorkPermit
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            PassportNumber = passportNumber.Trim().ToUpperInvariant(),
            Nationality = nationality.Trim(),
            VisaType = visaType.Trim().ToUpperInvariant(),
            VisaNumber = visaNumber.Trim().ToUpperInvariant(),
            VisaExpiryDate = visaExpiryDate,
            WorkPermitNumber = workPermitNumber.Trim().ToUpperInvariant(),
            WorkPermitExpiryDate = workPermitExpiryDate,
            NinetyDayReportDueDate = ninetyDayReportDueDate,
            Status = WorkPermitStatus.Active
        };

        if (id.HasValue)
        {
            entity.Id = id.Value;
        }

        return entity;
    }

    public void RecordNinetyDayReport(DateOnly reportedDate, DateTimeOffset utcNow)
    {
        LastNinetyDayReportedAt = reportedDate;
        NinetyDayReportDueDate = reportedDate.AddDays(90);
        UpdatedAt = utcNow;
    }
}
