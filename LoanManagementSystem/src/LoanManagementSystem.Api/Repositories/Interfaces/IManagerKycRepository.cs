using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;


namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IManagerKycRepository
    {
        Task<ErrorOr<KycDetailsDto>> GetAllKycDetailsByUserID(Guid UserID);
        Task<ErrorOr<KycStatsDto>> GetKycStats();
        Task<ErrorOr<string>> ApproveKyc(Guid id,Guid ManagerId);
        Task<ErrorOr<string>> RejectKycAsync(Guid id,Guid ManagerId,string remarks);
       Task<ErrorOr<UserLoanDetailsDto>> AllCustomerLoans(Guid id);
        Task<ManagerProfileDto> GetManagerProfile(Guid managerId);
        Task<List<ActivityDto>> GetRecentActivitiesAsync(Guid managerId);
       
    }
}