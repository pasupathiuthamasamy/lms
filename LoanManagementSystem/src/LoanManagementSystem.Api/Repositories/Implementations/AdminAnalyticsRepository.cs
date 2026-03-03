using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories.Implementations
{
    public class AdminAnalyticsRepository : IAdminAnalyticsRepository
    {
        private readonly AppDbContext _context;

        public AdminAnalyticsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AdminManagerPerformanceDto> GetManagerPerformanceAsync(int days)
        {
            // 👉 Service layer should handle default days
            var from = DateTime.UtcNow.Date.AddDays(-(days - 1));

            // 1️⃣ Get all managers
            var managers = await _context.Users
                .AsNoTracking()
                .Where(u => u.Role == UserRole.Manager)
                .Select(u => new
                {
                    u.User_Id,
                    u.FullName,
                    u.Email,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToListAsync();

            // 2️⃣ KYC stats (Approved + Rejected in ONE query)
            var kycStats = await _context.KycDetails
                .AsNoTracking()
                .Where(k =>
                    k.VerifiedByManagerId != null &&
                    k.VerifiedAt != null &&
                    k.VerifiedAt >= from &&
                    (k.KycStatus == KycStatus.Approved || k.KycStatus == KycStatus.Rejected)
                )
                .GroupBy(k => new { k.VerifiedByManagerId, k.KycStatus })
                .Select(g => new
                {
                    ManagerId = g.Key.VerifiedByManagerId!.Value,
                    Status = g.Key.KycStatus,
                    Count = g.Count(),
                    LastAt = g.Max(x => x.VerifiedAt)
                })
                .ToListAsync();

            // 3️⃣ Loan stats (Approved + Rejected in ONE query)
            var loanStats = await _context.Loans
                .AsNoTracking()
                .Where(l =>
                    l.ApprovedByManagerId != null &&
                    l.ApprovedAt != null &&
                    l.ApprovedAt >= from &&
                    (
                        l.LoanStatus == LoanStatus.Approved
                        || l.LoanStatus == LoanStatus.Active
                        || l.LoanStatus == LoanStatus.Rejected
                    )
                )
                .GroupBy(l => new
                {
                    l.ApprovedByManagerId,
                    NormalizedStatus = l.LoanStatus == LoanStatus.Rejected
                        ? LoanStatus.Rejected
                        : LoanStatus.Approved
                })
                .Select(g => new
                {
                    ManagerId = g.Key.ApprovedByManagerId!.Value,
                    Status = g.Key.NormalizedStatus,
                    Count = g.Count(),
                    Amount = g.Sum(x => x.Principal_Amount),
                    LastAt = g.Max(x => x.ApprovedAt)
                })
                .ToListAsync();

            // 4️⃣ Convert to lookups (replaces multiple dictionaries)
            var kycLookup = kycStats.ToLookup(x => x.ManagerId);
            var loanLookup = loanStats.ToLookup(x => x.ManagerId);

            // 5️⃣ Build manager rows
            var rows = managers.Select(m =>
            {
                var kyc = kycLookup[m.User_Id];
                var loan = loanLookup[m.User_Id];

                var kycApproved = kyc.FirstOrDefault(x => x.Status == KycStatus.Approved);
                var kycRejected = kyc.FirstOrDefault(x => x.Status == KycStatus.Rejected);

                var loanApproved = loan.FirstOrDefault(x => x.Status == LoanStatus.Approved);
                var loanRejected = loan.FirstOrDefault(x => x.Status == LoanStatus.Rejected);

                var lastAction = new[]
                {
                    kycApproved?.LastAt,
                    kycRejected?.LastAt,
                    loanApproved?.LastAt,
                    loanRejected?.LastAt
                }.Max();

                return new ManagerPerformanceRowDto
                {
                    ManagerId = m.User_Id,
                    ManagerName = m.FullName,
                    Email = m.Email,
                    IsAccountActive = m.IsActive,
                    CreatedAt = m.CreatedAt,

                    KycApprovals = kycApproved?.Count ?? 0,
                    KycRejections = kycRejected?.Count ?? 0,
                    LoanApprovals = loanApproved?.Count ?? 0,
                    LoanRejections = loanRejected?.Count ?? 0,
                    ApprovedAmount = loanApproved?.Amount ?? 0m,
                    LastActionAt = lastAction
                };
            })
            .OrderByDescending(r => r.TotalActions)
            .ThenBy(r => r.ManagerName)
            .ToList();

            // 6️⃣ Pending counts (kept separate for clarity)
            var totalPendingKyc = await _context.KycDetails
                .CountAsync(k => k.KycStatus == KycStatus.Pending);

            var totalPendingLoans = await _context.Loans
                .CountAsync(l => l.LoanStatus == LoanStatus.UnderReview);

            // 7️⃣ Final DTO
            return new AdminManagerPerformanceDto
            {
                TotalManagers = managers.Count,
                TotalPendingKyc = totalPendingKyc,
                TotalPendingLoans = totalPendingLoans,
                TotalKycApprovalsWindow = rows.Sum(x => x.KycApprovals),
                TotalKycRejectionsWindow = rows.Sum(x => x.KycRejections),
                TotalLoanApprovalsWindow = rows.Sum(x => x.LoanApprovals),
                Managers = rows
            };
        }
    }
}
