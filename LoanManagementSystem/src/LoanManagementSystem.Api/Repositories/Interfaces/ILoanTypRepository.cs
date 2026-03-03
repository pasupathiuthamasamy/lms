using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface ILoanTypeRepository
    {
        Task<List<LoanType>> GetAllLoanTypesAsync();
        Task<LoanType?> GetByNameAsync(string loanTypeName);

        Task<LoanType?> GetByIdAsync(Guid loanTypeId);
        Task<bool> UpdateInterestAsync(Guid loanTypeId, decimal newInterest);
    }
}
