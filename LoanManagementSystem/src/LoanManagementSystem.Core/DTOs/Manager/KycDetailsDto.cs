using LoanManagementSystem.Core.DTOs.Document;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Manager
{
    public class KycDetailsDto
    {
      public string FullName { get; set; } = string.Empty;
      public string Email { get; set; } = string.Empty;
      public string? ProfileImageUrl { get; set; }
      public DateTime DateOfBirth { get; set; }
      public string? PanNumber { get; set; }
      public string? AadhaarNumber { get; set; }
      public string? Address { get; set; }
      public string? Place { get; set; }
      public string? District { get; set; }
      public string? State { get; set; }
      public string? Pincode { get; set; }
      public string? Phone_Number { get; set; }
      public KycStatus kycStatus{get;set;}
      public string? Remarks { get; set; }
      public DateTime? VerifiedAt { get; set; }

      public List<DocumentDto> Documents{get;set;}

    }
    public class DocumentDto
    {
      public DocumentType DocumentType { get; set; }
      public string DocumentUrl { get; set; } = string.Empty;
    }
}