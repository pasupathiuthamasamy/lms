using System.Collections.Immutable;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization;
using Blazored.LocalStorage;
using LoanManagementSystem.Web;
using LoanManagementSystem.Web.Auth.Services;
using LoanManagementSystem.Web.Services;
using LoanManagementSystem.Web.Services.Admin;
using LoanManagementSystem.Web.Services.Payment;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Sysinfocus.AspNetCore.Components;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSysinfocus();

var apiBaseUrl =
    builder.Configuration["Api:BaseUrl"] ?? builder.Configuration["ApiBaseUrl"] ?? string.Empty;

if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    throw new InvalidOperationException("Api base URL is not configured.");
}

builder.Services.AddScoped<AuthTokenHandler>();
builder.Services.AddScoped(sp =>
{
    var handler = sp.GetRequiredService<AuthTokenHandler>();
    handler.InnerHandler = new HttpClientHandler();
    return new HttpClient(handler) { BaseAddress = new Uri(apiBaseUrl) };
});

builder.Services.AddSingleton(
    new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    }
);

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<AuthStateService>();
builder.Services.AddScoped<AuthStorage>();
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<LoanTypeApiService>();
builder.Services.AddScoped<UserApiService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<KycService>();
builder.Services.AddScoped<ManagerService>();
builder.Services.AddScoped<UserProfileService>();
builder.Services.AddScoped<CustomerApplicationsService>();
builder.Services.AddScoped<LoanFrontendService>();
builder.Services.AddScoped<ManagerKycService>();
builder.Services.AddScoped<AdminLoanTypeService>();
builder.Services.AddScoped<AdminAnalyticsService>();
builder.Services.AddScoped<AdminCustomerService>();
builder.Services.AddScoped<AdminDashboardService>();
builder.Services.AddScoped<AdminKycService>();
builder.Services.AddScoped<AdminLoanService>();
builder.Services.AddScoped<AdminManagerService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<PaymentGatewayService>();
builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<AdminReportClientService>();


builder.Services.AddScoped<CustomerApplicationsService>();
await builder.Build().RunAsync();
