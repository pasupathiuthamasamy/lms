using ErrorOr;
using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Helpers;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Auth;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        ErrorOr<AuthResponse> result = await _authService.LoginAsync(request);
        if (result.IsError)
            return result.ToActionResult();

        var authResponse = result.Value;
        AuthHelper.SetRefreshTokenCookie(
            Response,
            authResponse.RefreshToken,
            authResponse.RefreshTokenExpiry
        );

        return Ok(
            ApiResponse<LoginResponseDto>.SuccessResponse(
                new LoginResponseDto
                {
                    AccessToken = authResponse.AccessToken,
                    UserId = authResponse.UserId,
                    Role = authResponse.Role,
                }
            )
        );
    }

    [HttpPost("signup/customer")]
    public async Task<IActionResult> CustomerSignUp(SignUpRequestDto request)
    {
        ErrorOr<LoginResponseDto> result = await _authService.SignupAsync(
            request,
            UserRole.Customer
        );
        return result.ToActionResult();
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken()
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
        {
            return Unauthorized(
                ApiResponse<string>.FailureResponse(
                    new ApiError("RefreshToken.NotFound", "Refresh token is missing")
                )
            );
        }

        ErrorOr<AuthResponse> result = await _authService.RefreshTokenAsync(refreshToken);
        if (result.IsError)
            return result.ToActionResult();

        var authResponse = result.Value;
        AuthHelper.SetRefreshTokenCookie(
            Response,
            authResponse.RefreshToken,
            authResponse.RefreshTokenExpiry
        );

        return Ok(
            ApiResponse<LoginResponseDto>.SuccessResponse(
                new LoginResponseDto
                {
                    AccessToken = authResponse.AccessToken,
                    UserId = authResponse.UserId,
                    Role = authResponse.Role,
                }
            )
        );
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
        {
            await _authService.LogoutAsync(refreshToken);
            Response.Cookies.Delete("refreshToken");
        }

        return Ok(ApiResponse<string>.SuccessResponse("Logged out successfully"));
    }
}
