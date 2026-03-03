using LoanManagementSystem.Core.DTOs;

namespace LoanManagementSystem.Core.DTOs.Admin
{
    public class AdminOverviewDto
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
        public List<DailyDisbursementDto> Last7DaysDisbursement { get; set; } = [];
    }
}
