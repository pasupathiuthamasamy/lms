using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Payment;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;
        private readonly ILoanRepository _loanRepo;
        private readonly AppDbContext _context;

        public PaymentService(
            IPaymentRepository repo,
            ILoanRepository loanRepo,
            AppDbContext context
        )
        {
            _repo = repo;
            _loanRepo = loanRepo;
            _context = context;
        }

        public async Task<ErrorOr<string>> GenerateEmiAsync(Guid loanId, DateTime? emiStartDate)
        {
            var loan = await _loanRepo.GetLoanByIdAsync(loanId);

            if (loan == null)
                return Error.NotFound("Loan.NotFound", "Loan not found");

            var existingSchedule = await _repo.GetScheduleByLoanIdAsync(loanId);
            if (existingSchedule.Any())
                return Error.Conflict(
                    "EMI.AlreadyGenerated",
                    "EMI already generated for this loan"
                );

            decimal P = loan.Principal_Amount;
            decimal annualRate = loan.InterestRate;
            int N = loan.TenureMonths;

            decimal R = annualRate / 12 / 100;

            decimal EMI =
                P
                * R
                * (decimal)Math.Pow((double)(1 + R), N)
                / ((decimal)Math.Pow((double)(1 + R), N) - 1);

            var schedules = new List<RepaymentSchedule>();
            decimal remainingPrincipal = P;

            DateTime today = DateTime.UtcNow;
            DateTime firstDueDate = new DateTime(
                today.Year,
                today.Month,
                8,
                0,
                0,
                0,
                DateTimeKind.Utc
            ).AddMonths(2);

            if (loan.LoanType?.LoanName == "Education Loan")
                firstDueDate = new DateTime(
                    emiStartDate.HasValue ? emiStartDate.Value.Year : today.Year,
                    emiStartDate.HasValue ? emiStartDate.Value.Month : today.Month,
                    8,
                    0,
                    0,
                    0,
                    DateTimeKind.Utc
                ).AddMonths(6);

            DateTime dueDate = firstDueDate;

            for (int i = 1; i <= N; i++)
            {
                decimal interest = remainingPrincipal * R;
                decimal principal = EMI - interest;

                schedules.Add(
                    new RepaymentSchedule
                    {
                        Scheduled_Id = Guid.NewGuid(),
                        LoanId = loanId,
                        EMI_Num = i,
                        DueDate = dueDate,
                        EmiAmount = Math.Round(EMI, 2),
                        PrincipalAmount = Math.Round(principal, 2),
                        InterestAmount = Math.Round(interest, 2),
                        IsPaid = false,
                    }
                );

                remainingPrincipal -= principal;
                dueDate = dueDate.AddMonths(1);
            }

            await _repo.AddRepaymentSchedulesAsync(schedules);
            await _repo.SaveChangesAsync();

            return "EMI schedule generated successfully";
        }

        public async Task<List<PaymentResponseDto>> GetEmiScheduleAsync(Guid loanId)
        {
            var schedules = await _repo.GetScheduleByLoanIdAsync(loanId);

            return schedules
                .Select(x => new PaymentResponseDto
                {
                    LoanId = x.LoanId,
                    EmiNumber = x.EMI_Num,
                    DueDate = x.DueDate,
                    EmiAmount = x.EmiAmount,
                    PrincipalAmount = x.PrincipalAmount,
                    InterestAmount = x.InterestAmount,
                    IsPaid = x.IsPaid,
                })
                .ToList();
        }

        public async Task<List<EmiWithFineResponseDto>> GetEmiScheduleWithFineAsync(Guid loanId)
        {
            return await _repo.GetEmiScheduleWithFineAsync(loanId);
        }

        public async Task<ErrorOr<string>> PayEmiAsync(PayEmiRequestDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var loan = await _repo.GetLoanByIdAsync(dto.LoanId);

                if (loan == null)
                    return Error.NotFound("Loan.NotFound", "The specified loan does not exist.");

                if (loan.LoanStatus != LoanStatus.Active)
                    return Error.Validation(
                        "Loan.NotActive",
                        "EMI payment is allowed only for active loans."
                    );

                if (loan.NPA)
                    return Error.Validation(
                        "Loan.NPA",
                        "This loan is marked as NPA. Please contact support."
                    );

                var schedule = await _repo.GetScheduleByIdAsync(dto.ScheduleId);

                if (schedule == null)
                    return Error.NotFound(
                        "EMI.NotFound",
                        "The requested EMI schedule was not found."
                    );

                if (schedule.LoanId != dto.LoanId)
                    return Error.Validation(
                        "EMI.InvalidLoan",
                        "The EMI does not belong to the specified loan."
                    );

                if (schedule.IsPaid)
                    return Error.Validation(
                        "EMI.AlreadyPaid",
                        $"EMI number {schedule.EMI_Num} has already been paid on {schedule.PaidAt?.ToString("dd-MM-yyyy")}."
                    );

                var allSchedules = await _repo.GetScheduleByLoanIdAsync(dto.LoanId);

                var previousUnpaid = allSchedules
                    .Where(x => x.EMI_Num < schedule.EMI_Num && !x.IsPaid)
                    .Any();

                if (previousUnpaid)
                    return Error.Validation(
                        "EMI.PreviousUnpaid",
                        $"Please clear all previous EMIs before paying EMI number {schedule.EMI_Num}."
                    );

                var today = DateTime.UtcNow.Date;

                var paymentDate = DateTime.UtcNow;
                int delayDays = 0;

                if (paymentDate.Date > schedule.DueDate.Date)
                {
                    delayDays = (paymentDate.Date - schedule.DueDate.Date).Days;
                }

                var payment = new Payment
                {
                    PaymentId = Guid.NewGuid(),
                    LoanId = dto.LoanId,
                    Scheduled_Id = schedule.Scheduled_Id,
                    Amount = schedule.EmiAmount,
                    PaymentStatus = PaymentStatus.Success,
                    PaymentDate = paymentDate,
                    DelayDays = delayDays,
                };

                await _repo.AddPaymentAsync(payment);

                schedule.IsPaid = true;
                schedule.PaidAt = paymentDate;

                _repo.UpdateRepaymentSchedule(schedule);

                var overdue = await _repo.GetActiveOverdueByScheduleIdAsync(schedule.Scheduled_Id);

                if (overdue != null)
                {
                    overdue.IsActive = false;
                    overdue.Status = LoanOverduePaymentStatus.Paid;
                    overdue.UpdatedOn = DateTime.UtcNow;

                    _repo.UpdateLoanOverdue(overdue);
                }

                loan.RemainingAmount -= schedule.EmiAmount;

                if (loan.RemainingAmount < 0)
                    loan.RemainingAmount = 0;

                var remainingEmis = allSchedules
                    .Where(x => !x.IsPaid && x.Scheduled_Id != schedule.Scheduled_Id)
                    .Any();

                if (!remainingEmis)
                {
                    loan.LoanStatus = LoanStatus.Closed;
                }

                var overdueEmis = allSchedules
                    .Where(x => !x.IsPaid && (today - x.DueDate.Date).Days > 90)
                    .Count();

                if (overdueEmis >= 1)
                {
                    loan.NPA = true;
                }

                _repo.UpdateLoan(loan);

                await _repo.SaveChangesAsync();
                await transaction.CommitAsync();

                return $"EMI number {schedule.EMI_Num} paid successfully.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return Error.Failure(
                    "EMI.PaymentFailed",
                    "An unexpected error occurred while processing the EMI payment."
                );
            }
        }
    }
}
