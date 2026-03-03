using System.Net.Http.Json;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs.Manager;
using System.Text.Json.Serialization;
using LoanManagementSystem.Web.Options;


namespace LoanManagementSystem.Web.Services
{
    public sealed class ManagerKycService
    {
        private readonly HttpClient _http;
        readonly JsonSerializerOptions _jsonOptions;

        public ManagerKycService(HttpClient http, JsonSerializerOptions jsonOptions)
        {
            _http = http;
            _jsonOptions = jsonOptions;

        }

        public async Task<KycDetailsDto?> GetCustomerKycAsync(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId)) return null;

            var url = $"api/manager/dashboard-customer/customer-kyc/{customerId}";
            var api = await _http.GetFromJsonAsync<ApiEnvelope<KycDetailsDto>>(url, JsonOptions.Default);
            return api?.data;
        }


        public async Task ApproveAsync(KycResponseDto dto)
        {
            // manager id is derived from token on server side
            var url = $"api/manager/dashboard/kyc-approval/{dto.UserId}";
            var resp = await _http.PutAsync(url, null);

            if (!resp.IsSuccessStatusCode)
                throw new Exception(await resp.Content.ReadAsStringAsync());
        }

        public async Task RejectAsync(KycResponseDto dto)
        {
            var url = $"api/manager/dashboard/kyc-rejection/{dto.UserId}";

            var content = JsonContent.Create(dto.Remarks.Trim());

            var resp = await _http.PutAsync(url, content);

            if (!resp.IsSuccessStatusCode)
                throw new Exception(await resp.Content.ReadAsStringAsync());
        }

        private sealed class ApiEnvelope<T>
        {
            public T? data { get; set; }
            public string? message { get; set; }
        }
    }
}
