using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Data.Seed;

/// <summary>
/// Documents for KYC (Aadhaar, PAN, CustomerPhoto per customer)
/// plus loan-specific documents per loan type:
///   Education: BonafideCertificate, Feestructure, NomineeRelationshipProof, IncomeCertificateOfCoApplicant
///   Vehicle:   DrivingLicense, VehicleSellerAgreement
///   Consumer:  IncomeProofCertificate, BankStatement
///   Personal:  IncomeProofCertificate, BankStatement
///
/// Common file URLs are reused across users so only one physical file per type is needed.
/// </summary>
public static class DocumentSeed
{
    // Common reusable document URLs
    private const string AadhaarUrl = "/documents/AadhaarCard/AadhaarCard.jpeg";
    private const string PanUrl = "/documents/PanCard/pancard.jpg";
    private const string PhotoUrl = "/documents/CustomerPhoto/customer_photo.jpg";
    private const string BonafideUrl = "/documents/BonafideCertificate/bonafide_certificate.pdf";
    private const string FeeStructureUrl = "/documents/Feestructure/fee_structure.pdf";
    private const string NomineeProofUrl =
        "/documents/NomineeRelationshipProof/nominee_relationship_proof.pdf";
    private const string CoApplicantIncomeUrl =
        "/documents/IncomeCertificateOfCoApplicant/co_applicant_income_certificate.pdf";
    private const string DrivingLicenseUrl = "/documents/DrivingLicense/driving_license.pdf";
    private const string VehicleSellerUrl =
        "/documents/VehicleSellerAgreement/vehicle_seller_agreement.pdf";
    private const string IncomeProofUrl =
        "/documents/IncomeProofCertificate/income_proof_certificate.pdf";
    private const string BankStatementUrl = "/documents/BankStatement/bank_statement.pdf";

    // Manager IDs
    private static readonly Guid Rahul = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901");
    private static readonly Guid Priya = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012");
    private static readonly Guid Arun = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123");

