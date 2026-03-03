using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Customer;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Web.Options;
using Microsoft.AspNetCore.Components;

namespace LoanManagementSystem.Web.Services
{
    public class CustomerApplicationsService
    {
        private readonly HttpClient _http;
        private readonly NavigationManager _nav;

        public CustomerApplicationsService(HttpClient http, NavigationManager nav)
        {
            _http = http;
            _nav = nav;
        }

        // KPI Summary
        public async Task<CustomerApplicationsSummaryDto?> GetSummaryAsync(Guid userId)
        {
            Console.WriteLine($"User id is {userId}");
            Console.WriteLine(_http.BaseAddress);

            var url = $"api/applications/summary/{userId}";
            var api = await _http.GetFromJsonAsync<ApiResponse<CustomerApplicationsSummaryDto>>(url, JsonOptions.Default);

            return api?.Data;
        }

        // Full Applications List
        public async Task<List<CustomerApplicationCardDto>?> GetFilteredApplicationsAsync(
            Guid userId,
            string? status,
            string? search,
            string sort)
        {
            var url =
                $"api/applications/{userId}" +
                $"?status={Uri.EscapeDataString(status ?? "all")}" +
                $"&search={Uri.EscapeDataString(search ?? "")}" +
                $"&sort={Uri.EscapeDataString(sort ?? "newest")}";

            var api = await _http.GetFromJsonAsync<ApiResponse<List<CustomerApplicationCardDto>>>(url, JsonOptions.Default);
            return api?.Data;
        }

        // Sign Agreement
        public async Task<ApiResponse<string>?> SignAgreementAsync(Guid loanId)
        {
            try
            {
                var httpResponse = await _http.PostAsync($"api/applications/agreement/sign/{loanId}", null);

                var result = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<string>>(JsonOptions.Default);

                if (result == null)
                {
                    return ApiResponse<string>.FailureResponse(
                        new ApiError("Agreement.Unknown", "Unexpected error while signing agreement.")
                    );
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SignAgreementAsync error: {ex.Message}");
                return ApiResponse<string>.FailureResponse(
                    new ApiError("Network.Error", "Network error while signing agreement. Please try again.")
                );
            }
        }

        // Download Agreement PDF (browser download, no file stored)
        public void DownloadAgreement(Guid loanId)
        {
            var absoluteUrl = new Uri(_http.BaseAddress!, $"api/applications/agreement/download/{loanId}").ToString();

            // Force full page load so it doesn't stay inside Blazor routing
            _nav.NavigateTo(absoluteUrl, forceLoad: true);
        }

    }
}
