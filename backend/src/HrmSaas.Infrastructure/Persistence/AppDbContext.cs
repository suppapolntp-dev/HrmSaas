using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Assets;
using HrmSaas.Domain.Attendance;
using HrmSaas.Domain.Audit;
using HrmSaas.Domain.Common;
using HrmSaas.Domain.Compensation;
using HrmSaas.Domain.Compliance;
using HrmSaas.Domain.Contingent;
using HrmSaas.Domain.Customization;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Engagement;
using HrmSaas.Domain.Expenses;
using HrmSaas.Domain.Helpdesk;
using HrmSaas.Domain.Identity;
using HrmSaas.Domain.Integrations;
using HrmSaas.Domain.LaborRelations;
using HrmSaas.Domain.Learning;
using HrmSaas.Domain.Offboarding;
using HrmSaas.Domain.Organizations;
using HrmSaas.Domain.Payroll;
using HrmSaas.Domain.Performance;
using HrmSaas.Domain.Platform;
using HrmSaas.Domain.Recruitment;
using HrmSaas.Domain.Workflows;
using HrmSaas.Domain.Workforce;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IAppDbContext
{
    private readonly ITenantContext? _tenantContext;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext? tenantContext = null)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    private Guid? CurrentTenantId => _tenantContext?.TenantId;
    private Guid? CurrentCompanyId => _tenantContext?.ActiveCompanyId;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<JobGrade> JobGrades => Set<JobGrade>();
    public DbSet<CompanyCalendarEvent> CompanyCalendarEvents => Set<CompanyCalendarEvent>();

    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserCompanyRole> UserCompanyRoles => Set<UserCompanyRole>();

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmploymentContract> EmploymentContracts => Set<EmploymentContract>();
    public DbSet<EmployeeReportingLine> EmployeeReportingLines => Set<EmployeeReportingLine>();

    public DbSet<ShiftDefinition> ShiftDefinitions => Set<ShiftDefinition>();
    public DbSet<ShiftBreakRule> ShiftBreakRules => Set<ShiftBreakRule>();
    public DbSet<EmployeeShiftRoster> EmployeeShiftRosters => Set<EmployeeShiftRoster>();
    public DbSet<AttendanceLog> AttendanceLogs => Set<AttendanceLog>();
    public DbSet<AttendanceDailySummary> AttendanceDailySummaries => Set<AttendanceDailySummary>();

    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveEntitlementPolicy> LeaveEntitlementPolicies => Set<LeaveEntitlementPolicy>();
    public DbSet<EmployeeLeaveBalance> EmployeeLeaveBalances => Set<EmployeeLeaveBalance>();
    public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();
    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
    public DbSet<ApprovalRequest> ApprovalRequests => Set<ApprovalRequest>();
    public DbSet<ApprovalActionLog> ApprovalActionLogs => Set<ApprovalActionLog>();

    public DbSet<PayrollPeriod> PayrollPeriods => Set<PayrollPeriod>();
    public DbSet<SalaryComponent> SalaryComponents => Set<SalaryComponent>();
    public DbSet<TaxBracket> TaxBrackets => Set<TaxBracket>();
    public DbSet<SsoConfiguration> SsoConfigurations => Set<SsoConfiguration>();
    public DbSet<Payslip> Payslips => Set<Payslip>();
    public DbSet<PayslipItem> PayslipItems => Set<PayslipItem>();

    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<OnboardingTask> OnboardingTasks => Set<OnboardingTask>();
    public DbSet<HeadcountRequisition> HeadcountRequisitions => Set<HeadcountRequisition>();
    public DbSet<InterviewSchedule> InterviewSchedules => Set<InterviewSchedule>();
    public DbSet<InterviewScorecard> InterviewScorecards => Set<InterviewScorecard>();
    public DbSet<JobOffer> JobOffers => Set<JobOffer>();

    public DbSet<PerformanceCycle> PerformanceCycles => Set<PerformanceCycle>();
    public DbSet<EmployeeGoal> EmployeeGoals => Set<EmployeeGoal>();
    public DbSet<PerformanceReview> PerformanceReviews => Set<PerformanceReview>();
    public DbSet<Feedback360Request> Feedback360Requests => Set<Feedback360Request>();
    public DbSet<Feedback360Response> Feedback360Responses => Set<Feedback360Response>();
    public DbSet<MeritBonusMatrix> MeritBonusMatrices => Set<MeritBonusMatrix>();
    public DbSet<PerformanceImprovementPlan> PerformanceImprovementPlans => Set<PerformanceImprovementPlan>();

    public DbSet<SkillDefinition> SkillDefinitions => Set<SkillDefinition>();
    public DbSet<EmployeeSkill> EmployeeSkills => Set<EmployeeSkill>();
    public DbSet<LearningCourse> LearningCourses => Set<LearningCourse>();
    public DbSet<CourseEnrollment> CourseEnrollments => Set<CourseEnrollment>();
    public DbSet<TrainingBudget> TrainingBudgets => Set<TrainingBudget>();
    public DbSet<TrainingComplianceReport> TrainingComplianceReports => Set<TrainingComplianceReport>();

    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<ExpenseClaim> ExpenseClaims => Set<ExpenseClaim>();
    public DbSet<MileagePerDiemRate> MileagePerDiemRates => Set<MileagePerDiemRate>();
    public DbSet<CashAdvance> CashAdvances => Set<CashAdvance>();
    public DbSet<CashAdvanceSettlement> CashAdvanceSettlements => Set<CashAdvanceSettlement>();

    public DbSet<SalaryStructure> SalaryStructures => Set<SalaryStructure>();
    public DbSet<WelfarePolicy> WelfarePolicies => Set<WelfarePolicy>();
    public DbSet<WelfareClaim> WelfareClaims => Set<WelfareClaim>();
    public DbSet<GroupInsurancePolicy> GroupInsurancePolicies => Set<GroupInsurancePolicy>();
    public DbSet<GroupInsuranceMember> GroupInsuranceMembers => Set<GroupInsuranceMember>();
    public DbSet<EmployeeLoan> EmployeeLoans => Set<EmployeeLoan>();

    public DbSet<CompanyAsset> CompanyAssets => Set<CompanyAsset>();
    public DbSet<AssetAssignment> AssetAssignments => Set<AssetAssignment>();

    public DbSet<RecognitionBadge> RecognitionBadges => Set<RecognitionBadge>();
    public DbSet<EmployeeRecognition> EmployeeRecognitions => Set<EmployeeRecognition>();
    public DbSet<CompanyAnnouncement> CompanyAnnouncements => Set<CompanyAnnouncement>();
    public DbSet<AnnouncementReadReceipt> AnnouncementReadReceipts => Set<AnnouncementReadReceipt>();
    public DbSet<PulseSurvey> PulseSurveys => Set<PulseSurvey>();
    public DbSet<PulseSurveyResponse> PulseSurveyResponses => Set<PulseSurveyResponse>();

    public DbSet<OffboardingCase> OffboardingCases => Set<OffboardingCase>();
    public DbSet<OffboardingClearanceItem> OffboardingClearanceItems => Set<OffboardingClearanceItem>();
    public DbSet<RetirementPolicy> RetirementPolicies => Set<RetirementPolicy>();
    public DbSet<RetirementSchedule> RetirementSchedules => Set<RetirementSchedule>();

    public DbSet<DisciplinaryCase> DisciplinaryCases => Set<DisciplinaryCase>();
    public DbSet<WarningLetter> WarningLetters => Set<WarningLetter>();
    public DbSet<GrievanceReport> GrievanceReports => Set<GrievanceReport>();
    public DbSet<SeveranceRuleConfig> SeveranceRuleConfigs => Set<SeveranceRuleConfig>();

    public DbSet<PdpaConsentVersion> PdpaConsentVersions => Set<PdpaConsentVersion>();
    public DbSet<PdpaConsentRecord> PdpaConsentRecords => Set<PdpaConsentRecord>();
    public DbSet<DataRetentionPolicy> DataRetentionPolicies => Set<DataRetentionPolicy>();
    public DbSet<OhsIncident> OhsIncidents => Set<OhsIncident>();

    public DbSet<HrSlaPolicy> HrSlaPolicies => Set<HrSlaPolicy>();
    public DbSet<HrTicket> HrTickets => Set<HrTicket>();
    public DbSet<HrTicketComment> HrTicketComments => Set<HrTicketComment>();
    public DbSet<KnowledgeArticle> KnowledgeArticles => Set<KnowledgeArticle>();
    public DbSet<GeneratedHrLetter> GeneratedHrLetters => Set<GeneratedHrLetter>();

    public DbSet<HeadcountBudget> HeadcountBudgets => Set<HeadcountBudget>();
    public DbSet<KeyPosition> KeyPositions => Set<KeyPosition>();
    public DbSet<SuccessionCandidate> SuccessionCandidates => Set<SuccessionCandidate>();
    public DbSet<TalentNineBoxAssessment> TalentNineBoxAssessments => Set<TalentNineBoxAssessment>();
    public DbSet<InternalJobApplication> InternalJobApplications => Set<InternalJobApplication>();

    public DbSet<ContractorContract> ContractorContracts => Set<ContractorContract>();
    public DbSet<WithholdingTaxCertificate> WithholdingTaxCertificates => Set<WithholdingTaxCertificate>();
    public DbSet<ForeignWorkPermit> ForeignWorkPermits => Set<ForeignWorkPermit>();
    public DbSet<ProjectTimesheet> ProjectTimesheets => Set<ProjectTimesheet>();

    public DbSet<SsoProviderConfig> SsoProviderConfigs => Set<SsoProviderConfig>();
    public DbSet<BiometricDevice> BiometricDevices => Set<BiometricDevice>();
    public DbSet<AccountingGlMapping> AccountingGlMappings => Set<AccountingGlMapping>();
    public DbSet<AccountingExportLog> AccountingExportLogs => Set<AccountingExportLog>();

    public DbSet<CustomFieldDefinition> CustomFieldDefinitions => Set<CustomFieldDefinition>();
    public DbSet<TenantWebhook> TenantWebhooks => Set<TenantWebhook>();
    public DbSet<WebhookDeliveryLog> WebhookDeliveryLogs => Set<WebhookDeliveryLog>();

    public DbSet<SaasPlan> SaasPlans => Set<SaasPlan>();
    public DbSet<TenantSubscription> TenantSubscriptions => Set<TenantSubscription>();
    public DbSet<TenantFeatureFlag> TenantFeatureFlags => Set<TenantFeatureFlag>();
    public DbSet<TenantBillingSnapshot> TenantBillingSnapshots => Set<TenantBillingSnapshot>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public async Task<User?> FindUserByEmailForLoginAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
        await Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.auth_lookup_email', {normalizedEmail}, true);",
            cancellationToken);

        User? user = await Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return user;
    }

    public async Task SetTenantRlsSessionAsync(CancellationToken cancellationToken = default)
    {
        if (!CurrentTenantId.HasValue)
        {
            return;
        }

        string tenantIdText = CurrentTenantId.Value.ToString();
        await Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.current_tenant_id', {tenantIdText}, true);",
            cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        ApplyGlobalQueryFilters(modelBuilder);
    }

    private void ApplyGlobalQueryFilters(ModelBuilder modelBuilder)
    {
        // Tenant + SoftDelete entities (no CompanyId)
        ApplyTenantSoftDeleteFilter<Company>(modelBuilder);
        ApplyTenantSoftDeleteFilter<User>(modelBuilder);
        ApplyTenantSoftDeleteFilter<Role>(modelBuilder);

        // Tenant-only entities (immutable / append-only / child configuration)
        ApplyTenantOnlyFilter<UserSession>(modelBuilder);
        ApplyTenantOnlyFilter<ShiftBreakRule>(modelBuilder);
        ApplyTenantOnlyFilter<AttendanceLog>(modelBuilder);
        ApplyTenantOnlyFilter<WorkflowStep>(modelBuilder);
        ApplyTenantOnlyFilter<ApprovalActionLog>(modelBuilder);
        ApplyTenantOnlyFilter<PayslipItem>(modelBuilder);
        ApplyTenantOnlyFilter<AuditLog>(modelBuilder);

        // Tenant + Company + SoftDelete entities
        ApplyTenantCompanySoftDeleteFilter<Branch>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<Department>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<Position>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<JobGrade>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<CompanyCalendarEvent>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<UserCompanyRole>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<Employee>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmploymentContract>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmployeeReportingLine>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<ShiftDefinition>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmployeeShiftRoster>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<AttendanceDailySummary>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<LeaveType>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<LeaveEntitlementPolicy>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmployeeLeaveBalance>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<WorkflowDefinition>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<ApprovalRequest>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<PayrollPeriod>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<SalaryComponent>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<Payslip>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<JobPosting>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<JobApplication>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<OnboardingTask>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<HeadcountRequisition>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<InterviewSchedule>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<InterviewScorecard>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<JobOffer>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<PerformanceCycle>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmployeeGoal>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<PerformanceReview>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<Feedback360Request>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<Feedback360Response>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<MeritBonusMatrix>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<PerformanceImprovementPlan>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<SkillDefinition>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmployeeSkill>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<LearningCourse>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<CourseEnrollment>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<ExpenseCategory>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<ExpenseClaim>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<MileagePerDiemRate>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<CashAdvance>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<CashAdvanceSettlement>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<SalaryStructure>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<WelfarePolicy>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<WelfareClaim>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<GroupInsurancePolicy>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<GroupInsuranceMember>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmployeeLoan>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<CompanyAsset>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<AssetAssignment>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<RecognitionBadge>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<EmployeeRecognition>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<CompanyAnnouncement>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<AnnouncementReadReceipt>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<PulseSurvey>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<PulseSurveyResponse>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<OffboardingCase>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<OffboardingClearanceItem>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<RetirementPolicy>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<RetirementSchedule>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<DisciplinaryCase>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<WarningLetter>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<GrievanceReport>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<SeveranceRuleConfig>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<PdpaConsentVersion>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<PdpaConsentRecord>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<DataRetentionPolicy>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<OhsIncident>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<HrSlaPolicy>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<HrTicket>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<HrTicketComment>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<KnowledgeArticle>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<GeneratedHrLetter>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<TrainingBudget>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<TrainingComplianceReport>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<HeadcountBudget>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<KeyPosition>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<SuccessionCandidate>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<TalentNineBoxAssessment>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<InternalJobApplication>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<ContractorContract>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<WithholdingTaxCertificate>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<ForeignWorkPermit>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<ProjectTimesheet>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<SsoProviderConfig>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<BiometricDevice>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<AccountingGlMapping>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<AccountingExportLog>(modelBuilder);

        ApplyTenantCompanySoftDeleteFilter<CustomFieldDefinition>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<TenantWebhook>(modelBuilder);
        ApplyTenantCompanySoftDeleteFilter<WebhookDeliveryLog>(modelBuilder);

        // Platform-level entities (SoftDelete only; cross-tenant management)
        ApplySoftDeleteFilter<SaasPlan>(modelBuilder);
        ApplySoftDeleteFilter<TenantSubscription>(modelBuilder);
        ApplySoftDeleteFilter<TenantFeatureFlag>(modelBuilder);
        ApplySoftDeleteFilter<TenantBillingSnapshot>(modelBuilder);
    }

    private void ApplySoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ISoftDeletable
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
    }

    private void ApplyTenantOnlyFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantScoped
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
            CurrentTenantId.HasValue &&
            e.TenantId == CurrentTenantId.Value);
    }

    private void ApplyTenantSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantScoped, ISoftDeletable
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
            !e.IsDeleted &&
            CurrentTenantId.HasValue &&
            e.TenantId == CurrentTenantId.Value);
    }

    private void ApplyTenantCompanySoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantScoped, ICompanyScoped, ISoftDeletable
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
            !e.IsDeleted &&
            CurrentTenantId.HasValue &&
            e.TenantId == CurrentTenantId.Value &&
            (!CurrentCompanyId.HasValue || e.CompanyId == CurrentCompanyId.Value));
    }
}
