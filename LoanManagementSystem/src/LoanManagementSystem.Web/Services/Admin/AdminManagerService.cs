using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.Meta;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Core.Results;
using LoanManagementSystem.Web.Options;

namespace LoanManagementSystem.Web.Services.Admin;

public class AdminManagerService
{
    private readonly HttpClient _http;

    public AdminManagerService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResponse<PagedResult<AdminManagerDto>>?> GetManagersAsync(
        PaginationDto pagination
    )
    {
        var url =
            $"api/admin/managers?PageNumber={pagination.PageNumber}&PageSize={pagination.PageSize}";

        return await _http.GetFromJsonAsync<ApiResponse<PagedResult<AdminManagerDto>>>(
            url,
            JsonOptions.Default
        );
    }

    public async Task<AdminManagerDetailDto?> GetManagerDetailAsync(Guid managerId)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<AdminManagerDetailDto>>(
            $"api/admin/managers/{managerId}",
            JsonOptions.Default
        );
        return response?.Data;
    }

    public async Task<ApiResponse<AdminManagerDto>?> CreateManagerAsync(CreateManagerDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/admin/managers", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<AdminManagerDto>>(
            JsonOptions.Default
        );
    }

    public async Task<ApiResponse<AdminManagerDto>?> UpdateManagerAsync(
        Guid managerId,
        UpdateManagerDto dto
    )
    {
        var response = await _http.PutAsJsonAsync($"api/admin/managers/{managerId}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<AdminManagerDto>>(
            JsonOptions.Default
        );
    }

    public async Task<ApiResponse<AdminManagerDto>?> SoftDeleteManagerAsync(Guid managerId)
    {
        var response = await _http.DeleteAsync($"api/admin/managers/{managerId}");
        return await response.Content.ReadFromJsonAsync<ApiResponse<AdminManagerDto>>(
            JsonOptions.Default
        );
    }
}
