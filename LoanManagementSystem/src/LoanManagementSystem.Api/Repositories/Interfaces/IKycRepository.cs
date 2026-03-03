using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Kyc;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IKycDetailsRepository
    {
        Task AddAsync(KycDetails kycDetails);
        Task<KycStatusViewDto?> GetKycStatusByUserIdAsync(Guid userId);
        Task<KycDetails?> GetByUserIdAsync(Guid userId);
        Task UpdateAsync(KycDetails kycDetails);
        Task<KycDetails?> GetKycByUserIdAsync(Guid userId);


    }
}
