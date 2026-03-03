using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_CreditScores")]
    public class CreditScore
    {
        [Key]
        public Guid CreditScoreId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [Range(300, 900, ErrorMessage = "CIBIL score must be between 300 and 900.")]
        public int Cibil_Score { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
