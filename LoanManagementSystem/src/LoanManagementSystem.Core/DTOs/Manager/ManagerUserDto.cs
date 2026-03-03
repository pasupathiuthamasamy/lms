
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Manager
{
    public class ManagerUserDto
    {
        public Guid CustomerId{get;set;}
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
         public string? ProfileImageUrl { get; set; }
        public string? PanNumber { get; set; }
        public string? AadhaarNumber { get; set; }
        public string? Address { get; set; }
        public string? Place { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? Pincode { get; set; }
        public string? PostOffice { get; set; }
        public string? Phone_Number { get; set; }

        public KycStatus KycStatus { get; set; } = KycStatus.Pending;
        public bool IsActive { get; set; } = true;
        
    }
}