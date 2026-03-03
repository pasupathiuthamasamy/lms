using Hangfire;
using Hangfire.SqlServer;

namespace LoanManagementSystem.Api.Extensions;

public static class HangfireExtensions
{
    public static IServiceCollection AddHangfireServices(
        this IServiceCollection services,
        IConfiguration config
    )
    {
        services.AddHangfire(x => x.UseSqlServerStorage(config.GetConnectionString("Hangfire")));
        services.AddHangfireServer(options =>
        {
            options.SchedulePollingInterval = TimeSpan.FromSeconds(5);
        });

        return services;
    }

    public static void UseHangfireDashboardApp(this IApplicationBuilder app)
    {
        app.UseHangfireDashboard("/hangfire");
    }
}
