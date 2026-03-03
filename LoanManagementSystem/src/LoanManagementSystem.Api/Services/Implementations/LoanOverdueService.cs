using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;

namespace LoanManagementSystem.Api.Services.Implementations;

public class LoanOverdueService : ILoanOverdueService
{
    private readonly ILoanOverdueRepository _loanOverdueRepository;

    public LoanOverdueService(ILoanOverdueRepository loanOverdueRepository)
    {
        _loanOverdueRepository = loanOverdueRepository;
    }

    public async Task ApplyOverdueChargesAsync()
    {
        var repaymentSchedules = await _loanOverdueRepository.GetOverdueRepayments();
        var hasChanges = false;

        foreach (var schedule in repaymentSchedules)
        {
            if (schedule.IsPaid)
                continue;

            var overdueDays = (DateTime.UtcNow - schedule.DueDate).Days;
            var penaltyInterestRatePercentage = 20;
            var penaltyInterestRate = penaltyInterestRatePercentage / 100m;
            var penaltyAmount = penaltyInterestRate * schedule.EmiAmount;

            var penalInterestRateAnnualPercentage = 36;
            var penalInterestRate = penalInterestRateAnnualPercentage / 100m;
            var penalInterestRateAnnual = penalInterestRate / 365m;
            var penalInterestAmount = penalInterestRateAnnual * schedule.EmiAmount * overdueDays;

            var totalCharge = penaltyAmount + penalInterestAmount;

            await _loanOverdueRepository.ApplyOverdueChargeAsync(
                schedule.Scheduled_Id,
                penaltyAmount,
                penalInterestAmount,
                overdueDays,
                totalCharge,
                penaltyInterestRatePercentage,
                penalInterestRateAnnualPercentage
            );

            hasChanges = true;
        }

        if (hasChanges)
        {
            await _loanOverdueRepository.SaveChangesAsync();
        }
    }
}
