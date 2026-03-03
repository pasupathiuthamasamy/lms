using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Data.Seed;

/// <summary>
/// 10 Loans across 4 types and varied statuses.
/// Loan Types:
///   Education  = 9f568180-bff7-4491-b269-634d6562d189  (10%)
///   Vehicle    = e7eb6f58-2e5c-4239-80aa-6aa5dac22096  (8.5%)
///   Consumer   = 8a3eda22-ae9f-431c-bc42-a75e0453a73d  (7.5%)
///   Personal   = 396333b3-b177-4215-b672-9e19f0d4e2a5  (12%)
///
/// Managers:
///   Rahul  = b2c3d4e5-f6a7-8901-bcde-f12345678901
///   Priya  = c3d4e5f6-a7b8-9012-cdef-123456789012
///   Arun   = d4e5f6a7-b8c9-0123-defa-234567890123
/// </summary>
public static class LoanSeed
{
    // Loan-type IDs
    private static readonly Guid Education = Guid.Parse("9f568180-bff7-4491-b269-634d6562d189");
    private static readonly Guid Vehicle = Guid.Parse("e7eb6f58-2e5c-4239-80aa-6aa5dac22096");
    private static readonly Guid Consumer = Guid.Parse("8a3eda22-ae9f-431c-bc42-a75e0453a73d");
    private static readonly Guid Personal = Guid.Parse("396333b3-b177-4215-b672-9e19f0d4e2a5");

    // Manager IDs
    private static readonly Guid Rahul = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901");
    private static readonly Guid Priya = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012");
    private static readonly Guid Arun = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123");

