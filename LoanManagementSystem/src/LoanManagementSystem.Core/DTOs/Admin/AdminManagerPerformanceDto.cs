namespace LoanManagementSystem.Core.DTOs.Admin
{
    public class AdminManagerPerformanceDto
    {
        public int TotalManagers { get; set; }
        public int TotalPendingKyc { get; set; }
        public int TotalPendingLoans { get; set; }
        public int TotalKycApprovalsWindow { get; set; }
        public int TotalKycRejectionsWindow { get; set; }
        public int TotalLoanApprovalsWindow { get; set; }
         public int TotalLoanRejectionsWindow { get; set; }
        public List<ManagerPerformanceRowDto> Managers { get; set; } = [];
    }

    public class ManagerPerformanceRowDto
{
    public Guid ManagerId { get; set; }
    public string ManagerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsAccountActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public int KycApprovals { get; set; }
    public int KycRejections { get; set; }

    public int LoanApprovals { get; set; }
    public int LoanRejections { get; set; }   // ⭐ ADD THIS

    public decimal ApprovedAmount { get; set; }
    public DateTime? LastActionAt { get; set; }

    public int TotalActions => KycApprovals + KycRejections + LoanApprovals + LoanRejections;

    public decimal LoanApprovalRate =>
        (LoanApprovals + LoanRejections) == 0
        ? 0
        : (LoanApprovals * 100m) / (LoanApprovals + LoanRejections);
}

}
