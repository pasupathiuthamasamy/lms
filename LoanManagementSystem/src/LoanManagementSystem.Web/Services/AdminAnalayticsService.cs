using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Admin;

namespace LoanManagementSystem.Web.Services.Admin
{
    public class AdminAnalyticsService
    {
        private readonly HttpClient _http;

        public AdminAnalyticsService(HttpClient http)
        {
            _http = http;
        }

        public async Task<AdminManagerPerformanceDto?> GetManagerPerformanceAsync(int days = 7)
        {
            var response = await _http.GetAsync($"api/admin/analytics/manager-performance?days={days}");
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Manager performance request failed ({(int)response.StatusCode}): {body}"
                );
            }

            var result =
                await response.Content.ReadFromJsonAsync<ApiResponse<AdminManagerPerformanceDto>>();
            if (result?.Data is null)
            {
                throw new InvalidOperationException(
                    "Manager performance response did not contain a data payload."
                );
            }

            return result.Data;
        }

        public class ApiResponse<T>
        {
            public T? Data { get; set; }
            public string? Message { get; set; }
        }
    }
}
