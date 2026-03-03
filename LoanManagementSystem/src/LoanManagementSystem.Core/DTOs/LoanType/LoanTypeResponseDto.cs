namespace LoanManagementSystem.Core.DTOs.LoanType
{
    public class LoanTypeResponseDto
    {
        public Guid LoanTypeId { get; set; }
        public string LoanName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Interest { get; set; }
        public string Eligibility { get; set; } = string.Empty;
        public string DocumentsRequired { get; set; } = string.Empty;
}
}