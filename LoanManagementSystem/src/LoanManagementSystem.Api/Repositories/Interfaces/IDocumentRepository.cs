using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Repositories.Interfaces
{
    public interface IDocumentRepository
{
    Task AddAsync(Document document);

    Task<List<Document>> GetKycDocumentsByUserIdAsync(Guid userId);

    Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId);
}

}
