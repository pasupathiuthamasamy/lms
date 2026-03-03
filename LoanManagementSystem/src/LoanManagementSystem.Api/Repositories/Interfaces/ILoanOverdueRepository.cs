using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Repositories.Interfaces;

public interface ILoanOverdueRepository
{
    Task<IEnumerable<RepaymentSchedule>> GetOverdueRepayments();
    Task ApplyOverdueChargeAsync(
        Guid repaymentScheduleId,
        decimal penaltyAmount,
        decimal penalInterestAmount,
        int overdueDays,
        decimal totalAmount,
        decimal penaltyInterestRatePercentage,
        decimal penalInterestRateAnnualPercentage
    );
    Task SaveChangesAsync();
}
