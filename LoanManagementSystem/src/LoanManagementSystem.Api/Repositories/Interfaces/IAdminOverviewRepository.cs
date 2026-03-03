using ErrorOr;
using LoanManagementSystem.Core.DTOs;
namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IAdminOverviewRepository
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
        Task<ErrorOr<int>> GetPendingLoansLast7Days();
        Task<ErrorOr<int>> GetApprovedLoansLast7Days();
        Task<ErrorOr<int>> GetRejectedLoansLast7Days();
    }
}
