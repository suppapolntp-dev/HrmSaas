using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Compliance;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Compliance;

public interface IComplianceService
{
    Task<IReadOnlyList<PdpaConsentVersionDto>> GetConsentVersionsAsync(bool includeInactive, CancellationToken cancellationToken = default);
    Task<PdpaConsentVersionDto> CreateConsentVersionAsync(CreatePdpaConsentVersionRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PdpaConsentRecordDto>> GetConsentRecordsAsync(Guid? versionId, string? status, CancellationToken cancellationToken = default);
    Task<PdpaConsentRecordDto> RecordConsentAsync(RecordPdpaConsentRequest request, string? ipAddress, CancellationToken cancellationToken = default);
    Task<PdpaConsentRecordDto> WithdrawConsentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DataRetentionPolicyDto>> GetRetentionPoliciesAsync(bool includeInactive, CancellationToken cancellationToken = default);
    Task<DataRetentionPolicyDto> CreateRetentionPolicyAsync(CreateDataRetentionPolicyRequest request, CancellationToken cancellationToken = default);
    Task<DataRetentionPolicyDto> ExecuteRetentionPolicyAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OhsIncidentDto>> GetOhsIncidentsAsync(string? status, string? severity, CancellationToken cancellationToken = default);
    Task<OhsIncidentDto> ReportOhsIncidentAsync(ReportOhsIncidentRequest request, CancellationToken cancellationToken = default);
    Task<OhsIncidentDto> UpdateOhsIncidentAsync(Guid id, UpdateOhsIncidentRequest request, CancellationToken cancellationToken = default);
}

public sealed class ComplianceService : IComplianceService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public ComplianceService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<PdpaConsentVersionDto>> GetConsentVersionsAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        IQueryable<PdpaConsentVersion> query = _dbContext.PdpaConsentVersions.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        return await query
            .OrderByDescending(x => x.EffectiveFrom)
            .ThenBy(x => x.Code)
            .Select(x => new PdpaConsentVersionDto(
                x.Id,
                x.Code,
                x.VersionNumber,
                x.Title,
                x.ContentMarkdown,
                x.PurposeCategory,
                x.EffectiveFrom,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<PdpaConsentVersionDto> CreateConsentVersionAsync(
        CreatePdpaConsentVersionRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.PdpaConsentVersions
            .AnyAsync(x => x.Code == normalizedCode && x.VersionNumber == request.VersionNumber.Trim(), cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"PDPA consent version '{normalizedCode}' v{request.VersionNumber.Trim()} already exists.");
        }

        var entity = PdpaConsentVersion.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.VersionNumber,
            request.Title,
            request.ContentMarkdown,
            request.PurposeCategory,
            request.EffectiveFrom,
            request.IsActive);

        _dbContext.PdpaConsentVersions.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new PdpaConsentVersionDto(
            entity.Id,
            entity.Code,
            entity.VersionNumber,
            entity.Title,
            entity.ContentMarkdown,
            entity.PurposeCategory,
            entity.EffectiveFrom,
            entity.IsActive);
    }

    public async Task<IReadOnlyList<PdpaConsentRecordDto>> GetConsentRecordsAsync(
        Guid? versionId,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from r in _dbContext.PdpaConsentRecords.AsNoTracking()
                    join v in _dbContext.PdpaConsentVersions.AsNoTracking() on r.ConsentVersionId equals v.Id
                    join e in _dbContext.Employees.AsNoTracking() on r.EmployeeId equals e.Id into empJoin
                    from emp in empJoin.DefaultIfEmpty()
                    select new { Record = r, Version = v, Employee = emp };

        if (versionId.HasValue)
        {
            query = query.Where(x => x.Record.ConsentVersionId == versionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Record.Status == normalizedStatus);
        }

        return await query
            .OrderByDescending(x => x.Record.ConsentedAt)
            .Select(x => new PdpaConsentRecordDto(
                x.Record.Id,
                x.Record.ConsentVersionId,
                x.Version.Code,
                x.Version.VersionNumber,
                x.Version.Title,
                x.Record.EmployeeId,
                x.Employee != null ? x.Employee.EmployeeCode : null,
                x.Employee != null ? x.Employee.FirstName + " " + x.Employee.LastName : null,
                x.Record.SubjectEmail,
                x.Record.SubjectName,
                x.Record.Status,
                x.Record.ConsentedAt,
                x.Record.WithdrawnAt,
                x.Record.IpAddress))
            .ToListAsync(cancellationToken);
    }