    public static IEnumerable<Loan> Get()
    {
        return new[]
        {
            // ── L1: Sreyas – Vehicle Loan – Active (12 mo, 11 EMIs paid, last overdue) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000001"),
                UserId = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"),
                LoanTypeId = Vehicle,
                LoanAmount = 271250.00m, // Principal + Interest
                InterestRate = 8.5m,
                Principal_Amount = 250000.00m,
                InterestAmount = 21250.00m,
                RemainingAmount = 22604.17m, // 11 of 12 paid → 1 EMI remaining
                TenureMonths = 12,
                CreditScoreAtApproval = 780,
                LoanStatus = LoanStatus.Active,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000001"),
                ApprovedByManagerId = Rahul,
                ManagerRemarks = "Driving license verified. Vehicle loan sanctioned.",
                ApprovedAt = new DateTime(2025, 2, 1, 10, 0, 0, DateTimeKind.Utc),
                IsAgreementSigned = true,
                AgreementSignedAt = new DateTime(2025, 2, 1, 11, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 1, 20, 9, 0, 0, DateTimeKind.Utc),
            },
            // ── L2: Vikram – Vehicle Loan – Active (24 mo, 1 EMI paid) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000002"),
                UserId = Guid.Parse("f6a7b8c9-d0e1-2345-fabc-456789012345"),
                LoanTypeId = Vehicle,
                LoanAmount = 542500.00m,
                InterestRate = 8.5m,
                Principal_Amount = 500000.00m,
                InterestAmount = 42500.00m,
                RemainingAmount = 519895.83m, // 1 of 24 paid
                TenureMonths = 24,
                CreditScoreAtApproval = 720,
                LoanStatus = LoanStatus.Active,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000002"),
                ApprovedByManagerId = Priya,
                ManagerRemarks = "Driving license verified. Vehicle loan sanctioned.",
                ApprovedAt = new DateTime(2026, 1, 20, 14, 0, 0, DateTimeKind.Utc),
                IsAgreementSigned = true,
                AgreementSignedAt = new DateTime(2026, 1, 20, 15, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 17, 11, 0, 0, DateTimeKind.Utc),
            },
            // ── L3: Deepa – Consumer Loan – Closed (6 mo, all paid) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000003"),
                UserId = Guid.Parse("a7b8c9d0-e1f2-3456-abcd-567890123456"),
                LoanTypeId = Consumer,
                LoanAmount = 53750.00m,
                InterestRate = 7.5m,
                Principal_Amount = 50000.00m,
                InterestAmount = 3750.00m,
                RemainingAmount = 0.00m,
                TenureMonths = 6,
                CreditScoreAtApproval = 810,
                LoanStatus = LoanStatus.Closed,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000003"),
                ApprovedByManagerId = Arun,
                ManagerRemarks = "Low amount, good credit score. Approved.",
                ApprovedAt = new DateTime(2025, 7, 5, 9, 0, 0, DateTimeKind.Utc),
                IsAgreementSigned = true,
                AgreementSignedAt = new DateTime(2025, 7, 5, 10, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 7, 3, 14, 0, 0, DateTimeKind.Utc),
            },
            // ── L4: Suresh – Personal Loan – Active (12 mo, 2 EMIs paid) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000004"),
                UserId = Guid.Parse("b8c9d0e1-f2a3-4567-bcde-678901234567"),
                LoanTypeId = Personal,
                LoanAmount = 224000.00m,
                InterestRate = 12.0m,
                Principal_Amount = 200000.00m,
                InterestAmount = 24000.00m,
                RemainingAmount = 186666.67m, // 2 of 12 paid
                TenureMonths = 12,
                CreditScoreAtApproval = 690,
                LoanStatus = LoanStatus.Active,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000004"),
                ApprovedByManagerId = Rahul,
                ManagerRemarks = "Income verified. Personal loan approved.",
                ApprovedAt = new DateTime(2026, 1, 22, 10, 0, 0, DateTimeKind.Utc),
                IsAgreementSigned = true,
                AgreementSignedAt = new DateTime(2026, 1, 22, 11, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 19, 15, 0, 0, DateTimeKind.Utc),
            },
            // ── L5: Meera – Education Loan – Active (18 mo, 1 EMI paid) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000005"),
                UserId = Guid.Parse("c9d0e1f2-a3b4-5678-cdef-789012345678"),
                LoanTypeId = Education,
                LoanAmount = 412500.00m,
                InterestRate = 10.0m,
                Principal_Amount = 375000.00m,
                InterestAmount = 37500.00m,
                RemainingAmount = 389583.33m, // 1 of 18 paid
                TenureMonths = 18,
                CreditScoreAtApproval = 750,
                LoanStatus = LoanStatus.Active,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000005"),
                ApprovedByManagerId = Priya,
                ManagerRemarks = "Bonafide certificate verified. Approved.",
                ApprovedAt = new DateTime(2026, 1, 25, 11, 0, 0, DateTimeKind.Utc),
                IsAgreementSigned = true,
                AgreementSignedAt = new DateTime(2026, 1, 25, 12, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 20, 10, 0, 0, DateTimeKind.Utc),
            },
            // ── L6: Ajay – Vehicle Loan – Rejected ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000006"),
                UserId = Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789"),
                LoanTypeId = Vehicle,
                LoanAmount = 325500.00m,
                InterestRate = 8.5m,
                Principal_Amount = 300000.00m,
                InterestAmount = 25500.00m,
                RemainingAmount = 325500.00m,
                TenureMonths = 12,
                CreditScoreAtApproval = 700,
                LoanStatus = LoanStatus.Rejected,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000006"),
                ApprovedByManagerId = Arun,
                ManagerRemarks = "Insufficient income proof for the requested amount. Rejected.",
                ApprovedAt = null,
                IsAgreementSigned = false,
                CreatedAt = new DateTime(2026, 1, 22, 16, 0, 0, DateTimeKind.Utc),
            },
            // ── L7: Lakshmi – Consumer Loan – Active (12 mo, 2 EMIs paid, 1 overdue) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000007"),
                UserId = Guid.Parse("e1f2a3b4-c5d6-7890-efab-901234567890"),
                LoanTypeId = Consumer,
                LoanAmount = 161250.00m,
                InterestRate = 7.5m,
                Principal_Amount = 150000.00m,
                InterestAmount = 11250.00m,
                RemainingAmount = 134375.00m, // 2 of 12 paid
                TenureMonths = 12,
                CreditScoreAtApproval = 830,
                LoanStatus = LoanStatus.Active,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000007"),
                ApprovedByManagerId = Rahul,
                ManagerRemarks = "Good credit history. Approved.",
                ApprovedAt = new DateTime(2026, 1, 24, 10, 0, 0, DateTimeKind.Utc),
                IsAgreementSigned = true,
                AgreementSignedAt = new DateTime(2026, 1, 24, 11, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 22, 13, 0, 0, DateTimeKind.Utc),
            },
            // ── L8: Ravi – Personal Loan – Approved (agreement not signed yet) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000008"),
                UserId = Guid.Parse("b4c5d6e7-f8a9-0123-bcde-234567890bcd"),
                LoanTypeId = Personal,
                LoanAmount = 336000.00m,
                InterestRate = 12.0m,
                Principal_Amount = 300000.00m,
                InterestAmount = 36000.00m,
                RemainingAmount = 336000.00m,
                TenureMonths = 12,
                CreditScoreAtApproval = 800,
                LoanStatus = LoanStatus.Approved,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000008"),
                ApprovedByManagerId = Priya,
                ManagerRemarks = "Strong credit profile. Approved.",
                ApprovedAt = new DateTime(2026, 2, 15, 10, 0, 0, DateTimeKind.Utc),
                IsAgreementSigned = false,
                CreatedAt = new DateTime(2026, 2, 10, 14, 0, 0, DateTimeKind.Utc),
            },
            // ── L9: Divya – Education Loan – Applied (pending review) ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000009"),
                UserId = Guid.Parse("c5d6e7f8-a9b0-1234-cdef-345678901cde"),
                LoanTypeId = Education,
                LoanAmount = 220000.00m,
                InterestRate = 10.0m,
                Principal_Amount = 200000.00m,
                InterestAmount = 20000.00m,
                RemainingAmount = 220000.00m,
                TenureMonths = 12,
                CreditScoreAtApproval = 760,
                LoanStatus = LoanStatus.Applied,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000009"),
                ApprovedByManagerId = null,
                ManagerRemarks = null,
                ApprovedAt = null,
                IsAgreementSigned = false,
                CreatedAt = new DateTime(2026, 2, 14, 9, 0, 0, DateTimeKind.Utc),
            },
            // ── L10: Manoj – Vehicle Loan – UnderReview ──
            new Loan
            {
                LoanId = Guid.Parse("11000001-0001-0001-0001-000000000010"),
                UserId = Guid.Parse("d6e7f8a9-b0c1-2345-defa-456789012def"),
                LoanTypeId = Vehicle,
                LoanAmount = 434000.00m,
                InterestRate = 8.5m,
                Principal_Amount = 400000.00m,
                InterestAmount = 34000.00m,
                RemainingAmount = 434000.00m,
                TenureMonths = 24,
                CreditScoreAtApproval = 710,
                LoanStatus = LoanStatus.UnderReview,
                NomineeId = Guid.Parse("dd000001-0001-0001-0001-000000000010"),
                ApprovedByManagerId = null,
                ManagerRemarks = null,
                ApprovedAt = null,
                IsAgreementSigned = false,
                CreatedAt = new DateTime(2026, 2, 16, 11, 0, 0, DateTimeKind.Utc),
            },
        };
    }
}