    public static IEnumerable<Document> Get()
    {
        var docs = new List<Document>();

        // ── KYC Documents (Aadhaar + PAN + Photo) for all 15 customers ──
        var customers = new[]
        {
            // ---------------- EXISTING 15 customers (keep same) ----------------
            (Id: Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"), Mgr: Rahul, At: (DateTime?)new DateTime(2025, 1, 8, 14, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("f6a7b8c9-d0e1-2345-fabc-456789012345"), Mgr: Priya, At: (DateTime?)new DateTime(2026, 1, 16, 15, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("a7b8c9d0-e1f2-3456-abcd-567890123456"), Mgr: Arun,  At: (DateTime?)new DateTime(2026, 1, 17, 13, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("b8c9d0e1-f2a3-4567-bcde-678901234567"), Mgr: Rahul, At: (DateTime?)new DateTime(2026, 1, 18, 16, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("c9d0e1f2-a3b4-5678-cdef-789012345678"), Mgr: Priya, At: (DateTime?)new DateTime(2026, 1, 19, 12, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789"), Mgr: Arun,  At: (DateTime?)new DateTime(2026, 1, 20, 17, 30, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("e1f2a3b4-c5d6-7890-efab-901234567890"), Mgr: Rahul, At: (DateTime?)new DateTime(2026, 1, 21, 14, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("f2a3b4c5-d6e7-8901-fabc-012345678901"), Mgr: Priya, At: (DateTime?)new DateTime(2026, 1, 22, 11, 30, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),

            // Pending KYC (existing)
            (Id: Guid.Parse("a3b4c5d6-e7f8-9012-abcd-123456789abc"), Mgr: Rahul, At: (DateTime?)null, Status: VerificationStatus.PendingApproval, IncludePhoto: true),
            (Id: Guid.Parse("b4c5d6e7-f8a9-0123-bcde-234567890bcd"), Mgr: Arun,  At: (DateTime?)new DateTime(2026, 1, 24, 14, 30, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("c5d6e7f8-a9b0-1234-cdef-345678901cde"), Mgr: Rahul, At: (DateTime?)new DateTime(2026, 1, 25, 12, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("d6e7f8a9-b0c1-2345-defa-456789012def"), Mgr: Priya, At: (DateTime?)new DateTime(2026, 1, 26, 16, 45, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("e7f8a9b0-c1d2-3456-efab-567890123efa"), Mgr: Priya, At: (DateTime?)null, Status: VerificationStatus.PendingApproval, IncludePhoto: true),
            (Id: Guid.Parse("f8a9b0c1-d2e3-4567-fabc-678901234fab"), Mgr: Arun,  At: (DateTime?)new DateTime(2026, 1, 28, 18, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),
            (Id: Guid.Parse("a9b0c1d2-e3f4-5678-abcd-789012345abc"), Mgr: Rahul, At: (DateTime?)new DateTime(2026, 1, 29, 10, 30, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: true),

            // ---------------- NEW 12 customers (Sep 2025 → Feb 2026) ----------------
            (Id: Guid.Parse("3f8a2c71-9e4b-4d6a-b2f3-1a7c5e9204d1"), Mgr: Rahul, At: (DateTime?)new DateTime(2025, 9, 8, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: false), // Arjun
            (Id: Guid.Parse("7b2d9f34-0a61-4e93-a6c5-8d12e7b4f902"), Mgr: Priya, At: (DateTime?)new DateTime(2025, 9, 21, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Rejected, IncludePhoto: false), // Neha

            (Id: Guid.Parse("c41e6a82-5d3f-48b1-9a74-2f6c0e1d9b35"), Mgr: Arun,  At: (DateTime?)new DateTime(2025, 10, 9, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: false), // Rahul Verma
            (Id: Guid.Parse("1a9c3f72-6b54-4aef-8c21-93d5e0b7f4a6"), Mgr: Rahul, At: (DateTime?)new DateTime(2025, 10, 24, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Rejected, IncludePhoto: false), // Aisha

            (Id: Guid.Parse("92f0c7d5-1e6a-4c83-b942-7d1f3a8e605b"), Mgr: Priya, At: (DateTime?)new DateTime(2025, 11, 7, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: false), // Kiran
            (Id: Guid.Parse("5e3b1a94-d6f2-4b77-8a15-c0d9e4623f81"), Mgr: Arun,  At: (DateTime?)new DateTime(2025, 11, 22, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Rejected, IncludePhoto: false), // Priya Das

            (Id: Guid.Parse("ab47e2c1-8d95-4fa3-9c60-6b2e1d7358f4"), Mgr: Rahul, At: (DateTime?)new DateTime(2025, 12, 6, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: false), // Nitin
            (Id: Guid.Parse("4c9d7e13-2f60-4a8c-b531-9e27d1f6a042"), Mgr: Priya, At: (DateTime?)new DateTime(2025, 12, 20, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Rejected, IncludePhoto: false), // Shreya

            (Id: Guid.Parse("d6b1f3e7-7a40-4c92-8f16-3e5a2c9d8170"), Mgr: Arun,  At: (DateTime?)new DateTime(2026, 1, 13, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: false), // Rohit
            (Id: Guid.Parse("81e4c6b9-3d52-4af7-9b28-5c0f2d7a6e31"), Mgr: Rahul, At: (DateTime?)new DateTime(2026, 1, 14, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Rejected, IncludePhoto: false), // Ananya

            (Id: Guid.Parse("2f9a5c74-b183-4d0a-a96e-7b3c2e1f8450"), Mgr: Priya, At: (DateTime?)new DateTime(2026, 2, 9, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Approved, IncludePhoto: false), // Sahil
            (Id: Guid.Parse("e37b0d92-6c45-4ab1-8e73-1f9a2d6c5048"), Mgr: Arun,  At: (DateTime?)new DateTime(2026, 2, 23, 10, 0, 0, DateTimeKind.Utc), Status: VerificationStatus.Rejected, IncludePhoto: false), // Keerthana
        };
        int seq = 1;
        foreach (var c in customers)
        {
            var status = c.Status;

            var verifiedBy =
                status == VerificationStatus.PendingApproval ? null : (Guid?)c.Mgr;

            var verifiedAt =
                status == VerificationStatus.PendingApproval ? null : c.At;

            // For approved/rejected customers:
            // Document upload time is 1 day before verification (i.e., when KYC was submitted)
            // For pending, keep your current default
            var createdAt =
                status == VerificationStatus.PendingApproval
                    ? new DateTime(2026, 1, 23, 9, 0, 0, DateTimeKind.Utc)
                    : c.At!.Value.AddDays(-1); // submittedAt = verifiedAt - 1 day

            // Aadhaar
            docs.Add(new Document
            {
                DocumentId = Guid.Parse($"ee{seq:D6}-0001-0001-0001-000000000001"),
                UserId = c.Id,
                LoanId = null,
                DocumentType = DocumentType.AadhaarCard,
                DocumentUrl = AadhaarUrl,
                VerificationStatus = status,
                VerifiedByManagerId = verifiedBy,
                VerifiedAt = verifiedAt,
                CreatedAt = createdAt,
            });

            // PAN
            docs.Add(new Document
            {
                DocumentId = Guid.Parse($"ee{seq:D6}-0001-0001-0001-000000000002"),
                UserId = c.Id,
                LoanId = null,
                DocumentType = DocumentType.PanCard,
                DocumentUrl = PanUrl,
                VerificationStatus = status,
                VerifiedByManagerId = verifiedBy,
                VerifiedAt = verifiedAt,
                CreatedAt = createdAt,
            });

            // Photo (ONLY for old customers)
            if (c.IncludePhoto)
            {
                docs.Add(new Document
                {
                    DocumentId = Guid.Parse($"ee{seq:D6}-0001-0001-0001-000000000003"),
                    UserId = c.Id,
                    LoanId = null,
                    DocumentType = DocumentType.CustomerPhoto,
                    DocumentUrl = PhotoUrl,
                    VerificationStatus = status,
                    VerifiedByManagerId = verifiedBy,
                    VerifiedAt = verifiedAt,
                    CreatedAt = createdAt,
                });
            }

            seq++;
        }
                
        // ── Loan-specific documents ──
        // L1: Sreyas – Vehicle Loan
        var l1 = Guid.Parse("11000001-0001-0001-0001-000000000001");
        var sreyas = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000001",
                    sreyas,
                    l1,
                    DocumentType.DrivingLicense,
                    DrivingLicenseUrl,
                    Rahul,
                    new DateTime(2025, 1, 18, 10, 0, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000002",
                    sreyas,
                    l1,
                    DocumentType.VehicleSellerAgreement,
                    VehicleSellerUrl,
                    Rahul,
                    new DateTime(2025, 1, 18, 10, 5, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L2: Vikram – Vehicle Loan
        var l2 = Guid.Parse("11000001-0001-0001-0001-000000000002");
        var vikram = Guid.Parse("f6a7b8c9-d0e1-2345-fabc-456789012345");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000005",
                    vikram,
                    l2,
                    DocumentType.DrivingLicense,
                    DrivingLicenseUrl,
                    Priya,
                    new DateTime(2026, 1, 19, 14, 0, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000006",
                    vikram,
                    l2,
                    DocumentType.VehicleSellerAgreement,
                    VehicleSellerUrl,
                    Priya,
                    new DateTime(2026, 1, 19, 14, 5, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L3: Deepa – Consumer Loan (Closed)
        var l3 = Guid.Parse("11000001-0001-0001-0001-000000000003");
        var deepa = Guid.Parse("a7b8c9d0-e1f2-3456-abcd-567890123456");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000007",
                    deepa,
                    l3,
                    DocumentType.IncomeProofCertificate,
                    IncomeProofUrl,
                    Arun,
                    new DateTime(2025, 7, 4, 9, 0, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000008",
                    deepa,
                    l3,
                    DocumentType.BankStatement,
                    BankStatementUrl,
                    Arun,
                    new DateTime(2025, 7, 4, 9, 5, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L4: Suresh – Personal Loan
        var l4 = Guid.Parse("11000001-0001-0001-0001-000000000004");
        var suresh = Guid.Parse("b8c9d0e1-f2a3-4567-bcde-678901234567");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000009",
                    suresh,
                    l4,
                    DocumentType.IncomeProofCertificate,
                    IncomeProofUrl,
                    Rahul,
                    new DateTime(2026, 1, 21, 15, 0, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000010",
                    suresh,
                    l4,
                    DocumentType.BankStatement,
                    BankStatementUrl,
                    Rahul,
                    new DateTime(2026, 1, 21, 15, 5, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L5: Meera – Education Loan
        var l5 = Guid.Parse("11000001-0001-0001-0001-000000000005");
        var meera = Guid.Parse("c9d0e1f2-a3b4-5678-cdef-789012345678");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000011",
                    meera,
                    l5,
                    DocumentType.BonafideCertificate,
                    BonafideUrl,
                    Priya,
                    new DateTime(2026, 1, 24, 11, 0, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000012",
                    meera,
                    l5,
                    DocumentType.Feestructure,
                    FeeStructureUrl,
                    Priya,
                    new DateTime(2026, 1, 24, 11, 5, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000013",
                    meera,
                    l5,
                    DocumentType.NomineeRelationshipProof,
                    NomineeProofUrl,
                    Priya,
                    new DateTime(2026, 1, 24, 11, 10, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000014",
                    meera,
                    l5,
                    DocumentType.IncomeCertificateOfCoApplicant,
                    CoApplicantIncomeUrl,
                    Priya,
                    new DateTime(2026, 1, 24, 11, 15, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L6: Ajay – Vehicle Loan (Rejected)
        var l6 = Guid.Parse("11000001-0001-0001-0001-000000000006");
        var ajay = Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000015",
                    ajay,
                    l6,
                    DocumentType.DrivingLicense,
                    DrivingLicenseUrl,
                    Arun,
                    new DateTime(2026, 1, 22, 16, 30, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000016",
                    ajay,
                    l6,
                    DocumentType.VehicleSellerAgreement,
                    VehicleSellerUrl,
                    Arun,
                    new DateTime(2026, 1, 22, 16, 35, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L7: Lakshmi – Consumer Loan
        var l7 = Guid.Parse("11000001-0001-0001-0001-000000000007");
        var lakshmi = Guid.Parse("e1f2a3b4-c5d6-7890-efab-901234567890");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000017",
                    lakshmi,
                    l7,
                    DocumentType.IncomeProofCertificate,
                    IncomeProofUrl,
                    Rahul,
                    new DateTime(2026, 1, 23, 13, 0, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000018",
                    lakshmi,
                    l7,
                    DocumentType.BankStatement,
                    BankStatementUrl,
                    Rahul,
                    new DateTime(2026, 1, 23, 13, 5, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L8: Ravi – Personal Loan (Approved, no agreement yet)
        var l8 = Guid.Parse("11000001-0001-0001-0001-000000000008");
        var ravi = Guid.Parse("b4c5d6e7-f8a9-0123-bcde-234567890bcd");
        docs.AddRange(
            new[]
            {
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000019",
                    ravi,
                    l8,
                    DocumentType.IncomeProofCertificate,
                    IncomeProofUrl,
                    Priya,
                    new DateTime(2026, 2, 12, 14, 0, 0, DateTimeKind.Utc)
                ),
                LoanDoc(
                    "ff000001-0001-0001-0001-000000000020",
                    ravi,
                    l8,
                    DocumentType.BankStatement,
                    BankStatementUrl,
                    Priya,
                    new DateTime(2026, 2, 12, 14, 5, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L9: Divya – Education Loan (Applied, docs pending approval)
        var l9 = Guid.Parse("11000001-0001-0001-0001-000000000009");
        var divya = Guid.Parse("c5d6e7f8-a9b0-1234-cdef-345678901cde");
        docs.AddRange(
            new[]
            {
                PendingLoanDoc(
                    "ff000001-0001-0001-0001-000000000021",
                    divya,
                    l9,
                    DocumentType.BonafideCertificate,
                    BonafideUrl,
                    new DateTime(2026, 2, 14, 9, 30, 0, DateTimeKind.Utc)
                ),
                PendingLoanDoc(
                    "ff000001-0001-0001-0001-000000000022",
                    divya,
                    l9,
                    DocumentType.Feestructure,
                    FeeStructureUrl,
                    new DateTime(2026, 2, 14, 9, 35, 0, DateTimeKind.Utc)
                ),
                PendingLoanDoc(
                    "ff000001-0001-0001-0001-000000000023",
                    divya,
                    l9,
                    DocumentType.NomineeRelationshipProof,
                    NomineeProofUrl,
                    new DateTime(2026, 2, 14, 9, 40, 0, DateTimeKind.Utc)
                ),
                PendingLoanDoc(
                    "ff000001-0001-0001-0001-000000000024",
                    divya,
                    l9,
                    DocumentType.IncomeCertificateOfCoApplicant,
                    CoApplicantIncomeUrl,
                    new DateTime(2026, 2, 14, 9, 45, 0, DateTimeKind.Utc)
                ),
            }
        );

        // L10: Manoj – Vehicle Loan (UnderReview, docs pending)
        var l10 = Guid.Parse("11000001-0001-0001-0001-000000000010");
        var manoj = Guid.Parse("d6e7f8a9-b0c1-2345-defa-456789012def");
        docs.AddRange(
            new[]
            {
                PendingLoanDoc(
                    "ff000001-0001-0001-0001-000000000025",
                    manoj,
                    l10,
                    DocumentType.DrivingLicense,
                    DrivingLicenseUrl,
                    new DateTime(2026, 2, 16, 11, 30, 0, DateTimeKind.Utc)
                ),
                PendingLoanDoc(
                    "ff000001-0001-0001-0001-000000000026",
                    manoj,
                    l10,
                    DocumentType.VehicleSellerAgreement,
                    VehicleSellerUrl,
                    new DateTime(2026, 2, 16, 11, 35, 0, DateTimeKind.Utc)
                ),
            }
        );

        return docs;
    }

    private static Document LoanDoc(
        string id,
        Guid userId,
        Guid loanId,
        DocumentType type,
        string url,
        Guid managerId,
        DateTime verifiedAt
    )
    {
        return new Document
        {
            DocumentId = Guid.Parse(id),
            UserId = userId,
            LoanId = loanId,
            DocumentType = type,
            DocumentUrl = url,
            VerificationStatus = VerificationStatus.Approved,
            VerifiedByManagerId = managerId,
            VerifiedAt = verifiedAt,
            CreatedAt = verifiedAt.AddMinutes(-30),
        };
    }

    private static Document PendingLoanDoc(
        string id,
        Guid userId,
        Guid loanId,
        DocumentType type,
        string url,
        DateTime createdAt
    )
    {
        return new Document
        {
            DocumentId = Guid.Parse(id),
            UserId = userId,
            LoanId = loanId,
            DocumentType = type,
            DocumentUrl = url,
            VerificationStatus = VerificationStatus.PendingApproval,
            VerifiedByManagerId = null,
            VerifiedAt = null,
            CreatedAt = createdAt,
        };
    }
}
