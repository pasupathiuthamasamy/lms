using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Common;
using LoanManagementSystem.Core.DTOs.LoanType;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.Results;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Services.Implementations
{
    public class ManagerService : IManagerService
    {
        private readonly IDashboardRepository repository;
        private readonly IManagerKycRepository repo;
        private readonly IManagerRepository _managerRepository;
        private readonly IPaymentService _paymentService;
        private readonly IWebHostEnvironment _env;
        private readonly ILoanRepository _loanRepo;

        public ManagerService(
            IDashboardRepository _repository,
            IManagerKycRepository _repo,
            IManagerRepository managerRepository,
            ILoanRepository loanRepo,
            IWebHostEnvironment env,
            IPaymentService paymentService
        )
        {
            repository = _repository;
            repo = _repo;
            _managerRepository = managerRepository;
            _loanRepo = loanRepo;
            _env = env;
            _paymentService = paymentService;
        }

        public async Task<ErrorOr<DashboardStatsDto>> GetDashboardStatsDtoAsync()
        {
            var totalLoans = await repository.GetTotalLoans();
            if (totalLoans.IsError)
                return totalLoans.Errors;

            var pendingLoans = await repository.GetPendingLoans();
            if (pendingLoans.IsError)
                return pendingLoans.Errors;

            var activeLoans = await repository.GetActiveUsers();
            if (activeLoans.IsError)
                return activeLoans.Errors;

            var approvedLoans = await repository.GetApprovedLoans();
            if (approvedLoans.IsError)
                return approvedLoans.Errors;

            var rejectedLoans = await repository.GetRejectedLoans();
            if (rejectedLoans.IsError)
                return rejectedLoans.Errors;

            var totalAmount = await repository.GetTotalLoanAmount();
            if (totalAmount.IsError)
                return totalAmount.Errors;

            var overdue = await repository.GetOverdueEmisToday();
            if (overdue.IsError)
                return overdue.Errors;

            var customers = await repository.GetTotalCustomers();
            if (customers.IsError)
                return customers.Errors;

            var last30Days = await repository.GetTotalDisbursedAmountIn30Days();
            if (last30Days.IsError)
                return last30Days.Errors;

            var last7Days = await repository.GetLast7DaysDisbursement();
            if (last7Days.IsError)
                return last7Days.Errors;

            var recentWeek = await repository.GetLoansApprovedRecentWeek();
            if (recentWeek.IsError)
                return recentWeek.Errors;

            var pendingKyc = await repository.GetPendingKyc();
            if (pendingKyc.IsError)
                return pendingKyc.Errors;

            var stat = new DashboardStatsDto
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
            };

            return stat;
        }

        public async Task<ErrorOr<List<ManagerUserDto>>> GetFilterUserListAsync(
            string Route1,
            string Route2
        )
        {
            return await repository.GetUserFilterList(Route1, Route2);
        }

        public async Task<ErrorOr<List<KycDto>>> GetKycDetailsAsync(string param)
        {
            return await repository.GetAllKycDetails(param);
        }

        public async Task<ErrorOr<KycDetailsDto>> GetKycDetailsByUserIdAsync(Guid id)
        {
            return await repo.GetAllKycDetailsByUserID(id);
        }

        public async Task<ErrorOr<KycStatsDto>> GetKycStatistics()
        {
            return await repo.GetKycStats();
        }

        public async Task<ErrorOr<List<ManagerUserDto>>> GetSortedUserListAsync(string Route)
        {
            return await repository.GetUserSortList(Route);
        }

        public async Task<ErrorOr<List<ManagerUserDto>>> GetUserDetailsAsync()
        {
            return await repository.GetUserList();
        }

        public async Task<ErrorOr<ManagerUserDto>> GetUserDetailsByIdAsync(Guid id)
        {
            return await repository.GetUserDetailsByID(id);
        }

        public async Task<ErrorOr<PagedResult<LoanListDetailsDto>>> GetAllLoansAsync(
            LoanListFilterDto filter,
            PaginationDto paginationParams
        )
        {
            var loans = await _managerRepository.GetAllLoansAsync(filter, paginationParams);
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

        public async Task<ErrorOr<string>> ApproveKycAsync(Guid id, Guid Managerid)
        {
            return await repo.ApproveKyc(id, Managerid);
        }

        public async Task<ErrorOr<string>> RejectKycAsync(Guid id, Guid Managerid, string remarks)
        {
            return await repo.RejectKycAsync(id, Managerid, remarks);
        }

        /// <summary>
        /// Retrieves detailed information about a specific loan for managerial review, including associated user details, loan
        /// type information, and related documents. This method is designed to provide a comprehensive view of the loan for managers to make informed decisions.
        /// </summary>
        public async Task<ErrorOr<LoanManagerViewDto>> GetLoanForManagerAsync(Guid loanId)
        {
            var loan = await _managerRepository.GetLoanByIdAsync(loanId);
            if (loan is null)
                return Error.NotFound("Loan.NotFound", "Loan not found");
 
            var user = await _managerRepository.GetUserByIdAsync(loan.UserId);
            if (user is null)
                return Error.NotFound("User.NotFound", "User associated with loan not found");
 
            var loanType = await _managerRepository.GetLoanTypeByIdAsync(loan.LoanTypeId);
            if (loanType is null)
                return Error.NotFound("LoanType.NotFound", "Loan type not found");
 
            var loanDocs = await _managerRepository.GetDocumentsByLoanIdAsync(loanId);
            var kycDocs = await _managerRepository.GetDocumentsByUserIdAsync(loan.UserId);
 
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

        public async Task<ErrorOr<string>> VerifyDocumentAsync(VerifyDocumentDto dto)
        {
            var document = await _managerRepository.GetByIdAsync(dto.DocumentId);

            if (document == null)
                return Error.NotFound("Document.NotFound", "Document not found");

            document.VerificationStatus = VerificationStatus.Approved;
            document.VerifiedByManagerId = dto.VerifiedByManagerId;
            document.VerifiedAt = DateTime.UtcNow;
            document.UpdatedAt = DateTime.UtcNow;

            await _managerRepository.UpdateAsync(document);

            return "Document verified successfully.";
        }

        public async Task<ErrorOr<string>> ApproveLoanAsync(
            Guid loanId,
            Guid managerId,
            LoanApproveDto loanApproveDto
        )
        {
            var loan = await _managerRepository.GetLoanByIdAsync(loanId);
            if (loan is null)
                return Error.NotFound("Loan.NotFound", "Loan not found");

            if (loan.LoanStatus == LoanStatus.Approved)
                return Error.Conflict("Loan.AlreadyApproved", "Loan is already approved");

            if (loan.LoanStatus == LoanStatus.Rejected)
                return Error.Conflict("Loan.AlreadyRejected", "Loan is already rejected");

            if (loan.LoanStatus != LoanStatus.Applied && loan.LoanStatus != LoanStatus.UnderReview)
                return Error.Conflict(
                    "Loan.InvalidStatus",
                    "Only loans with status 'Applied' or 'UnderReview' can be approved"
                );

            var documents = await _managerRepository.GetDocumentsByLoanIdAsync(loanId);
            if (documents.Any(doc => doc.VerificationStatus != VerificationStatus.Approved))
                return Error.Conflict(
                    "Loan.DocumentsNotVerified",
                    "All documents must be verified before approving the loan"
                );

            loan.LoanStatus = LoanStatus.Approved;
            loan.ApprovedByManagerId = managerId;
            loan.ApprovedAt = DateTime.UtcNow;
            await _managerRepository.UpdateAsync(loan);

            var isLoanStatusUpdated = await _loanRepo.UpdateLoanStatusAsync(
                loanId,
                LoanStatus.Approved
            );

            if (!isLoanStatusUpdated)
                return Error.Failure(
                    "LoanStatus.UpdateFailed",
                    "Failed to update loan status to Active"
                );

            var generatedEmiResponse = await _paymentService.GenerateEmiAsync(
                loanId,
                loanApproveDto.EmiStartDate
            );
            if (generatedEmiResponse.IsError)
                return generatedEmiResponse;

            return "Loan approved and EMI generated successfully.";
        }

        public async Task<ErrorOr<string>> RejectLoanAsync(
            Guid loanId,
            Guid managerId,
            string remarks
        )
        {
            var loan = await _managerRepository.GetLoanByIdAsync(loanId);
            if (loan is null)
                return Error.NotFound("Loan.NotFound", "Loan not found");

            if (loan.LoanStatus == LoanStatus.Rejected)
                return Error.Conflict("Loan.AlreadyRejected", "Loan is already rejected");

            if (loan.LoanStatus == LoanStatus.Approved)
                return Error.Conflict("Loan.AlreadyApproved", "Loan is already approved");

            if (loan.LoanStatus != LoanStatus.Applied && loan.LoanStatus != LoanStatus.UnderReview)
                return Error.Conflict(
                    "Loan.InvalidStatus",
                    "Only loans with status 'Applied' or 'UnderReview' can be rejected"
                );

            loan.LoanStatus = LoanStatus.Rejected;
            loan.ManagerRemarks = remarks;
            // store who rejected the loan so it shows up in manager statistics
            loan.ApprovedByManagerId = managerId;
            loan.ApprovedAt = DateTime.UtcNow;
            await _managerRepository.UpdateAsync(loan);

            return "Loan rejected successfully.";
        }

        public async Task<ErrorOr<UserLoanDetailsDto>> GetAllTheUserLoanDetailsById(Guid id)
        {
            return await repo.AllCustomerLoans(id);
        }
       public async Task<ErrorOr<ManagerProfileDto>>  GetManagerProfileAsync(Guid id)
        {
            return await repo.GetManagerProfile(id);
        }
        public async Task<List<ActivityDto>> GetRecentActivities(Guid managerId)
        {
            return await repo.GetRecentActivitiesAsync(managerId);
        }

        
    }
}
