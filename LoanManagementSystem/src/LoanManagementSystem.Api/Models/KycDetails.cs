using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_KycDetails")]
    public class KycDetails
    {
        [Key]
        public Guid KycId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public KycStatus KycStatus { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }
        public Guid? VerifiedByManagerId { get; set; }

        public DateTime? VerifiedAt { get; set; }


        public DateTime SubmittedAt { get; set; }   

    }
}
