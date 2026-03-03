using LoanManagementSystem.Api.Payments;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.PaymentGateway;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Controllers;

[ApiController]
[Route("api/payment-gateway")]
public class PaymentGatewayController : ControllerBase
{
    private readonly IPaymentGatewayService _paymentGatewayService;
    private readonly IConfiguration _configuration;

    public PaymentGatewayController(
        IPaymentGatewayService paymentGatewayService,
        IConfiguration configuration
    )
    {
        _paymentGatewayService = paymentGatewayService;
        _configuration = configuration;
    }

    [HttpPost("create-order")]
    public async Task<IActionResult> CreateOrder([FromBody] CreatePaymentDto payment)
    {
        var result = await _paymentGatewayService.CreateOrderAsync(payment);

        if (result.IsError)
            return BadRequest(result.Errors);

        var order = result.Value;
        return Ok(
            new
            {
                orderId = order["id"].ToString(),
                amount = (int)order["amount"],
                currency = order["currency"].ToString(),
                key = _configuration["Razorpay:Key"],
            }
        );
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] PaymentVerifyRequestDto paymentReq)
    {
        var valid = await _paymentGatewayService.VerifyPaymentAsync(paymentReq);

        if (valid.IsError)
            return BadRequest("Invalid payment");

        return Ok("Payment verified");
    }
}
