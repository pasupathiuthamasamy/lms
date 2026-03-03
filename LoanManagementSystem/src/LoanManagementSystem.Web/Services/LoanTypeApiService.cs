using LoanManagementSystem.Core.DTOs.LoanType;
using System.Net.Http.Json;
using System.Text.Json;

namespace LoanManagementSystem.Web.Services
{
    public class LoanTypeApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public LoanTypeApiService(HttpClient httpClient, JsonSerializerOptions jsonOptions  )
        {
            _httpClient = httpClient;
            _jsonOptions = jsonOptions;
        }

        public async Task<List<LoanTypeResponseDto>> GetLoanTypesAsync()
        {
            return await _httpClient
                .GetFromJsonAsync<List<LoanTypeResponseDto>>("api/LoanType", _jsonOptions)
                ?? new List<LoanTypeResponseDto>();
        }

        public async Task<LoanTypeResponseDto> GetLoanTypeByIdAsync(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<LoanTypeResponseDto>(
                $"api/loantype/{id}", _jsonOptions)
                ?? throw new Exception("Loan type not found");
        }

    }
}
