using ErrorOr;
using LoanManagementSystem.Core.DTOs.Customer;

namespace LoanManagementSystem.Api.Services.Interfaces;

public interface ICustomerApplicationsService
{
    Task<ErrorOr<CustomerApplicationsSummaryDto>> GetApplicationsSummaryAsync(Guid userId);
    Task<ErrorOr<List<CustomerApplicationCardDto>>> GetApplicationsAsync(Guid userId, string? status, string? search, string sort);
    Task<ErrorOr<string>> SignAgreementAsync(Guid loanId);
    Task<byte[]?> DownloadAgreementPdfAsync(Guid loanId);


}
