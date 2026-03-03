using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Core.Results;
using LoanManagementSystem.Web.Options;

namespace LoanManagementSystem.Web.Services.Admin;

public class AdminLoanService
{
    private readonly HttpClient _http;

    public AdminLoanService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResponse<PagedResult<LoanListDetailsDto>>?> GetLoansAsync(
        LoanListFilterDto filter,
        PaginationDto pagination
    )
    {
        var query = new List<string>();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            query.Add($"SearchTerm={Uri.EscapeDataString(filter.SearchTerm)}");
        }

        if (filter.LoanStatus.HasValue)
        {
            query.Add($"LoanStatus={filter.LoanStatus.Value}");
        }

        if (filter.SortBy.HasValue)
        {
            query.Add($"SortBy={filter.SortBy.Value}");
        }

        query.Add($"SortDescending={filter.SortDescending.ToString().ToLowerInvariant()}");
        query.Add($"PageNumber={pagination.PageNumber}");
        query.Add($"PageSize={pagination.PageSize}");

        var url = "api/admin/loans";
        if (query.Count > 0)
        {
            url = $"{url}?{string.Join("&", query)}";
        }

        return await _http.GetFromJsonAsync<ApiResponse<PagedResult<LoanListDetailsDto>>>(
            url,
            JsonOptions.Default
        );
    }

    public async Task<LoanManagerViewDto?> GetLoanAsync(Guid loanId)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<LoanManagerViewDto>>(
            $"api/admin/loans/{loanId}",
            JsonOptions.Default
        );

        return response is { Success: true } ? response.Data : null;
    }
}

