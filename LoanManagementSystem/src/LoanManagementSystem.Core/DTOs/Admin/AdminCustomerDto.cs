using LoanManagementSystem.Core.Enums;
namespace LoanManagementSystem.Core.DTOs.Admin
{
    public class AdminCustomerDto
    {
        public Guid CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone_Number { get; set; }
        public KycStatus KycStatus { get; set; } = KycStatus.Pending;
        public bool IsActive { get; set; } = true;
        public bool HasBorrowedLoan { get; set; }
    }
}
