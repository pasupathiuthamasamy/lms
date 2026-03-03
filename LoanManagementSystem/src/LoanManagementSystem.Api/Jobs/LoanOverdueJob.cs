using LoanManagementSystem.Api.Services.Interfaces;

namespace LoanManagementSystem.Api.Jobs;

public class LoanOverdueJob
{
    private readonly ILoanOverdueService _loanOverdueService;

    public LoanOverdueJob(ILoanOverdueService loanOverdueService)
    {
        _loanOverdueService = loanOverdueService;
    }

    public async Task ApplyOverDue()
    {
        await _loanOverdueService.ApplyOverdueChargesAsync();
    }
}
