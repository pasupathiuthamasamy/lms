using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Repositories
{
    public interface IAdminReportsRepository
    {
        Task<List<Loan>> GetAllLoansAsync(); //LoanFlows + Amounts
        Task<List<LoanType>> GetAllLoanTypesAsync(); //LoanTypes
        Task<List<Payment>> GetAllPaymentsAsync(); //Payments

        //Kyc
        Task<List<User>> GetAllCustomersAsync();
        Task<List<KycDetails>> GetAllKycDetailsAsync(); 

    }
}
