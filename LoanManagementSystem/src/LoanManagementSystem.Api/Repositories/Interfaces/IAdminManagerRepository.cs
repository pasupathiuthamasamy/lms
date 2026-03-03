using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.Meta;

namespace LoanManagementSystem.Api.Repositories.Interfaces;

public interface IAdminManagerRepository
{
    Task<(List<User> Items, PaginationMeta Meta)> GetAllManagersAsync(PaginationDto pagination);
    Task<User?> GetManagerByIdAsync(Guid managerId);
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> ExistsByEmailExcludingAsync(string email, Guid excludeManagerId);
    Task AddManagerAsync(User manager);
    void UpdateManager(User manager);
    Task SaveChangesAsync();
}
