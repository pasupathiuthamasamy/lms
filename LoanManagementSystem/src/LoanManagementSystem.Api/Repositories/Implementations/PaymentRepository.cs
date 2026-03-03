using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs.Payment;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddRepaymentSchedulesAsync(List<RepaymentSchedule> schedules)
        {
            await _context.RepaymentSchedules.AddRangeAsync(schedules);
        }

        public async Task<List<RepaymentSchedule>> GetScheduleByLoanIdAsync(Guid loanId)
        {
            return await _context
                .RepaymentSchedules.Where(x => x.LoanId == loanId)
                .OrderBy(x => x.EMI_Num)
                .ToListAsync();
        }

        public async Task<RepaymentSchedule?> GetScheduleByLoanAndEmiAsync(Guid loanId, int emiNo)
        {
            return await _context.RepaymentSchedules.FirstOrDefaultAsync(x =>
                x.LoanId == loanId && x.EMI_Num == emiNo
            );
        }

        public async Task<RepaymentSchedule?> GetScheduleByIdAsync(Guid scheduleId)
        {
            return await _context.RepaymentSchedules.FirstOrDefaultAsync(x =>
                x.Scheduled_Id == scheduleId
            );
        }

        public void UpdateRepaymentSchedule(RepaymentSchedule schedule)
        {
            _context.RepaymentSchedules.Update(schedule);
        }

        public async Task AddPaymentAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        public async Task<Loan?> GetLoanByIdAsync(Guid loanId)
        {
            return await _context.Loans.FirstOrDefaultAsync(x => x.LoanId == loanId);
        }

        public void UpdateLoan(Loan loan)
        {
            _context.Loans.Update(loan);
        }

        public async Task<LoanOverdue?> GetActiveOverdueByScheduleIdAsync(Guid scheduleId)
        {
            return await _context.LoanOverdues.FirstOrDefaultAsync(x =>
                x.RepaymentScheduleId == scheduleId && x.IsActive
            );
        }

        public void UpdateLoanOverdue(LoanOverdue overdue)
        {
            _context.LoanOverdues.Update(overdue);
        }

        public async Task<List<EmiWithFineResponseDto>> GetEmiScheduleWithFineAsync(Guid loanId)
        {
            return await _context
                .RepaymentSchedules.Where(x => x.LoanId == loanId)
                .OrderBy(x => x.EMI_Num)
                .Select(x => new EmiWithFineResponseDto
                {
                    ScheduledId = x.Scheduled_Id,
                    LoanId = x.LoanId,
                    EmiNumber = x.EMI_Num,
                    DueDate = x.DueDate,
                    EmiAmount = x.EmiAmount,
                    PrincipalAmount = x.PrincipalAmount,
                    InterestAmount = x.InterestAmount,
                    IsPaid = x.IsPaid,
                    PaidDate = x.PaidAt,

                    HasOverdue = _context.LoanOverdues.Any(o =>
                        o.RepaymentScheduleId == x.Scheduled_Id && o.IsActive
                    ),

                    PenaltyAmount = _context
                        .LoanOverdues.Where(o =>
                            o.RepaymentScheduleId == x.Scheduled_Id && o.IsActive
                        )
                        .Select(o => (decimal?)o.PenaltyAmount)
                        .FirstOrDefault(),

                    PenaltyInterestRate = _context
                        .LoanOverdues.Where(o =>
                            o.RepaymentScheduleId == x.Scheduled_Id && o.IsActive
                        )
                        .Select(o => (decimal?)o.PenaltyInterestRate)
                        .FirstOrDefault(),

                    PenalInterestAmount = _context
                        .LoanOverdues.Where(o =>
                            o.RepaymentScheduleId == x.Scheduled_Id && o.IsActive
                        )
                        .Select(o => (decimal?)o.PenalInterestAmount)
                        .FirstOrDefault(),

                    PenalInterestRateAnnual = _context
                        .LoanOverdues.Where(o =>
                            o.RepaymentScheduleId == x.Scheduled_Id && o.IsActive
                        )
                        .Select(o => (decimal?)o.PenalInterestRateAnnual)
                        .FirstOrDefault(),

                    OverdueDays = _context
                        .LoanOverdues.Where(o =>
                            o.RepaymentScheduleId == x.Scheduled_Id && o.IsActive
                        )
                        .Select(o => (int?)o.OverdueDays)
                        .FirstOrDefault(),

                    TotalFineAmount = _context
                        .LoanOverdues.Where(o =>
                            o.RepaymentScheduleId == x.Scheduled_Id && o.IsActive
                        )
                        .Select(o => (decimal?)o.TotalFineAmount)
                        .FirstOrDefault(),
                })
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public Task<RepaymentSchedule?> GetRepaymentScheduleByIdAsync(Guid scheduleId)
        {
            return _context.RepaymentSchedules.FirstOrDefaultAsync(x =>
                x.Scheduled_Id == scheduleId
            );
        }
    }
}
