using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/applications")]
    public class CustomerApplicationsController : ControllerBase
    {
        private readonly ICustomerApplicationsService service;

        public CustomerApplicationsController(ICustomerApplicationsService _service)
        {
            service = _service;
        }

        //  KPI card summary
        [HttpGet("summary/{userId:guid}")]
        public async Task<IActionResult> GetSummary([FromRoute] Guid userId)
        {
            var response = await service.GetApplicationsSummaryAsync(userId);
            return response.ToActionResult();
        }

        // List of all applications 
        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> GetAll([FromRoute] Guid userId, [FromQuery] string? status = "all", [FromQuery] string? search = null, [FromQuery] string sort = "newest")
        {
            var response = await service.GetApplicationsAsync(userId, status, search, sort);
            return response.ToActionResult();
        }

        // Loan Agreement signing
        [HttpPost("agreement/sign/{loanId:guid}")]
        public async Task<IActionResult> SignAgreement(Guid loanId)
        {
            var result = await service.SignAgreementAsync(loanId);
            return result.ToActionResult();
        }

        
        // Agreement PDF download
        [HttpGet("agreement/download/{loanId:guid}")]
        public async Task<IActionResult> DownloadAgreement([FromRoute] Guid loanId)
        {
            var bytes = await service.DownloadAgreementPdfAsync(loanId);
            if (bytes is null) return NotFound("Loan not found.");

            return File(bytes, "application/pdf", $"LoanAgreement_{loanId}.pdf");
        }

    }

    

}
