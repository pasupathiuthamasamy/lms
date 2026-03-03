using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Loan
{
    public class SubmitLoanApplicationRequest
    {
       
        public Guid UserId { get; set; }

        public Guid LoanTypeId { get; set; }

        public string LoanType { get; set; } = string.Empty;
        
        public decimal PrincipalAmount { get; set; }
        public int TenureMonths { get; set; }

       
        public string? NomineeName { get; set; }
        public string? Relation { get; set; }
        public int? NomineeCibilScore { get; set; }

       
        public List<UploadLoanDocumentDto> Documents { get; set; } = new();
    }

    public class UploadLoanDocumentDto
    {
        public DocumentType DocumentType { get; set; }
        public string FileName { get; set; } = string.Empty;
        public byte[] FileBytes { get; set; } = Array.Empty<byte>();
    }
}
