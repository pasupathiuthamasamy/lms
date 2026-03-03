using ErrorOr;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Results;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ErrorOr<PagedResult<AdminManagerDto>>> GetManagersAsync(PaginationDto pagination);
        Task<ErrorOr<AdminManagerDetailDto>> GetManagerDetailAsync(Guid managerId);
        Task<ErrorOr<AdminManagerDto>> CreateManagerAsync(CreateManagerDto dto);
        Task<ErrorOr<AdminManagerDto>> UpdateManagerAsync(Guid managerId, UpdateManagerDto dto);
        Task<ErrorOr<AdminManagerDto>> SoftDeleteManagerAsync(Guid managerId);
        Task<AdminManagerPerformanceDto> GetManagerPerformanceAsync(int days);
        Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersAsync();
        Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersSortedAsync(string route);
        Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersFilteredAsync(
            string activeRoute,
            string kycRoute
        );
        Task<ErrorOr<AdminCustomerDto>> GetDashboardCustomerByIdAsync(Guid id);
        Task<ErrorOr<DashboardStatsDto>> GetDashboardOverviewAsync();
        Task<ErrorOr<List<KycDto>>> GetKycDetailsAsync(string param);
        Task<ErrorOr<KycStatsDto>> GetKycStatisticsAsync();
        Task<ErrorOr<PagedResult<LoanListDetailsDto>>> GetLoansAsync(
            LoanListFilterDto filter,
            PaginationDto paginationParams
        );
        Task<ErrorOr<LoanManagerViewDto>> GetLoanByIdAsync(Guid loanId);
        Task<ErrorOr<ManagerUserDto>> GetCustomerProfileAsync(Guid id);
        Task<ErrorOr<UserLoanDetailsDto>> GetCustomerLoanSummaryAsync(Guid id);
        Task<bool> UpdateLoanTypeInterestAsync(Guid loanTypeId, UpdateLoanInterestDto request);
    }
}
