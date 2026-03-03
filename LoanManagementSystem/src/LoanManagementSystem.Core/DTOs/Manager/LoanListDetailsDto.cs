using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Manager;

public class LoanListDetailsDto
{
    public Guid LoanId { get; set; }
    public decimal Amount { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string LoanType { get; set; } = string.Empty;
    public decimal InterestRate { get; set; }
    public int TenureMonths { get; set; }
    public LoanStatus LoanStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}
