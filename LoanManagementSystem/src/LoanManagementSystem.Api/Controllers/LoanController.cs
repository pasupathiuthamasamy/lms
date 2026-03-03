using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Loan;
using Microsoft.AspNetCore.Mvc;
using LoanManagementSystem.Api.Exceptions;
using ErrorOr;
using LoanManagementSystem.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/loan")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

      
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitLoan(
            [FromBody] SubmitLoanApplicationRequest request)
        {
            ErrorOr<string> result = await _loanService.SubmitLoanAsync(request);
            return result.ToActionResult();
        }

        
    }
}
