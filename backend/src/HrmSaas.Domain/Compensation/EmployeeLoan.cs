using HrmSaas.Domain.Common;

namespace HrmSaas.Domain.Compensation;

public static class EmployeeLoanType
{
    public const string WelfareLoan = "WELFARE_LOAN";
    public const string EwaAdvance = "EWA_ADVANCE";
    public const string Emergency = "EMERGENCY";
}

public static class EmployeeLoanStatus
{
    public const string Pending = "PENDING";
    public const string Active = "ACTIVE";
    public const string Completed = "COMPLETED";
    public const string Rejected = "REJECTED";
}

public sealed class EmployeeLoan : TenantCompanyEntity
{
    private EmployeeLoan()
    {
    }

    public Guid EmployeeId { get; private set; }
    public string LoanType { get; private set; } = EmployeeLoanType.WelfareLoan;
    public decimal PrincipalAmount { get; private set; }
    public decimal InterestRatePercent { get; private set; }
    public int InstallmentMonths { get; private set; }
    public decimal MonthlyDeductionAmount { get; private set; }
    public decimal RemainingBalance { get; private set; }
    public string StartPeriodCode { get; private set; } = string.Empty;
    public string Status { get; private set; } = EmployeeLoanStatus.Pending;
    public Guid? ApprovedByEmployeeId { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public string? RejectionReason { get; private set; }
    public uint RowVersion { get; private set; }

    public static EmployeeLoan Create(
        Guid tenantId,
        Guid companyId,
        Guid employeeId,
        string loanType,
        decimal principalAmount,
        decimal interestRatePercent,
        int installmentMonths,
        string startPeriodCode,
        Guid? id = null)
    {
        if (principalAmount <= 0m)
        {
            throw new ArgumentException("Principal amount must be greater than zero.", nameof(principalAmount));
        }

        if (interestRatePercent < 0m)
        {
            throw new ArgumentException("Interest rate cannot be negative.", nameof(interestRatePercent));
        }

        if (installmentMonths <= 0)
        {
            throw new ArgumentException("Installment months must be greater than zero.", nameof(installmentMonths));
        }

        if (string.IsNullOrWhiteSpace(startPeriodCode))
        {
            throw new ArgumentException("Start period code is required.", nameof(startPeriodCode));
        }

        decimal totalInterest = Math.Round(principalAmount * (interestRatePercent / 100m), 4);
        decimal totalRepayable = principalAmount + totalInterest;
        decimal monthlyDeduction = Math.Round(totalRepayable / installmentMonths, 4);

        var loan = new EmployeeLoan
        {
            TenantId = tenantId,
            CompanyId = companyId,
            EmployeeId = employeeId,
            LoanType = string.IsNullOrWhiteSpace(loanType)
                ? EmployeeLoanType.WelfareLoan
                : loanType.Trim().ToUpperInvariant(),
            PrincipalAmount = principalAmount,
            InterestRatePercent = interestRatePercent,
            InstallmentMonths = installmentMonths,
            MonthlyDeductionAmount = monthlyDeduction,
            RemainingBalance = totalRepayable,
            StartPeriodCode = startPeriodCode.Trim().ToUpperInvariant(),
            Status = EmployeeLoanStatus.Pending
        };

        if (id.HasValue)
        {
            loan.Id = id.Value;
        }

        return loan;
    }

    public Result Approve(Guid approverEmployeeId, DateTimeOffset utcNow)
    {
        if (Status != EmployeeLoanStatus.Pending)
        {
            return Result.Failure(DomainErrors.Compensation.InvalidLoanTransition);
        }

        Status = EmployeeLoanStatus.Active;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAt = utcNow;
        RejectionReason = null;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result Reject(Guid approverEmployeeId, string? reason, DateTimeOffset utcNow)
    {
        if (Status != EmployeeLoanStatus.Pending)
        {
            return Result.Failure(DomainErrors.Compensation.InvalidLoanTransition);
        }

        Status = EmployeeLoanStatus.Rejected;
        ApprovedByEmployeeId = approverEmployeeId;
        ApprovedAt = utcNow;
        RejectionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        UpdatedAt = utcNow;
        return Result.Success();
    }
}
