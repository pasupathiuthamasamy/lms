using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<int>> GetTotalLoans() => await _context.Loans.CountAsync();

    public async Task<ErrorOr<int>> GetApprovedLoans() =>
        await _context.Loans.CountAsync(x =>
            x.LoanStatus == LoanManagementSystem.Core.Enums.LoanStatus.Approved
        );

    public async Task<ErrorOr<int>> GetRejectedLoans() =>
        await _context.Loans.CountAsync(x =>
            x.LoanStatus == LoanManagementSystem.Core.Enums.LoanStatus.Rejected
        );

    public async Task<ErrorOr<int>> GetActiveUsers() =>
        await _context.Loans.Select(x => x.LoanId).Distinct().CountAsync();

    public async Task<ErrorOr<int>> GetPendingLoans() =>
        await _context.Loans.CountAsync(x =>
            x.LoanStatus == LoanManagementSystem.Core.Enums.LoanStatus.UnderReview
        );

    public async Task<ErrorOr<decimal>> GetTotalLoanAmount() =>
        await _context.Loans.SumAsync(x => x.LoanAmount);

    public async Task<ErrorOr<int>> GetTotalCustomers() =>
        await _context.Users.Where(x => x.Role == UserRole.Customer).CountAsync();

    public async Task<ErrorOr<int>> GetOverdueEmisToday() =>
        await _context.RepaymentSchedules.CountAsync(x =>
            x.DueDate == DateTime.Today && x.IsPaid == false
        );

    public async Task<ErrorOr<decimal>> GetTotalDisbursedAmountIn30Days()
    {
        var startDate = DateTime.Today.AddDays(-30);
        return await _context
            .Loans.Where(x =>
                x.ApprovedAt != null
                && x.ApprovedAt >= startDate
                && x.LoanStatus != LoanStatus.Rejected
            )
            .SumAsync(x => x.LoanAmount);
    }

    public async Task<ErrorOr<int>> GetLoansApprovedRecentWeek()
    {
        var startDate = DateTime.Today.AddDays(-6);
        return await _context
            .Loans.Where(x =>
                x.ApprovedAt != null
                && x.ApprovedAt >= startDate
                && x.LoanStatus != LoanStatus.Rejected
            )
            .CountAsync();
    }

    public async Task<ErrorOr<int>> GetPendingKyc()
    {
        return await _context.KycDetails.Where(x => x.KycStatus == KycStatus.Pending).CountAsync();
    }

    public async Task<ErrorOr<List<DailyDisbursementDto>>> GetLast7DaysDisbursement()
    {
        var startDate = DateTime.Today.AddDays(-6);
        return await _context
            .Loans.Where(x =>
                x.ApprovedAt != null
                && x.ApprovedAt >= startDate
                && x.LoanStatus != LoanStatus.Rejected
            )
            .GroupBy(x => x.ApprovedAt.Value.Date)
            .Select(g => new DailyDisbursementDto
            {
                Date = g.Key,
                Amount = g.Sum(x => x.Principal_Amount),
            })
            .OrderBy(x => x.Date)
            .ToListAsync();
    }

    public async Task<ErrorOr<List<ManagerUserDto>>> GetUserList()
    {
        return await _context
            .Users.Where(x => x.Role == UserRole.Customer)
            .Select(x => new ManagerUserDto
            {
                CustomerId = x.User_Id,
                FullName = x.FullName,
                Email = x.Email,
                ProfileImageUrl = x.ProfileImageUrl,
                PanNumber = x.PanNumber,
                AadhaarNumber = x.AadhaarNumber,
                Address = x.AadhaarNumber,
                Place = x.Place,
                District = x.District,
                State = x.State,
                Pincode = x.Place,
                PostOffice = x.PostOffice,
                Phone_Number = x.Phone_Number,
                KycStatus = x.KycStatus,
                IsActive = x.IsActive,
            })
            .ToListAsync();
    }

    public async Task<ErrorOr<List<ManagerUserDto>>> GetUserSortList(string route)
    {
        var query = _context.Users.AsQueryable();

        if (route == "name-ascending")
        {
            query = query.OrderBy(x => x.FullName);
        }
        else if (route == "name-descending")
        {
            query = query.OrderByDescending(x => x.FullName);
        }

        return await query
            .Select(x => new ManagerUserDto
            {
                FullName = x.FullName,
                Email = x.Email,
                ProfileImageUrl = x.ProfileImageUrl,
                PanNumber = x.PanNumber,
                AadhaarNumber = x.AadhaarNumber,
                Address = x.AadhaarNumber,
                Place = x.Place,
                District = x.District,
                State = x.State,
                Pincode = x.Place,
                PostOffice = x.PostOffice,
                Phone_Number = x.Phone_Number,
                KycStatus = x.KycStatus,
                IsActive = x.IsActive,
            })
            .ToListAsync();
    }

    public async Task<ErrorOr<List<ManagerUserDto>>> GetUserFilterList(
        string activeRoute,
        string kycRoute
    )
    {
        var user = _context.Users.AsQueryable();

        if (!string.IsNullOrEmpty(activeRoute) && activeRoute.ToLower() != "all")
        {
            if (activeRoute.ToLower() == "active")
            {
                user = user.Where(x => x.IsActive);
            }
            else if (activeRoute.ToLower() == "inactive")
            {
                user = user.Where(x => !x.IsActive);
            }
        }

        if (!string.IsNullOrEmpty(kycRoute) && kycRoute.ToLower() != "all")
        {
            if (Enum.TryParse<KycStatus>(kycRoute, true, out var kycStatus))
            {
                user = user.Where(x => x.KycStatus == kycStatus);
            }
        }

        return await user
            .Select(x => new ManagerUserDto
            {
                FullName = x.FullName,
                Email = x.Email,
                ProfileImageUrl = x.ProfileImageUrl,
                PanNumber = x.PanNumber,
                AadhaarNumber = x.AadhaarNumber,
                Address = x.AadhaarNumber,
                Place = x.Place,
                District = x.District,
                State = x.State,
                Pincode = x.Place,
                PostOffice = x.PostOffice,
                Phone_Number = x.Phone_Number,
                KycStatus = x.KycStatus,
                IsActive = x.IsActive,
            })
            .ToListAsync();
    }

    public async Task<ErrorOr<ManagerUserDto>> GetUserDetailsByID(Guid id)
    {
        var user = await _context
            .Users.Where(x => x.User_Id == id)
            .Select(x => new ManagerUserDto
            {
                CustomerId = x.User_Id,
                FullName = x.FullName,
                Email = x.Email,
                ProfileImageUrl = x.ProfileImageUrl,
                PanNumber = x.PanNumber,
                AadhaarNumber = x.AadhaarNumber,
                Address = x.Address,
                Place = x.Place,
                District = x.District,
                State = x.State,
                Pincode = x.Pincode,
                PostOffice = x.PostOffice,
                Phone_Number = x.Phone_Number,
                KycStatus = x.KycStatus,
                IsActive = x.IsActive,
            })
            .FirstOrDefaultAsync();

        if (user is null)
        {
            return Error.NotFound("User.NotFound", "User not found");
        }

        return user;
    }

    public async Task<ErrorOr<List<KycDto>>> GetAllKycDetails(string param)
    {
        var query =
            from u in _context.Users
            join d in _context.KycDetails on u.User_Id equals d.UserId
            select new { u, d };

        if (!string.IsNullOrEmpty(param) && param != "all")
        {
            param = param.ToLower();

            if (param == "pending")
                query = query.Where(x => x.d.KycStatus == KycStatus.Pending);
            else if (param == "approved")
                query = query.Where(x => x.d.KycStatus == KycStatus.Approved);
            else if (param == "rejected")
                query = query.Where(x => x.d.KycStatus == KycStatus.Rejected);
        }

        var data = await query
            .Select(x => new
            {
                x.u.User_Id,
                x.u.FullName,
                x.u.Email,
                x.d.KycStatus,
                x.d.SubmittedAt,
            })
            .ToListAsync();

        return data
            .Select(x =>
            {
                var diff = DateTime.Now - x.SubmittedAt;
                string formatted;
                if (diff.TotalMinutes < 60)
                    formatted = $"{(int)diff.TotalMinutes}Min";
                else if (diff.TotalHours < 24)
                    formatted = $"{(int)diff.TotalHours}h";
                else if (diff.TotalDays < 30)
                    formatted = $"{(int)diff.TotalDays}d";
                else
                    formatted = $"{(int)(diff.TotalDays / 30)}m";

                return new KycDto
                {
                    User_Id = x.User_Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    KycStatus = x.KycStatus,
                    SubmittedOn = x.SubmittedAt,
                    DifferenceTime = formatted,
                };
            })
            .ToList();
    }
};
