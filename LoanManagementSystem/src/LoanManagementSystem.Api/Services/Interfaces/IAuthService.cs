using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Auth;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Services.Interfaces;

public interface IAuthService
{
    Task<ErrorOr<AuthResponse>> LoginAsync(LoginRequestDto request);
    Task LogoutAsync(string refreshToken);
    Task<ErrorOr<LoginResponseDto>> SignupAsync(SignUpRequestDto request, UserRole role);
    Task<ErrorOr<AuthResponse>> RefreshTokenAsync(string refreshToken);
}