namespace LoanManagementSystem.Core.DTOs.OTP
{
    public class VerifyOtpRequest
    {
        public Guid UserId { get; set; }
        public string PhoneNumber { get; set; }
        public string Code { get; set; }
    }

}