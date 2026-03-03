using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Core.Results;
using LoanManagementSystem.Web.Options;
 
namespace LoanManagementSystem.Web.Services;
 
public class ManagerService
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _jsonOptions;
 
    public ManagerService(HttpClient http, JsonSerializerOptions jsonOptions)
    {
        _http = http;
        _jsonOptions = jsonOptions;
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
 
        var url = "api/manager/loans";
 
        if (query.Count > 0)
        {
            url = $"{url}?{string.Join("&", query)}";
        }
 
        var data = await _http.GetFromJsonAsync<ApiResponse<PagedResult<LoanListDetailsDto>>>(
            url,
            JsonOptions.Default
        );
        Console.WriteLine(JsonSerializer.Serialize(data));
        return data;
    }
 
    public async Task<LoanManagerViewDto?> GetLoanAsync(Guid loanId)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<LoanManagerViewDto>>(
            $"api/manager/loans/{loanId}",
            _jsonOptions
        );
        Console.WriteLine(response?.Success);
        if (response == null || !response.Success || response.Data == null)
            return null;
 
        return response.Data;
    }
 
    public async Task<string> VerifyDocumentAsync(Guid documentId, Guid managerId)
    {
        var response = await _http.PostAsJsonAsync(
            "api/manager/documents/verify",
            new VerifyDocumentDto { DocumentId = documentId, VerifiedByManagerId = managerId }
        );
 
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
 
        return await response.Content.ReadAsStringAsync();
    }
 
       public async Task<string> ApproveLoanAsync(Guid loanId, DateTime? emiStartDate)
        {
            var response = await _http.PostAsJsonAsync(
                $"api/manager/loans/{loanId}/approve",
                new LoanApproveDto { EmiStartDate = emiStartDate },
                JsonOptions.Default
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
                throw new Exception(
                    error?.Error.Message ?? "An error occurred while approving the loan."
                );
            }

            return (await response.Content.ReadFromJsonAsync<ApiResponse<string>>())?.Data
                ?? "Loan approved successfully.";
        }

 
    public async Task<string> RejectLoanAsync(Guid loanId, string managerRemarks = "")
    {
        var response = await _http.PostAsJsonAsync(
            $"api/manager/loans/{loanId}/reject",
            managerRemarks
        );
 
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
            throw new Exception(
                error?.Error.Message ?? "An error occurred while rejecting the loan."
            );
        }
 
        return (await response.Content.ReadFromJsonAsync<ApiResponse<string>>())?.Data
            ?? "Loan rejected successfully.";
    }
 
    public async Task<ManagerUserDto?> GetCustomerAsync(Guid customerId)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<ManagerUserDto>>(
            $"api/manager/dashboard-customer/customer/{customerId}",JsonOptions.Default
        );
 
        return res?.Data;
    }
 
    public async Task<ManagerProfileDto?> GetProfile(Guid managerId)
    {
        try
        {
            var response = await _http.GetFromJsonAsync<ApiResponse<ManagerProfileDto>>(
                $"api/manager/manager-profile/{managerId}",
                _jsonOptions
            );
 
            if (response == null || !response.Success || response.Data == null)
                return null;
 
            return response.Data;
        }
        catch (Exception)
        {
            return null;
        }
    }
 
    public async Task<UserLoanDetailsDto?> GetCustomerLoansAsync(Guid customerId)
    {
        try
        {
            var httpResponse = await _http.GetAsync($"api/manager/customer-loan/{customerId}");
 
            if (httpResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return new UserLoanDetailsDto
                {
                    CountOfActiveLoans = 0,
                    CountOfApprovedLoan = 0,
                    CountOfRejectedLoan = 0,
                    CountOfClosedLoan = 0,
                    ListOfLoans = new List<LoanDetailsDto>()
                };
            }
 
            if (!httpResponse.IsSuccessStatusCode)
            {
                return null;
            }
 
            var response = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<UserLoanDetailsDto>>(_jsonOptions);
 
            if (response == null || !response.Success || response.Data == null)
                return null;
 
            return response.Data;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
 
    public async Task<List<ActivityDto>> GetRecentActivities()
    {
        return await _http.GetFromJsonAsync<List<ActivityDto>>("api/manager/activities", _jsonOptions)
            ?? new List<ActivityDto>();
    }
}
 
 