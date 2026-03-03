using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Web.Options;
namespace LoanManagementSystem.Web.Services.Admin
{
    public class AdminCustomerService
    {
        private readonly HttpClient _http;
        public AdminCustomerService(HttpClient http)
        {
            _http = http;
        }
        public async Task<List<AdminCustomerDto>> GetCustomersAsync()
        {
            var response = await _http.GetFromJsonAsync<ApiResponse<List<AdminCustomerDto>>>(
                "api/admin/dashboard-customer",
                JsonOptions.Default
            );

            return response?.Data ?? new List<AdminCustomerDto>();
        }

        public async Task<List<AdminCustomerDto>> GetCustomersSortedAsync(string sortBy)
        {
            var response = await _http.GetFromJsonAsync<ApiResponse<List<AdminCustomerDto>>>(
                $"api/admin/dashboard-customer/sort/{sortBy}",
                JsonOptions.Default
            );

            return response?.Data ?? new List<AdminCustomerDto>();
        }

        public async Task<List<AdminCustomerDto>> GetCustomersFilteredAsync(
            string statusFilter,
            string kycFilter
        )
        {
            var status = string.IsNullOrWhiteSpace(statusFilter) ? "all" : statusFilter;
            var kyc = string.IsNullOrWhiteSpace(kycFilter) ? "all" : kycFilter;
            var response = await _http.GetFromJsonAsync<ApiResponse<List<AdminCustomerDto>>>(
                $"api/admin/dashboard-customer/filter/{status}/{kyc}",
                JsonOptions.Default
            );

            return response?.Data ?? new List<AdminCustomerDto>();
        }

        public async Task<AdminCustomerDto?> GetCustomerByIdAsync(Guid customerId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ApiResponse<AdminCustomerDto>>(
                    $"api/admin/dashboard-customer/customer/{customerId}",
                    JsonOptions.Default
                );

                return response is { Success: true } ? response.Data : null;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<ManagerUserDto?> GetCustomerProfileAsync(Guid customerId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ApiResponse<ManagerUserDto>>(
                    $"api/admin/customers/{customerId}/profile",
                    JsonOptions.Default
                );

                return response is { Success: true } ? response.Data : null;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<UserLoanDetailsDto?> GetCustomerLoanSummaryAsync(Guid customerId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ApiResponse<UserLoanDetailsDto>>(
                    $"api/admin/customers/{customerId}/loan-summary",
                    JsonOptions.Default
                );

                return response is { Success: true } ? response.Data : null;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return new UserLoanDetailsDto
                {
                    CountOfActiveLoans = 0,
                    CountOfApprovedLoan = 0,
                    CountOfRejectedLoan = 0,
                    CountOfClosedLoan = 0,
                    ListOfLoans = new List<LoanDetailsDto>(),
                };
            }
        }
    }
}
