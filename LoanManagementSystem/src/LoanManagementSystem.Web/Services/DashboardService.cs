using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Loan;
using LoanManagementSystem.Core.DTOs.User;

namespace LoanManagementSystem.Web.Services
{
    public class DashboardService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions;

        public DashboardService(HttpClient http, JsonSerializerOptions jsonOptions)
        {
            _http = http;
            _jsonOptions = jsonOptions;
        }

        public async Task<DashboardSummaryDto?> GetDashboardSummaryAsync(Guid userId)
        {
            try
            {
                var response = await _http.GetAsync($"api/User/dashboard-summary/{userId}");
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                return await response.Content.ReadFromJsonAsync<DashboardSummaryDto>(_jsonOptions);
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<List<UserLoanDto>> GetUserLoansAsync()
        {
            return await _http.GetFromJsonAsync<List<UserLoanDto>>("api/loans/user");
        }

        public async Task<List<UserLoanWithProgressDto>> GetUserLoanStatusesAsync(Guid userId)
        {
            try
            {
                var response = await _http.GetAsync($"api/User/loanstatus/{userId}");
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return new List<UserLoanWithProgressDto>();
                }

                if (!response.IsSuccessStatusCode)
                {
                    return new List<UserLoanWithProgressDto>();
                }

                return await response.Content.ReadFromJsonAsync<List<UserLoanWithProgressDto>>(
                        _jsonOptions
                    ) ?? new List<UserLoanWithProgressDto>();
            }
            catch (HttpRequestException)
            {
                return new List<UserLoanWithProgressDto>();
            }
        }
    }
}
