namespace LoanManagementSystem.Core.DTOs.OTP;

public class OtpResponseDto
{
    public string Message { get; set; } = string.Empty;

  // valid will be in seconds instead of minutes
    public int ValidForSeconds { get; set; }
}
