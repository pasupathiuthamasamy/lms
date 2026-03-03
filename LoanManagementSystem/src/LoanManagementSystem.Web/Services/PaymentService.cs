using LoanManagementSystem.Core.DTOs.Payment;
using System.Net.Http.Json;
using LoanManagementSystem.Core.Responses;

namespace LoanManagementSystem.Web.Services
{
    public class PaymentService
    {
        private readonly HttpClient _http;

        public PaymentService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PaymentResponseDto>> GetEmiScheduleAsync(Guid loanId)
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<PaymentResponseDto>>(
                    $"api/payment/schedule/{loanId}"
                );
 
                return result ?? new List<PaymentResponseDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching EMI schedule: {ex.Message}");
                return new List<PaymentResponseDto>();
            }
        }

        public async Task<List<EmiWithFineResponseDto>> GetEmiScheduleWithFineAsync(Guid loanId)
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<EmiWithFineResponseDto>>(
                    $"api/payment/schedule-with-fine/{loanId}"
                );

                return result ?? new List<EmiWithFineResponseDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching EMI schedule with fine: {ex.Message}");
                return new List<EmiWithFineResponseDto>();
            }
        }

        public async Task<ApiResponse<string>> PayEmiAsync(PayEmiRequestDto dto)
        {
            try
            {
                var httpResponse = await _http.PostAsJsonAsync(
                    "api/payment/pay-emi",
                    dto
                );

                var result = await httpResponse.Content
                    .ReadFromJsonAsync<ApiResponse<string>>();

                if (result == null)
                {
                    return ApiResponse<string>.FailureResponse(
                        new ApiError(
                            "Payment.Unknown",
                            "Unexpected error occurred while processing payment."
                        )
                    );
                }

                return result;
            }
            catch
            {
                return ApiResponse<string>.FailureResponse(
                    new ApiError(
                        "Network.Error",
                        "Payment failed due to network issue. Please try again."
                    )
                );
            }
        }
    }
}
