using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Payment;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task AddRepaymentSchedulesAsync(List<RepaymentSchedule> schedules);

        Task<List<RepaymentSchedule>> GetScheduleByLoanIdAsync(Guid loanId);

        Task<RepaymentSchedule?> GetScheduleByLoanAndEmiAsync(Guid loanId, int emiNo);

        Task<RepaymentSchedule?> GetScheduleByIdAsync(Guid scheduleId);

        Task AddPaymentAsync(Payment payment);

        Task<Loan?> GetLoanByIdAsync(Guid loanId);

        void UpdateRepaymentSchedule(RepaymentSchedule schedule);

        void UpdateLoan(Loan loan);

        Task<LoanOverdue?> GetActiveOverdueByScheduleIdAsync(Guid scheduleId);

        void UpdateLoanOverdue(LoanOverdue overdue);

        Task<List<EmiWithFineResponseDto>> GetEmiScheduleWithFineAsync(Guid loanId);

        Task<RepaymentSchedule?> GetRepaymentScheduleByIdAsync(Guid scheduleId);

        Task SaveChangesAsync();
    }
}
