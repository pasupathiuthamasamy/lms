using Isopoh.Cryptography.Argon2;
using LoanManagementSystem.Api.Security.Interfaces;

namespace LoanManagementSystem.Api.Security.Implementations;

public class Argon2PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password)
    {
        return Argon2.Hash(password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        return Argon2.Verify(hashedPassword, providedPassword);
    }
}
