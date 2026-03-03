namespace LoanManagementSystem.Core.DTOs.OTP
{
    public class SendOtpRequest
    {
        public Guid UserId { get; set; }
        public string PhoneNumber { get; set; }
    }

}