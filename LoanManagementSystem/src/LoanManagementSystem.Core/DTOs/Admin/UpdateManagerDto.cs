using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.Core.DTOs.Admin;

public class UpdateManagerDto
{
    [MaxLength(150)]
    public string? FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [MaxLength(150)]
    public string? Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string? PhoneNumber { get; set; }
}
