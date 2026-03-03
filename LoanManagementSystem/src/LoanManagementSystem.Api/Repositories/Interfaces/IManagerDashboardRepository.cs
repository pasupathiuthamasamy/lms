using ErrorOr;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Manager;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IManagerDashboardRepository
    {
        Task<ErrorOr<List<ManagerUserDto>>> GetUserList();
        Task<ErrorOr<List<ManagerUserDto>>> GetUserSortList(string route);
        Task<ErrorOr<List<ManagerUserDto>>> GetUserFilterList(string activeRoute, string kycRoute);
        Task<ErrorOr<ManagerUserDto>> GetUserDetailsByID(Guid id);
        Task<ErrorOr<List<KycDto>>> GetAllKycDetails(string param);
    }
}
