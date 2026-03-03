using System;
using System.ComponentModel.DataAnnotations;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.User
{
    public class UserProfileDto
    {  
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [MaxLength(150, ErrorMessage = "Full name cannot exceed 150 characters")]
        public string FullName { get; set; } = string.Empty;
 
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        public DateTime DateOfBirth { get; set; }
        
        [MaxLength(500)]
        public string? ProfileImageUrl { get; set; }
 
        [Phone(ErrorMessage = "Invalid phone number")]
        [MaxLength(15)]
        public string? PhoneNumber { get; set; }
        [MaxLength(300)]
        public string? Address { get; set; }
 
        [MaxLength(100)]
        public string? Place { get; set; }
 
        [MaxLength(100)]
        public string? District { get; set; }
 
        [MaxLength(100)]
        public string? State { get; set; }
 
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits")]
        public string? Pincode { get; set; }
 
        [MaxLength(100)]
        public string? PostOffice { get; set; }
 
        [Required]
        public KycStatus KycStatus { get; set; }
 
        [Range(300, 900, ErrorMessage = "Credit score must be between 300 and 900")]
        public int CreditScore { get; set; }
 
        public DateTime? LastUpdatedAt { get; set; }

        public List<UserDocumentDto>? Documents { get; set; }
    }
}
