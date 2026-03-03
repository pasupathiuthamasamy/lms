using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Web.States;

namespace LoanManagementSystem.Web.Auth.Services;

public class AuthStateService
{
    public event Action? OnChange;

    public AuthState State { get; private set; } = new();

    public void SetAuth(string userId, UserRole role)
    {
        State = new AuthState
        {
            IsAuthenticated = true,
            UserId = userId,
            Role = role,
        };
        NotifyStateChanged();
    }

    public void Logout()
    {
        State = new AuthState();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
