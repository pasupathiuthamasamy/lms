using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly AppDbContext _context;

        public LoanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddLoanAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
        }

        public async Task<Loan?> GetLoanByIdAsync(Guid loanId)
        {
            return await _context
                .Loans.Include(l => l.LoanType)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);
        }

        public Task<List<RepaymentSchedule>> GetLoanEmisByLoanIdAsync(Guid loanId)
        {
            return _context.RepaymentSchedules.Where(r => r.LoanId == loanId).ToListAsync();
        }

        public async Task<bool> HasActiveNpaAsync(Guid userId)
        {
            return await _context.Loans.AnyAsync(l => l.UserId == userId && l.NPA);
        }

        public async Task<bool> UpdateLoanStatusAsync(Guid loanId, LoanStatus status)
        {
            var loan = await _context.Loans.FindAsync(loanId);
            if (loan == null)
                return false;

            loan.LoanStatus = status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
