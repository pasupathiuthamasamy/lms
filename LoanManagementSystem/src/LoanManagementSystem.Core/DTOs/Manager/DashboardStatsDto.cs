namespace LoanManagementSystem.Core.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalLoans { get; set; }
        public int ApprovedLoan { get; set; }
        public int PendingLoan { get; set; }
        public int ActiveLoan { get; set; }
        public int RejectedLoan { get; set; }
        public decimal TotalDisbursedAmount { get; set; }
        public decimal TotalDisbursedAmountIn30Days { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOverDueEmiToday { get; set; }
        public int LoansApprovedRecentWeek { get; set; }
        public int PendingKyc { get; set; }
        public int PendingLoanLast7Days { get; set; }
        public int ApprovedLoanLast7Days { get; set; }
        public int RejectedLoanLast7Days { get; set; }

        public List<DailyDisbursementDto> Last7DaysDisbursement { get; set; } = [];
    }

    public class DailyDisbursementDto
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }
}
