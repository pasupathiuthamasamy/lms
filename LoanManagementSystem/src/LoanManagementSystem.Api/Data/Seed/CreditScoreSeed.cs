using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Data.Seed;

public static class CreditScoreSeed
{
    public static IEnumerable<CreditScore> Get()
    {
        return new[]
        {
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000001"),
                UserId = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"), // Sreyas
                Cibil_Score = 780,
                CreatedAt = new DateTime(2025, 1, 8, 14, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000002"),
                UserId = Guid.Parse("f6a7b8c9-d0e1-2345-fabc-456789012345"), // Vikram
                Cibil_Score = 720,
                CreatedAt = new DateTime(2026, 1, 16, 15, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000003"),
                UserId = Guid.Parse("a7b8c9d0-e1f2-3456-abcd-567890123456"), // Deepa
                Cibil_Score = 810,
                CreatedAt = new DateTime(2026, 1, 17, 13, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000004"),
                UserId = Guid.Parse("b8c9d0e1-f2a3-4567-bcde-678901234567"), // Suresh
                Cibil_Score = 690,
                CreatedAt = new DateTime(2026, 1, 18, 16, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000005"),
                UserId = Guid.Parse("c9d0e1f2-a3b4-5678-cdef-789012345678"), // Meera
                Cibil_Score = 750,
                CreatedAt = new DateTime(2026, 1, 19, 12, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000006"),
                UserId = Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789"), // Ajay
                Cibil_Score = 700,
                CreatedAt = new DateTime(2026, 1, 20, 17, 45, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000007"),
                UserId = Guid.Parse("e1f2a3b4-c5d6-7890-efab-901234567890"), // Lakshmi
                Cibil_Score = 830,
                CreatedAt = new DateTime(2026, 1, 21, 14, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000008"),
                UserId = Guid.Parse("f2a3b4c5-d6e7-8901-fabc-012345678901"), // Karthik
                Cibil_Score = 670,
                CreatedAt = new DateTime(2026, 1, 22, 11, 45, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000009"),
                UserId = Guid.Parse("a3b4c5d6-e7f8-9012-abcd-123456789abc"), // Sneha
                Cibil_Score = 740,
                CreatedAt = new DateTime(2026, 1, 23, 9, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000010"),
                UserId = Guid.Parse("b4c5d6e7-f8a9-0123-bcde-234567890bcd"), // Ravi
                Cibil_Score = 800,
                CreatedAt = new DateTime(2026, 1, 24, 14, 45, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000011"),
                UserId = Guid.Parse("c5d6e7f8-a9b0-1234-cdef-345678901cde"), // Divya
                Cibil_Score = 760,
                CreatedAt = new DateTime(2026, 1, 25, 12, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000012"),
                UserId = Guid.Parse("d6e7f8a9-b0c1-2345-defa-456789012def"), // Manoj
                Cibil_Score = 710,
                CreatedAt = new DateTime(2026, 1, 26, 17, 0, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000013"),
                UserId = Guid.Parse("e7f8a9b0-c1d2-3456-efab-567890123efa"), // Kavitha
                Cibil_Score = 680,
                CreatedAt = new DateTime(2026, 1, 27, 10, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000014"),
                UserId = Guid.Parse("f8a9b0c1-d2e3-4567-fabc-678901234fab"), // Naveen
                Cibil_Score = 790,
                CreatedAt = new DateTime(2026, 1, 28, 18, 30, 0, DateTimeKind.Utc),
            },
            new CreditScore
            {
                CreditScoreId = Guid.Parse("cc000001-0001-0001-0001-000000000015"),
                UserId = Guid.Parse("a9b0c1d2-e3f4-5678-abcd-789012345abc"), // Pooja
                Cibil_Score = 770,
                CreatedAt = new DateTime(2026, 1, 29, 10, 45, 0, DateTimeKind.Utc),
            },
        };
    }
}
