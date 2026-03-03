using System.IO.Pipes;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using LoanManagementSystem.Core.DTOs.OTP;
using LoanManagementSystem.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Customer")]
    [Route("api/[controller]")]
    public class KycController : ControllerBase
    {
        private readonly IKycService _kycService;
        public KycController(IKycService kycService)
        {
            _kycService = kycService;
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitKyc([FromBody] SubmitKycRequest request)
        {
            await _kycService.SubmitKycAsync(request);
            return Ok(new { message = "KYC submitted successfully" });
        }

        
        [HttpGet("status/{userId}")]
        public async Task<IActionResult> GetKycStatus(Guid userId)
        {
            var result = await _kycService.GetKycStatusAsync(userId);

            if (result == null)
                return NotFound("KYC status not found");

            return Ok(result);
        }
        //The KYC Status Will Show in User-Profile
        [HttpGet("profile-status/{userId}")]
        public async Task<IActionResult> GetKycProfileStatus(Guid userId)
        {
            var result = await _kycService.GetUserKycStatusAsync(userId);

            if (result == null)
            {
            return Ok(result);
            }

            return Ok(result);
        }


        


       [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
        {
            try
            {
                var verificationService = HttpContext.RequestServices.GetService<IPhoneVerificationService>();
                if (verificationService is null)
                {
                    return StatusCode(StatusCodes.Status503ServiceUnavailable, "OTP service is not available.");
                }

                var response = await verificationService.SendOtpAsync(
                    request.UserId,
                    request.PhoneNumber);

                return response.ToActionResult();
            }
            catch (Exception ex)
            {
                return Problem(
                    title: "OTP service initialization failed",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            try
            {
                var verificationService = HttpContext.RequestServices.GetService<IPhoneVerificationService>();
                if (verificationService is null)
                {
                    return StatusCode(StatusCodes.Status503ServiceUnavailable, "OTP service is not available.");
                }

                var response = await verificationService.VerifyOtpAsync(
                    request.UserId,
                    request.PhoneNumber,
                    request.Code);

                return response.ToActionResult();
            }
            catch (Exception ex)
            {
                return Problem(
                    title: "OTP service initialization failed",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }


    }
}
