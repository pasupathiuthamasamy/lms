using System.Security.Claims;

namespace LoanManagementSystem.Api.Extensions;

public static class AuthExtensions
{
    public static string? GetUserId(this HttpRequest request)
    {
        return request.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }

    public static Guid? GetUserIdAsGuid(this HttpRequest request)
    {
        var userId = request.GetUserId();
        if (Guid.TryParse(userId, out var id))
        {
            return id;
        }
        return null;
    }
}
