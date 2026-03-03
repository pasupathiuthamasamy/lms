using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.LoanType;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Results;

namespace LoanManagementSystem.Api.Repositories.Interfaces;

public interface IManagerRepository
{
    Task<PagedResult<Loan>> GetAllLoansAsync(
        LoanListFilterDto filter,
        PaginationDto paginationParams
    );

    Task<Loan?> GetLoanByIdAsync(Guid loanId);
    Task<User?> GetUserByIdAsync(Guid userId);
    Task<LoanType?> GetLoanTypeByIdAsync(Guid loanTypeId);
    Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId);
    Task<List<Document>> GetDocumentsByUserIdAsync(Guid userId);

    Task<Document?> GetByIdAsync(Guid documentId);
    Task UpdateAsync(Document document);
    Task UpdateAsync(Loan loan);
  
 
}
