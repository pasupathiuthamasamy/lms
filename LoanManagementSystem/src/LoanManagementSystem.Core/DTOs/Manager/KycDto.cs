using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Manager
{
    public class KycDto
    {
        public Guid User_Id { get; set; }
        public string FullName{get;set;} = string.Empty;
        public string Email{get;set;} = string.Empty;
        public DateTime SubmittedOn{get;set;}
        public string? DifferenceTime { get; set; }

         public KycStatus KycStatus { get; set; } = KycStatus.Pending;
    }
}