using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Data.Seed;

public static class ManagerSeed
{
    private const string PasswordHash =
        "$argon2id$v=19$m=16,t=2,p=1$NGJIUndhZmRiQktnbVoyUA$mmmCTFDjx8+J5RYlNeFHRQ";

    public static IEnumerable<User> Get()
    {
        return new[]
        {
            new User
            {
                User_Id = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"),
                FullName = "Rahul Sharma",
                Email = "rahul.sharma@novaloan.com",
                PasswordHash = PasswordHash,
                Role = UserRole.Manager,
                DateOfBirth = new DateTime(1988, 5, 15, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true,
                IsKycCompleted = true,
                KycStatus = KycStatus.Approved,
                Phone_Number = "9100000001",
                Address = "12, MG Road",
                Place = "Koramangala",
                District = "Bengaluru Urban",
                State = "Karnataka",
                Pincode = "560034",
                CreatedAt = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc),
            },
            new User
            {
                User_Id = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012"),
                FullName = "Priya Nair",
                Email = "priya.nair@novaloan.com",
                PasswordHash = PasswordHash,
                Role = UserRole.Manager,
                DateOfBirth = new DateTime(1992, 8, 22, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true,
                IsKycCompleted = true,
                KycStatus = KycStatus.Approved,
                Phone_Number = "9100000002",
                Address = "45, Anna Salai",
                Place = "T. Nagar",
                District = "Chennai",
                State = "Tamil Nadu",
                Pincode = "600017",
                CreatedAt = new DateTime(2026, 1, 8, 0, 0, 0, DateTimeKind.Utc),
            },
            new User
            {
                User_Id = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123"),
                FullName = "Arun Menon",
                Email = "arun.menon@novaloan.com",
                PasswordHash = PasswordHash,
                Role = UserRole.Manager,
                DateOfBirth = new DateTime(1985, 11, 3, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true,
                IsKycCompleted = true,
                KycStatus = KycStatus.Approved,
                Phone_Number = "9100000003",
                Address = "78, MG Road",
                Place = "Ernakulam",
                District = "Ernakulam",
                State = "Kerala",
                Pincode = "682011",
                CreatedAt = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc),
            },
        };
    }
}
