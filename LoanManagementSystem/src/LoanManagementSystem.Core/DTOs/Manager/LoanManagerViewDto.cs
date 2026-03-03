using LoanManagementSystem.Core.DTOs.LoanType;
using LoanManagementSystem.Core.DTOs.Manager;
namespace LoanManagementSystem.Core.DTOs.Manager;
public class LoanManagerViewDto
{
    public LoanDto Loan { get; set; } = default!;
    public UserSummaryDto User { get; set; } = default!;
    public LoanTypeResponseDto LoanType { get; set; } = default!;
    public List<DocumentViewDto> Documents { get; set; } = new();
}
