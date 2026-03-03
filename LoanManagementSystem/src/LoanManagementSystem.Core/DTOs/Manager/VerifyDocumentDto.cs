namespace LoanManagementSystem.Core.DTOs.Manager;

public class VerifyDocumentDto
{
    public Guid DocumentId { get; set; }
    public Guid VerifiedByManagerId { get; set; }
}
