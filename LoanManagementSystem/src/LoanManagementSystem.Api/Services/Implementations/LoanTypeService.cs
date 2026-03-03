using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.LoanType;

namespace LoanManagementSystem.Api.Services
{
    public class LoanTypeService : ILoanTypeService
    {
        private readonly ILoanTypeRepository _loanTypeRepository;

        public LoanTypeService(ILoanTypeRepository loanTypeRepository)
        {
            _loanTypeRepository = loanTypeRepository;
        }

        public async Task<List<LoanTypeResponseDto>> GetAllLoanTypesAsync()
        {
            var loanTypes = await _loanTypeRepository.GetAllLoanTypesAsync();

            // include eligibility/docs so consumers can render details
            return loanTypes.Select(lt => new LoanTypeResponseDto
            {
                LoanTypeId = lt.LoanTypeId,
                LoanName = lt.LoanName,
                Description = lt.Description,
                Interest = lt.Interest,
                Eligibility = lt.Eligibility,
                DocumentsRequired = lt.DocumentsRequired
            }).ToList();
        }

        public async Task<LoanTypeResponseDto?> GetLoanTypeByIdAsync(Guid loanTypeId)
        {
            var loanType = await _loanTypeRepository.GetByIdAsync(loanTypeId);

            if (loanType == null)
                return null;

            return new LoanTypeResponseDto
            {
                LoanTypeId = loanType.LoanTypeId,
                LoanName = loanType.LoanName,
                Description = loanType.Description,
                Interest = loanType.Interest,
                Eligibility = loanType.Eligibility,
                DocumentsRequired = loanType.DocumentsRequired
            };
        }

        public async Task<bool> UpdateInterestAsync(Guid loanTypeId, UpdateLoanInterestDto request)
        {
            return await _loanTypeRepository.UpdateInterestAsync(loanTypeId, request.NewInterest);
        }

    }
}
