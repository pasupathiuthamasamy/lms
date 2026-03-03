using ErrorOr;
using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/manager")]
    public class ManagerController : ControllerBase
    {
        private readonly IManagerService service;

        public ManagerController(IManagerService _service)
        {
            service = _service;
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("dashboard-overview")]
        public async Task<IActionResult> GetDashBoardStatistics()
        {
            var response = await service.GetDashboardStatsDtoAsync();
            return response.ToActionResult();
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("dashboard-customer")]
        public async Task<IActionResult> GetUsersDetails()
        {
            var response = await service.GetUserDetailsAsync();
            return response.ToActionResult();
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("dashboard-customer/sort/{Route}")]
        public async Task<IActionResult> GetSortedUserList([FromRoute] string Route)
        {
            var response = await service.GetSortedUserListAsync(Route);
            return response.ToActionResult();
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("dashboard-customer/filter/{Route1}/{Route2}")]
        public async Task<IActionResult> GetFilterUserList(
            [FromRoute] string Route1,
            [FromRoute] string Route2
        )
        {
            var response = await service.GetFilterUserListAsync(Route1, Route2);
            return response.ToActionResult();
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("dashboard-customer/customer/{id}")]
        public async Task<IActionResult> GetUserDetailsById([FromRoute] Guid id)
        {
            var response = await service.GetUserDetailsByIdAsync(id);
            return response.ToActionResult();
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("dashboard-customer/kyc/{param}")]
        public async Task<IActionResult> GetAllKycDetails([FromRoute] string param)
        {
            var response = await service.GetKycDetailsAsync(param);
            return response.ToActionResult();
        }

        [Authorize(Roles = "Manager, Admin")]
        [HttpGet("dashboard-customer/customer-kyc/{id}")]
        public async Task<IActionResult> GetKycDetailsById([FromRoute] Guid id)
        {
            var response = await service.GetKycDetailsByUserIdAsync(id);
            return response.ToActionResult();
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("dashboard/kyc-stats")]
        public async Task<IActionResult> GetKycStatisticDetails()
        {
            var response = await service.GetKycStatistics();
            return response.ToActionResult();
        }

        [HttpGet("loans")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetAllLoans(
            [FromQuery] LoanListFilterDto filter,
            [FromQuery] PaginationDto paginationParams
        )
        {
            ErrorOr<PagedResult<LoanListDetailsDto>> response = await service.GetAllLoansAsync(
                filter,
                paginationParams
            );
            return response.ToActionResult();
        }

        [HttpPost("loans/{id}/approve")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> ApproveLoan(
            [FromRoute] Guid id,
            [FromBody] LoanApproveDto loanApproveDto
        )
        {
            // determine manager id from authenticated user claims
            var managerId = HttpContext.Request.GetUserIdAsGuid() ?? Guid.Empty;
            var response = await service.ApproveLoanAsync(id, managerId, loanApproveDto);
            return response.ToActionResult();
        }

        [HttpPost("loans/{id}/reject")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> RejectLoan([FromRoute] Guid id, [FromBody] string? remarks)
        {
            var managerId = HttpContext.Request.GetUserIdAsGuid() ?? Guid.Empty;
            var response = await service.RejectLoanAsync(id, managerId, remarks ?? "");
            return response.ToActionResult();
        }

        [HttpPut("dashboard/kyc-approval/{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> KycApproval(
            [FromRoute] Guid id
        )
        {
            var managerId = HttpContext.Request.GetUserIdAsGuid() ?? Guid.Empty;
            var response = await service.ApproveKycAsync(id, managerId);
            return response.ToActionResult();
        }

        [HttpPut("dashboard/kyc-rejection/{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> KycRejection(
            [FromRoute] Guid id,
            [FromBody] string remarks
        )
        {
            var managerId = HttpContext.Request.GetUserIdAsGuid() ?? Guid.Empty;
            var response = await service.RejectKycAsync(id, managerId, remarks);
            return response.ToActionResult();
        }

        [HttpGet("loans/{loanId:guid}")]
        [Authorize(Roles = "Manager, Customer, Admin")]
        public async Task<IActionResult> GetLoan([FromRoute] Guid loanId)
        {
            var response = await service.GetLoanForManagerAsync(loanId);
            return response.ToActionResult();
        }

        [HttpPost("documents/verify")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> VerifyDocument([FromBody] VerifyDocumentDto dto)
        {
            var response = await service.VerifyDocumentAsync(dto);
            return response.ToActionResult();
        }

        [HttpGet("customer-loan/{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetCustomerLoanDetailsById([FromRoute] Guid id)
        {
            var response = await service.GetAllTheUserLoanDetailsById(id);
            return response.ToActionResult();
        }

        [HttpGet("manager-profile/{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetManagerProfileDetails(Guid id)
        {
            var data = await service.GetManagerProfileAsync(id);
            return data.ToActionResult();
        }

        [HttpGet("loans/{loanId}/noc")]
        public async Task<IActionResult> GenerateNoc(Guid loanId)
        {
            var result = await service.GetLoanForManagerAsync(loanId);

            if (result.IsError)
                return result.ToActionResult();

            var pdfBytes = NocPdfGenerator.Generate(result.Value);

            return File(pdfBytes, "application/pdf", $"Loan-NOC-{loanId}.pdf");
        }

        [HttpGet("activities")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetRecentActivities()
        {
            var managerId = HttpContext.Request.GetUserIdAsGuid() ?? Guid.Empty;
            var activities = await service.GetRecentActivities(managerId);
            return Ok(activities);
        }
    }
}
