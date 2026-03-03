namespace LoanManagementSystem.Core.DTOs.Customer;

public sealed class CustomerApplicationsSummaryDto
{
    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
    public int RejectedCount { get; set; }
    public List<CustomerApplicationCardDto> Active { get; set; } = new();
}

public sealed class CustomerApplicationCardDto
{
    public Guid AppId { get; set; } 
    public string LoanType { get; set; } = "";
    public decimal Amount { get; set; }
    public int TenureMonths { get; set; }
    public decimal InterestRate { get; set; }
    public string Status { get; set; } = "";
    public DateTime AppliedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? Remarks { get; set; }
    public bool IsAgreementSigned { get; set; }
}
