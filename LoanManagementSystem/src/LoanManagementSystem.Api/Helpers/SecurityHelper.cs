using System.Security.Cryptography;
using System.Text;

namespace LoanManagementSystem.Api.Helpers;

public static class SecurityHelper
{
    public static string HashWithSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
