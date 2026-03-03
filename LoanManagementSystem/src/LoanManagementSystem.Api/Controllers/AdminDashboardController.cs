using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.Manager;
using Microsoft.AspNetCore.Mvc;
namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IAdminService _adminService;
        public AdminDashboardController(IAdminService adminService)
        {
            _adminService = adminService;
        }
        [HttpGet("dashboard-customer")]
        public async Task<IActionResult> GetDashboardCustomers()
        {
            var response = await _adminService.GetDashboardCustomersAsync();
            return response.ToActionResult();
        }
        [HttpGet("dashboard-customer/sort/{route}")]
        public async Task<IActionResult> GetDashboardCustomersSorted([FromRoute] string route)
        {
            var response = await _adminService.GetDashboardCustomersSortedAsync(route);
            return response.ToActionResult();
        }
        [HttpGet("dashboard-customer/filter/{activeRoute}/{kycRoute}")]
        public async Task<IActionResult> GetDashboardCustomersFiltered(
            [FromRoute] string activeRoute,
            [FromRoute] string kycRoute
        )
        {
            var response = await _adminService.GetDashboardCustomersFilteredAsync(
                activeRoute,
                kycRoute
            );
            return response.ToActionResult();
        }
        [HttpGet("dashboard-customer/customer/{id}")]
        public async Task<IActionResult> GetDashboardCustomerById([FromRoute] Guid id)
        {
            var response = await _adminService.GetDashboardCustomerByIdAsync(id);
            return response.ToActionResult();
        }
        [HttpGet("dashboard/overview")]
        public async Task<IActionResult> GetDashboardOverview()
        {
            var response = await _adminService.GetDashboardOverviewAsync();
            return response.ToActionResult();
        }
        [HttpGet("kyc/{param}")]
        public async Task<IActionResult> GetKycDetails([FromRoute] string param)
        {
            var response = await _adminService.GetKycDetailsAsync(param);
            return response.ToActionResult();
        }
        [HttpGet("kyc/stats")]
        public async Task<IActionResult> GetKycStats()
        {
            var response = await _adminService.GetKycStatisticsAsync();
            return response.ToActionResult();
        }
        [HttpGet("loans")]
        public async Task<IActionResult> GetLoans(
            [FromQuery] LoanListFilterDto filter,
            [FromQuery] PaginationDto paginationParams
        )
        {
            var response = await _adminService.GetLoansAsync(filter, paginationParams);
            return response.ToActionResult();
        }
        [HttpGet("loans/{loanId:guid}")]
        public async Task<IActionResult> GetLoanById([FromRoute] Guid loanId)
        {
            var response = await _adminService.GetLoanByIdAsync(loanId);
            return response.ToActionResult();
        }
        [HttpGet("customers/{id:guid}/profile")]
        public async Task<IActionResult> GetCustomerProfile([FromRoute] Guid id)
        {
            var response = await _adminService.GetCustomerProfileAsync(id);
            return response.ToActionResult();
        }
        [HttpGet("customers/{id:guid}/loan-summary")]
        public async Task<IActionResult> GetCustomerLoanSummary([FromRoute] Guid id)
        {
            var response = await _adminService.GetCustomerLoanSummaryAsync(id);
            return response.ToActionResult();
        }

        [HttpPut("loan-types/update-interest/{loanTypeId}")]
        public async Task<IActionResult> UpdateInterest(
            Guid loanTypeId,
            [FromBody] UpdateLoanInterestDto request
        )
        {
            if (request.NewInterest <= 0)
            {
                return BadRequest("Interest rate must be greater than zero");
            }

            var updated = await _adminService.UpdateLoanTypeInterestAsync(loanTypeId, request);
            if (!updated)
            {
                return NotFound("Loan type not found");
            }

            return Ok("Interest updated successfully");
        }
    }
}
