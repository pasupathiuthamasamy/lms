using LoanManagementSystem.Core.DTOs.Admin.LoanFlow;
using LoanManagementSystem.Core.Dtos.Admin.LoanTypes;
using LoanManagementSystem.Core.Dtos.Admin.Payments;
using LoanManagementSystem.Core.Dtos.Admin.Kyc;
using LoanManagementSystem.Core.Dtos.Admin.Amounts;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IAdminReportsService
    {
        Task<LoanFlowReportDto> GetLoanFlowAsync(int months = 6); // LoanFlows
        Task<ReportLoanTypesDto> GetLoanTypesAsync(int months = 6); //LoanTypes
        Task<ReportPaymentsDto> GetPaymentsAsync(int months = 6); //Payments
        Task<ReportKycDto> GetKycReportAsync(); //Kyc
        Task<List<ReportAmountsDto>> GetAmountsAsync(int months = 6); //Amounts
    }
}
