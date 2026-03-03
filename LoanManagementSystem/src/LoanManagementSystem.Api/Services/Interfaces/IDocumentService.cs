using Microsoft.AspNetCore.Http;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Services.Interfaces
{
    public interface IDocumentService
    {
        Task UploadDocumentAsync(
            Guid userId,
            Guid? loanId,
            DocumentType  documentType,
            IFormFile file);

        Task<List<Document>> GetDocumentsByUserIdAsync(Guid userId);
        Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId);
    }
}
