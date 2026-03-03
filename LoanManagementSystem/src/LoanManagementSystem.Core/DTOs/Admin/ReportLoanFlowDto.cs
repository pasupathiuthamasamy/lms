namespace LoanManagementSystem.Core.DTOs.Admin.LoanFlow
{
    public class LoanFlowReportDto
    {
        public int Applied { get; set; }
        public int Approved { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }

        public List<LoanFlowTrendPointDto> Trend { get; set; } = new();
    }

    public class LoanFlowTrendPointDto
    {
        public string Label { get; set; } = string.Empty;
        public DateTime MonthStart { get; set; }

        public int Applied { get; set; }
        public int Approved { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }
    }
}
