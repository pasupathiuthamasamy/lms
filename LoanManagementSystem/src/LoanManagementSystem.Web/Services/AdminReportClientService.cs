using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Admin.LoanFlow;
using LoanManagementSystem.Core.Dtos.Admin.LoanTypes;
using LoanManagementSystem.Core.Dtos.Admin.Payments;
using LoanManagementSystem.Core.Dtos.Admin.Kyc;
using LoanManagementSystem.Core.Dtos.Admin.Amounts;
using LoanManagementSystem.Web.Options;

namespace LoanManagementSystem.Web.Services
{
    public class AdminReportClientService
    {
        private readonly HttpClient _http;

        public AdminReportClientService(HttpClient http)
        {
            _http = http;
        }

        public async Task<LoanFlowReportDto?> GetLoanFlowAsync(int months = 6) //Loan Flow
        {
            var url = $"api/admin/reports/loanflow?months={months}";
            return await _http.GetFromJsonAsync<LoanFlowReportDto>(url);
        }

        public async Task<ReportLoanTypesDto?> GetLoanTypesAsync(int months = 6) //Loan Types
        {
            return await _http.GetFromJsonAsync<ReportLoanTypesDto>(
                $"api/admin/reports/loantypes?months={months}"
            );
        }

        public async Task<ReportPaymentsDto?> GetPaymentsAsync(int months = 6) //Payments
        {
            return await _http.GetFromJsonAsync<ReportPaymentsDto>($"api/admin/reports/payments?months={months}");
        }

        public async Task<ReportKycDto?> GetKycAsync() //Kyc
        {
            return await _http.GetFromJsonAsync<ReportKycDto>("api/admin/reports/kyc", JsonOptions.Default);
        }

        public async Task<List<ReportAmountsDto>?> GetAmountsAsync(int months = 6)//Amount
        {
            return await _http.GetFromJsonAsync<List<ReportAmountsDto>>($"api/admin/reports/amounts?months={months}", JsonOptions.Default);
        }

    }
}
