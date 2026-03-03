namespace LoanManagementSystem.Core.Dtos.Admin.Amounts
{
    public class ReportAmountsDto
    {
        public DateTime MonthStart { get; set; }
        public string Label { get; set; } = string.Empty;

        public decimal Disbursed { get; set; }
    }
}
