namespace LoanManagementSystem.Core.Dtos.Admin.LoanTypes
{
    public class ReportLoanTypesDto
    {
        // ===== KPI CARDS =====
        public int Types { get; set; }

        public int Applied { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }

        // chart
        public List<LoanTypeSeriesDto> Series { get; set; } = new();
    }

    public class LoanTypeSeriesDto
    {
        public Guid LoanTypeId { get; set; }
        public string LoanTypeName { get; set; } = string.Empty;

        public int Applied { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }

        public int Total { get; set; } // Applied + Approved + Rejected
    }
}
