using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    // [Authorize(Roles = "Admin")]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("managers")]
        public async Task<IActionResult> GetManagers([FromQuery] PaginationDto pagination)
        {
            var response = await _adminService.GetManagersAsync(pagination);
            return response.ToActionResult();
        }

        [HttpGet("managers/{managerId}")]
        public async Task<IActionResult> GetManagerDetails(Guid managerId)
        {
            var response = await _adminService.GetManagerDetailAsync(managerId);
            return response.ToActionResult();
        }

        [HttpPost("managers")]
        public async Task<IActionResult> CreateManager([FromBody] CreateManagerDto dto)
        {
            var response = await _adminService.CreateManagerAsync(dto);
            return response.ToActionResult();
        }

        [HttpPut("managers/{managerId}")]
        public async Task<IActionResult> UpdateManager(
            Guid managerId,
            [FromBody] UpdateManagerDto dto
        )
        {
            var response = await _adminService.UpdateManagerAsync(managerId, dto);
            return response.ToActionResult();
        }

        [HttpDelete("managers/{managerId}")]
        public async Task<IActionResult> SoftDeleteManager(Guid managerId)
        {
            var response = await _adminService.SoftDeleteManagerAsync(managerId);
            return response.ToActionResult();
        }
    }
}
