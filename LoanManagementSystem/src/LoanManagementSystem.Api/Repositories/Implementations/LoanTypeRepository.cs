using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories
{
    public class LoanTypeRepository : ILoanTypeRepository
    {
        private readonly AppDbContext _context;

        public LoanTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<LoanType>> GetAllLoanTypesAsync()
        {
            return await _context.LoanTypes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<LoanType?> GetByNameAsync(string loanTypeName)
        {
            return await _context.LoanTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.LoanName.ToLower() ==
                    loanTypeName.ToLower());
        }

        public async Task<LoanType?> GetByIdAsync(Guid loanTypeId)
        {
            return await _context.LoanTypes
                .FirstOrDefaultAsync(x => x.LoanTypeId == loanTypeId);
        }

        public async Task<bool> UpdateInterestAsync(Guid loanTypeId, decimal newInterest)
        {
            var loanType = await _context.LoanTypes
                .FirstOrDefaultAsync(x => x.LoanTypeId == loanTypeId);

            if (loanType is null)
            {
                return false;
            }

            loanType.Interest = newInterest;
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
