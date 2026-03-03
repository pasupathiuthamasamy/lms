namespace LoanManagementSystem.Core.DTOs.Loan;

public class UserLoanWithProgressDto
{
    public Guid LoanId { get; set; }
    public string LoanType { get; set; } = string.Empty;
    public decimal LoanAmount { get; set; }
    public int TenureMonths { get; set; }

    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public decimal PercentageCompleted { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? DecisionAt { get; set; }
}
