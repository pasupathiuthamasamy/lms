using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_Loans")]
    public class Loan
    {
        [Key]
        public Guid LoanId { get; set; }

        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        [Required]
        public Guid LoanTypeId { get; set; }
        public LoanType LoanType { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(1, double.MaxValue, ErrorMessage = "Loan amount must be greater than zero.")]
        public decimal LoanAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(0.1, 100, ErrorMessage = "Interest rate must be between 0.1 and 100.")]
        public decimal InterestRate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Principal_Amount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal InterestAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingAmount { get; set; }

        [Required]
        [Range(1, 48, ErrorMessage = "Tenure must be between 1 and 48 months.")]
        public int TenureMonths { get; set; }

        [Required]
        [Range(300, 900)]
        public int CreditScoreAtApproval { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public LoanStatus LoanStatus { get; set; }

        public Guid? NomineeId { get; set; }

        public Guid? ApprovedByManagerId { get; set; }

        [MaxLength(1000)]
        public string? ManagerRemarks { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public bool IsAgreementSigned { get; set; } = false;
        public DateTime? AgreementSignedAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool NPA { get; set; } = false;
    }
}
