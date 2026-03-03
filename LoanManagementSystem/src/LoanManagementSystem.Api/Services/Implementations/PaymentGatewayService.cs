using ErrorOr;
using LoanManagementSystem.Api.Payments;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.PaymentGateway;
using Razorpay.Api;

namespace LoanManagementSystem.Api.Services.Implementations;

public class PaymentGatewayService : IPaymentGatewayService
{
    private readonly IRazorpayService _razorpayService;
    private readonly IPaymentRepository _paymentRepository;

    public PaymentGatewayService(
        IRazorpayService razorpayService,
        IPaymentRepository paymentRepository
    )
    {
        _razorpayService = razorpayService;
        _paymentRepository = paymentRepository;
    }

    public async Task<ErrorOr<Order>> CreateOrderAsync(CreatePaymentDto payment)
    {
        var emiSchedule = await _paymentRepository.GetRepaymentScheduleByIdAsync(
            payment.RepaymentScheduleId
        );
        if (emiSchedule is null)
            return Error.NotFound("EMI.NotFound", "The requested EMI schedule was not found.");

        if (emiSchedule.IsPaid)
            return Error.Validation(
                "EMI.AlreadyPaid",
                $"EMI number {emiSchedule.EMI_Num} has already been paid on {emiSchedule.PaidAt?.ToString("dd-MM-yyyy")}."
            );

        var loan = await _paymentRepository.GetLoanByIdAsync(emiSchedule.LoanId);
        if (loan is null)
            return Error.NotFound("Loan.NotFound", "The specified loan does not exist.");

        if (loan.LoanStatus != Core.Enums.LoanStatus.Active)
            return Error.Validation(
                "Loan.NotActive",
                "EMI payment is allowed only for active loans."
            );

        if (loan.NPA)
            return Error.Validation(
                "Loan.NPA",
                "This loan is marked as NPA. Please contact support."
            );

        var allSchedules = await _paymentRepository.GetScheduleByLoanIdAsync(emiSchedule.LoanId);
        var previousUnpaid = allSchedules.Any(x => x.EMI_Num < emiSchedule.EMI_Num && !x.IsPaid);

        if (previousUnpaid)
            return Error.Validation(
                "EMI.PreviousUnpaid",
                $"Please clear all previous EMIs before paying EMI number {emiSchedule.EMI_Num}."
            );

        decimal totalAmount = emiSchedule.EmiAmount;

        if (DateTime.UtcNow.Date > emiSchedule.DueDate.Date)
        {
            var overdue = await _paymentRepository.GetActiveOverdueByScheduleIdAsync(
                emiSchedule.Scheduled_Id
            );
            if (overdue is not null)
            {
                totalAmount += overdue.TotalFineAmount;
            }
        }

        var order = _razorpayService.CreateOrder(
            totalAmount,
            payment.RepaymentScheduleId.ToString()
        );
        return order;
    }

    public async Task<ErrorOr<bool>> VerifyPaymentAsync(PaymentVerifyRequestDto paymentReq)
    {
        var verified = _razorpayService.VerifyPayment(
            paymentReq.RazorpayOrderId,
            paymentReq.RazorpayPaymentId,
            paymentReq.RazorpaySignature
        );
        return verified;
    }
}
