using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.Responses;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/admin/analytics")]
    public class AdminAnalyticsController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminAnalyticsController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("manager-performance")]
        public async Task<IActionResult> GetManagerPerformance([FromQuery] int days = 7)
        {
            var dto = await _adminService.GetManagerPerformanceAsync(days);
            return Ok(ApiResponse<AdminManagerPerformanceDto>.SuccessResponse(dto));
        }
    }
}
