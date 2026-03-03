using LoanManagementSystem.Core.Enums;
namespace LoanManagementSystem.Core.DTOs.Manager;
public class LoanDto
{
    public Guid LoanId { get; set; }
    public Guid UserId { get; set; }
    public Guid LoanTypeId { get; set; }

    public decimal LoanAmount { get; set; }
    public decimal InterestRate { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal RemainingAmount { get; set; }

    public int TenureMonths { get; set; }
    public int CreditScoreAtApproval { get; set; }
    public LoanStatus LoanStatus { get; set; }

    public DateTime CreatedAt { get; set; }
}
