using ErrorOr;
namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IPhoneVerificationService
    {
        Task<ErrorOr<string>> SendOtpAsync(Guid userId, string phoneNumber);
        Task<ErrorOr<string>> VerifyOtpAsync(Guid userId, string phoneNumber, string code);
    }



}