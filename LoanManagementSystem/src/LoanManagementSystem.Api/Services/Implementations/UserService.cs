using System.Text.Json;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs;
using LoanManagementSystem.Core.DTOs.Loan;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Enums;
using Microsoft.AspNetCore.Hosting;

namespace LoanManagementSystem.Api.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IWebHostEnvironment _env;
        private readonly ILoanRepository _loanRepo;

        public UserService(IUserRepository repo, IWebHostEnvironment env, ILoanRepository loanRepo)
        {
            _repo = repo;
            _env = env;
            _loanRepo = loanRepo;
        }

        //Fetching UserDetails in-Profile
        public Task<UserProfileDto> GetUserProfileAsync(Guid userId)
        {
            return _repo.GetUserProfileAsync(userId);
        }

        //User can Edit the Address in Profile Section
        public async Task<bool> UpdateUserAddressAsync(Guid userId, UpdateAddressDto dto)
        {
            return await _repo.UpdateUserAddressAsync(userId, dto);
        }

        //the UserLoanCommandCenter-The ActiveLoans,Outstanding Amount,Pending Approvals
        public Task<DashboardSummaryDto> GetDashboardSummaryAsync(Guid userId)
        {
            return _repo.GetDashboardSummaryAsync(userId);
        }

        public Task<UserBasicInfoDto?> GetBasicUserInfoAsync(Guid userId)
        {
            return _repo.GetBasicUserInfoAsync(userId);
        }

        //UserLoan-Application TimeLine
        public async Task<List<UserLoanWithProgressDto>> GetUserLoanStatusesAsync(Guid userId)
        {
            var loans = await _repo.GetUserLoanStatusesAsync(userId);
            var result = new List<UserLoanWithProgressDto>();

            foreach (var item in loans)
            {
                var loanEmis = await _loanRepo.GetLoanEmisByLoanIdAsync(item.loan.LoanId);
                var payedEmisCount = loanEmis.Count(emi => emi.IsPaid);
                var totalTenure = item.loan.TenureMonths;
                var percentageCompleted =
                    totalTenure > 0 ? (decimal)payedEmisCount / totalTenure * 100 : 0;

                var mapped = MapLoanStatus(item.loan);

                result.Add(
                    new UserLoanWithProgressDto
                    {
                        LoanId = item.loan.LoanId,
                        LoanType = item.loanType.LoanName,
                        LoanAmount = item.loan.RemainingAmount,
                        TenureMonths = item.loan.TenureMonths,
                        Status = mapped.status,
                        Message = mapped.message,
                        PercentageCompleted = percentageCompleted,
                        CreatedAt = item.loan.CreatedAt,
                        DecisionAt = item.loan.ApprovedAt,
                    }
                );
            }

            return result;
        }

        //For Mapping the Status of Loan
        private (string status, string message) MapLoanStatus(Loan loan)
        {
            switch (loan.LoanStatus)
            {
                case LoanStatus.Applied:
                    return ("Applied", "Your loan application has been submitted.");

                case LoanStatus.UnderReview:
                    return ("In Progress", "Your loan is under review.");

                case LoanStatus.Approved:
                    return ("Approved", "Your loan has been approved.");

                case LoanStatus.Rejected:
                    return (
                        "Rejected",
                        string.IsNullOrEmpty(loan.ManagerRemarks)
                            ? "Loan was rejected by the bank."
                            : loan.ManagerRemarks
                    );

                case LoanStatus.Active:
                    return ("Active", "Loan is active and repayment started.");

                case LoanStatus.Closed:
                    return ("Closed", "Loan fully repaid. Thank you!");

                default:
                    return ("Unknown", "");
            }
        }

        public async Task UpdateProfileImageAsync(UpdateProfileImageDto dto)
        {
            var folderPath = Path.Combine(_env.WebRootPath, "documents", "CustomerPhoto");

            Directory.CreateDirectory(folderPath);

            var fileName = $"{dto.UserId}_CustomerPhoto.jpg";
            var filePath = Path.Combine(folderPath, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            await File.WriteAllBytesAsync(filePath, dto.FileBytes);

            var imageUrl = $"/documents/CustomerPhoto/{fileName}";

            await _repo.UpdateProfileImageUrlAsync(dto.UserId, imageUrl);
        }
    }
}
