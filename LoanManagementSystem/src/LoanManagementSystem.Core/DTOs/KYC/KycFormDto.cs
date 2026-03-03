using System.ComponentModel.DataAnnotations;
using LoanManagementSystem.Core.CustomValidations;

public class KycFormDto
{
    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a valid 10-digit phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required")]
    [MinimumAge(18)]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Address is required")]
    public string AddressLine1 { get; set; } = string.Empty;

    [Required(ErrorMessage = "Place is required")]
    public string Place { get; set; } = string.Empty;

    [Required(ErrorMessage = "District is required")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required")]
    public string Country { get; set; } = "India";

    [Required(ErrorMessage = "Post office is required")]
    public string PostOffice { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pincode is required")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits")]
    public string Pincode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Aadhaar number is required")]
    [RegularExpression(@"^\d{12}$", ErrorMessage = "Aadhaar must be 12 digits")]
    public string AadhaarNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "PAN number is required")]
    [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]$", ErrorMessage = "Invalid PAN format")]
    public string PanNumber { get; set; } = string.Empty;
}
