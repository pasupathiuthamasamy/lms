using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Web.Options;

namespace LoanManagementSystem.Web.Services.Admin;

public class AdminKycService
{
    private readonly HttpClient _http;

    public AdminKycService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<KycDto>> GetKycDetailsAsync(string status)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<List<KycDto>>>(
            $"api/admin/kyc/{status}",
            JsonOptions.Default
        );

        return response is { Success: true } ? response.Data ?? new List<KycDto>() : new List<KycDto>();
    }

    public async Task<KycStatsDto?> GetKycStatsAsync()
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<KycStatsDto>>(
            "api/admin/kyc/stats",
            JsonOptions.Default
        );

        return response is { Success: true } ? response.Data : null;
    }
}

