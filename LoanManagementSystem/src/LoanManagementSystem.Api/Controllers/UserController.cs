using ErrorOr;
using LoanManagementSystem.Api.Extensions;
using LoanManagementSystem.Api.Services;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Loan;
using LoanManagementSystem.Core.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Customer")]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly IManagerService _managerservice;

        public UserController(IUserService service, IManagerService managerservice)
        {
            _service = service;
            _managerservice = managerservice;
        }

        //Fetching UserDetails in-Profile
        [HttpGet("{userId}")]
        public async Task<ActionResult<UserProfileDto>> GetUserProfile(Guid userId)
        {
            var profile = await _service.GetUserProfileAsync(userId);
            if (profile == null)
                return NotFound();
            return Ok(profile);
        }

        //User can Edit the Address in Profile Section
        [HttpPut("{userId}/address")]
        public async Task<IActionResult> UpdateAddress(Guid userId, [FromBody] UpdateAddressDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateUserAddressAsync(userId, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        //the UserLoanCommandCenter-The ActiveLoans,Outstanding Amount,Pending Approvals
        [HttpGet("dashboard-summary/{userId}")]
        public async Task<IActionResult> GetDashboardSummary(Guid userId)
        {
            var result = await _service.GetDashboardSummaryAsync(userId);
            return Ok(result);
        }

        [HttpGet("{userId:guid}/basic-info")]
        public async Task<IActionResult> GetBasicUserInfo(Guid userId)
        {
            var user = await _service.GetBasicUserInfoAsync(userId);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpGet("loanstatus/{userId}")]
        public async Task<ActionResult<List<UserLoanWithProgressDto>>> GetApplicationStatus(
            Guid userId
        )
        {
            var result = await _service.GetUserLoanStatusesAsync(userId);
            return Ok(result);
        }

        [HttpPost("profile-image")]
        public async Task<IActionResult> UpdateProfileImage([FromBody] UpdateProfileImageDto dto)
        {
            await _service.UpdateProfileImageAsync(dto);
            return Ok();
        }
    }
}
