using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Applications;
using LoanManagementSystem.Core.DTOs.Payment;


namespace LoanManagementSystem.Api.Repositories.Interfaces;

public interface ICustomerApplicationsRepository
{
    Task<List<Loan>> GetLoansByUserAsync(Guid userId);
    Task<Loan?> GetLoanByIdAsync(Guid loanId);
    Task SaveAsync();
    Task<LoanAgreementInfoDto?> GetLoanAgreementInfoAsync(Guid loanId);
    Task<List<PaymentResponseDto>> GetEmiScheduleByLoanIdAsync(Guid loanId);

}
