using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Data.Seed;

public static class AdminSeed
{
    public static IEnumerable<User> Get()
    {
        return new[]
        {
            new User
            {
                User_Id = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"),
                FullName = "Nova Admin",
                Email = "admin@novaloan.com",
                PasswordHash =
                    "$argon2id$v=19$m=65536,t=3,p=1$1sQBIMRhzPYVNF4ys5hMYw$ZHEQI6gWROqPnoEq2Ig1Vw8jXsX7cfuZRW/r6Kz7CLA",
                Role = UserRole.Admin,
                DateOfBirth = new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true,
                IsKycCompleted = true,
                KycStatus = KycStatus.Approved,
                Phone_Number = "9000000001",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            },
        };
    }
}
