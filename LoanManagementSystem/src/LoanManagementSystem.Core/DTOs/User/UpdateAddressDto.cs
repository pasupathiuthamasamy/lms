using System.ComponentModel.DataAnnotations;
namespace LoanManagementSystem.Core.DTOs.User;
public class UpdateAddressDto
{
    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? Place { get; set; }

    [MaxLength(100)]
    public string? District { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [RegularExpression(@"^\d{6}$")]
    public string? Pincode { get; set; }

    [MaxLength(100)]
    public string? PostOffice { get; set; }
}
