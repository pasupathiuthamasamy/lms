using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Web.States;

public class AuthState
{
    public bool IsAuthenticated { get; set; }
    public string UserId { get; set; } = string.Empty;
    public UserRole? Role { get; set; }
}
