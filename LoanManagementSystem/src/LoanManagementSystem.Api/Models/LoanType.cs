using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_LoanType")]
    public class LoanType
    {
        [Key]
        public Guid LoanTypeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string LoanName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(0.1, 100, ErrorMessage = "Interest rate must be between 0.1 and 100.")]
        public decimal Interest { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Eligibility { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string DocumentsRequired { get; set; } = string.Empty;
    }
}
