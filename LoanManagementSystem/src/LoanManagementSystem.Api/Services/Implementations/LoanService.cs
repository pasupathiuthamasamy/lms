using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Exceptions;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Loan;
using LoanManagementSystem.Core.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Services
{
    public class LoanService : ILoanService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILoanRepository _loanRepository;
        private readonly ILoanTypeRepository _loanTypeRepository;
        private readonly IUserRepository _userRepository;

        public LoanService(
            AppDbContext context,
            IWebHostEnvironment env,
            ILoanRepository loanRepository,
            ILoanTypeRepository loanTypeRepository,
            IUserRepository userRepository
        )
        {
            _context = context;
            _env = env;
            _loanRepository = loanRepository;
            _loanTypeRepository = loanTypeRepository;
            _userRepository = userRepository;
        }

        public async Task<ErrorOr<string>> SubmitLoanAsync(SubmitLoanApplicationRequest request)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                return Error.NotFound("User.NotFound", "User account not found.");



            if (!user.IsKycCompleted)
                return Error.Validation(
                    "User.KycIncomplete",
                    "Please complete your KYC before applying for a loan."
                );

            if (await _loanRepository.HasActiveNpaAsync(request.UserId))
                return Error.Validation(
                    "User.NpaActive",
                    "You are not eligible to apply for a new loan due to an existing NPA."
                );

            var userCibil = await _context
                .CreditScores.Where(x => x.UserId == request.UserId)
                .Select(x => x.Cibil_Score)
                .FirstOrDefaultAsync();

            if (userCibil < 600)
                return Error.Validation(
                    "User.CreditScoreLow",
                    "Your credit score is too low to apply for a loan."
                );

            var loanType = await _loanTypeRepository.GetByIdAsync(request.LoanTypeId);

            if (loanType == null)
                return Error.NotFound("LoanType.NotFound", "Selected loan type is not available.");

                var activeLoanCount = await _userRepository.GetActiveLoanCountAsync(request.UserId);

                if (activeLoanCount >= 2)
                    return Error.Validation(
                        "Loan.ActiveLoanLimitReached",
                        @"You already have 2 active loans. You cannot apply for more loans 
                        until one is closed."
                    );

                var hasActiveSameLoanType =
                await _userRepository.HasActiveLoanByTypeAsync(request.UserId, loanType.LoanTypeId);

            if (hasActiveSameLoanType)
                return Error.Validation(
                    "Loan.SameLoanTypeAlreadyActive",
                    $@"You already have an active {loanType.LoanName}. 
                    You cannot apply for the same loan type again."
                );

            decimal principal = request.PrincipalAmount;
            decimal annualInterestRate = loanType.Interest;

            decimal monthlyRate = annualInterestRate / 12m / 100m;
            int tenureMonths = request.TenureMonths;

            decimal totalInterest = 0m;
            decimal remainingPrincipal = principal;

            decimal emi;

            if (monthlyRate == 0)
            {
                emi = principal / tenureMonths;
            }
            else
            {
                decimal power = (decimal)Math.Pow((double)(1 + monthlyRate), tenureMonths);
                emi = principal * monthlyRate * power / (power - 1);
            }

            emi = Math.Ceiling(emi);

            for (int i = 0; i < tenureMonths; i++)
            {
                decimal monthlyInterest = remainingPrincipal * monthlyRate;

                monthlyInterest = Math.Round(monthlyInterest, 2);

                decimal principalComponent = emi - monthlyInterest;

                totalInterest += monthlyInterest;
                remainingPrincipal -= principalComponent;

                if (remainingPrincipal < 0)
                    remainingPrincipal = 0;
            }

            totalInterest = Math.Ceiling(totalInterest);
            decimal totalLoanAmount = Math.Ceiling(principal + totalInterest);

            Guid? nomineeId = null;

            if (loanType.LoanName.ToLower().Contains("education"))
            {
                nomineeId = Guid.NewGuid();

                var nominee = new NomineeDetails
                {
                    NomineeId = nomineeId.Value,
                    UserId = request.UserId,
                    NomineeName = request.NomineeName!,
                    Relation = request.Relation!,
                    NomineeCibilScore = request.NomineeCibilScore!.Value,
                };

                await _context.NomineeDetails.AddAsync(nominee);
            }

            var loan = new Loan
            {
                LoanId = Guid.NewGuid(),
                UserId = request.UserId,
                LoanTypeId = loanType.LoanTypeId,
                LoanAmount = totalLoanAmount,
                Principal_Amount = request.PrincipalAmount,
                InterestAmount = totalInterest,
                InterestRate = loanType.Interest,
                RemainingAmount = totalLoanAmount,
                TenureMonths = request.TenureMonths,
                CreditScoreAtApproval = userCibil,
                LoanStatus = LoanStatus.Applied,
                NomineeId = nomineeId,
                NPA = false,
                CreatedAt = DateTime.UtcNow,
            };

            await _loanRepository.AddLoanAsync(loan);

            foreach (var document in request.Documents)
            {
                await SaveDocumentAsync(document, request.UserId, loan.LoanId);
            }

            await transaction.CommitAsync();
            return "Loan application submitted successfully.";
        }

        private async Task SaveDocumentAsync(UploadLoanDocumentDto dto, Guid userId, Guid loanId)
        {
            var folderPath = Path.Combine(
                _env.WebRootPath,
                "documents",
                dto.DocumentType.ToString()
            );

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var extension = Path.GetExtension(dto.FileName);
            var fileName = $"{userId}_{dto.DocumentType}{extension}";

            var fullPath = Path.Combine(folderPath, fileName);

            await File.WriteAllBytesAsync(fullPath, dto.FileBytes);

            var existing = await _context.Documents.FirstOrDefaultAsync(d =>
                d.UserId == userId && d.DocumentType == dto.DocumentType
            );

            if (existing != null)
            {
                existing.DocumentUrl = $"/documents/{dto.DocumentType}/{fileName}";
                existing.VerificationStatus = VerificationStatus.PendingApproval;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var document = new Document
                {
                    DocumentId = Guid.NewGuid(),
                    UserId = userId,
                    LoanId = loanId,
                    DocumentType = dto.DocumentType,
                    DocumentUrl = $"/documents/{dto.DocumentType}/{fileName}",
                    VerificationStatus = VerificationStatus.PendingApproval,
                    CreatedAt = DateTime.UtcNow,
                };

                await _context.Documents.AddAsync(document);
            }

            await _context.SaveChangesAsync();
        }
    }
}
