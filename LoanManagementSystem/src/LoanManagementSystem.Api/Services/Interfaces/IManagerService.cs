using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.LoanType;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Results;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IManagerService
    {
        Task<ErrorOr<DashboardStatsDto>> GetDashboardStatsDtoAsync();
        Task<ErrorOr<List<ManagerUserDto>>> GetUserDetailsAsync();
        Task<ErrorOr<List<ManagerUserDto>>> GetSortedUserListAsync(string Route);
        Task<ErrorOr<List<ManagerUserDto>>> GetFilterUserListAsync(string Route1, string Route2);
        Task<ErrorOr<ManagerUserDto>> GetUserDetailsByIdAsync(Guid id);
        Task<ErrorOr<List<KycDto>>> GetKycDetailsAsync(string param);
        Task<ErrorOr<KycDetailsDto>> GetKycDetailsByUserIdAsync(Guid id);
        Task<ErrorOr<KycStatsDto>> GetKycStatistics();
        Task<ErrorOr<PagedResult<LoanListDetailsDto>>> GetAllLoansAsync(
            LoanListFilterDto filter,
            PaginationDto paginationParams
        );
        Task<ErrorOr<string>> ApproveKycAsync(Guid id, Guid Managerid);
        Task<ErrorOr<string>> RejectKycAsync(Guid id, Guid Managerid, string remarks);

        Task<ErrorOr<LoanManagerViewDto>> GetLoanForManagerAsync(Guid loanId);

        Task<ErrorOr<string>> VerifyDocumentAsync(VerifyDocumentDto dto);
        Task<ErrorOr<string>> ApproveLoanAsync(
            Guid loanId,
            Guid managerId,
            LoanApproveDto loanApproveDto
        );
        Task<List<ActivityDto>> GetRecentActivities(Guid managerId);
        Task<ErrorOr<string>> RejectLoanAsync(Guid loanId, Guid managerId, string remarks);
        Task<ErrorOr<UserLoanDetailsDto>> GetAllTheUserLoanDetailsById(Guid id);
        Task<ErrorOr<ManagerProfileDto>>  GetManagerProfileAsync(Guid id);
         
    }
}
