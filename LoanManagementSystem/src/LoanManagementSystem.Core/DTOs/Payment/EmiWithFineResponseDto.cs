namespace LoanManagementSystem.Core.DTOs.Payment
{
    public class EmiWithFineResponseDto
    {
        public Guid ScheduledId { get; set; }
        public Guid LoanId { get; set; }

        public int EmiNumber { get; set; }
        public DateTime DueDate { get; set; }

        public decimal EmiAmount { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }

        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }

        public bool HasOverdue { get; set; }

        public decimal? PenaltyAmount { get; set; }
        public decimal? PenaltyInterestRate { get; set; }
        public decimal? PenalInterestAmount { get; set; }
        public decimal? PenalInterestRateAnnual { get; set; }
        public int? OverdueDays { get; set; }
        public decimal? TotalFineAmount { get; set; }
    }
}
