using System.Security.Principal;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Auth;

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
