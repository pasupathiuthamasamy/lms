using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface ILoanRepository
    {
        Task AddLoanAsync(Loan loan);
        Task<Loan?> GetLoanByIdAsync(Guid loanId);
        Task<bool> HasActiveNpaAsync(Guid userId);
        Task<bool> UpdateLoanStatusAsync(Guid loanId, LoanStatus status);
        Task<List<RepaymentSchedule>> GetLoanEmisByLoanIdAsync(Guid loanId);
    }
}
