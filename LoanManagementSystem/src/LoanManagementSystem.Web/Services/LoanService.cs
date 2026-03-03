using System.Net.Http.Json;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs.Loan;

namespace LoanManagementSystem.Web.Services;

public class LoanFrontendService
{
    private readonly HttpClient _http;

    public LoanFrontendService(HttpClient http)
    {
        _http = http;
    }

    public async Task SubmitLoanAsync(SubmitLoanApplicationRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/loan/submit", request);

        if (response.IsSuccessStatusCode)
            return;

        var content = await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(content))
        {
            try
            {
                var apiResponse = JsonSerializer.Deserialize<ErrorOrResponse>(
                    content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (apiResponse?.Error != null)
                {
                    throw new Exception(apiResponse.Error.Message);
                }
            }
            catch (JsonException)
            {
                throw new Exception("Something went wrong. Please try again.");
            }
        }

        throw new Exception("Loan submission failed. Please try again later.");
    }

    private class ErrorOrResponse
    {
        public bool Success { get; set; }
        public ErrorDetail? Error { get; set; }
    }

    private class ErrorDetail
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
