using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.Core.DTOs.Admin;

public class CreateManagerDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(
        100,
        MinimumLength = 6,
        ErrorMessage = "Password must be at least 6 characters long."
    )]
    public string Password { get; set; } = string.Empty;

    [MaxLength(15)]
    public string? PhoneNumber { get; set; }
}
