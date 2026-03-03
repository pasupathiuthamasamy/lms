using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfileDto> GetUserProfileAsync(Guid userId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.User_Id == userId);
        if (user == null)
            return null!;

        var credit = await _context
            .CreditScores.Where(c => c.UserId == userId)
            .OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt)
            .FirstOrDefaultAsync();

        return new UserProfileDto
        {
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.Phone_Number,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address,
            Place = user.Place,
            District = user.District,
            State = user.State,
            Pincode = user.Pincode,
            PostOffice = user.PostOffice,
            ProfileImageUrl = user.ProfileImageUrl,
            KycStatus = user.KycStatus,
            CreditScore = credit?.Cibil_Score ?? 0,
            LastUpdatedAt = credit?.UpdatedAt ?? user.UpdatedAt,
        };
    }

    public async Task<bool> UpdateUserAddressAsync(Guid userId, UpdateAddressDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.User_Id == userId);

        if (user == null)
            return false;

        user.Address = dto.Address;
        user.Place = dto.Place;
        user.District = dto.District;
        user.State = dto.State;
        user.Pincode = dto.Pincode;
        user.PostOffice = dto.PostOffice;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(Guid userId)
    {
        var activeLoans = await _context
            .Loans.Where(l =>
                l.UserId == userId
                && (l.LoanStatus == LoanStatus.Active || l.LoanStatus == LoanStatus.Approved)
            )
            .CountAsync();

        var totalOutstanding =
            await _context
                .Loans.Where(l =>
                    l.UserId == userId
                    && (l.LoanStatus == LoanStatus.Active || l.LoanStatus == LoanStatus.Approved)
                )
                .SumAsync(l => (decimal?)l.RemainingAmount)
            ?? 0;

        var pendingApprovals = await _context
            .Loans.Where(l => l.UserId == userId && (l.LoanStatus == LoanStatus.Applied))
            .CountAsync();

        return new DashboardSummaryDto
        {
            ActiveLoans = activeLoans,
            TotalOutstanding = totalOutstanding,
            PendingApprovals = pendingApprovals,
        };
    }

    public async Task<User?> GetByIdAsync(Guid userId)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.User_Id == userId);
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetActiveLoanCountAsync(Guid userId)
    {
        return await _context.Loans.CountAsync(x =>
            x.UserId == userId && x.LoanStatus == LoanStatus.Active
        );
    }

    public async Task<bool> HasActiveLoanByTypeAsync(Guid userId, Guid loanTypeId)
    {
        return await _context.Loans.AnyAsync(x =>
            x.UserId == userId && x.LoanTypeId == loanTypeId && x.LoanStatus == LoanStatus.Active
        );
    }

    public async Task<UserBasicInfoDto?> GetBasicUserInfoAsync(Guid userId)
    {
        return await _context
            .Users.Where(u => u.User_Id == userId)
            .Select(u => new UserBasicInfoDto
            {
                UserId = u.User_Id,
                FullName = u.FullName,
                Email = u.Email,
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<(Loan loan, LoanType loanType)>> GetUserLoanStatusesAsync(Guid userId)
    {
        return await _context
            .Loans.Where(l => l.UserId == userId)
            .Join(
                _context.LoanTypes,
                loan => loan.LoanTypeId,
                type => type.LoanTypeId,
                (loan, type) => new { loan, type }
            )
            .OrderByDescending(x => x.loan.CreatedAt)
            .Select(x => new ValueTuple<Loan, LoanType>(x.loan, x.type))
            .ToListAsync();
    }

    public async Task UpdateProfileImageUrlAsync(Guid userId, string imageUrl)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return;

        user.ProfileImageUrl = imageUrl;
        await _context.SaveChangesAsync();
    }
}
