using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Kyc;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IKycService
    {
        Task SubmitKycAsync(SubmitKycRequest request);
        Task<KycStatusViewDto?> GetKycStatusAsync(Guid userId);
        Task<KycStatusDto?> GetUserKycStatusAsync(Guid userId);
    }
}
