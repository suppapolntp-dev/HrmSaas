using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Common;
using HrmSaas.Domain.Compensation;
using HrmSaas.Domain.Employees;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Compensation;

public sealed class CompensationService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public CompensationService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<SalaryStructureDto>> GetSalaryStructuresAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var query = from s in _dbContext.SalaryStructures.AsNoTracking()
                    join g in _dbContext.JobGrades.AsNoTracking() on s.JobGradeId equals g.Id
                    select new { Structure = s, Grade = g };

        if (!includeInactive)
        {
            query = query.Where(x => x.Structure.IsActive);
        }

        return await query
            .OrderBy(x => x.Grade.LevelOrder)
            .ThenBy(x => x.Structure.Code)
            .Select(x => new SalaryStructureDto(
                x.Structure.Id,
                x.Structure.JobGradeId,
                x.Grade.Code,
                x.Grade.Name,
                x.Structure.Code,
                x.Structure.Name,
                x.Structure.Currency,
                x.Structure.MinSalary,
                x.Structure.MidSalary,
                x.Structure.MaxSalary,
                x.Structure.EffectiveFrom,
                x.Structure.EffectiveTo,
                x.Structure.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<SalaryStructureDto> CreateSalaryStructureAsync(
        CreateSalaryStructureRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.SalaryStructures
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Salary structure code '{normalizedCode}' already exists.");
        }

        var grade = await _dbContext.JobGrades
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.JobGradeId, cancellationToken);
        if (grade is null)
        {
            throw new NotFoundException("Job grade not found.");
        }

        var structure = SalaryStructure.Create(
            tenantId,
            companyId,
            request.JobGradeId,
            normalizedCode,
            request.Name,
            request.Currency,
            request.MinSalary,
            request.MidSalary,
            request.MaxSalary,
            request.EffectiveFrom,
            request.EffectiveTo,
            request.IsActive);

        _dbContext.SalaryStructures.Add(structure);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new SalaryStructureDto(
            structure.Id,
            structure.JobGradeId,
            grade.Code,
            grade.Name,
            structure.Code,
            structure.Name,
            structure.Currency,
            structure.MinSalary,
            structure.MidSalary,
            structure.MaxSalary,
            structure.EffectiveFrom,
            structure.EffectiveTo,
            structure.IsActive);
    }

    public async Task<IReadOnlyList<WelfarePolicyDto>> GetWelfarePoliciesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var query = from p in _dbContext.WelfarePolicies.AsNoTracking()
                    join g in _dbContext.JobGrades.AsNoTracking() on p.JobGradeId equals g.Id into gradeJoin
                    from grade in gradeJoin.DefaultIfEmpty()
                    select new { Policy = p, GradeName = grade != null ? grade.Name : null };

        if (!includeInactive)
        {
            query = query.Where(x => x.Policy.IsActive);
        }

        return await query
            .OrderBy(x => x.Policy.Name)
            .Select(x => new WelfarePolicyDto(
                x.Policy.Id,
                x.Policy.Code,
                x.Policy.Name,
                x.Policy.Category,
                x.Policy.AnnualLimitAmount,
                x.Policy.JobGradeId,
                x.GradeName,
                x.Policy.MinTenureMonths,
                x.Policy.RequiresReceipt,
                x.Policy.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<WelfarePolicyDto> CreateWelfarePolicyAsync(
        CreateWelfarePolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.WelfarePolicies
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Welfare policy code '{normalizedCode}' already exists.");
        }

        string? gradeName = null;
        if (request.JobGradeId.HasValue)
        {
            var grade = await _dbContext.JobGrades
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.JobGradeId.Value, cancellationToken);
            if (grade is null)
            {
                throw new NotFoundException("Job grade not found.");
            }
            gradeName = grade.Name;
        }

        var policy = WelfarePolicy.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Name,
            request.Category,
            request.AnnualLimitAmount,
            request.JobGradeId,
            request.MinTenureMonths,
            request.RequiresReceipt,
            request.IsActive);

        _dbContext.WelfarePolicies.Add(policy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WelfarePolicyDto(
            policy.Id,
            policy.Code,
            policy.Name,
            policy.Category,
            policy.AnnualLimitAmount,
            policy.JobGradeId,
            gradeName,
            policy.MinTenureMonths,
            policy.RequiresReceipt,
            policy.IsActive);
    }

    public async Task<IReadOnlyList<WelfareClaimDto>> GetMyWelfareClaimsAsync(
        CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);
        return await QueryWelfareClaimsAsync(employee.Id, null, cancellationToken);
    }

    public async Task<IReadOnlyList<WelfareClaimDto>> GetWelfareClaimsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        return await QueryWelfareClaimsAsync(null, status, cancellationToken);
    }

    public async Task<WelfareClaimDto> SubmitWelfareClaimAsync(
        SubmitWelfareClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        WelfarePolicy policy = await _dbContext.WelfarePolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.WelfarePolicyId && x.IsActive, cancellationToken)
            ?? throw new NotFoundException("Active welfare policy not found.");

        if (policy.RequiresReceipt && string.IsNullOrWhiteSpace(request.ReceiptUrl))
        {
            throw new ConflictException("Receipt URL is required for this welfare policy.");
        }

        var yearStart = new DateOnly(request.ClaimDate.Year, 1, 1);
        var yearEnd = new DateOnly(request.ClaimDate.Year, 12, 31);

        decimal usedAmount = await _dbContext.WelfareClaims
            .AsNoTracking()
            .Where(x => x.EmployeeId == employee.Id
                && x.WelfarePolicyId == policy.Id
                && x.ClaimDate >= yearStart
                && x.ClaimDate <= yearEnd
                && x.Status != WelfareClaimStatus.Rejected)
            .SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m;

        if (usedAmount + request.Amount > policy.AnnualLimitAmount)
        {
            throw new ConflictException(
                $"Claim exceeds annual welfare limit ({policy.AnnualLimitAmount:N2}). Used: {usedAmount:N2}.");
        }

        var claim = WelfareClaim.Create(
            tenantId,
            companyId,
            employee.Id,
            policy.Id,
            request.ClaimDate,
            request.Amount,
            request.Description,
            request.ReceiptUrl);

        _dbContext.WelfareClaims.Add(claim);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetWelfareClaimByIdAsync(claim.Id, cancellationToken);
    }

    public async Task<WelfareClaimDto> DecideWelfareClaimAsync(
        Guid claimId,
        DecideWelfareClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        Employee approver = await RequireCurrentEmployeeAsync(cancellationToken);
        WelfareClaim claim = await _dbContext.WelfareClaims
            .FirstOrDefaultAsync(x => x.Id == claimId, cancellationToken)
            ?? throw new NotFoundException("Welfare claim not found.");

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Result result = request.Approve
            ? claim.Approve(approver.Id, now)
            : claim.Reject(approver.Id, request.RejectionReason, now);

        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetWelfareClaimByIdAsync(claim.Id, cancellationToken);
    }

    public async Task<WelfareClaimDto> MarkWelfareClaimPaidAsync(
        Guid claimId,
        CancellationToken cancellationToken = default)
    {
        WelfareClaim claim = await _dbContext.WelfareClaims
            .FirstOrDefaultAsync(x => x.Id == claimId, cancellationToken)
            ?? throw new NotFoundException("Welfare claim not found.");

        Result result = claim.MarkPaid(DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetWelfareClaimByIdAsync(claim.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<GroupInsurancePolicyDto>> GetInsurancePoliciesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.GroupInsurancePolicies
            .AsNoTracking()
            .OrderByDescending(x => x.CoverageStartDate)
            .Select(x => new GroupInsurancePolicyDto(
                x.Id,
                x.PolicyNumber,
                x.ProviderName,
                x.PlanName,
                x.CoverageStartDate,
                x.CoverageEndDate,
                x.EmployerPremiumMonthly,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<GroupInsurancePolicyDto> CreateInsurancePolicyAsync(
        CreateGroupInsurancePolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedNumber = request.PolicyNumber.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.GroupInsurancePolicies
            .AnyAsync(x => x.PolicyNumber == normalizedNumber, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Policy number '{normalizedNumber}' already exists.");
        }

        var policy = GroupInsurancePolicy.Create(
            tenantId,
            companyId,
            normalizedNumber,
            request.ProviderName,
            request.PlanName,
            request.CoverageStartDate,
            request.CoverageEndDate,
            request.EmployerPremiumMonthly,
            request.IsActive);

        _dbContext.GroupInsurancePolicies.Add(policy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GroupInsurancePolicyDto(
            policy.Id,
            policy.PolicyNumber,
            policy.ProviderName,
            policy.PlanName,
            policy.CoverageStartDate,
            policy.CoverageEndDate,
            policy.EmployerPremiumMonthly,
            policy.IsActive);
    }

    public async Task<IReadOnlyList<GroupInsuranceMemberDto>> GetInsuranceMembersAsync(
        Guid? policyId,
        CancellationToken cancellationToken = default)
    {
        var query = from m in _dbContext.GroupInsuranceMembers.AsNoTracking()
                    join p in _dbContext.GroupInsurancePolicies.AsNoTracking() on m.PolicyId equals p.Id
                    join e in _dbContext.Employees.AsNoTracking() on m.EmployeeId equals e.Id
                    select new { Member = m, Policy = p, Employee = e };

        if (policyId.HasValue)
        {
            query = query.Where(x => x.Member.PolicyId == policyId.Value);
        }

        return await query
            .OrderByDescending(x => x.Member.EnrolledDate)
            .Select(x => new GroupInsuranceMemberDto(
                x.Member.Id,
                x.Member.PolicyId,
                x.Policy.PolicyNumber,
                x.Member.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Member.MemberType,
                x.Member.MemberName,
                x.Member.NationalIdLast4,
                x.Member.EnrolledDate,
                x.Member.TerminatedDate,
                x.Member.Status))
            .ToListAsync(cancellationToken);
    }

    public async Task<GroupInsuranceMemberDto> EnrollInsuranceMemberAsync(
        EnrollInsuranceMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        GroupInsurancePolicy policy = await _dbContext.GroupInsurancePolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PolicyId, cancellationToken)
            ?? throw new NotFoundException("Group insurance policy not found.");

        Employee employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.EmployeeId, cancellationToken)
            ?? throw new NotFoundException("Employee not found.");

        var member = GroupInsuranceMember.Create(
            tenantId,
            companyId,
            policy.Id,
            employee.Id,
            request.MemberType,
            request.MemberName,
            request.NationalIdLast4,
            request.EnrolledDate);

        _dbContext.GroupInsuranceMembers.Add(member);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GroupInsuranceMemberDto(
            member.Id,
            member.PolicyId,
            policy.PolicyNumber,
            member.EmployeeId,
            employee.EmployeeCode,
            $"{employee.FirstName} {employee.LastName}",
            member.MemberType,
            member.MemberName,
            member.NationalIdLast4,
            member.EnrolledDate,
            member.TerminatedDate,
            member.Status);
    }

    public async Task<GroupInsuranceMemberDto> TerminateInsuranceMemberAsync(
        Guid memberId,
        TerminateInsuranceMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        GroupInsuranceMember member = await _dbContext.GroupInsuranceMembers
            .FirstOrDefaultAsync(x => x.Id == memberId, cancellationToken)
            ?? throw new NotFoundException("Group insurance member not found.");

        Result result = member.Terminate(request.TerminatedDate, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var items = await GetInsuranceMembersAsync(member.PolicyId, cancellationToken);
        return items.First(x => x.Id == member.Id);
    }

    public async Task<IReadOnlyList<EmployeeLoanDto>> GetMyLoansAsync(CancellationToken cancellationToken = default)
    {
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);
        return await QueryLoansAsync(employee.Id, null, cancellationToken);
    }

    public async Task<IReadOnlyList<EmployeeLoanDto>> GetLoansAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        return await QueryLoansAsync(null, status, cancellationToken);
    }

    public async Task<EmployeeLoanDto> RequestLoanAsync(
        RequestEmployeeLoanRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee employee = await RequireCurrentEmployeeAsync(cancellationToken);

        var loan = EmployeeLoan.Create(
            tenantId,
            companyId,
            employee.Id,
            request.LoanType,
            request.PrincipalAmount,
            request.InterestRatePercent,
            request.InstallmentMonths,
            request.StartPeriodCode);

        _dbContext.EmployeeLoans.Add(loan);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new EmployeeLoanDto(
            loan.Id,
            loan.EmployeeId,
            employee.EmployeeCode,
            $"{employee.FirstName} {employee.LastName}",
            loan.LoanType,
            loan.PrincipalAmount,
            loan.InterestRatePercent,
            loan.InstallmentMonths,
            loan.MonthlyDeductionAmount,
            loan.RemainingBalance,
            loan.StartPeriodCode,
            loan.Status,
            loan.ApprovedAt,
            loan.RejectionReason);
    }

    public async Task<EmployeeLoanDto> DecideLoanAsync(
        Guid loanId,
        DecideEmployeeLoanRequest request,
        CancellationToken cancellationToken = default)
    {
        Employee approver = await RequireCurrentEmployeeAsync(cancellationToken);
        EmployeeLoan loan = await _dbContext.EmployeeLoans
            .FirstOrDefaultAsync(x => x.Id == loanId, cancellationToken)
            ?? throw new NotFoundException("Employee loan not found.");

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Result result = request.Approve
            ? loan.Approve(approver.Id, now)
            : loan.Reject(approver.Id, request.RejectionReason, now);

        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var loans = await QueryLoansAsync(loan.EmployeeId, null, cancellationToken);
        return loans.First(x => x.Id == loan.Id);
    }

    private async Task<IReadOnlyList<WelfareClaimDto>> QueryWelfareClaimsAsync(
        Guid? employeeId,
        string? status,
        CancellationToken cancellationToken)
    {
        var query = from c in _dbContext.WelfareClaims.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on c.EmployeeId equals e.Id
                    join p in _dbContext.WelfarePolicies.AsNoTracking() on c.WelfarePolicyId equals p.Id
                    select new { Claim = c, Employee = e, Policy = p };

        if (employeeId.HasValue)
        {
            query = query.Where(x => x.Claim.EmployeeId == employeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Claim.Status == normalized);
        }

        return await query
            .OrderByDescending(x => x.Claim.ClaimDate)
            .ThenByDescending(x => x.Claim.CreatedAt)
            .Select(x => new WelfareClaimDto(
                x.Claim.Id,
                x.Claim.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Claim.WelfarePolicyId,
                x.Policy.Code,
                x.Policy.Name,
                x.Claim.ClaimDate,
                x.Claim.Amount,
                x.Claim.Description,
                x.Claim.ReceiptUrl,
                x.Claim.Status,
                x.Claim.ApprovedAt,
                x.Claim.PaidAt,
                x.Claim.RejectionReason))
            .ToListAsync(cancellationToken);
    }

    private async Task<WelfareClaimDto> GetWelfareClaimByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var list = await (from c in _dbContext.WelfareClaims.AsNoTracking()
                          join e in _dbContext.Employees.AsNoTracking() on c.EmployeeId equals e.Id
                          join p in _dbContext.WelfarePolicies.AsNoTracking() on c.WelfarePolicyId equals p.Id
                          where c.Id == id
                          select new WelfareClaimDto(
                              c.Id,
                              c.EmployeeId,
                              e.EmployeeCode,
                              e.FirstName + " " + e.LastName,
                              c.WelfarePolicyId,
                              p.Code,
                              p.Name,
                              c.ClaimDate,
                              c.Amount,
                              c.Description,
                              c.ReceiptUrl,
                              c.Status,
                              c.ApprovedAt,
                              c.PaidAt,
                              c.RejectionReason))
            .ToListAsync(cancellationToken);

        return list.FirstOrDefault() ?? throw new NotFoundException("Welfare claim not found.");
    }

    private async Task<IReadOnlyList<EmployeeLoanDto>> QueryLoansAsync(
        Guid? employeeId,
        string? status,
        CancellationToken cancellationToken)
    {
        var query = from l in _dbContext.EmployeeLoans.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on l.EmployeeId equals e.Id
                    select new { Loan = l, Employee = e };

        if (employeeId.HasValue)
        {
            query = query.Where(x => x.Loan.EmployeeId == employeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Loan.Status == normalized);
        }

        return await query
            .OrderByDescending(x => x.Loan.CreatedAt)
            .Select(x => new EmployeeLoanDto(
                x.Loan.Id,
                x.Loan.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Loan.LoanType,
                x.Loan.PrincipalAmount,
                x.Loan.InterestRatePercent,
                x.Loan.InstallmentMonths,
                x.Loan.MonthlyDeductionAmount,
                x.Loan.RemainingBalance,
                x.Loan.StartPeriodCode,
                x.Loan.Status,
                x.Loan.ApprovedAt,
                x.Loan.RejectionReason))
            .ToListAsync(cancellationToken);
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private async Task<Employee> RequireCurrentEmployeeAsync(CancellationToken cancellationToken)
    {
        Guid userId = _tenantContext.CurrentUserId
            ?? throw new UnauthorizedException("Authenticated user context is required.");

        Employee? employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        return employee ?? throw new NotFoundException("Employee profile for current user was not found.");
    }
}
