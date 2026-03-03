namespace LoanManagementSystem.Api.Helpers;

public static class AuthHelper
{
    public static void SetRefreshTokenCookie(
        HttpResponse response,
        string refreshToken,
        DateTime expires
    )
    {
        var isProduction =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = expires,
            Secure = isProduction,
            SameSite = isProduction ? SameSiteMode.None : SameSiteMode.Lax,
            Path = "/",
        };

        response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
    }
}
