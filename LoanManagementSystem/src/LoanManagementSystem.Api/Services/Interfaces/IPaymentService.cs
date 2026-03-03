using ErrorOr;
using LoanManagementSystem.Core.DTOs.Payment;
using ErrorOr;
namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<ErrorOr<string>> GenerateEmiAsync(Guid loanId, DateTime? emiStartDate);

        Task<List<PaymentResponseDto>> GetEmiScheduleAsync(Guid loanId);

        Task<List<EmiWithFineResponseDto>> GetEmiScheduleWithFineAsync(Guid loanId);


        // Task PayEmiAsync(Guid loanId, int emiNo);

        Task<ErrorOr<string>> PayEmiAsync(PayEmiRequestDto dto);
    }
}
