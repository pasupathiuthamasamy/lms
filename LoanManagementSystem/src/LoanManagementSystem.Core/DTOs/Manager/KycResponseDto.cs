namespace LoanManagementSystem.Core.DTOs.Manager
{
    public class KycResponseDto
    {
        public Guid UserId { get; set; }
        public Guid ManagerId { get; set; }
        public string Remarks { get; set; } = "";
    }
}
