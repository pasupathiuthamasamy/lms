using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.Meta;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories.Implementations;

public class AdminManagerRepository : IAdminManagerRepository
{
    private readonly AppDbContext _context;

    public AdminManagerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<User> Items, PaginationMeta Meta)> GetAllManagersAsync(
        PaginationDto pagination
    )
    {
        var query = _context
            .Users.Where(u => u.Role == UserRole.Manager)
            .OrderByDescending(u => u.CreatedAt);

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pagination.PageSize);

        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var meta = new PaginationMeta
        {
            Page = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
        };

        return (items, meta);
    }

    public async Task<User?> GetManagerByIdAsync(Guid managerId)
    {
        return await _context.Users.FirstOrDefaultAsync(u =>
            u.User_Id == managerId && u.Role == UserRole.Manager
        );
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<bool> ExistsByEmailExcludingAsync(string email, Guid excludeManagerId)
    {
        return await _context.Users.AnyAsync(u =>
            u.Email == email && u.User_Id != excludeManagerId
        );
    }

    public async Task AddManagerAsync(User manager)
    {
        await _context.Users.AddAsync(manager);
    }

    public void UpdateManager(User manager)
    {
        _context.Users.Update(manager);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
