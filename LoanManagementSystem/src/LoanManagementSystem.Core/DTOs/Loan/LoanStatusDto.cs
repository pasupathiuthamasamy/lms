namespace LoanManagementSystem.Core.DTOs
{
    public class UserLoanStatusDto
    {
        public Guid LoanId { get; set; }
        public string LoanType { get; set; } = string.Empty;
        public decimal LoanAmount { get; set; }
            public int TenureMonths { get; set; } 

        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
