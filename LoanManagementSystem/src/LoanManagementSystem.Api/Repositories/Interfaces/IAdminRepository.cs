using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Results;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersAsync();
        Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersSortedAsync(string route);
        Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersFilteredAsync(
            string activeRoute,
            string kycRoute
        );
        Task<ErrorOr<AdminCustomerDto>> GetDashboardCustomerByIdAsync(Guid id);
        Task<ErrorOr<ManagerUserDto>> GetUserDetailsByID(Guid id);
        Task<ErrorOr<List<KycDto>>> GetAllKycDetails(string param);
        Task<ErrorOr<KycStatsDto>> GetKycStats();
        Task<ErrorOr<UserLoanDetailsDto>> AllCustomerLoans(Guid id);
        Task<PagedResult<Loan>> GetAllLoansAsync(LoanListFilterDto filter, PaginationDto paginationParams);
        Task<Loan?> GetLoanByIdAsync(Guid loanId);
        Task<User?> GetUserByIdAsync(Guid userId);
        Task<LoanType?> GetLoanTypeByIdAsync(Guid loanTypeId);
        Task<bool> UpdateLoanTypeInterestAsync(Guid loanTypeId, decimal newInterest);
        Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId);
        Task<List<Document>> GetDocumentsByUserIdAsync(Guid userId);
    }
}
