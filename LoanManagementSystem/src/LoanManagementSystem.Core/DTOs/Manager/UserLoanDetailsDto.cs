using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Manager
{
    public class UserLoanDetailsDto
    {
        public int CountOfActiveLoans{get;set;}
        public int CountOfApprovedLoan{get;set;}
        public int CountOfRejectedLoan{get;set;}
        public int CountOfClosedLoan{get;set;}
        public List<LoanDetailsDto> ListOfLoans{get;set;}

    }
    public class LoanDetailsDto
    {
        public Guid LoanId{get;set;}
        public string LoanType{get;set;}
        public LoanStatus LoanStatus{get;set;}
    }
}