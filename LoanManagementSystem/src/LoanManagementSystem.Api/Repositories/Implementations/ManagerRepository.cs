using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.LoanType;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.Enums.Filters;
using LoanManagementSystem.Core.Meta;
using LoanManagementSystem.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories.Implementations;

public class ManagerRepository : IManagerRepository
{
    private readonly AppDbContext _context;

    public ManagerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Loan>> GetAllLoansAsync(
        LoanListFilterDto filter,
        PaginationDto paginationParams
    )
    {
        var query = _context
            .Loans.Include(x => x.User)
            .Include(x => x.LoanType)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.SearchTerm))
            query = query.Where(x =>
                x.User.FullName.Contains(filter.SearchTerm)
                || x.User.Email.Contains(filter.SearchTerm)
            );

        if (filter.LoanStatus.HasValue)
        {
            query = query.Where(x => x.LoanStatus == filter.LoanStatus.Value);
        }

        if (filter.SortBy.HasValue)
        {
            query = filter.SortBy.Value switch
            {
                LoanSortBy.CreatedAt => query.OrderByDescending(x => x.CreatedAt),
                LoanSortBy.LoanAmount => query.OrderByDescending(x => x.LoanAmount),
                _ => query,
            };
        }

        if (!filter.SortDescending)
        {
            query = query.Reverse();
        }

        int totalItems = await query.CountAsync();
        int totalPages = (int)Math.Ceiling((double)totalItems / paginationParams.PageSize);

        query = query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize);

        return new PagedResult<Loan>(
            items: await query.ToListAsync(),
            meta: new PaginationMeta
            {
                TotalItems = totalItems,
                Page = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalPages = totalPages,
            }
        );
    }

    public async Task<Loan?> GetLoanByIdAsync(Guid loanId)
    {
        return await _context.Loans.AsNoTracking().FirstOrDefaultAsync(l => l.LoanId == loanId);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.User_Id == userId);
    }

    public async Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId)
    {
        return await _context.Documents.AsNoTracking().Where(d => d.LoanId == loanId).ToListAsync();
    }

    public async Task<List<Document>> GetDocumentsByUserIdAsync(Guid userId)
    {
        return await _context
            .Documents.AsNoTracking()
            .Where(d =>
                d.UserId == userId
                && (
                    d.DocumentType == DocumentType.AadhaarCard
                    || d.DocumentType == DocumentType.PanCard
                )
            )
            .ToListAsync();
    }

    public async Task<LoanType?> GetLoanTypeByIdAsync(Guid loanTypeId)
    {
        return await _context
            .LoanTypes.AsNoTracking()
            .FirstOrDefaultAsync(x => x.LoanTypeId == loanTypeId);
    }

    public async Task<Document?> GetByIdAsync(Guid documentId)
    {
        return await _context.Documents.FirstOrDefaultAsync(d => d.DocumentId == documentId);
    }

    public async Task UpdateAsync(Document document)
    {
        _context.Documents.Update(document);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Loan loan)
    {
        _context.Loans.Update(loan);
        await _context.SaveChangesAsync();
    }

}
