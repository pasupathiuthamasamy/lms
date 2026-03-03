using LoanManagementSystem.Api.Security.Implementations;
using LoanManagementSystem.Api.Security.Interfaces;

namespace LoanManagementSystem.Api.Extensions;

public static class SecurityServiceExtensions
{
    public static IServiceCollection AddSecurityServices(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();
        services.AddScoped<ISecurityService, SecurityService>();

        return services;
    }
}
