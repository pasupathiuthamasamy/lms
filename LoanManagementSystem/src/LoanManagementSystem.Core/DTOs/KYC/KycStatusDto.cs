using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Kyc;
public class KycStatusDto
{
    public KycStatus? KycStatus { get; set; }
    public string? Remarks { get; set; }
}
