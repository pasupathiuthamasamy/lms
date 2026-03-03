using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Security.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Admin;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.LoanType;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.Results;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IAdminAnalyticsRepository _adminAnalyticsRepository;
        private readonly IAdminManagerRepository _adminManagerRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAdminRepository _adminRepository;

        private readonly IAdminOverviewRepository _adminoverview;
        private readonly IWebHostEnvironment _env;

        public AdminService(
            IAdminAnalyticsRepository adminAnalyticsRepository,
            IAdminManagerRepository adminManagerRepository,
            IPasswordHasher passwordHasher,
            IAdminRepository adminRepository,
            IWebHostEnvironment env,
            IAdminOverviewRepository adminoverview
        )
        {
            _adminAnalyticsRepository = adminAnalyticsRepository;
            _adminManagerRepository = adminManagerRepository;
            _passwordHasher = passwordHasher;
            _adminRepository = adminRepository;
            _env = env;
            _adminoverview = adminoverview;
        }

    public async Task<AdminManagerPerformanceDto> GetManagerPerformanceAsync(int days)
        {
            
            if (days <= 0)
                days = 7;

            return await _adminAnalyticsRepository.GetManagerPerformanceAsync(days);
        }

        public async Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersAsync()
        {
            return await _adminRepository.GetDashboardCustomersAsync();
        }

        public async Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersSortedAsync(
            string route
        )
        {
            return await _adminRepository.GetDashboardCustomersSortedAsync(route);
        }

        public async Task<ErrorOr<List<AdminCustomerDto>>> GetDashboardCustomersFilteredAsync(
            string activeRoute,
            string kycRoute
        )
        {
            return await _adminRepository.GetDashboardCustomersFilteredAsync(activeRoute, kycRoute);
        }

        public async Task<ErrorOr<AdminCustomerDto>> GetDashboardCustomerByIdAsync(Guid id)
        {
            return await _adminRepository.GetDashboardCustomerByIdAsync(id);
        }

        public async Task<ErrorOr<DashboardStatsDto>> GetDashboardOverviewAsync()
        {
            var totalLoans = await _adminoverview.GetTotalLoans();
            if (totalLoans.IsError)
                return totalLoans.Errors;

            var pendingLoans = await _adminoverview.GetPendingLoans();
            if (pendingLoans.IsError)
                return pendingLoans.Errors;

            var activeLoans = await _adminoverview.GetActiveUsers();
            if (activeLoans.IsError)
                return activeLoans.Errors;

            var approvedLoans = await _adminoverview.GetApprovedLoans();
            if (approvedLoans.IsError)
                return approvedLoans.Errors;

            var rejectedLoans = await _adminoverview.GetRejectedLoans();
            if (rejectedLoans.IsError)
                return rejectedLoans.Errors;

            var totalAmount = await _adminoverview.GetTotalLoanAmount();
            if (totalAmount.IsError)
                return totalAmount.Errors;

            var overdue = await _adminoverview.GetOverdueEmisToday();
            if (overdue.IsError)
                return overdue.Errors;

            var customers = await _adminoverview.GetTotalCustomers();
            if (customers.IsError)
                return customers.Errors;

            var last30Days = await _adminoverview.GetTotalDisbursedAmountIn30Days();
            if (last30Days.IsError)
                return last30Days.Errors;

            var last7Days = await _adminoverview.GetLast7DaysDisbursement();
            if (last7Days.IsError)
                return last7Days.Errors;

            var recentWeek = await _adminoverview.GetLoansApprovedRecentWeek();
            if (recentWeek.IsError)
                return recentWeek.Errors;

            var pendingKyc = await _adminoverview.GetPendingKyc();
            if (pendingKyc.IsError)
                return pendingKyc.Errors;
            
            var pendingLoansLast7Days = await _adminoverview.GetPendingLoansLast7Days();
            if (pendingLoansLast7Days.IsError)
                return pendingLoansLast7Days.Errors;

            var approvedLoansLast7Days = await _adminoverview.GetApprovedLoansLast7Days();
            if (approvedLoansLast7Days.IsError)
                return approvedLoansLast7Days.Errors;

            var rejectedLoansLast7Days = await _adminoverview.GetRejectedLoansLast7Days();
            if (rejectedLoansLast7Days.IsError)
                return rejectedLoansLast7Days.Errors;

            return new DashboardStatsDto
            {
                TotalLoans = totalLoans.Value,
                PendingLoan = pendingLoans.Value,
                ActiveLoan = activeLoans.Value,
                ApprovedLoan = approvedLoans.Value,
                RejectedLoan = rejectedLoans.Value,
                TotalDisbursedAmount = totalAmount.Value,
                TotalOverDueEmiToday = overdue.Value,
                TotalCustomers = customers.Value,
                TotalDisbursedAmountIn30Days = last30Days.Value,
                Last7DaysDisbursement = last7Days.Value,
                LoansApprovedRecentWeek = recentWeek.Value,
                PendingKyc = pendingKyc.Value,
                PendingLoanLast7Days = pendingLoansLast7Days.Value,
                ApprovedLoanLast7Days = approvedLoansLast7Days.Value,
                RejectedLoanLast7Days = rejectedLoansLast7Days.Value,
            };
        }

        public Task<ErrorOr<List<KycDto>>> GetKycDetailsAsync(string param)
        {
            return _adminRepository.GetAllKycDetails(param);
        }

        public Task<ErrorOr<KycStatsDto>> GetKycStatisticsAsync()
        {
            return _adminRepository.GetKycStats();
        }

        public async Task<ErrorOr<PagedResult<LoanListDetailsDto>>> GetLoansAsync(
            LoanListFilterDto filter,
            PaginationDto paginationParams
        )
        {
            var loans = await _adminRepository.GetAllLoansAsync(filter, paginationParams);
            var loanList = loans
                .Items.Select(loan => new LoanListDetailsDto
                {
                    LoanId = loan.LoanId,
                    UserFullName = loan.User.FullName,
                    Amount = loan.Principal_Amount,
                    TenureMonths = loan.TenureMonths,
                    InterestRate = loan.InterestRate,
                    LoanStatus = loan.LoanStatus,
                    LoanType = loan.LoanType.LoanName,
                    CreatedAt = loan.CreatedAt,
                })
                .ToList();

            return new PagedResult<LoanListDetailsDto>(items: loanList, meta: loans.Meta);
        }

        public async Task<ErrorOr<LoanManagerViewDto>> GetLoanByIdAsync(Guid loanId)
        {
            var loan = await _adminRepository.GetLoanByIdAsync(loanId);
            if (loan is null)
                return Error.NotFound("Loan.NotFound", "Loan not found");

            var user = await _adminRepository.GetUserByIdAsync(loan.UserId);
            if (user is null)
                return Error.NotFound("User.NotFound", "User associated with loan not found");

            var loanType = await _adminRepository.GetLoanTypeByIdAsync(loan.LoanTypeId);
            if (loanType is null)
                return Error.NotFound("LoanType.NotFound", "Loan type not found");

            var loanDocs = await _adminRepository.GetDocumentsByLoanIdAsync(loanId);
            var kycDocs = await _adminRepository.GetDocumentsByUserIdAsync(loan.UserId);
            var allDocs = loanDocs.Concat(kycDocs).DistinctBy(d => d.DocumentId);

            var documentDtos = new List<DocumentViewDto>();

            foreach (var doc in allDocs)
            {
                var physicalPath = Path.Combine(
                    _env.WebRootPath,
                    doc.DocumentUrl.TrimStart('/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString())
                );

                if (!File.Exists(physicalPath))
                    continue;

                documentDtos.Add(
                    new DocumentViewDto
                    {
                        DocumentId = doc.DocumentId,
                        DocumentType = doc.DocumentType,
                        VerificationStatus = doc.VerificationStatus,
                        FileName = Path.GetFileName(physicalPath),
                        FileBytes = await File.ReadAllBytesAsync(physicalPath),
                    }
                );
            }
            return new LoanManagerViewDto
            {
                Loan = new LoanDto
                {
                    LoanId = loan.LoanId,
                    UserId = loan.UserId,
                    LoanTypeId = loan.LoanTypeId,
                    LoanAmount = loan.LoanAmount,
                    InterestRate = loan.InterestRate,
                    PrincipalAmount = loan.Principal_Amount,
                    InterestAmount = loan.InterestAmount,
                    RemainingAmount = loan.RemainingAmount,
                    TenureMonths = loan.TenureMonths,
                    CreditScoreAtApproval = loan.CreditScoreAtApproval,
                    LoanStatus = loan.LoanStatus,
                    CreatedAt = loan.CreatedAt,
                },
                User = new UserSummaryDto
                {
                    UserId = user.User_Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.Phone_Number,
                    DateOfBirth = user.DateOfBirth,
                    IsKycCompleted = user.IsKycCompleted,
                },
                LoanType = new LoanTypeResponseDto
                {
                    LoanTypeId = loanType.LoanTypeId,
                    LoanName = loanType.LoanName,
                    Description = loanType.Description,
                    Interest = loanType.Interest,
                    Eligibility = loanType.Eligibility,
                    DocumentsRequired = loanType.DocumentsRequired,
                },
                Documents = documentDtos,
            };
        }

        public Task<ErrorOr<ManagerUserDto>> GetCustomerProfileAsync(Guid id)
        {
            return _adminRepository.GetUserDetailsByID(id);
        }

        public Task<ErrorOr<UserLoanDetailsDto>> GetCustomerLoanSummaryAsync(Guid id)
        {
            return _adminRepository.AllCustomerLoans(id);
        }

        public async Task<ErrorOr<PagedResult<AdminManagerDto>>> GetManagersAsync(
            PaginationDto pagination
        )
        {
            var (managers, meta) = await _adminManagerRepository.GetAllManagersAsync(pagination);

            var items = managers
                .Select(m => new AdminManagerDto
                {
                    ManagerId = m.User_Id,
                    FullName = m.FullName,
                    Email = m.Email,
                    PhoneNumber = m.Phone_Number,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                })
                .ToList();

            return new PagedResult<AdminManagerDto>(items: items, meta: meta);
        }

        public async Task<ErrorOr<AdminManagerDetailDto>> GetManagerDetailAsync(Guid managerId)
        {
            var manager = await _adminManagerRepository.GetManagerByIdAsync(managerId);

            if (manager is null)
                return Error.NotFound("Manager.NotFound", "Manager not found");

            return new AdminManagerDetailDto
            {
                ManagerId = manager.User_Id,
                FullName = manager.FullName,
                Email = manager.Email,
                PhoneNumber = manager.Phone_Number,
                ProfileImageUrl = manager.ProfileImageUrl,
                DateOfBirth = manager.DateOfBirth,
                Address = manager.Address,
                Place = manager.Place,
                District = manager.District,
                State = manager.State,
                Pincode = manager.Pincode,
                IsActive = manager.IsActive,
                CreatedAt = manager.CreatedAt,
            };
        }

        public async Task<ErrorOr<AdminManagerDto>> CreateManagerAsync(CreateManagerDto dto)
        {
            var exists = await _adminManagerRepository.ExistsByEmailAsync(dto.Email);
            if (exists)
                return Error.Conflict(
                    "Manager.AlreadyExists",
                    "A user with this email already exists"
                );

            var manager = new User
            {
                User_Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                Phone_Number = dto.PhoneNumber,
                Role = UserRole.Manager,
                CreatedAt = DateTime.UtcNow,
            };

            await _adminManagerRepository.AddManagerAsync(manager);
            await _adminManagerRepository.SaveChangesAsync();

            return new AdminManagerDto
            {
                ManagerId = manager.User_Id,
                FullName = manager.FullName,
                Email = manager.Email,
                PhoneNumber = manager.Phone_Number,
                IsActive = manager.IsActive,
                CreatedAt = manager.CreatedAt,
            };
        }

        public async Task<ErrorOr<AdminManagerDto>> UpdateManagerAsync(
            Guid managerId,
            UpdateManagerDto dto
        )
        {
            var manager = await _adminManagerRepository.GetManagerByIdAsync(managerId);
            if (manager is null)
                return Error.NotFound("Manager.NotFound", "Manager not found");

            if (dto.Email is not null)
            {
                var emailTaken = await _adminManagerRepository.ExistsByEmailExcludingAsync(
                    dto.Email,
                    managerId
                );
                if (emailTaken)
                    return Error.Conflict(
                        "Manager.EmailConflict",
                        "A user with this email already exists"
                    );
            }

            manager.FullName = dto.FullName ?? manager.FullName;
            manager.Email = dto.Email ?? manager.Email;
            manager.Phone_Number = dto.PhoneNumber ?? manager.Phone_Number;
            manager.UpdatedAt = DateTime.UtcNow;

            _adminManagerRepository.UpdateManager(manager);
            await _adminManagerRepository.SaveChangesAsync();

            return new AdminManagerDto
            {
                ManagerId = manager.User_Id,
                FullName = manager.FullName,
                Email = manager.Email,
                PhoneNumber = manager.Phone_Number,
                IsActive = manager.IsActive,
                CreatedAt = manager.CreatedAt,
            };
        }

        public async Task<ErrorOr<AdminManagerDto>> SoftDeleteManagerAsync(Guid managerId)
        {
            var manager = await _adminManagerRepository.GetManagerByIdAsync(managerId);
            if (manager is null)
                return Error.NotFound("Manager.NotFound", "Manager not found");

            if (!manager.IsActive)
                return Error.Conflict("Manager.AlreadyDeleted", "Manager is already deactivated");

            manager.IsActive = false;
            manager.UpdatedAt = DateTime.UtcNow;

            _adminManagerRepository.UpdateManager(manager);
            await _adminManagerRepository.SaveChangesAsync();

            return new AdminManagerDto
            {
                ManagerId = manager.User_Id,
                FullName = manager.FullName,
                Email = manager.Email,
                PhoneNumber = manager.Phone_Number,
                IsActive = manager.IsActive,
                CreatedAt = manager.CreatedAt,
            };
        }

        public Task<bool> UpdateLoanTypeInterestAsync(
            Guid loanTypeId,
            UpdateLoanInterestDto request
        )
        {
            return _adminRepository.UpdateLoanTypeInterestAsync(loanTypeId, request.NewInterest);
        }
    }
}
