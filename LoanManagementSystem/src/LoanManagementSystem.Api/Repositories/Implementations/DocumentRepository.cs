using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly AppDbContext _context;

        public DocumentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Document document)
        {
            await _context.Documents.AddAsync(document);
            await _context.SaveChangesAsync();
        }

      
    public async Task<List<Document>> GetKycDocumentsByUserIdAsync(Guid userId)
    {
        return await _context.Documents
            .Where(d => d.UserId == userId && d.LoanId == null)
            .AsNoTracking()
            .ToListAsync();
    }

    
    public async Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId)
    {
        return await _context.Documents
            .Where(d => d.LoanId == loanId)
            .AsNoTracking()
            .ToListAsync();
    }

    }
}
