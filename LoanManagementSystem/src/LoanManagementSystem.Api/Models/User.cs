using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagementSystem.Core.CustomValidations;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Models
{
    [Table("tbl_Users")]
    public class User
    {
        [Key]
        public Guid User_Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public UserRole Role { get; set; }

        [MaxLength(500)]
        public string? ProfileImageUrl { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        [MinimumAge(18)]
        public DateTime DateOfBirth { get; set; }

        [MaxLength(10)]
        public string? PanNumber { get; set; }

        [MaxLength(12)]
        public string? AadhaarNumber { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? Place { get; set; }

        [MaxLength(100)]
        public string? District { get; set; }

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(10)]
        public string? Pincode { get; set; }

        [MaxLength(100)]
        public string? PostOffice { get; set; }

        [MaxLength(15)]
        public string? Phone_Number { get; set; }

        public bool IsKycCompleted { get; set; } = false;

        [Column(TypeName = "nvarchar(50)")]
        public KycStatus KycStatus { get; set; } = KycStatus.Pending;

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
        public bool IsPhoneVerified { get; set; } = false;

        public DateTime? PhoneVerifiedAt { get; set; }


        public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
