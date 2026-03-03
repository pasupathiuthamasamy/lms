using ErrorOr;
using LoanManagementSystem.Core.DTOs.Loan;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface ILoanService
    {
        Task<ErrorOr<string>> SubmitLoanAsync(SubmitLoanApplicationRequest request);
    }
}
