using ErrorOr;
using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Payments;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Payment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace LoanManagementSystem.Api.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentController(IPaymentService service)
    {
        _service = service;
    }

    // [HttpPost("generate-emi/{loanId}")]
    // public async Task<IActionResult> GenerateEmi(Guid loanId)
    // {
    //     await _service.GenerateEmiAsync(loanId);
    //     return Ok("EMI Generated");
    // }

    [HttpGet("schedule/{loanId}")]
    public async Task<IActionResult> GetSchedule(Guid loanId)
    {
        var result = await _service.GetEmiScheduleAsync(loanId);
        return Ok(result);
    }
    [Authorize(Roles = "Customer")]
    [HttpGet("schedule-with-fine/{loanId}")]
    public async Task<IActionResult> GetScheduleWithFine(Guid loanId)
    {
        var result = await _service.GetEmiScheduleWithFineAsync(loanId);
        return Ok(result);
    }
    [Authorize(Roles = "Customer")]
    [HttpPost("pay-emi")]
    public async Task<IActionResult> PayEmi([FromBody] PayEmiRequestDto dto)
    {
        var response = await _service.PayEmiAsync(dto);
        return response.ToActionResult();
    }
}
