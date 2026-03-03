using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_RepaymentSchedules")]
    public class RepaymentSchedule
    {
        [Key]
        public Guid Scheduled_Id { get; set; }

        [Required]
        public Guid LoanId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "EMI number must be greater than zero.")]
        public int EMI_Num { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "EMI amount must be greater than zero.")]
        public decimal EmiAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal PrincipalAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal InterestAmount { get; set; }

        public bool IsPaid { get; set; } = false;

        public DateTime? PaidAt { get; set; }
    }
}
