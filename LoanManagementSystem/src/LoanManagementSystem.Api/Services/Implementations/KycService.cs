using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Kyc;
using LoanManagementSystem.Core.DTOs.Document;
using LoanManagementSystem.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
namespace LoanManagementSystem.Api.Services
{
    public class KycService : IKycService
    {
        private readonly IUserRepository _userRepository;
        private readonly IKycDetailsRepository _kycDetailsRepository;
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;

        public KycService(
            IUserRepository userRepository,
            IKycDetailsRepository kycDetailsRepository,
            IWebHostEnvironment env,
            AppDbContext context)
        {
            _userRepository = userRepository;
            _kycDetailsRepository = kycDetailsRepository;
            _env = env;
            _context = context;
        }

        public async Task SubmitKycAsync(SubmitKycRequest request)
        {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
        
        var user = await _userRepository.GetByIdAsync(request.UserId);

        if (user == null)
            throw new Exception("User not found");

        
        user.Address = request.Address;
        user.Place = request.Place;
        user.District = request.District;
        user.State = request.State;
        user.PostOffice = request.PostOffice;
        user.Pincode = request.Pincode;
        user.Phone_Number = request.Phone_Number;
        user.PanNumber = request.PanNumber;
        user.AadhaarNumber = request.AadhaarNumber;
        user.DateOfBirth = request.DateOfBirth;
        user.KycStatus = KycStatus.InProgress;
        user.IsKycCompleted = false;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user);

        
        var existingKyc =
            await _kycDetailsRepository.GetByUserIdAsync(request.UserId);

        if (existingKyc != null)
        {
            existingKyc.KycStatus = KycStatus.InProgress;
            existingKyc.SubmittedAt = DateTime.UtcNow;
            await _kycDetailsRepository.UpdateAsync(existingKyc);
        }
        else
        {
            var kycDetails = new KycDetails
            {
                KycId = Guid.NewGuid(),
                UserId = request.UserId,
                KycStatus = KycStatus.InProgress,
                SubmittedAt = DateTime.UtcNow
            };

            await _kycDetailsRepository.AddAsync(kycDetails);
        }

       
        foreach (var document in request.Documents)
        {
            await SaveDocumentAsync(document);
        }

        await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
        }

        private async Task SaveDocumentAsync(UploadDocumentDto dto)
        {
            if (dto.FileBytes == null || dto.FileBytes.Length == 0)
                throw new ArgumentException("Invalid file");

            var documentType = (DocumentType)dto.DocumentType;

            var folderPath = Path.Combine(
                _env.WebRootPath,
                "documents",
                documentType.ToString());

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var extension = Path.GetExtension(dto.FileName);
            var fileName = $"{dto.UserId}_{documentType}{extension}";
            var fullPath = Path.Combine(folderPath, fileName);

            await File.WriteAllBytesAsync(fullPath, dto.FileBytes);

            var existingDocument = await _context.Documents
                .FirstOrDefaultAsync(d =>
                    d.UserId == dto.UserId &&
                    d.DocumentType == documentType);

            if (existingDocument != null)
            {
                
                existingDocument.DocumentUrl =
                    $"/documents/{documentType}/{fileName}";
                existingDocument.VerificationStatus =
                    VerificationStatus.PendingApproval;
                existingDocument.UpdatedAt = DateTime.UtcNow;

                _context.Documents.Update(existingDocument);
            }
            else
            {
               
                var document = new Document
                {
                    DocumentId = Guid.NewGuid(),
                    UserId = dto.UserId,
                    LoanId = dto.LoanId,
                    DocumentType = documentType,
                    DocumentUrl =
                        $"/documents/{documentType}/{fileName}",
                    VerificationStatus =
                        VerificationStatus.PendingApproval,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Documents.AddAsync(document);
            }

            await _context.SaveChangesAsync();
        }


        public async Task<KycStatusViewDto?> GetKycStatusAsync(Guid userId)
        {
            return await _kycDetailsRepository.GetKycStatusByUserIdAsync(userId);
        }
       //the KYC Status is Show in User-Profile
     public async Task<KycStatusDto?> GetUserKycStatusAsync(Guid userId)
    {
        try
        {
            var kyc = await _kycDetailsRepository.GetKycByUserIdAsync(userId);

            if (kyc == null)
            {
                var user = await _userRepository.GetByIdAsync(userId);
                return new KycStatusDto
                {
                    KycStatus = user?.KycStatus ?? KycStatus.Pending,
                    Remarks = null
                };
            }

            return new KycStatusDto
            {
                KycStatus = kyc.KycStatus,
                Remarks = kyc.KycStatus == KycStatus.Rejected
                            ? kyc.Remarks
                            : null
            };
        }
        catch (Exception ex)
        {
            // Prevent profile status endpoint from failing hard on legacy/bad KYC rows.
            Console.Error.WriteLine($"Error reading KYC profile status for user {userId}: {ex}");

            var user = await _userRepository.GetByIdAsync(userId);
            return new KycStatusDto
            {
                KycStatus = user?.KycStatus ?? KycStatus.Pending,
                Remarks = null
            };
        }
    }





    }      
}
