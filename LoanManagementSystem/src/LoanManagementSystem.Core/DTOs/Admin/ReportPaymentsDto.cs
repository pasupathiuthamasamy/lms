namespace LoanManagementSystem.Core.Dtos.Admin.Payments
{
    public class ReportPaymentsDto
    {
        // KPI
        public int Success { get; set; }
        public int Failed { get; set; }

        // Chart
        public List<PaymentsTrendPointDto> Trend { get; set; } = new();
    }

    public class PaymentsTrendPointDto
    {
        public DateTime MonthStart { get; set; }
        public string Label { get; set; } = string.Empty;

        public int Success { get; set; }
        public int Failed { get; set; }
    }
}
