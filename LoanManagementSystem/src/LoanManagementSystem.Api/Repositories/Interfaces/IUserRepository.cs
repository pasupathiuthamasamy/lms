using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.User;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IUserRepository
    {
       
        Task<UserProfileDto> GetUserProfileAsync(Guid userId);
        Task<User?> GetByIdAsync(Guid userId);
        Task UpdateAsync(User user);
        Task<UserBasicInfoDto?> GetBasicUserInfoAsync(Guid userId);

        Task<List<(Loan loan, LoanType loanType)>> GetUserLoanStatusesAsync(Guid userId);
        Task<DashboardSummaryDto> GetDashboardSummaryAsync(Guid userId);

        Task UpdateProfileImageUrlAsync(Guid userId, string imageUrl);
        Task<bool> UpdateUserAddressAsync(Guid userId, UpdateAddressDto dto);

        Task<int> GetActiveLoanCountAsync(Guid userId);

        Task<bool> HasActiveLoanByTypeAsync(Guid userId, Guid loanTypeId);

       
    }
}
