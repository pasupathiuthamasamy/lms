namespace LoanManagementSystem.Core.DTOs.Admin;

public class AdminManagerDetailDto
{
    public Guid ManagerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? Place { get; set; }
    public string? District { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
