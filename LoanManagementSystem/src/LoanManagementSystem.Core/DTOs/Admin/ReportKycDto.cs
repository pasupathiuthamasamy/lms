namespace LoanManagementSystem.Core.Dtos.Admin.Kyc
{
    public class ReportKycDto
    {
        public int TotalCustomers { get; set; }

        public int Approved { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }
        public int NotApplied { get; set; }
    }
}
