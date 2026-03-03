using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Data.Seed;

/// <summary>
/// KYC records for customers whose KycStatus is Approved or Pending.
/// Verified by managers Rahul (b2c3d4e5), Priya (c3d4e5f6), Arun (d4e5f6a7).
/// </summary>
public static class KycDetailsSeed
{
    public static IEnumerable<KycDetails> Get()
    {
        // Manager GUIDs
        var rahul = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901");
        var priya = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012");
        var arun = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123");

        return new[]
        {
            // --- Approved customers ---
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000001"),
                UserId = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"), // Sreyas
                KycStatus = KycStatus.Approved,
                Remarks = "All documents verified. KYC approved.",
                VerifiedByManagerId = rahul,
                VerifiedAt = new DateTime(2025, 1, 8, 14, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2025, 1, 7, 10, 30, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000002"),
                UserId = Guid.Parse("f6a7b8c9-d0e1-2345-fabc-456789012345"), // Vikram
                KycStatus = KycStatus.Approved,
                Remarks = "Documents verified successfully.",
                VerifiedByManagerId = priya,
                VerifiedAt = new DateTime(2026, 1, 16, 15, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 16, 11, 15, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000003"),
                UserId = Guid.Parse("a7b8c9d0-e1f2-3456-abcd-567890123456"), // Deepa
                KycStatus = KycStatus.Approved,
                Remarks = "Identity and address proof verified.",
                VerifiedByManagerId = arun,
                VerifiedAt = new DateTime(2026, 1, 17, 13, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 17, 9, 45, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000004"),
                UserId = Guid.Parse("b8c9d0e1-f2a3-4567-bcde-678901234567"), // Suresh
                KycStatus = KycStatus.Approved,
                Remarks = "KYC complete.",
                VerifiedByManagerId = rahul,
                VerifiedAt = new DateTime(2026, 1, 18, 16, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 18, 14, 20, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000005"),
                UserId = Guid.Parse("c9d0e1f2-a3b4-5678-cdef-789012345678"), // Meera
                KycStatus = KycStatus.Approved,
                Remarks = "Verified. All clear.",
                VerifiedByManagerId = priya,
                VerifiedAt = new DateTime(2026, 1, 19, 12, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 19, 9, 0, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000006"),
                UserId = Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789"), // Ajay
                KycStatus = KycStatus.Approved,
                Remarks = "KYC approved after document re-upload.",
                VerifiedByManagerId = arun,
                VerifiedAt = new DateTime(2026, 1, 20, 17, 30, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 20, 16, 15, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000007"),
                UserId = Guid.Parse("e1f2a3b4-c5d6-7890-efab-901234567890"), // Lakshmi
                KycStatus = KycStatus.Approved,
                Remarks = "Documents in order. Approved.",
                VerifiedByManagerId = rahul,
                VerifiedAt = new DateTime(2026, 1, 21, 14, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 21, 12, 45, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000008"),
                UserId = Guid.Parse("f2a3b4c5-d6e7-8901-fabc-012345678901"), // Karthik
                KycStatus = KycStatus.Approved,
                Remarks = "Verified.",
                VerifiedByManagerId = priya,
                VerifiedAt = new DateTime(2026, 1, 22, 11, 30, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 22, 10, 30, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000010"),
                UserId = Guid.Parse("b4c5d6e7-f8a9-0123-bcde-234567890bcd"), // Ravi
                KycStatus = KycStatus.Approved,
                Remarks = "All documents verified.",
                VerifiedByManagerId = arun,
                VerifiedAt = new DateTime(2026, 1, 24, 14, 30, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 24, 13, 15, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000011"),
                UserId = Guid.Parse("c5d6e7f8-a9b0-1234-cdef-345678901cde"), // Divya
                KycStatus = KycStatus.Approved,
                Remarks = "KYC approved.",
                VerifiedByManagerId = rahul,
                VerifiedAt = new DateTime(2026, 1, 25, 12, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 25, 11, 15, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000012"),
                UserId = Guid.Parse("d6e7f8a9-b0c1-2345-defa-456789012def"), // Manoj
                KycStatus = KycStatus.Approved,
                Remarks = "Verified and approved.",
                VerifiedByManagerId = priya,
                VerifiedAt = new DateTime(2026, 1, 26, 16, 45, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 26, 15, 45, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000014"),
                UserId = Guid.Parse("f8a9b0c1-d2e3-4567-fabc-678901234fab"), // Naveen
                KycStatus = KycStatus.Approved,
                Remarks = "KYC approved.",
                VerifiedByManagerId = arun,
                VerifiedAt = new DateTime(2026, 1, 28, 18, 0, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 28, 17, 15, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000015"),
                UserId = Guid.Parse("a9b0c1d2-e3f4-5678-abcd-789012345abc"), // Pooja
                KycStatus = KycStatus.Approved,
                Remarks = "All documents verified. KYC approved.",
                VerifiedByManagerId = rahul,
                VerifiedAt = new DateTime(2026, 1, 29, 10, 30, 0, DateTimeKind.Utc),
                SubmittedAt = new DateTime(2026, 1, 29, 9, 30, 0, DateTimeKind.Utc),
            },
            // --- Pending customers (Sneha, Kavitha) ---
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000009"),
                UserId = Guid.Parse("a3b4c5d6-e7f8-9012-abcd-123456789abc"), // Sneha
                KycStatus = KycStatus.Pending,
                Remarks = null,
                VerifiedByManagerId = null,
                VerifiedAt = null,
                SubmittedAt = new DateTime(2026, 1, 23, 9, 0, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("aa000001-0001-0001-0001-000000000013"),
                UserId = Guid.Parse("e7f8a9b0-c1d2-3456-efab-567890123efa"), // Kavitha
                KycStatus = KycStatus.Pending,
                Remarks = null,
                VerifiedByManagerId = null,
                VerifiedAt = null,
                SubmittedAt = new DateTime(2026, 1, 27, 10, 0, 0, DateTimeKind.Utc),
            },

            // Sep 2025
            new KycDetails
            {
                KycId = Guid.Parse("6c8f2b1a-3d7e-4b6f-9b12-0a8d1f3c5e7a"),
                UserId = Guid.Parse("3f8a2c71-9e4b-4d6a-b2f3-1a7c5e9204d1"), // Arjun Menon (Approved)
                KycStatus = KycStatus.Approved,
                Remarks = "KYC Approved",
                VerifiedByManagerId = rahul,
                SubmittedAt = new DateTime(2025, 9, 7, 10, 0, 0, DateTimeKind.Utc),   // CreatedAt 2025-09-05 + 2d
                VerifiedAt  = new DateTime(2025, 9, 8, 10, 0, 0, DateTimeKind.Utc),   // +1d
            },
            new KycDetails
            {
                KycId = Guid.Parse("b13a9c4e-0f6d-4a91-8c2b-7e5d1a3f9b20"),
                UserId = Guid.Parse("7b2d9f34-0a61-4e93-a6c5-8d12e7b4f902"), // Neha Sharma (Rejected)
                KycStatus = KycStatus.Rejected,
                Remarks = "Blurry image",
                VerifiedByManagerId = priya,
                SubmittedAt = new DateTime(2025, 9, 20, 10, 0, 0, DateTimeKind.Utc),  // CreatedAt 2025-09-18 + 2d
                VerifiedAt  = new DateTime(2025, 9, 21, 10, 0, 0, DateTimeKind.Utc),
            },

            // Oct 2025
            new KycDetails
            {
                KycId = Guid.Parse("2d5e7a1c-9b40-4c83-8f12-6a0d3c9e1b74"),
                UserId = Guid.Parse("c41e6a82-5d3f-48b1-9a74-2f6c0e1d9b35"), // Rahul Verma (Approved)
                KycStatus = KycStatus.Approved,
                Remarks = "KYC Approved",
                VerifiedByManagerId = arun,
                SubmittedAt = new DateTime(2025, 10, 8, 10, 0, 0, DateTimeKind.Utc),  // CreatedAt 2025-10-06 + 2d
                VerifiedAt  = new DateTime(2025, 10, 9, 10, 0, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("9e1b7c2a-6f34-4d28-a10c-4b7e2d9f1a55"),
                UserId = Guid.Parse("1a9c3f72-6b54-4aef-8c21-93d5e0b7f4a6"), // Aisha Khan (Rejected)
                KycStatus = KycStatus.Rejected,
                Remarks = "Invalid document",
                VerifiedByManagerId = rahul,
                SubmittedAt = new DateTime(2025, 10, 23, 10, 0, 0, DateTimeKind.Utc), // CreatedAt 2025-10-21 + 2d
                VerifiedAt  = new DateTime(2025, 10, 24, 10, 0, 0, DateTimeKind.Utc),
            },

            // Nov 2025
            new KycDetails
            {
                KycId = Guid.Parse("4a6d2c8f-1b75-4e2d-9c30-7f1a5d2b8e66"),
                UserId = Guid.Parse("92f0c7d5-1e6a-4c83-b942-7d1f3a8e605b"), // Kiran Joshi (Approved)
                KycStatus = KycStatus.Approved,
                Remarks = "KYC Approved",
                VerifiedByManagerId = priya,
                SubmittedAt = new DateTime(2025, 11, 6, 10, 0, 0, DateTimeKind.Utc),  // CreatedAt 2025-11-04 + 2d
                VerifiedAt  = new DateTime(2025, 11, 7, 10, 0, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("c07b1a9d-5e62-4f8a-9d31-2a7e5c1b8f90"),
                UserId = Guid.Parse("5e3b1a94-d6f2-4b77-8a15-c0d9e4623f81"), // Priya Das (Rejected)
                KycStatus = KycStatus.Rejected,
                Remarks = "PAN mismatch",
                VerifiedByManagerId = arun,
                SubmittedAt = new DateTime(2025, 11, 21, 10, 0, 0, DateTimeKind.Utc), // CreatedAt 2025-11-19 + 2d
                VerifiedAt  = new DateTime(2025, 11, 22, 10, 0, 0, DateTimeKind.Utc),
            },

            // Dec 2025
            new KycDetails
            {
                KycId = Guid.Parse("1f3c9a6b-7d20-4b5d-8c14-9e2a1b7c6d33"),
                UserId = Guid.Parse("ab47e2c1-8d95-4fa3-9c60-6b2e1d7358f4"), // Nitin Rao (Approved)
                KycStatus = KycStatus.Approved,
                Remarks = "KYC Approved",
                VerifiedByManagerId = rahul,
                SubmittedAt = new DateTime(2025, 12, 5, 10, 0, 0, DateTimeKind.Utc),  // CreatedAt 2025-12-03 + 2d
                VerifiedAt  = new DateTime(2025, 12, 6, 10, 0, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("7a2d6c1e-8f90-4c2b-a3d1-5e7b9c1a2d44"),
                UserId = Guid.Parse("4c9d7e13-2f60-4a8c-b531-9e27d1f6a042"), // Shreya Nair (Rejected)
                KycStatus = KycStatus.Rejected,
                Remarks = "Address proof unclear",
                VerifiedByManagerId = priya,
                SubmittedAt = new DateTime(2025, 12, 19, 10, 0, 0, DateTimeKind.Utc), // CreatedAt 2025-12-17 + 2d
                VerifiedAt  = new DateTime(2025, 12, 20, 10, 0, 0, DateTimeKind.Utc),
            },

            // Jan 2026
            new KycDetails
            {
                KycId = Guid.Parse("5d9b2a7e-3c10-4f6a-8b21-0d7e1a2b3c55"),
                UserId = Guid.Parse("d6b1f3e7-7a40-4c92-8f16-3e5a2c9d8170"), // Rohit Bansal (Approved)
                KycStatus = KycStatus.Approved,
                Remarks = "KYC Approved",
                VerifiedByManagerId = arun,
                SubmittedAt = new DateTime(2026, 1, 12, 10, 0, 0, DateTimeKind.Utc),  // CreatedAt 2026-01-10 + 2d
                VerifiedAt  = new DateTime(2026, 1, 13, 10, 0, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("8c1a2d7e-4b90-4d1f-a2c3-9e7b1a5d2c66"),
                UserId = Guid.Parse("81e4c6b9-3d52-4af7-9b28-5c0f2d7a6e31"), // Ananya Roy (Rejected)
                KycStatus = KycStatus.Rejected,
                Remarks = "Photo mismatch",
                VerifiedByManagerId = rahul,
                SubmittedAt = new DateTime(2026, 1, 13, 10, 0, 0, DateTimeKind.Utc),  // CreatedAt 2026-01-11 + 2d
                VerifiedAt  = new DateTime(2026, 1, 14, 10, 0, 0, DateTimeKind.Utc),
            },

            // Feb 2026
            new KycDetails
            {
                KycId = Guid.Parse("3b7e1a2d-6c55-4a90-9d2c-1a7b3c5e8f77"),
                UserId = Guid.Parse("2f9a5c74-b183-4d0a-a96e-7b3c2e1f8450"), // Sahil Jain (Approved)
                KycStatus = KycStatus.Approved,
                Remarks = "KYC Approved",
                VerifiedByManagerId = priya,
                SubmittedAt = new DateTime(2026, 2, 8, 10, 0, 0, DateTimeKind.Utc),   // CreatedAt 2026-02-06 + 2d
                VerifiedAt  = new DateTime(2026, 2, 9, 10, 0, 0, DateTimeKind.Utc),
            },
            new KycDetails
            {
                KycId = Guid.Parse("0a7d2c9e-1b66-4f33-8c5e-2d9b7a1c3e88"),
                UserId = Guid.Parse("e37b0d92-6c45-4ab1-8e73-1f9a2d6c5048"), // Keerthana S (Rejected)
                KycStatus = KycStatus.Rejected,
                Remarks = "Aadhaar number not matching",
                VerifiedByManagerId = arun,
                SubmittedAt = new DateTime(2026, 2, 22, 10, 0, 0, DateTimeKind.Utc),  // CreatedAt 2026-02-20 + 2d
                VerifiedAt  = new DateTime(2026, 2, 23, 10, 0, 0, DateTimeKind.Utc),
            },
        };
    }
}
