using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;
namespace LoanManagementSystem.Api.Repositories.Implementations
{
    public class AdminOverviewRepository : IAdminOverviewRepository
    {
        private readonly AppDbContext _context;
        public AdminOverviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ErrorOr<int>> GetTotalLoans() => await _context.Loans.CountAsync();

        public async Task<ErrorOr<int>> GetApprovedLoans() =>
            await _context.Loans.CountAsync(x => x.LoanStatus == LoanStatus.Approved);

        public async Task<ErrorOr<int>> GetRejectedLoans() =>
            await _context.Loans.CountAsync(x => x.LoanStatus == LoanStatus.Rejected);

        public async Task<ErrorOr<int>> GetActiveUsers() =>
            await _context.Loans.CountAsync(x => x.LoanStatus == LoanStatus.Active);

        public async Task<ErrorOr<int>> GetPendingLoans() =>
            await _context.Loans.CountAsync(x => x.LoanStatus == LoanStatus.UnderReview ||  x.LoanStatus == LoanStatus.Applied);

        public async Task<ErrorOr<decimal>> GetTotalLoanAmount() =>
            await _context.Loans.SumAsync(x => x.Principal_Amount);

        public async Task<ErrorOr<int>> GetTotalCustomers() =>
            await _context.Users.Where(x => x.Role == UserRole.Customer).CountAsync();

        public async Task<ErrorOr<int>> GetOverdueEmisToday() =>
            await _context.RepaymentSchedules.CountAsync(x =>
                x.DueDate == DateTime.Today && x.IsPaid == false
            );
        public async Task<ErrorOr<decimal>> GetTotalDisbursedAmountIn30Days()
        {
            var startDate = DateTime.Today.AddDays(-30);
            return await _context
                .Loans.Where(x =>
                    x.ApprovedAt != null
                    && x.ApprovedAt >= startDate
                    && (x.LoanStatus == LoanStatus.Approved || x.LoanStatus == LoanStatus.Active)
                )
                .SumAsync(x => x.Principal_Amount);
        }
        public async Task<ErrorOr<int>> GetLoansApprovedRecentWeek()
        {
            var startDate = DateTime.Today.AddDays(-6);
            return await _context
                .Loans.Where(x =>
                    x.ApprovedAt != null
                    && x.ApprovedAt >= startDate
                    && (x.LoanStatus == LoanStatus.Approved || x.LoanStatus == LoanStatus.Active)
                )
                .CountAsync();
        }
        public async Task<ErrorOr<int>> GetPendingKyc()
        {
            return await _context.KycDetails.Where(x => x.KycStatus == KycStatus.Pending).CountAsync();
        }
        public async Task<ErrorOr<int>> GetPendingLoansLast7Days()
        {
            var startDate = DateTime.Today.AddDays(-6);
            return await _context.Loans.CountAsync(x =>
                x.CreatedAt >= startDate
                && (x.LoanStatus == LoanStatus.UnderReview || x.LoanStatus == LoanStatus.Applied)
            );
        }
        public async Task<ErrorOr<int>> GetApprovedLoansLast7Days()
        {
            var startDate = DateTime.Today.AddDays(-6);
            return await _context.Loans.CountAsync(x =>
                x.CreatedAt >= startDate
                && (x.LoanStatus == LoanStatus.Approved || x.LoanStatus == LoanStatus.Active)
            );
        }
        public async Task<ErrorOr<int>> GetRejectedLoansLast7Days()
        {
            var startDate = DateTime.Today.AddDays(-6);
            return await _context.Loans.CountAsync(x =>
                x.CreatedAt >= startDate
                && x.LoanStatus == LoanStatus.Rejected
            );
        }
        public async Task<ErrorOr<List<DailyDisbursementDto>>> GetLast7DaysDisbursement()
        {
            var startDate = DateTime.Today.AddDays(-6);
            return await _context
                .Loans.Where(x =>
                    x.ApprovedAt != null
                    && x.ApprovedAt >= startDate
                    && (x.LoanStatus == LoanStatus.Approved || x.LoanStatus == LoanStatus.Active)
                )
                .GroupBy(x => x.ApprovedAt.Value.Date)
                .Select(g => new DailyDisbursementDto
                {
                    Date = g.Key,
                    Amount = g.Sum(x => x.Principal_Amount),
                })
                .OrderBy(x => x.Date)
                .ToListAsync();
        }
    }
}
