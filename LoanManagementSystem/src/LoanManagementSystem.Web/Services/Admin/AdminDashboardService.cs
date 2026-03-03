using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Web.Options;

namespace LoanManagementSystem.Web.Services.Admin;

public class AdminDashboardService
{
    private readonly HttpClient _http;

    public AdminDashboardService(HttpClient http)
    {
        _http = http;
    }

    public async Task<DashboardStatsDto?> GetOverviewAsync()
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<DashboardStatsDto>>(
            "api/admin/dashboard/overview",
            JsonOptions.Default
        );

        return response is { Success: true } ? response.Data : null;
    }
}

