using LoanManagementSystem.Core.DTOs.Loan;
using LoanManagementSystem.Core.DTOs.User;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDto> GetUserProfileAsync(Guid userId);
        Task<UserBasicInfoDto?> GetBasicUserInfoAsync(Guid userId);
        Task<DashboardSummaryDto> GetDashboardSummaryAsync(Guid userId);

        Task<List<UserLoanWithProgressDto>> GetUserLoanStatusesAsync(Guid userId);

        Task<bool> UpdateUserAddressAsync(Guid userId, UpdateAddressDto dto);

        Task UpdateProfileImageAsync(UpdateProfileImageDto dto);
    }
}
