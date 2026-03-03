using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_NomineeDetails")]
    public class NomineeDetails
    {
        [Key]
        public Guid NomineeId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string NomineeName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Relation { get; set; } = string.Empty;
        [Required]
        [Range(300, 900, ErrorMessage = "Nominee CIBIL score must be between 300 and 900.")]
        public int NomineeCibilScore { get; set; }
    }
}
