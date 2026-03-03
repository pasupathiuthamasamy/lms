using ErrorOr;
using LoanManagementSystem.Core.DTOs.PaymentGateway;
using Razorpay.Api;

namespace LoanManagementSystem.Api.Services.Interfaces;

public interface IPaymentGatewayService
{
    Task<ErrorOr<Order>> CreateOrderAsync(CreatePaymentDto payment);
    Task<ErrorOr<bool>> VerifyPaymentAsync(PaymentVerifyRequestDto paymentReq);
}
