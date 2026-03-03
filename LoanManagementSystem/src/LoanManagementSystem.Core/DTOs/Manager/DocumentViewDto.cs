using LoanManagementSystem.Core.Enums;
namespace LoanManagementSystem.Core.DTOs.Manager;
public class DocumentViewDto
{
    public Guid DocumentId { get; set; }
    public DocumentType DocumentType { get; set; }
    public VerificationStatus VerificationStatus { get; set; }

    public string FileName { get; set; } = string.Empty;
    public byte[] FileBytes { get; set; } = Array.Empty<byte>();
}
