using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Organizations;

public static class CalendarEventType
{
    public const string PublicHoliday = "PUBLIC_HOLIDAY";
    public const string CompanyHoliday = "COMPANY_HOLIDAY";
    public const string CompanyEvent = "COMPANY_EVENT";
    public const string PayrollCutoff = "PAYROLL_CUTOFF";
}

public sealed class CompanyCalendarEvent : TenantCompanyEntity
{
    private CompanyCalendarEvent()
    {
    }

    public Guid? BranchId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public DateOnly EventDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string EventType { get; private set; } = CalendarEventType.PublicHoliday;
    public bool IsWorkingDay { get; private set; }
    public string? Description { get; private set; }

    public static CompanyCalendarEvent Create(
        Guid tenantId,
        Guid companyId,
        Guid? branchId,
        string code,
        string title,
        DateOnly eventDate,
        DateOnly endDate,
        string eventType,
        bool isWorkingDay,
        string? description = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Calendar event code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Calendar event title is required.", nameof(title));
        }

        if (eventDate > endDate)
        {
            throw new ArgumentException("Event start date cannot be after end date.", nameof(eventDate));
        }

        var calendarEvent = new CompanyCalendarEvent
        {
            TenantId = tenantId,
            CompanyId = companyId,
            BranchId = branchId,
            Code = code.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            EventDate = eventDate,
            EndDate = endDate,
            EventType = string.IsNullOrWhiteSpace(eventType)
                ? CalendarEventType.PublicHoliday
                : eventType.Trim().ToUpperInvariant(),
            IsWorkingDay = isWorkingDay,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim()
        };

        if (id.HasValue)
        {
            calendarEvent.Id = id.Value;
        }

        return calendarEvent;
    }

    public void Update(
        Guid? branchId,
        string title,
        DateOnly eventDate,
        DateOnly endDate,
        string eventType,
        bool isWorkingDay,
        string? description,
        DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Calendar event title is required.", nameof(title));
        }

        if (eventDate > endDate)
        {
            throw new ArgumentException("Event start date cannot be after end date.", nameof(eventDate));
        }

        BranchId = branchId;
        Title = title.Trim();
        EventDate = eventDate;
        EndDate = endDate;
        EventType = string.IsNullOrWhiteSpace(eventType)
            ? CalendarEventType.PublicHoliday
            : eventType.Trim().ToUpperInvariant();
        IsWorkingDay = isWorkingDay;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        UpdatedAt = utcNow;
    }
}
