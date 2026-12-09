namespace HrmSaas.Domain.Common;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
}

public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
}

public sealed class Result<TValue> : Result
{
    private readonly TValue? _value;

    internal Result(TValue? value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public TValue Value
    {
        get
        {
            if (IsFailure || _value is null)
            {
                throw new InvalidOperationException("Cannot access Value on a failed Result.");
            }

            return _value;
        }
    }
}

public static class DomainErrors
{
    public static class Workflow
    {
        public static readonly Error InvalidTransition = new(
            "WORKFLOW_INVALID_TRANSITION",
            "Cannot transition approval request from its current status.");

        public static readonly Error InvalidStepOrder = new(
            "WORKFLOW_INVALID_STEP_ORDER",
            "Step order must be greater than zero.");
    }

    public static class Leave
    {
        public static readonly Error InsufficientBalance = new(
            "LEAVE_INSUFFICIENT_BALANCE",
            "Remaining leave days are insufficient for this request.");

        public static readonly Error InvalidQuotaAmount = new(
            "LEAVE_INVALID_QUOTA",
            "Leave quota amount cannot be negative.");
    }

    public static class Payroll
    {
        public static readonly Error PeriodAlreadyLocked = new(
            "PAYROLL_PERIOD_LOCKED",
            "Payroll period is already locked and cannot be modified.");

        public static readonly Error PeriodNotCalculated = new(
            "PAYROLL_PERIOD_NOT_CALCULATED",
            "Payroll period must be calculated or approved before locking.");
    }

    public static class Recruitment
    {
        public static readonly Error InvalidPostingTransition = new(
            "RECRUITMENT_INVALID_POSTING_TRANSITION",
            "Cannot transition job posting from its current status.");

        public static readonly Error InvalidStageTransition = new(
            "RECRUITMENT_INVALID_STAGE_TRANSITION",
            "Cannot transition job application from its current stage.");

        public static readonly Error InvalidTaskTransition = new(
            "RECRUITMENT_INVALID_TASK_TRANSITION",
            "Invalid onboarding task status transition.");

        public static readonly Error InvalidRequisitionTransition = new(
            "RECRUITMENT_INVALID_REQUISITION_TRANSITION",
            "Cannot transition headcount requisition from its current status.");

        public static readonly Error InvalidOfferTransition = new(
            "RECRUITMENT_INVALID_OFFER_TRANSITION",
            "Cannot transition job offer from its current status.");
    }

    public static class Performance
    {
        public static readonly Error InvalidCycleTransition = new(
            "PERFORMANCE_INVALID_CYCLE_TRANSITION",
            "Cannot transition performance cycle from its current status.");

        public static readonly Error InvalidGoalUpdate = new(
            "PERFORMANCE_INVALID_GOAL_UPDATE",
            "Cannot update goal progress in its current state.");

        public static readonly Error InvalidReviewTransition = new(
            "PERFORMANCE_INVALID_REVIEW_TRANSITION",
            "Cannot transition performance review from its current status.");

        public static readonly Error InvalidFeedbackTransition = new(
            "PERFORMANCE_INVALID_FEEDBACK_TRANSITION",
            "Feedback 360 request is not in pending status.");

        public static readonly Error InvalidPipTransition = new(
            "PERFORMANCE_INVALID_PIP_TRANSITION",
            "Cannot transition performance improvement plan from its current status.");
    }

    public static class Learning
    {
        public static readonly Error InvalidCourseTransition = new(
            "LEARNING_INVALID_COURSE_TRANSITION",
            "Cannot transition learning course from its current status.");

        public static readonly Error InvalidEnrollmentUpdate = new(
            "LEARNING_INVALID_ENROLLMENT_UPDATE",
            "Cannot update course enrollment in its current status.");
    }

    public static class Expenses
    {
        public static readonly Error InvalidClaimTransition = new(
            "EXPENSE_INVALID_CLAIM_TRANSITION",
            "Cannot transition expense claim from its current status.");

        public static readonly Error InvalidAdvanceTransition = new(
            "EXPENSE_INVALID_ADVANCE_TRANSITION",
            "Cannot transition cash advance from its current status.");
    }

    public static class Compensation
    {
        public static readonly Error InvalidWelfareClaimTransition = new(
            "COMPENSATION_INVALID_WELFARE_TRANSITION",
            "Cannot transition welfare claim from its current status.");

        public static readonly Error WelfareAnnualLimitExceeded = new(
            "COMPENSATION_WELFARE_LIMIT_EXCEEDED",
            "Welfare claim exceeds remaining annual policy limit.");

        public static readonly Error InvalidLoanTransition = new(
            "COMPENSATION_INVALID_LOAN_TRANSITION",
            "Cannot transition employee loan from its current status.");

        public static readonly Error InvalidInsuranceMemberTransition = new(
            "COMPENSATION_INVALID_INSURANCE_MEMBER_TRANSITION",
            "Group insurance member is already terminated.");
    }

    public static class Assets
    {
        public static readonly Error AssetNotAvailable = new(
            "ASSET_NOT_AVAILABLE",
            "Asset is not available for assignment.");

        public static readonly Error AssetNotAssigned = new(
            "ASSET_NOT_ASSIGNED",
            "Asset is not currently assigned to an employee.");

        public static readonly Error AssignmentAlreadyReturned = new(
            "ASSET_ASSIGNMENT_ALREADY_RETURNED",
            "Asset assignment has already been returned.");
    }

    public static class Engagement
    {
        public static readonly Error SelfRecognitionNotAllowed = new(
            "ENGAGEMENT_SELF_RECOGNITION",
            "Employees cannot send a recognition card to themselves.");
    }

    public static class Offboarding
    {
        public static readonly Error InvalidCaseTransition = new(
            "OFFBOARDING_INVALID_CASE_TRANSITION",
            "Cannot transition offboarding case from its current status.");
    }
}
