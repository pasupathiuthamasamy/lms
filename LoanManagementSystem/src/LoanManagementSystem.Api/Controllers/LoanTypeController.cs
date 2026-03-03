using LoanManagementSystem.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace LoanManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoanTypeController : ControllerBase
{
    private readonly ILoanTypeService _loanTypeService;

    public LoanTypeController(ILoanTypeService loanTypeService)
    {
        _loanTypeService = loanTypeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllLoanTypes()
    {
        var loanTypes = await _loanTypeService.GetAllLoanTypesAsync();
        return Ok(loanTypes);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetLoanTypeById(Guid id)
    {
        var loanType = await _loanTypeService.GetLoanTypeByIdAsync(id);

        if (loanType == null)
            return NotFound(new { message = "Loan type not found" });

        return Ok(loanType);
    }
}
