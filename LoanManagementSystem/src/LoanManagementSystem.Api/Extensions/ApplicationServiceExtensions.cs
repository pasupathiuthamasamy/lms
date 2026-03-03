using LoanManagementSystem.Api.Jobs;
using LoanManagementSystem.Api.Payments;
using LoanManagementSystem.Api.Repositories;
using LoanManagementSystem.Api.Repositories.Implementations;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services;
using LoanManagementSystem.Api.Services.Implementations;
using LoanManagementSystem.Api.Services.Interfaces;

namespace LoanManagementSystem.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAuthServices();
        services.AddLoanServices();
        services.AddKycServices();
        services.AddManagerServices();
        services.AddAdminServices();
        services.AddDashboardServices();
        services.AddUserServices();
        services.AddPaymentServices();
        services.AddPaymentGatewayServices();
        services.AddAdminManagerServices();
        return services;
    }

    public static IServiceCollection AddApplicationJobs(this IServiceCollection services)
    {
        services.AddScoped<LoanOverdueJob>();
        return services;
    }

    public static IServiceCollection AddAuthServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }

    public static IServiceCollection AddLoanServices(this IServiceCollection services)
    {
        services.AddScoped<ILoanTypeRepository, LoanTypeRepository>();
        services.AddScoped<ILoanTypeService, LoanTypeService>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<ILoanOverdueRepository, LoanOverdueRepository>();
        services.AddScoped<ILoanOverdueService, LoanOverdueService>();
        return services;
    }

    public static IServiceCollection AddKycServices(this IServiceCollection services)
    {
        services.AddScoped<IKycDetailsRepository, KycDetailsRepository>();
        services.AddScoped<IKycService, KycService>();
        return services;
    }

    public static IServiceCollection AddManagerServices(this IServiceCollection services)
    {
        services.AddScoped<IManagerService, ManagerService>();
        services.AddScoped<IManagerRepository, ManagerRepository>();
        services.AddScoped<IManagerKycRepository, ManagerKycRepository>();
        return services;
    }

    public static IServiceCollection AddAdminServices(this IServiceCollection services)
    {
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<IAdminAnalyticsRepository, AdminAnalyticsRepository>();
        services.AddScoped<IAdminOverviewRepository, AdminOverviewRepository>();
        return services;
    }

    public static IServiceCollection AddDashboardServices(this IServiceCollection services)
    {
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        return services;
    }

    public static IServiceCollection AddUserServices(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }

    public static IServiceCollection AddPaymentServices(this IServiceCollection services)
    {
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }

    public static IServiceCollection AddPaymentGatewayServices(this IServiceCollection services)
    {
        services.AddScoped<IRazorpayService, RazorpayService>();
        services.AddScoped<IPaymentGatewayService, PaymentGatewayService>();
        return services;
    }

    public static IServiceCollection AddAdminManagerServices(this IServiceCollection services)
    {
        services.AddScoped<IAdminManagerRepository, AdminManagerRepository>();
        return services;
    }
}
