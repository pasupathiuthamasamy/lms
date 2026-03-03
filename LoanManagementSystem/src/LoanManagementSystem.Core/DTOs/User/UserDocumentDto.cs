using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.User;
public class UserDocumentDto
{
    public DocumentType DocumentType { get; set; }
    public string DocumentUrl { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = string.Empty; 
}
