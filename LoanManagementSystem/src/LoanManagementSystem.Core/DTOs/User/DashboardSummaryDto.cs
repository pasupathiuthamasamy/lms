namespace LoanManagementSystem.Core.DTOs.User
{
    public class DashboardSummaryDto
    {
        public int ActiveLoans { get; set; }
        public decimal TotalOutstanding { get; set; }
        public int PendingApprovals { get; set; }
    }
}
