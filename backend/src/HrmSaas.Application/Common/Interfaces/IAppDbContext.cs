using HrmSaas.Domain.Assets;
using HrmSaas.Domain.Attendance;
using HrmSaas.Domain.Audit;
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

namespace HrmSaas.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<Company> Companies { get; }
    DbSet<Branch> Branches { get; }
    DbSet<Department> Departments { get; }
    DbSet<Position> Positions { get; }
    DbSet<JobGrade> JobGrades { get; }
    DbSet<CompanyCalendarEvent> CompanyCalendarEvents { get; }

    DbSet<User> Users { get; }
    DbSet<UserSession> UserSessions { get; }
    DbSet<Role> Roles { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<UserCompanyRole> UserCompanyRoles { get; }

    DbSet<Employee> Employees { get; }
    DbSet<EmploymentContract> EmploymentContracts { get; }
    DbSet<EmployeeReportingLine> EmployeeReportingLines { get; }

    DbSet<ShiftDefinition> ShiftDefinitions { get; }
    DbSet<ShiftBreakRule> ShiftBreakRules { get; }
    DbSet<EmployeeShiftRoster> EmployeeShiftRosters { get; }
    DbSet<AttendanceLog> AttendanceLogs { get; }
    DbSet<AttendanceDailySummary> AttendanceDailySummaries { get; }

    DbSet<LeaveType> LeaveTypes { get; }
    DbSet<LeaveEntitlementPolicy> LeaveEntitlementPolicies { get; }
    DbSet<EmployeeLeaveBalance> EmployeeLeaveBalances { get; }
    DbSet<WorkflowDefinition> WorkflowDefinitions { get; }
    DbSet<WorkflowStep> WorkflowSteps { get; }
    DbSet<ApprovalRequest> ApprovalRequests { get; }
    DbSet<ApprovalActionLog> ApprovalActionLogs { get; }

    DbSet<PayrollPeriod> PayrollPeriods { get; }
    DbSet<SalaryComponent> SalaryComponents { get; }
    DbSet<TaxBracket> TaxBrackets { get; }
    DbSet<SsoConfiguration> SsoConfigurations { get; }
    DbSet<Payslip> Payslips { get; }
    DbSet<PayslipItem> PayslipItems { get; }

    DbSet<JobPosting> JobPostings { get; }
    DbSet<JobApplication> JobApplications { get; }
    DbSet<OnboardingTask> OnboardingTasks { get; }
    DbSet<HeadcountRequisition> HeadcountRequisitions { get; }
    DbSet<InterviewSchedule> InterviewSchedules { get; }
    DbSet<InterviewScorecard> InterviewScorecards { get; }
    DbSet<JobOffer> JobOffers { get; }

    DbSet<PerformanceCycle> PerformanceCycles { get; }
    DbSet<EmployeeGoal> EmployeeGoals { get; }
    DbSet<PerformanceReview> PerformanceReviews { get; }
    DbSet<Feedback360Request> Feedback360Requests { get; }
    DbSet<Feedback360Response> Feedback360Responses { get; }
    DbSet<MeritBonusMatrix> MeritBonusMatrices { get; }
    DbSet<PerformanceImprovementPlan> PerformanceImprovementPlans { get; }

    DbSet<SkillDefinition> SkillDefinitions { get; }
    DbSet<EmployeeSkill> EmployeeSkills { get; }
    DbSet<LearningCourse> LearningCourses { get; }
    DbSet<CourseEnrollment> CourseEnrollments { get; }
    DbSet<TrainingBudget> TrainingBudgets { get; }
    DbSet<TrainingComplianceReport> TrainingComplianceReports { get; }

    DbSet<ExpenseCategory> ExpenseCategories { get; }
    DbSet<ExpenseClaim> ExpenseClaims { get; }
    DbSet<MileagePerDiemRate> MileagePerDiemRates { get; }
    DbSet<CashAdvance> CashAdvances { get; }
    DbSet<CashAdvanceSettlement> CashAdvanceSettlements { get; }

    DbSet<SalaryStructure> SalaryStructures { get; }
    DbSet<WelfarePolicy> WelfarePolicies { get; }
    DbSet<WelfareClaim> WelfareClaims { get; }
    DbSet<GroupInsurancePolicy> GroupInsurancePolicies { get; }
    DbSet<GroupInsuranceMember> GroupInsuranceMembers { get; }
    DbSet<EmployeeLoan> EmployeeLoans { get; }

    DbSet<CompanyAsset> CompanyAssets { get; }
    DbSet<AssetAssignment> AssetAssignments { get; }

    DbSet<RecognitionBadge> RecognitionBadges { get; }
    DbSet<EmployeeRecognition> EmployeeRecognitions { get; }
    DbSet<CompanyAnnouncement> CompanyAnnouncements { get; }
    DbSet<AnnouncementReadReceipt> AnnouncementReadReceipts { get; }
    DbSet<PulseSurvey> PulseSurveys { get; }
    DbSet<PulseSurveyResponse> PulseSurveyResponses { get; }

    DbSet<OffboardingCase> OffboardingCases { get; }
    DbSet<OffboardingClearanceItem> OffboardingClearanceItems { get; }
    DbSet<RetirementPolicy> RetirementPolicies { get; }
    DbSet<RetirementSchedule> RetirementSchedules { get; }

    DbSet<DisciplinaryCase> DisciplinaryCases { get; }
    DbSet<WarningLetter> WarningLetters { get; }
    DbSet<GrievanceReport> GrievanceReports { get; }
    DbSet<SeveranceRuleConfig> SeveranceRuleConfigs { get; }

    DbSet<PdpaConsentVersion> PdpaConsentVersions { get; }
    DbSet<PdpaConsentRecord> PdpaConsentRecords { get; }
    DbSet<DataRetentionPolicy> DataRetentionPolicies { get; }
    DbSet<OhsIncident> OhsIncidents { get; }

    DbSet<HrSlaPolicy> HrSlaPolicies { get; }
    DbSet<HrTicket> HrTickets { get; }
    DbSet<HrTicketComment> HrTicketComments { get; }
    DbSet<KnowledgeArticle> KnowledgeArticles { get; }
    DbSet<GeneratedHrLetter> GeneratedHrLetters { get; }

    DbSet<HeadcountBudget> HeadcountBudgets { get; }
    DbSet<KeyPosition> KeyPositions { get; }
    DbSet<SuccessionCandidate> SuccessionCandidates { get; }
    DbSet<TalentNineBoxAssessment> TalentNineBoxAssessments { get; }
    DbSet<InternalJobApplication> InternalJobApplications { get; }

    DbSet<ContractorContract> ContractorContracts { get; }
    DbSet<WithholdingTaxCertificate> WithholdingTaxCertificates { get; }
    DbSet<ForeignWorkPermit> ForeignWorkPermits { get; }
    DbSet<ProjectTimesheet> ProjectTimesheets { get; }

    DbSet<SsoProviderConfig> SsoProviderConfigs { get; }
    DbSet<BiometricDevice> BiometricDevices { get; }
    DbSet<AccountingGlMapping> AccountingGlMappings { get; }
    DbSet<AccountingExportLog> AccountingExportLogs { get; }

    DbSet<CustomFieldDefinition> CustomFieldDefinitions { get; }
    DbSet<TenantWebhook> TenantWebhooks { get; }
    DbSet<WebhookDeliveryLog> WebhookDeliveryLogs { get; }

    DbSet<SaasPlan> SaasPlans { get; }
    DbSet<TenantSubscription> TenantSubscriptions { get; }
    DbSet<TenantFeatureFlag> TenantFeatureFlags { get; }
    DbSet<TenantBillingSnapshot> TenantBillingSnapshots { get; }

    DbSet<AuditLog> AuditLogs { get; }

    Task<User?> FindUserByEmailForLoginAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
