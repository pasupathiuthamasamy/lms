using System;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Kyc
{
    public class KycStatusViewDto
    {
        public Guid UserId { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        public KycStatus UserKycStatus { get; set; }
        public bool IsKycCompleted { get; set; }

        public KycStatus CurrentKycStatus { get; set; }
        public string? Remarks { get; set; }

        public Guid? VerifiedByManagerId { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }
}
