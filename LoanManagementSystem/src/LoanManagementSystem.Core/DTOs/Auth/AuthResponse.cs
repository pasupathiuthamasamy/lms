using System.Security.Principal;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Auth;

public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiry { get; set; }
    public string UserId { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}