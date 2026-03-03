using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_Documents")]
    public class Document
    {
        [Key]
        public Guid DocumentId { get; set; }

        public Guid? LoanId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public DocumentType DocumentType { get; set; }

        [Required]
        [MaxLength(500)]
        public string DocumentUrl { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public VerificationStatus VerificationStatus { get; set; } =
            VerificationStatus.PendingApproval;

        public Guid? VerifiedByManagerId { get; set; }

        public DateTime? VerifiedAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
