using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs
{
    public class LoanDetailsDto
    {
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public decimal Principal_Amount { get; set; }
        public decimal InterestAmount { get; set; }

        public decimal RemainingAmount { get; set; }
        public int TenureMonths { get; set; }
        public int CreditScoreAtApproval { get; set; }
        public LoanStatus LoanStatus { get; set; }
       
        public string? ManagerRemarks { get; set; }
    }
}