    public async Task<PdpaConsentRecordDto> RecordConsentAsync(
        RecordPdpaConsentRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        var version = await _dbContext.PdpaConsentVersions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ConsentVersionId, cancellationToken);
        if (version is null)
        {
            throw new NotFoundException("PDPA consent version not found.");
        }

        string? employeeCode = null;
        string? employeeName = null;
        if (request.EmployeeId.HasValue)
        {
            var employee = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.EmployeeId.Value, cancellationToken);
            if (employee is null)
            {
                throw new NotFoundException("Employee not found.");
            }
            employeeCode = employee.EmployeeCode;
            employeeName = $"{employee.FirstName} {employee.LastName}";
        }

        var record = PdpaConsentRecord.Create(
            tenantId,
            companyId,
            request.ConsentVersionId,
            request.EmployeeId,
            request.SubjectEmail,
            request.SubjectName,
            DateTimeOffset.UtcNow,
            ipAddress);

        _dbContext.PdpaConsentRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new PdpaConsentRecordDto(
            record.Id,
            record.ConsentVersionId,
            version.Code,
            version.VersionNumber,
            version.Title,
            record.EmployeeId,
            employeeCode,
            employeeName,
            record.SubjectEmail,
            record.SubjectName,
            record.Status,
            record.ConsentedAt,
            record.WithdrawnAt,
            record.IpAddress);
    }

    public async Task<PdpaConsentRecordDto> WithdrawConsentAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.PdpaConsentRecords
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (record is null)
        {
            throw new NotFoundException("PDPA consent record not found.");
        }

        if (record.Status == PdpaConsentStatus.Withdrawn)
        {
            throw new ConflictException("PDPA consent has already been withdrawn.");
        }

        record.Withdraw(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var version = await _dbContext.PdpaConsentVersions
            .AsNoTracking()
            .FirstAsync(x => x.Id == record.ConsentVersionId, cancellationToken);

        string? employeeCode = null;
        string? employeeName = null;
        if (record.EmployeeId.HasValue)
        {
            var employee = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == record.EmployeeId.Value, cancellationToken);
            if (employee is not null)
            {
                employeeCode = employee.EmployeeCode;
                employeeName = $"{employee.FirstName} {employee.LastName}";
            }
        }

        return new PdpaConsentRecordDto(
            record.Id,
            record.ConsentVersionId,
            version.Code,
            version.VersionNumber,
            version.Title,
            record.EmployeeId,
            employeeCode,
            employeeName,
            record.SubjectEmail,
            record.SubjectName,
            record.Status,
            record.ConsentedAt,
            record.WithdrawnAt,
            record.IpAddress);
    }

    public async Task<IReadOnlyList<DataRetentionPolicyDto>> GetRetentionPoliciesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        IQueryable<DataRetentionPolicy> query = _dbContext.DataRetentionPolicies.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        return await query
            .OrderBy(x => x.Code)
            .Select(x => new DataRetentionPolicyDto(
                x.Id,
                x.Code,
                x.DataCategory,
                x.RetentionDays,
                x.ActionOnExpiry,
                x.LegalBasis,
                x.IsActive,
                x.LastExecutedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<DataRetentionPolicyDto> CreateRetentionPolicyAsync(
        CreateDataRetentionPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.DataRetentionPolicies
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Data retention policy code '{normalizedCode}' already exists.");
        }

        var policy = DataRetentionPolicy.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.DataCategory,
            request.RetentionDays,
            request.ActionOnExpiry,
            request.LegalBasis,
            request.IsActive);

        _dbContext.DataRetentionPolicies.Add(policy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DataRetentionPolicyDto(
            policy.Id,
            policy.Code,
            policy.DataCategory,
            policy.RetentionDays,
            policy.ActionOnExpiry,
            policy.LegalBasis,
            policy.IsActive,
            policy.LastExecutedAt);
    }

    public async Task<DataRetentionPolicyDto> ExecuteRetentionPolicyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var policy = await _dbContext.DataRetentionPolicies
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (policy is null)
        {
            throw new NotFoundException("Data retention policy not found.");
        }

        policy.MarkExecuted(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DataRetentionPolicyDto(
            policy.Id,
            policy.Code,
            policy.DataCategory,
            policy.RetentionDays,
            policy.ActionOnExpiry,
            policy.LegalBasis,
            policy.IsActive,
            policy.LastExecutedAt);
    }

    public async Task<IReadOnlyList<OhsIncidentDto>> GetOhsIncidentsAsync(
        string? status,
        string? severity,
        CancellationToken cancellationToken = default)
    {
        var query = from i in _dbContext.OhsIncidents.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on i.AffectedEmployeeId equals e.Id into empJoin
                    from emp in empJoin.DefaultIfEmpty()
                    select new { Incident = i, Employee = emp };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Incident.Status == normalizedStatus);
        }

        if (!string.IsNullOrWhiteSpace(severity))
        {
            string normalizedSeverity = severity.Trim().ToUpperInvariant();
            query = query.Where(x => x.Incident.Severity == normalizedSeverity);
        }

        return await query
            .OrderByDescending(x => x.Incident.IncidentDateTime)
            .Select(x => new OhsIncidentDto(
                x.Incident.Id,
                x.Incident.IncidentNumber,
                x.Incident.AffectedEmployeeId,
                x.Employee != null ? x.Employee.EmployeeCode : null,
                x.Employee != null ? x.Employee.FirstName + " " + x.Employee.LastName : null,
                x.Incident.BranchId,
                x.Incident.IncidentDateTime,
                x.Incident.Location,
                x.Incident.Severity,
                x.Incident.Description,
                x.Incident.RootCause,
                x.Incident.CorrectiveAction,
                x.Incident.WorkDaysLost,
                x.Incident.CompensationFundClaimed,
                x.Incident.Status))
            .ToListAsync(cancellationToken);
    }

    public async Task<OhsIncidentDto> ReportOhsIncidentAsync(
        ReportOhsIncidentRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        string? employeeCode = null;
        string? employeeName = null;
        if (request.AffectedEmployeeId.HasValue)
        {
            var employee = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.AffectedEmployeeId.Value, cancellationToken);
            if (employee is null)
            {
                throw new NotFoundException("Affected employee not found.");
            }
            employeeCode = employee.EmployeeCode;
            employeeName = $"{employee.FirstName} {employee.LastName}";
        }

        string incidentNumber = $"OHS-{DateTimeOffset.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        var incident = OhsIncident.Create(
            tenantId,
            companyId,
            incidentNumber,
            request.AffectedEmployeeId,
            request.BranchId,
            request.IncidentDateTime,
            request.Location,
            request.Severity,
            request.Description,
            request.WorkDaysLost,
            request.CompensationFundClaimed);

        _dbContext.OhsIncidents.Add(incident);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OhsIncidentDto(
            incident.Id,
            incident.IncidentNumber,
            incident.AffectedEmployeeId,
            employeeCode,
            employeeName,
            incident.BranchId,
            incident.IncidentDateTime,
            incident.Location,
            incident.Severity,
            incident.Description,
            incident.RootCause,
            incident.CorrectiveAction,
            incident.WorkDaysLost,
            incident.CompensationFundClaimed,
            incident.Status);
    }

    public async Task<OhsIncidentDto> UpdateOhsIncidentAsync(
        Guid id,
        UpdateOhsIncidentRequest request,
        CancellationToken cancellationToken = default)
    {
        var incident = await _dbContext.OhsIncidents
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (incident is null)
        {
            throw new NotFoundException("OHS incident not found.");
        }

        incident.UpdateInvestigation(request.RootCause, request.CorrectiveAction, request.Status, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        string? employeeCode = null;
        string? employeeName = null;
        if (incident.AffectedEmployeeId.HasValue)
        {
            var employee = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == incident.AffectedEmployeeId.Value, cancellationToken);
            if (employee is not null)
            {
                employeeCode = employee.EmployeeCode;
                employeeName = $"{employee.FirstName} {employee.LastName}";
            }
        }

        return new OhsIncidentDto(
            incident.Id,
            incident.IncidentNumber,
            incident.AffectedEmployeeId,
            employeeCode,
            employeeName,
            incident.BranchId,
            incident.IncidentDateTime,
            incident.Location,
            incident.Severity,
            incident.Description,
            incident.RootCause,
            incident.CorrectiveAction,
            incident.WorkDaysLost,
            incident.CompensationFundClaimed,
            incident.Status);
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
