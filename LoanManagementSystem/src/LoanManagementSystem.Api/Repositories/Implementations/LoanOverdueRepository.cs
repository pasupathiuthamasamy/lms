using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories.Implementations;

public class LoanOverdueRepository : ILoanOverdueRepository
{
    readonly AppDbContext _context;

    public LoanOverdueRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task ApplyOverdueChargeAsync(
        Guid repaymentScheduleId,
        decimal penaltyAmount,
        decimal penalInterestAmount,
        int overdueDays,
        decimal totalAmount,
        decimal penaltyInterestRatePercentage,
        decimal penalInterestRateAnnualPercentage
    )
    {
        var existingOverdue = await _context.LoanOverdues.FirstOrDefaultAsync(lo =>
            lo.RepaymentScheduleId == repaymentScheduleId
        );

        if (existingOverdue is not null)
        {
            existingOverdue.PenaltyAmount = penaltyAmount;
            existingOverdue.PenalInterestAmount = penalInterestAmount;
            existingOverdue.OverdueDays = overdueDays;
            existingOverdue.TotalFineAmount = totalAmount;
            existingOverdue.PenaltyInterestRate = penaltyInterestRatePercentage;
            existingOverdue.PenalInterestRateAnnual = penalInterestRateAnnualPercentage;
            existingOverdue.LastCalculatedDate = DateTime.UtcNow;
            existingOverdue.UpdatedOn = DateTime.UtcNow;
        }
        else
        {
            await _context.LoanOverdues.AddAsync(
                new LoanOverdue
                {
                    OverdueId = Guid.NewGuid(),
                    RepaymentScheduleId = repaymentScheduleId,
                    PenaltyAmount = penaltyAmount,
                    PenalInterestAmount = penalInterestAmount,
                    OverdueDays = overdueDays,
                    TotalFineAmount = totalAmount,
                    PenaltyInterestRate = penaltyInterestRatePercentage,
                    PenalInterestRateAnnual = penalInterestRateAnnualPercentage,
                    LastCalculatedDate = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow,
                    Status = LoanOverduePaymentStatus.Pending,
                }
            );
        }
    }

    public async Task<IEnumerable<RepaymentSchedule>> GetOverdueRepayments()
    {
        return await _context
            .RepaymentSchedules.AsNoTracking()
            .Where(rs => rs.DueDate < DateTime.UtcNow && !rs.IsPaid)
            .OrderBy(rs => rs.DueDate)
            .Take(1000)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
