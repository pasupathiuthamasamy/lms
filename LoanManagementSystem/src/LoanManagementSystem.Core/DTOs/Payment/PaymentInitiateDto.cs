namespace LoanManagementSystem.Core.DTOs.Payment
{
    public class PaymentInitialDto
    {
        public Guid LoanId { get; set; }

        public int EmiNumber { get; set; }

        public DateTime DueDate { get; set; }

        public decimal EmiAmount { get; set; }

        public decimal PrincipalAmount { get; set; }

        public decimal InterestAmount { get; set; }
    }
}
