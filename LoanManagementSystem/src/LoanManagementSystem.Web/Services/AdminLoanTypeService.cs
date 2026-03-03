using System.Net.Http.Json;
using LoanManagementSystem.Core.DTOs.Admin;
namespace LoanManagementSystem.Web.Services
{
    public class AdminLoanTypeService
    {
        private readonly HttpClient _http;
        public AdminLoanTypeService(HttpClient http)
        {
            _http = http;
        }
      public async Task<bool> UpdateInterestAsync(Guid loanTypeId, decimal newInterest)
{
    var dto = new UpdateLoanInterestDto
    {
        NewInterest = newInterest
    };

    var response = await _http.PutAsJsonAsync(
        $"api/admin/loan-types/update-interest/{loanTypeId}",
        dto);

    return response.IsSuccessStatusCode;
}

    }
}
