namespace LoanManagementSystem.Core.DTOs.Document
{
    public class UploadDocumentDto
    {
        public Guid UserId { get; set; }
        public Guid? LoanId { get; set; }
        public int DocumentType { get; set; }
        public byte[] FileBytes { get; set; } = null!;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}
