using System.ComponentModel.DataAnnotations;
using LoanManagementSystem.Core.DTOs.Document;

namespace LoanManagementSystem.Api.Models
{
    public class SubmitKycRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? Place { get; set; }

        [MaxLength(100)]
        public string? District { get; set; }

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(100)]
        public string? PostOffice { get; set; }

        [MaxLength(10)]
        public string? Pincode { get; set; }

        [MaxLength(15)]
        public string? Phone_Number { get; set; }

        [MaxLength(10)]
        public string? PanNumber { get; set; }

        [MaxLength(12)]
        public string? AadhaarNumber { get; set; }

         public List<UploadDocumentDto> Documents { get; set; } = new();
    }
}

