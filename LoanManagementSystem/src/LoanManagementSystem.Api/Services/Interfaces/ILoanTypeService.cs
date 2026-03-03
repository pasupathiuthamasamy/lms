using LoanManagementSystem.Core.DTOs.LoanType;
using LoanManagementSystem.Core.DTOs.Admin;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface ILoanTypeService
    {
        Task<List<LoanTypeResponseDto>> GetAllLoanTypesAsync();
        Task<LoanTypeResponseDto?> GetLoanTypeByIdAsync(Guid loanTypeId);
        Task<bool> UpdateInterestAsync(Guid loanTypeId, UpdateLoanInterestDto request);
    }
}
