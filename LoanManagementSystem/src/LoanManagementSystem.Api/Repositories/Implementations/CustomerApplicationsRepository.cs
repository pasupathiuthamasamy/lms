using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Core.DTOs.Applications;
using LoanManagementSystem.Core.DTOs.Payment;

namespace LoanManagementSystem.Api.Repositories.Implementations;

public class CustomerApplicationsRepository : ICustomerApplicationsRepository
{
    private readonly AppDbContext _context; 

    public CustomerApplicationsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Loan>> GetLoansByUserAsync(Guid userId)
    {
        return await _context.Loans
        .AsNoTracking()
        .Where(l => l.UserId == userId)
        .Include(l => l.LoanType)
        .ToListAsync();
    }

    public async Task<Loan?> GetLoanByIdAsync(Guid loanId)
    {
        return await _context.Loans.FirstOrDefaultAsync(x => x.LoanId == loanId);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    

    public async Task<LoanAgreementInfoDto?> GetLoanAgreementInfoAsync(Guid loanId)
    {
        return await _context.Loans
            .AsNoTracking()
            .Where(x => x.LoanId == loanId)
            .Select(x => new LoanAgreementInfoDto
            {
                LoanId = x.LoanId,
                LoanAmount = x.LoanAmount,
                InterestRate = x.InterestRate,
                TenureMonths = x.TenureMonths,
                CreatedAt = x.CreatedAt,
                CustomerName = x.User.FullName 
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<PaymentResponseDto>> GetEmiScheduleByLoanIdAsync(Guid loanId)
    {
        return await _context.RepaymentSchedules
            .AsNoTracking()
            .Where(x => x.LoanId == loanId)
            .OrderBy(x => x.EMI_Num) // or x.DueDate if you prefer
            .Select(x => new PaymentResponseDto
            {
                ScheduledId = x.Scheduled_Id,
                LoanId = x.LoanId,
                EmiNumber = x.EMI_Num,
                DueDate = x.DueDate,
                EmiAmount = x.EmiAmount,
                PrincipalAmount = x.PrincipalAmount,
                InterestAmount = x.InterestAmount,
                IsPaid = x.IsPaid,
                PaidDate = x.PaidAt
            })
            .ToListAsync();
    }



}
