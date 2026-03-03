using LoanManagementSystem.Core.DTOs.Admin;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IAdminAnalyticsRepository
    {
        Task<AdminManagerPerformanceDto> GetManagerPerformanceAsync(int days);
    }
}
