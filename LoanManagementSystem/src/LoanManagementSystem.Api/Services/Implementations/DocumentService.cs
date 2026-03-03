using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace LoanManagementSystem.Api.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IWebHostEnvironment _env;

        public DocumentService(
            IDocumentRepository documentRepository,
            IWebHostEnvironment env)
        {
            _documentRepository = documentRepository;
            _env = env;
        }

        public async Task UploadDocumentAsync(
            Guid userId,
            Guid? loanId,
            DocumentType documentType,
            IFormFile file)
        {
            
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file");

           
            var folderPath = Path.Combine(
                _env.WebRootPath,
                "documents",
                documentType.ToString());

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            
            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{userId}_{documentType}{extension}";
            var fullPath = Path.Combine(folderPath, fileName);

            
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

           
            var document = new Document
            {
                DocumentId = Guid.NewGuid(),
                UserId = userId,
                LoanId = loanId,
                DocumentType = documentType,
                DocumentUrl = $"/documents/{documentType}/{fileName}",
                VerificationStatus = VerificationStatus.PendingApproval,
                CreatedAt = DateTime.UtcNow
            };

            await _documentRepository.AddAsync(document);
        }

        public async Task<List<Document>> GetDocumentsByUserIdAsync(Guid userId)
        {
            return await _documentRepository.GetKycDocumentsByUserIdAsync(userId);
        }

        public async Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId)
        {
            return await _documentRepository.GetDocumentsByLoanIdAsync(loanId);
        }
        
    }
}
