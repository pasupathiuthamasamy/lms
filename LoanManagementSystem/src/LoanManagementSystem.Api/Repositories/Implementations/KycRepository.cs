
using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs.Kyc;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Repositories
{
    public class KycDetailsRepository : IKycDetailsRepository
    {
        private readonly AppDbContext _context;

        public KycDetailsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(KycDetails kycDetails)
        {
            await _context.KycDetails.AddAsync(kycDetails);
            await _context.SaveChangesAsync();
        }

        public async Task<KycStatusViewDto?> GetKycStatusByUserIdAsync(Guid userId)
    {
        return await (
            from user in _context.Users.AsNoTracking()
            join kyc in _context.KycDetails.AsNoTracking()
                on user.User_Id equals kyc.UserId into kycGroup
            from kyc in kycGroup.DefaultIfEmpty()
            where user.User_Id == userId
            select new KycStatusViewDto
            {
                UserId = user.User_Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.Phone_Number,
                UserKycStatus = user.KycStatus,
                IsKycCompleted = user.IsKycCompleted,

                CurrentKycStatus = kyc != null
                    ? kyc.KycStatus
                    : KycStatus.Pending, 

                Remarks = kyc != null ? kyc.Remarks : null,
                VerifiedByManagerId = kyc != null ? kyc.VerifiedByManagerId : null,
                VerifiedAt = kyc != null ? kyc.VerifiedAt : null
            }
        ).FirstOrDefaultAsync();
    }


        public async Task<KycDetails?> GetByUserIdAsync(Guid userId)
        {
            return await _context.KycDetails
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task UpdateAsync(KycDetails kycDetails)
        {
            _context.KycDetails.Update(kycDetails);
            await _context.SaveChangesAsync();
        }

    
     public async Task<KycDetails?> GetKycByUserIdAsync(Guid userId)
    {
        return await _context.KycDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId);
    }
    }

}
