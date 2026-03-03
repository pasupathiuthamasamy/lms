using ErrorOr;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Manager;
namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<ErrorOr<int>> GetTotalLoans();
        Task<ErrorOr<int>> GetApprovedLoans();
        Task<ErrorOr<int>> GetRejectedLoans();
        Task<ErrorOr<int>> GetPendingLoans();
        Task<ErrorOr<int>> GetActiveUsers();
        Task<ErrorOr<decimal>> GetTotalLoanAmount();
        Task<ErrorOr<int>> GetTotalCustomers();
        Task<ErrorOr<int>> GetOverdueEmisToday();
        Task<ErrorOr<List<DailyDisbursementDto>>> GetLast7DaysDisbursement();
        Task<ErrorOr<decimal>> GetTotalDisbursedAmountIn30Days();
        Task<ErrorOr<int>> GetLoansApprovedRecentWeek();
        Task<ErrorOr<int>> GetPendingKyc();
        Task<ErrorOr<List<ManagerUserDto>>> GetUserList();
        Task<ErrorOr<List<ManagerUserDto>>> GetUserSortList(string route);
        Task<ErrorOr<List<ManagerUserDto>>> GetUserFilterList(string activeRoute, string kycRoute);
        Task<ErrorOr<ManagerUserDto>> GetUserDetailsByID(Guid id);
        Task<ErrorOr<List<KycDto>>> GetAllKycDetails(string param);
    }
}
