namespace LoanManagementSystem.Core.DTOs.Applications
{
    public class LoanAgreementInfoDto
    {
        public Guid LoanId { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int TenureMonths { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CustomerName { get; set; }
    }
}
