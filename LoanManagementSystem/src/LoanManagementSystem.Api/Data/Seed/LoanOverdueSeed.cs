using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Data.Seed;

/// <summary>
/// Overdue entries:
/// 1. Lakshmi's L7 EMI 2 – paid 10 days late.
///    RepaymentSchedule seq 74 → bb000074-0001-0001-0001-000000000001
///    Penalty: 2% of EMI (13437.50) = 268.75
///    Penal interest: 24% p.a. → daily 0.0657534%, on 13437.50 for 10 days = 88.36
///    Total fine = 268.75 + 88.36 = 357.11
///    Status = Paid
///
/// 2. Sreyas's L1 EMI 12 – overdue (unpaid), due Feb 1 2026, ~18 days overdue.
///    RepaymentSchedule seq 12 → bb000012-0001-0001-0001-000000000001
///    Penalty: 2% of EMI (22604.17) = 452.08
///    Penal interest: 24% p.a. on 22604.17 for 18 days = 267.53
///    Total fine = 452.08 + 267.53 = 719.61
///    Status = Pending (active overdue)
/// </summary>
public static class LoanOverdueSeed
{
    public static IEnumerable<LoanOverdue> Get()
    {
        return
        [
            new LoanOverdue
            {
                OverdueId = Guid.Parse("cc000001-0001-0001-0001-000000000001"),
                RepaymentScheduleId = Guid.Parse("bb000074-0001-0001-0001-000000000001"),
                PenaltyAmount = 268.75m,
                PenaltyInterestRate = 2.00m,
                PenalInterestAmount = 88.36m,
                PenalInterestRateAnnual = 24.00m,
                LastCalculatedDate = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc),
                OverdueDays = 10,
                TotalFineAmount = 357.11m,
                Status = LoanOverduePaymentStatus.Paid,
                IsActive = false,
                CreatedOn = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc), // day after due
                UpdatedOn = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc), // paid date
            },
            // Sreyas – L1 EMI 12, due Feb 1 2026, ~18 days overdue (unpaid)
            new LoanOverdue
            {
                OverdueId = Guid.Parse("cc000002-0001-0001-0001-000000000001"),
                RepaymentScheduleId = Guid.Parse("bb000012-0001-0001-0001-000000000001"),
                PenaltyAmount = 452.08m,
                PenaltyInterestRate = 2.00m,
                PenalInterestAmount = 267.53m,
                PenalInterestRateAnnual = 24.00m,
                LastCalculatedDate = new DateTime(2026, 2, 19, 0, 0, 0, DateTimeKind.Utc),
                OverdueDays = 18,
                TotalFineAmount = 719.61m,
                Status = LoanOverduePaymentStatus.Pending,
                IsActive = true,
                CreatedOn = new DateTime(2026, 2, 2, 0, 0, 0, DateTimeKind.Utc), // day after due
                UpdatedOn = new DateTime(2026, 2, 19, 0, 0, 0, DateTimeKind.Utc),
            },
        ];
    }
}
