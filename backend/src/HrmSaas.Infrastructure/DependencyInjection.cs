using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Application.Features.Analytics;
using HrmSaas.Application.Features.Assets;
using HrmSaas.Application.Features.Attendance;
using HrmSaas.Application.Features.Auth;
using HrmSaas.Application.Features.Calendar;
using HrmSaas.Application.Features.Compensation;
using HrmSaas.Application.Features.Compliance;
using HrmSaas.Application.Features.Contingent;
using HrmSaas.Application.Features.Customization;
using HrmSaas.Application.Features.Dashboard;
using HrmSaas.Application.Features.Employees;
using HrmSaas.Application.Features.Engagement;
using HrmSaas.Application.Features.Expenses;
using HrmSaas.Application.Features.Helpdesk;
using HrmSaas.Application.Features.Integrations;
using HrmSaas.Application.Features.LaborRelations;
using HrmSaas.Application.Features.Learning;
using HrmSaas.Application.Features.Offboarding;
using HrmSaas.Application.Features.Organizations;
using HrmSaas.Application.Features.Payroll;
using HrmSaas.Application.Features.Performance;
using HrmSaas.Application.Features.Platform;
using HrmSaas.Application.Features.Recruitment;
using HrmSaas.Application.Features.Settings;
using HrmSaas.Application.Features.Workflows;
using HrmSaas.Application.Features.Workforce;
using HrmSaas.Infrastructure.Options;
using HrmSaas.Infrastructure.Persistence;
using HrmSaas.Infrastructure.Persistence.Seed;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HrmSaas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<SessionOptions>()
            .BindConfiguration(SessionOptions.SectionName)
            .ValidateOnStart();

        services.AddOptions<ProxyOptions>()
            .BindConfiguration(ProxyOptions.SectionName)
            .ValidateOnStart();

        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<TenantRlsConnectionInterceptor>();

        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            });
            options.AddInterceptors(serviceProvider.GetRequiredService<TenantRlsConnectionInterceptor>());
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<DatabaseSeeder>();

        services.AddDistributedMemoryCache();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ISessionStore, DistributedSessionStore>();
        services.AddScoped<AuthService>();
        services.AddScoped<OrganizationService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<AttendanceService>();
        services.AddScoped<LeaveAndWorkflowService>();
        services.AddScoped<PayrollService>();
        services.AddScoped<RbacAndAuditService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<RecruitmentService>();
        services.AddScoped<RecruitmentExtendedService>();
        services.AddScoped<PerformanceService>();
        services.AddScoped<PerformanceExtendedService>();
        services.AddScoped<LearningService>();
        services.AddScoped<ExpenseService>();
        services.AddScoped<ExpenseExtendedService>();
        services.AddScoped<CompensationService>();
        services.AddScoped<AssetService>();
        services.AddScoped<EngagementService>();
        services.AddScoped<AnalyticsService>();
        services.AddScoped<CalendarService>();
        services.AddScoped<IOffboardingService, OffboardingService>();
        services.AddScoped<ILaborRelationsService, LaborRelationsService>();
        services.AddScoped<IComplianceService, ComplianceService>();
        services.AddScoped<IHelpdeskService, HelpdeskService>();
        services.AddScoped<IWorkforceService, WorkforceService>();
        services.AddScoped<IContingentService, ContingentService>();
        services.AddScoped<IIntegrationsService, IntegrationsService>();
        services.AddScoped<ICustomizationService, CustomizationService>();
        services.AddScoped<IPlatformService, PlatformService>();

        services.AddAuthentication(SessionAuthDefaults.AuthenticationScheme)
            .AddScheme<AuthenticationSchemeOptions, CookieSessionAuthHandler>(
                SessionAuthDefaults.AuthenticationScheme,
                _ => { });

        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }
}
