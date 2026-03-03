using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Data.Seed;

public static class NomineeDetailsSeed
{
    public static IEnumerable<NomineeDetails> Get()
    {
        return new[]
        {
            // Nominee for Sreyas (Vehicle Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000001"),
                UserId = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"),
                NomineeName = "Satheesh Menon",
                Relation = "Father",
                NomineeCibilScore = 720,
            },
            // Nominee for Vikram (Vehicle Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000002"),
                UserId = Guid.Parse("f6a7b8c9-d0e1-2345-fabc-456789012345"),
                NomineeName = "Pradeep Singh",
                Relation = "Brother",
                NomineeCibilScore = 700,
            },
            // Nominee for Deepa (Consumer Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000003"),
                UserId = Guid.Parse("a7b8c9d0-e1f2-3456-abcd-567890123456"),
                NomineeName = "Ramesh Krishnan",
                Relation = "Father",
                NomineeCibilScore = 750,
            },
            // Nominee for Suresh (Personal Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000004"),
                UserId = Guid.Parse("b8c9d0e1-f2a3-4567-bcde-678901234567"),
                NomineeName = "Anita Kumar",
                Relation = "Wife",
                NomineeCibilScore = 680,
            },
            // Nominee for Meera (Education Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000005"),
                UserId = Guid.Parse("c9d0e1f2-a3b4-5678-cdef-789012345678"),
                NomineeName = "Rajesh Patel",
                Relation = "Father",
                NomineeCibilScore = 730,
            },
            // Nominee for Ajay (Vehicle Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000006"),
                UserId = Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789"),
                NomineeName = "Mary Thomas",
                Relation = "Mother",
                NomineeCibilScore = 690,
            },
            // Nominee for Lakshmi (Consumer Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000007"),
                UserId = Guid.Parse("e1f2a3b4-c5d6-7890-efab-901234567890"),
                NomineeName = "Subramaniam Iyer",
                Relation = "Husband",
                NomineeCibilScore = 810,
            },
            // Nominee for Ravi (Personal Loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000008"),
                UserId = Guid.Parse("b4c5d6e7-f8a9-0123-bcde-234567890bcd"),
                NomineeName = "Sunita Mohan",
                Relation = "Wife",
                NomineeCibilScore = 760,
            },
            // Nominee for Divya (Applied – Education loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000009"),
                UserId = Guid.Parse("c5d6e7f8-a9b0-1234-cdef-345678901cde"),
                NomineeName = "Gopan Nambiar",
                Relation = "Father",
                NomineeCibilScore = 740,
            },
            // Nominee for Manoj (UnderReview – Vehicle loan)
            new NomineeDetails
            {
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000010"),
                UserId = Guid.Parse("d6e7f8a9-b0c1-2345-defa-456789012def"),
                NomineeName = "Rekha Pillai",
                Relation = "Wife",
                NomineeCibilScore = 700,
            },
        };
    }
}
