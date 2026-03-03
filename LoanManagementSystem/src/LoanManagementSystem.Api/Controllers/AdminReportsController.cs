using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Admin.LoanFlow;
using LoanManagementSystem.Core.Dtos.Admin.LoanTypes;
using LoanManagementSystem.Core.Dtos.Admin.Kyc;
using LoanManagementSystem.Core.Dtos.Admin.Amounts;
using LoanManagementSystem.Core.Dtos.Admin.Payments;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/reports")]
    public class AdminReportsController : ControllerBase
    {
        private readonly IAdminReportsService _service;

        public AdminReportsController(IAdminReportsService service)
        {
            _service = service;
        }

        // GET: api/admin/reports/loanflow?months=6
        [HttpGet("loanflow")]
        public async Task<ActionResult<LoanFlowReportDto>> GetLoanFlow([FromQuery] int months = 6)
        {
            var data = await _service.GetLoanFlowAsync(months);
            return Ok(data);
        }
    
        // GET: api/admin/reports/loantypes?months=6
        [HttpGet("loantypes")]
        public async Task<ActionResult<ReportLoanTypesDto>> GetLoanTypes([FromQuery] int months = 6)
        {
            var data = await _service.GetLoanTypesAsync(months);
            return Ok(data);
        }

        // GET: api/admin/reports/payments?months=6
        [HttpGet("payments")]
        public async Task<ActionResult<ReportPaymentsDto>> GetPayments([FromQuery] int months = 6)
        {
            var result = await _service.GetPaymentsAsync(months);
            return Ok(result);
        }

        // GET: api/admin/reports/kyc?months=6
        [HttpGet("kyc")]
        public async Task<ActionResult<ReportKycDto>> GetKyc()
        {
            var result = await _service.GetKycReportAsync();
            return Ok(result);
        }

        // GET: api/admin/reports/amounts?months=6
        [HttpGet("amounts")]
        public async Task<ActionResult<List<ReportAmountsDto>>> GetAmounts([FromQuery] int months = 6)
        {
            var result = await _service.GetAmountsAsync(months);
            return Ok(result);
        }
    
    }
}
