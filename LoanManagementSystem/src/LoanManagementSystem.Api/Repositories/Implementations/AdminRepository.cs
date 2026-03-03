using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.Enums.Filters;
using LoanManagementSystem.Core.Meta;
using LoanManagementSystem.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Repositories.Implementations
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;

        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersAsync()
        {
            return await _context
                .Users.Where(x => x.Role == UserRole.Customer)
                .Select(x => new AdminCustomerDto
                {
                    CustomerId = x.User_Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Phone_Number = x.Phone_Number,
                    KycStatus = x.KycStatus,
                    IsActive = x.IsActive,
                    HasBorrowedLoan = _context.Loans.Any(l => l.UserId == x.User_Id),
                })
                .ToListAsync();
        }

        public async Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersSortedAsync(
            string route
        )
        {
            var query = _context.Users.Where(x => x.Role == UserRole.Customer).AsQueryable();

            if (route == "name-ascending")
            {
                query = query.OrderBy(x => x.FullName);
            }
            else if (route == "name-descending")
            {
                query = query.OrderByDescending(x => x.FullName);
            }

            return await query
                .Select(x => new AdminCustomerDto
                {
                    CustomerId = x.User_Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Phone_Number = x.Phone_Number,
                    KycStatus = x.KycStatus,
                    IsActive = x.IsActive,
                    HasBorrowedLoan = _context.Loans.Any(l => l.UserId == x.User_Id),
                })
                .ToListAsync();
        }

        public async Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersFilteredAsync(
            string activeRoute,
            string kycRoute
        )
        {
            var user = _context.Users.Where(x => x.Role == UserRole.Customer).AsQueryable();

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
                .Select(x => new AdminCustomerDto
                {
                    CustomerId = x.User_Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Phone_Number = x.Phone_Number,
                    KycStatus = x.KycStatus,
                    IsActive = x.IsActive,
                    HasBorrowedLoan = _context.Loans.Any(l => l.UserId == x.User_Id),
                })
                .ToListAsync();
        }

        public async Task<ErrorOr<AdminCustomerDto>> GetDashboardCustomerByIdAsync(Guid id)
        {
            var customer = await _context
                .Users.Where(x => x.Role == UserRole.Customer && x.User_Id == id)
                .Select(
                    x =>
                        new AdminCustomerDto
                        {
                            CustomerId = x.User_Id,
                            FullName = x.FullName,
                            Email = x.Email,
                            Phone_Number = x.Phone_Number,
                            KycStatus = x.KycStatus,
                            IsActive = x.IsActive,
                            HasBorrowedLoan = _context.Loans.Any(l => l.UserId == x.User_Id),
                        }
                )
                .FirstOrDefaultAsync();

            if (customer is null)
            {
                return Error.NotFound("Customer.NotFound", "Customer not found");
            }

            return customer;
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

        public async Task<ErrorOr<KycStatsDto>> GetKycStats()
        {
            int approvedKyc = await _context.KycDetails.CountAsync(x => x.KycStatus == KycStatus.Approved);
            int rejectedKyc = await _context.KycDetails.CountAsync(x => x.KycStatus == KycStatus.Rejected);
            int pendingKyc = await _context.KycDetails.CountAsync(x => x.KycStatus == KycStatus.Pending);

            return new KycStatsDto
            {
                ApprovedKycCount = approvedKyc,
                PendingKycCount = pendingKyc,
                RejectedKycCount = rejectedKyc,
            };
        }

        public async Task<ErrorOr<UserLoanDetailsDto>> AllCustomerLoans(Guid id)
        {
            var loans = await _context
                .Loans.Where(l => l.UserId == id)
                .Select(l => new LoanManagementSystem.Core.DTOs.Manager.LoanDetailsDto
                {
                    LoanId = l.LoanId,
                    LoanType = l.LoanType.LoanName,
                    LoanStatus = l.LoanStatus,
                })
                .ToListAsync();

            if (!loans.Any())
                return Error.NotFound("Loans.NotFound", "No loans found");

            return new UserLoanDetailsDto
            {
                CountOfActiveLoans = loans.Count(l => l.LoanStatus == LoanStatus.Active),
                CountOfApprovedLoan = loans.Count(l => l.LoanStatus == LoanStatus.Approved),
                CountOfRejectedLoan = loans.Count(l => l.LoanStatus == LoanStatus.Rejected),
                CountOfClosedLoan = loans.Count(l => l.LoanStatus == LoanStatus.Closed),
                ListOfLoans = loans,
            };
        }

        public async Task<PagedResult<Loan>> GetAllLoansAsync(
            LoanListFilterDto filter,
            PaginationDto paginationParams
        )
        {
            var query = _context
                .Loans.Include(x => x.User)
                .Include(x => x.LoanType)
                .AsNoTracking()
                .AsQueryable();
            if (!string.IsNullOrEmpty(filter.SearchTerm))
                query = query.Where(x =>
                    x.User.FullName.Contains(filter.SearchTerm) || x.User.Email.Contains(filter.SearchTerm)
                );
            if (filter.LoanStatus.HasValue)
            {
                query = query.Where(x => x.LoanStatus == filter.LoanStatus.Value);
            }
            if (filter.SortBy.HasValue)
            {
                query = filter.SortBy.Value switch
                {
                    LoanSortBy.CreatedAt => query.OrderByDescending(x => x.CreatedAt),
                    LoanSortBy.LoanAmount => query.OrderByDescending(x => x.LoanAmount),
                    _ => query,
                };
            }
            if (!filter.SortDescending)
            {
                query = query.Reverse();
            }

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / paginationParams.PageSize);

            query = query
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize);

            return new PagedResult<Loan>(
                items: await query.ToListAsync(),
                meta: new PaginationMeta
                {
                    TotalItems = totalItems,
                    Page = paginationParams.PageNumber,
                    PageSize = paginationParams.PageSize,
                    TotalPages = totalPages,
                }
            );
        }

        public async Task<Loan?> GetLoanByIdAsync(Guid loanId)
        {
            return await _context.Loans.AsNoTracking().FirstOrDefaultAsync(l => l.LoanId == loanId);
        }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.User_Id == userId);
        }

        public async Task<List<Document>> GetDocumentsByLoanIdAsync(Guid loanId)
        {
            return await _context.Documents.AsNoTracking().Where(d => d.LoanId == loanId).ToListAsync();
        }

        public async Task<List<Document>> GetDocumentsByUserIdAsync(Guid userId)
        {
            return await _context
                .Documents.AsNoTracking()
                .Where(d =>
                    d.UserId == userId
                    && (d.DocumentType == DocumentType.AadhaarCard || d.DocumentType == DocumentType.PanCard)
                )
                .ToListAsync();
        }

        public async Task<LoanType?> GetLoanTypeByIdAsync(Guid loanTypeId)
        {
            return await _context
                .LoanTypes.AsNoTracking()
                .FirstOrDefaultAsync(x => x.LoanTypeId == loanTypeId);
        }

        public async Task<bool> UpdateLoanTypeInterestAsync(Guid loanTypeId, decimal newInterest)
        {
            var loanType = await _context.LoanTypes.FirstOrDefaultAsync(x => x.LoanTypeId == loanTypeId);
            if (loanType == null)
                return false;

            loanType.Interest = newInterest;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
