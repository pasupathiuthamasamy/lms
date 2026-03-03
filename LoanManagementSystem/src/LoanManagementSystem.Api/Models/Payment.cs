using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagementSystem.Core.Enums;
namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_Payments")]
    public class Payment
    {
        [Key]
        public Guid PaymentId { get; set; }

        [Required]
        public Guid LoanId { get; set; }

        [Required]
        public Guid Scheduled_Id { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Payment amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public PaymentStatus PaymentStatus { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Delay days cannot be negative.")]
        public int DelayDays { get; set; }
    }
}
