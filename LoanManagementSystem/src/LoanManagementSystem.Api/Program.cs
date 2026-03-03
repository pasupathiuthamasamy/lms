using System.Text.Json;
using System.Text.Json.Serialization;
using Hangfire;
using LoanManagementSystem.Api.Configurations;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Jobs;
using LoanManagementSystem.Api.Repositories;
using LoanManagementSystem.Api.Repositories.Implementations;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services;
using LoanManagementSystem.Api.Services.Implementations;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Api.Twilio;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHangfireServices(builder.Configuration);
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddAuthentication();
builder.Services.Configure<TwilioSettings>(builder.Configuration.GetSection("Twilio"));

builder.Services.AddScoped<IPhoneVerificationService, PhoneVerificationService>();
builder.Services.AddScoped<ICustomerApplicationsService, CustomerApplicationsService>();
builder.Services.AddScoped<ICustomerApplicationsRepository, CustomerApplicationsRepository>();
builder.Services.AddScoped<IAdminAnalyticsRepository, AdminAnalyticsRepository>();
builder.Services.AddScoped<IAdminOverviewRepository, AdminOverviewRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IAdminReportsRepository, AdminReportsRepository>();
builder.Services.AddScoped<IAdminReportsService, AdminReportsService>();

builder.Services.AddSecurityServices();
builder.Services.AddApplicationServices();
builder.Services.AddApplicationJobs();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
);

builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowAll",
        policy =>
            policy
                .WithOrigins("http://localhost:3000", "https://localhost:7125")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
    );
});

QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHangfireDashboardApp();

app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

RecurringJob.AddOrUpdate<LoanOverdueJob>(
    "daily-loan-overdue-job",
    job => job.ApplyOverDue(),
    "* 5 * * * *"
);

await app.RunAsync();
