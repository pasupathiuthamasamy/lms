using Razorpay.Api;

namespace LoanManagementSystem.Api.Payments;

public interface IRazorpayService
{
    Order CreateOrder(decimal amount, string receipt);
    bool VerifyPayment(string orderId, string paymentId, string signature);
}
