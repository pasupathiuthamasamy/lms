using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.PaymentGateway;

namespace LoanManagementSystem.Web.Services.Payment;

public class PaymentGatewayService
{
    private readonly HttpClient _httpClient;

    public PaymentGatewayService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CreateOrderResponse?> CreateOrderAsync(Guid repaymentScheduleId)
    {
        var orderRequest = new CreatePaymentDto { RepaymentScheduleId = repaymentScheduleId };

        var response = await _httpClient.PostAsJsonAsync<CreatePaymentDto>(
            "api/payment-gateway/create-order",
            orderRequest
        );
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<CreateOrderResponse>();
        return result;
    }

    public async Task<bool> VerifyPaymentAsync(PaymentVerifyRequestDto verifyRequest)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/payment-gateway/verify",
            verifyRequest
        );
        return response.IsSuccessStatusCode;
    }
}

public class CreateOrderResponse
{
    public string OrderId { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string Key { get; set; } = string.Empty;
}
