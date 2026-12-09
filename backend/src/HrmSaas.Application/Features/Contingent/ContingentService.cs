using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Contingent;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Contingent;

public sealed class ContingentService : IContingentService
{
    private const int ExpiryAlertThresholdDays = 30;
    private const int NinetyDayReportAlertThresholdDays = 15;

    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public ContingentService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<ContractorContractDto>> GetContractsAsync(
        string? status,
        string? contractorType,
        CancellationToken cancellationToken = default)
    {
        var query = from c in _dbContext.ContractorContracts.AsNoTracking()
                    join d in _dbContext.Departments.AsNoTracking() on c.DepartmentId equals d.Id into deptJoin
                    from dept in deptJoin.DefaultIfEmpty()
                    select new { Contract = c, Department = dept };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Contract.Status == normalizedStatus);
        }

        if (!string.IsNullOrWhiteSpace(contractorType))
        {
            string normalizedType = contractorType.Trim().ToUpperInvariant();
            query = query.Where(x => x.Contract.ContractorType == normalizedType);
        }

        return await query
            .OrderByDescending(x => x.Contract.StartDate)
            .ThenBy(x => x.Contract.ContractNumber)
            .Select(x => new ContractorContractDto(
                x.Contract.Id,
                x.Contract.ContractNumber,
                x.Contract.ContractorName,
                x.Contract.ContractorType,
                x.Contract.Email,
                x.Contract.TaxId,
                x.Contract.DepartmentId,
                x.Department != null ? x.Department.Name : null,
                x.Contract.StartDate,
                x.Contract.EndDate,
                x.Contract.BillingRate,
                x.Contract.RateUnit,
                x.Contract.Currency,
                x.Contract.WithholdingTaxRatePercent,
                x.Contract.Status))
            .ToListAsync(cancellationToken);
    }

    public async Task<ContractorContractDto> CreateContractAsync(
        CreateContractorContractRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        if (string.IsNullOrWhiteSpace(request.ContractNumber) || string.IsNullOrWhiteSpace(request.ContractorName))
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { { "contractNumber", new[] { "Contract number and contractor name are required." } } });
        }

        if (request.EndDate < request.StartDate)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { { "endDate", new[] { "EndDate cannot be earlier than StartDate." } } });
        }

        if (request.BillingRate < 0m || request.WithholdingTaxRatePercent < 0m)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { { "billingRate", new[] { "Billing rate and tax rate cannot be negative." } } });
        }

        string normalizedNumber = request.ContractNumber.Trim().ToUpperInvariant();
        bool duplicate = await _dbContext.ContractorContracts
            .AnyAsync(x => x.ContractNumber == normalizedNumber, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Contractor contract '{normalizedNumber}' already exists.");
        }

        string? departmentName = null;
        if (request.DepartmentId.HasValue)
        {
            var dept = await _dbContext.Departments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.DepartmentId.Value, cancellationToken);
            if (dept is null)
            {
                throw new NotFoundException("Department not found.");
            }
            departmentName = dept.Name;
        }

        var entity = ContractorContract.Create(
            tenantId,
            companyId,
            normalizedNumber,
            request.ContractorName,
            request.ContractorType,
            request.Email,
            request.TaxId,
            request.DepartmentId,
            request.StartDate,
            request.EndDate,
            request.BillingRate,
            request.RateUnit,
            request.Currency,
            request.WithholdingTaxRatePercent);

        _dbContext.ContractorContracts.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ContractorContractDto(
            entity.Id,
            entity.ContractNumber,
            entity.ContractorName,
            entity.ContractorType,
            entity.Email,
            entity.TaxId,
            entity.DepartmentId,
            departmentName,
            entity.StartDate,
            entity.EndDate,
            entity.BillingRate,
            entity.RateUnit,
            entity.Currency,
            entity.WithholdingTaxRatePercent,
            entity.Status);
    }

    public async Task<IReadOnlyList<WithholdingTaxCertificateDto>> GetWhtCertificatesAsync(
        Guid? contractId,
        int? taxYear,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from w in _dbContext.WithholdingTaxCertificates.AsNoTracking()
                    join c in _dbContext.ContractorContracts.AsNoTracking() on w.ContractorContractId equals c.Id
                    select new { Cert = w, Contract = c };

        if (contractId.HasValue)
        {
            query = query.Where(x => x.Cert.ContractorContractId == contractId.Value);
        }

        if (taxYear.HasValue)
        {
            query = query.Where(x => x.Cert.TaxYear == taxYear.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Cert.Status == normalizedStatus);
        }

        return await query
            .OrderByDescending(x => x.Cert.PaymentDate)
            .ThenByDescending(x => x.Cert.CertificateNumber)
            .Select(x => new WithholdingTaxCertificateDto(
                x.Cert.Id,
                x.Cert.CertificateNumber,
                x.Cert.ContractorContractId,
                x.Contract.ContractNumber,
                x.Contract.ContractorName,
                x.Contract.TaxId,
                x.Cert.TaxFormType,
                x.Cert.TaxYear,
                x.Cert.PaymentDate,
                x.Cert.GrossAmount,
                x.Cert.TaxWithheldAmount,
                x.Cert.NetPaidAmount,
                x.Cert.Status,
                x.Cert.IssuedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<WithholdingTaxCertificateDto> CreateWhtCertificateAsync(
        CreateWithholdingTaxCertificateRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        if (string.IsNullOrWhiteSpace(request.CertificateNumber))
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { { "certificateNumber", new[] { "Certificate number is required." } } });
        }

        if (request.GrossAmount <= 0m || request.TaxWithheldAmount < 0m || request.TaxWithheldAmount > request.GrossAmount)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { { "grossAmount", new[] { "Invalid gross or tax withheld amounts." } } });
        }

        string normalizedNumber = request.CertificateNumber.Trim().ToUpperInvariant();
        bool duplicate = await _dbContext.WithholdingTaxCertificates
            .AnyAsync(x => x.CertificateNumber == normalizedNumber, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Withholding tax certificate '{normalizedNumber}' already exists.");
        }

        var contract = await _dbContext.ContractorContracts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ContractorContractId, cancellationToken);
        if (contract is null)
        {
            throw new NotFoundException("Contractor contract not found.");
        }

        DateTimeOffset? issuedAt = request.IssueImmediately ? DateTimeOffset.UtcNow : null;
        var entity = WithholdingTaxCertificate.Create(
            tenantId,
            companyId,
            normalizedNumber,
            contract.Id,
            request.TaxFormType,
            request.TaxYear,
            request.PaymentDate,
            request.GrossAmount,
            request.TaxWithheldAmount,
            issuedAt);

        _dbContext.WithholdingTaxCertificates.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WithholdingTaxCertificateDto(
            entity.Id,
            entity.CertificateNumber,
            entity.ContractorContractId,
            contract.ContractNumber,
            contract.ContractorName,
            contract.TaxId,
            entity.TaxFormType,
            entity.TaxYear,
            entity.PaymentDate,
            entity.GrossAmount,
            entity.TaxWithheldAmount,
            entity.NetPaidAmount,
            entity.Status,
            entity.IssuedAt);
    }

    public async Task<WithholdingTaxCertificateDto> IssueWhtCertificateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var cert = await _dbContext.WithholdingTaxCertificates
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (cert is null)
        {
            throw new NotFoundException("Withholding tax certificate not found.");
        }

        if (cert.Status == WhtCertificateStatus.Cancelled)
        {
            throw new ConflictException("Cannot issue a cancelled withholding tax certificate.");
        }

        if (cert.Status != WhtCertificateStatus.Issued)
        {
            cert.Issue(DateTimeOffset.UtcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var contract = await _dbContext.ContractorContracts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == cert.ContractorContractId, cancellationToken);

        return new WithholdingTaxCertificateDto(
            cert.Id,
            cert.CertificateNumber,
            cert.ContractorContractId,
            contract?.ContractNumber ?? "-",
            contract?.ContractorName ?? "-",
            contract?.TaxId,
            cert.TaxFormType,
            cert.TaxYear,
            cert.PaymentDate,
            cert.GrossAmount,
            cert.TaxWithheldAmount,
            cert.NetPaidAmount,
            cert.Status,
            cert.IssuedAt);
    }

    public async Task<IReadOnlyList<ForeignWorkPermitDto>> GetWorkPermitsAsync(
        string? status,
        bool alertsOnly,
        CancellationToken cancellationToken = default)
    {
        var rows = await (from p in _dbContext.ForeignWorkPermits.AsNoTracking()
                          join e in _dbContext.Employees.AsNoTracking() on p.EmployeeId equals e.Id
                          orderby p.WorkPermitExpiryDate, p.NinetyDayReportDueDate
                          select new { Permit = p, Employee = e })
            .ToListAsync(cancellationToken);

        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        string? normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToUpperInvariant();

        var result = new List<ForeignWorkPermitDto>();
        foreach (var row in rows)
        {
            ForeignWorkPermitDto dto = MapWorkPermitDto(
                row.Permit,
                row.Employee.EmployeeCode,
                $"{row.Employee.FirstName} {row.Employee.LastName}".Trim(),
                today);

            if (normalizedStatus is not null && dto.Status != normalizedStatus)
            {
                continue;
            }

            if (alertsOnly && !dto.HasExpiryAlert && !dto.HasNinetyDayReportAlert)
            {
                continue;
            }

            result.Add(dto);
        }

        return result;
    }

    public async Task<ForeignWorkPermitDto> CreateWorkPermitAsync(
        CreateForeignWorkPermitRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        if (string.IsNullOrWhiteSpace(request.PassportNumber) || string.IsNullOrWhiteSpace(request.WorkPermitNumber))
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { { "workPermitNumber", new[] { "Passport and work permit numbers are required." } } });
        }

        var employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Employee not found.");
        }

        string normalizedPermitNumber = request.WorkPermitNumber.Trim().ToUpperInvariant();
        bool duplicate = await _dbContext.ForeignWorkPermits
            .AnyAsync(x => x.WorkPermitNumber == normalizedPermitNumber, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Work permit '{normalizedPermitNumber}' already exists.");
        }

        var entity = ForeignWorkPermit.Create(
            tenantId,
            companyId,
            employee.Id,
            request.PassportNumber,
            request.Nationality,
            request.VisaType,
            request.VisaNumber,
            request.VisaExpiryDate,
            normalizedPermitNumber,
            request.WorkPermitExpiryDate,
            request.NinetyDayReportDueDate);

        _dbContext.ForeignWorkPermits.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        return MapWorkPermitDto(
            entity,
            employee.EmployeeCode,
            $"{employee.FirstName} {employee.LastName}".Trim(),
            today);
    }

    public async Task<ForeignWorkPermitDto> RecordNinetyDayReportAsync(
        Guid id,
        RecordNinetyDayReportRequest request,
        CancellationToken cancellationToken = default)
    {
        var permit = await _dbContext.ForeignWorkPermits
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (permit is null)
        {
            throw new NotFoundException("Foreign work permit not found.");
        }

        permit.RecordNinetyDayReport(request.ReportedDate, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == permit.EmployeeId, cancellationToken);

        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        return MapWorkPermitDto(
            permit,
            employee?.EmployeeCode ?? "-",
            employee is not null ? $"{employee.FirstName} {employee.LastName}".Trim() : "-",
            today);
    }

    public async Task<IReadOnlyList<ProjectTimesheetDto>> GetTimesheetsAsync(
        Guid? contractId,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from t in _dbContext.ProjectTimesheets.AsNoTracking()
                    join c in _dbContext.ContractorContracts.AsNoTracking() on t.ContractorContractId equals c.Id
                    select new { Timesheet = t, Contract = c };

        if (contractId.HasValue)
        {
            query = query.Where(x => x.Timesheet.ContractorContractId == contractId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Timesheet.Status == normalizedStatus);
        }

        return await query
            .OrderByDescending(x => x.Timesheet.WorkDate)
            .ThenBy(x => x.Timesheet.ProjectCode)
            .Select(x => new ProjectTimesheetDto(
                x.Timesheet.Id,
                x.Timesheet.ContractorContractId,
                x.Contract.ContractNumber,
                x.Contract.ContractorName,
                x.Timesheet.ProjectCode,
                x.Timesheet.ProjectName,
                x.Timesheet.WorkDate,
                x.Timesheet.HoursWorked,
                x.Timesheet.BillableAmount,
                x.Timesheet.Description,
                x.Timesheet.Status,
                x.Timesheet.ApprovedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectTimesheetDto> LogTimesheetAsync(
        LogProjectTimesheetRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        if (request.HoursWorked <= 0m || request.BillableAmount < 0m)
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { { "hoursWorked", new[] { "Hours worked must be positive and billable amount cannot be negative." } } });
        }

        var contract = await _dbContext.ContractorContracts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ContractorContractId, cancellationToken);
        if (contract is null)
        {
            throw new NotFoundException("Contractor contract not found.");
        }

        var entity = ProjectTimesheet.Create(
            tenantId,
            companyId,
            contract.Id,
            request.ProjectCode,
            request.ProjectName,
            request.WorkDate,
            request.HoursWorked,
            request.BillableAmount,
            request.Description);

        _dbContext.ProjectTimesheets.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ProjectTimesheetDto(
            entity.Id,
            entity.ContractorContractId,
            contract.ContractNumber,
            contract.ContractorName,
            entity.ProjectCode,
            entity.ProjectName,
            entity.WorkDate,
            entity.HoursWorked,
            entity.BillableAmount,
            entity.Description,
            entity.Status,
            entity.ApprovedAt);
    }

    public async Task<ProjectTimesheetDto> ApproveTimesheetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var timesheet = await _dbContext.ProjectTimesheets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (timesheet is null)
        {
            throw new NotFoundException("Project timesheet not found.");
        }

        if (timesheet.Status == ProjectTimesheetStatus.Rejected)
        {
            throw new ConflictException("Cannot approve a rejected timesheet.");
        }

        if (timesheet.Status == ProjectTimesheetStatus.Submitted)
        {
            timesheet.Approve(DateTimeOffset.UtcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var contract = await _dbContext.ContractorContracts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == timesheet.ContractorContractId, cancellationToken);

        return new ProjectTimesheetDto(
            timesheet.Id,
            timesheet.ContractorContractId,
            contract?.ContractNumber ?? "-",
            contract?.ContractorName ?? "-",
            timesheet.ProjectCode,
            timesheet.ProjectName,
            timesheet.WorkDate,
            timesheet.HoursWorked,
            timesheet.BillableAmount,
            timesheet.Description,
            timesheet.Status,
            timesheet.ApprovedAt);
    }

    public async Task<ContingentLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default)
    {
        List<ContingentLookupItemDto> employees = await _dbContext.Employees
            .AsNoTracking()
            .OrderBy(x => x.EmployeeCode)
            .Select(x => new ContingentLookupItemDto(
                x.Id,
                x.EmployeeCode,
                x.FirstName + " " + x.LastName))
            .ToListAsync(cancellationToken);

        List<ContingentLookupItemDto> departments = await _dbContext.Departments
            .AsNoTracking()
            .OrderBy(x => x.Code)
            .Select(x => new ContingentLookupItemDto(
                x.Id,
                x.Code,
                x.Name))
            .ToListAsync(cancellationToken);

        return new ContingentLookupsDto(employees, departments);
    }

    private static ForeignWorkPermitDto MapWorkPermitDto(
        ForeignWorkPermit permit,
        string employeeCode,
        string employeeName,
        DateOnly today)
    {
        int daysUntilVisa = permit.VisaExpiryDate.DayNumber - today.DayNumber;
        int daysUntilPermit = permit.WorkPermitExpiryDate.DayNumber - today.DayNumber;
        int daysUntilNinetyDay = permit.NinetyDayReportDueDate.DayNumber - today.DayNumber;

        bool hasExpiryAlert = daysUntilVisa <= ExpiryAlertThresholdDays || daysUntilPermit <= ExpiryAlertThresholdDays;
        bool hasNinetyDayAlert = daysUntilNinetyDay <= NinetyDayReportAlertThresholdDays;
        string effectiveStatus = ResolveWorkPermitStatus(permit.Status, daysUntilVisa, daysUntilPermit);

        return new ForeignWorkPermitDto(
            permit.Id,
            permit.EmployeeId,
            employeeCode,
            employeeName,
            permit.PassportNumber,
            permit.Nationality,
            permit.VisaType,
            permit.VisaNumber,
            permit.VisaExpiryDate,
            permit.WorkPermitNumber,
            permit.WorkPermitExpiryDate,
            permit.NinetyDayReportDueDate,
            permit.LastNinetyDayReportedAt,
            effectiveStatus,
            daysUntilVisa,
            daysUntilPermit,
            daysUntilNinetyDay,
            hasExpiryAlert,
            hasNinetyDayAlert);
    }

    private static string ResolveWorkPermitStatus(string persistedStatus, int daysUntilVisa, int daysUntilPermit)
    {
        if (persistedStatus == WorkPermitStatus.Cancelled || persistedStatus == WorkPermitStatus.Renewing)
        {
            return persistedStatus;
        }

        if (daysUntilVisa < 0 || daysUntilPermit < 0)
        {
            return WorkPermitStatus.Expired;
        }

        if (daysUntilVisa <= ExpiryAlertThresholdDays || daysUntilPermit <= ExpiryAlertThresholdDays)
        {
            return WorkPermitStatus.ExpiringSoon;
        }

        return persistedStatus;
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }
}
