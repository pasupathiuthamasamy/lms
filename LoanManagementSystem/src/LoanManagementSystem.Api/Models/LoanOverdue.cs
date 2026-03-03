using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Models;

public class LoanOverdue
{
    [Key]
    public Guid OverdueId { get; set; }

    [Required]
    public Guid RepaymentScheduleId { get; set; }

    [ForeignKey(nameof(RepaymentScheduleId))]
    public RepaymentSchedule? RepaymentSchedule { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PenaltyAmount { get; set; }

    [Required]
    [Column(TypeName = "decimal(5,2)")]
    public decimal PenaltyInterestRate { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PenalInterestAmount { get; set; }

    [Required]
    [Column(TypeName = "decimal(5,2)")]
    public decimal PenalInterestRateAnnual { get; set; }

    public DateTime LastCalculatedDate { get; set; } = DateTime.UtcNow;

    public int OverdueDays { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalFineAmount { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(50)")]
    public LoanOverduePaymentStatus Status { get; set; } = LoanOverduePaymentStatus.Pending;

    public bool IsActive { get; set; } = true;

    [Required]
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedOn { get; set; }
}
