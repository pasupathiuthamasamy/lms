namespace LoanManagementSystem.Api.Payments;

using System.Security.Cryptography;
using System.Text;
using Razorpay.Api;

public class RazorpayService : IRazorpayService
{
    private readonly string _key;
    private readonly string _secret;

    public RazorpayService(IConfiguration config)
    {
        _key = config["Razorpay:Key"] ?? "";
        _secret = config["Razorpay:Secret"] ?? "";
    }

    public Order CreateOrder(decimal amount, string receipt)
    {
        RazorpayClient client = new RazorpayClient(_key, _secret);

        Dictionary<string, object> options = new Dictionary<string, object>();
        options.Add("amount", amount * 100);
        options.Add("currency", "INR");
        options.Add("receipt", receipt);
        options.Add("payment_capture", 1);

        Order order = client.Order.Create(options);
        return order;
    }

    public bool VerifyPayment(string orderId, string paymentId, string signature)
    {
        string payload = orderId + "|" + paymentId;

        var secretBytes = Encoding.UTF8.GetBytes(_secret);
        using var hmac = new HMACSHA256(secretBytes);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        string generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();

        return generatedSignature == signature;
    }
}
