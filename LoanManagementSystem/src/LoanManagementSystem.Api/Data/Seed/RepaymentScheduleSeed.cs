using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Data.Seed;

/// <summary>
/// Repayment schedules for loans that are Active or Closed.
/// L1: Sreyas Vehicle    – 12 EMIs, 11 paid (Mar 2025–Jan 2026), EMI 12 overdue (Feb 2026)
/// L2: Vikram Vehicle    – 24 EMIs, 1 paid   (Feb 2026 paid)
/// L3: Deepa  Consumer   – 6 EMIs, all paid  (Aug-Jan 2025-26, closed)
/// L4: Suresh Personal   – 12 EMIs, 2 paid   (Feb-Jan, first 2 paid)
/// L5: Meera  Education  – 18 EMIs, 1 paid   (Feb 2026 paid)
/// L7: Lakshmi Consumer  – 12 EMIs, 2 paid (1 late → overdue) (Feb-Jan)
/// </summary>
public static class RepaymentScheduleSeed
{
    public static IEnumerable<RepaymentSchedule> Get()
    {
        var schedules = new List<RepaymentSchedule>();
        int globalSeq = 1;

        // ── L1: Sreyas – Vehicle – 271250/12 = 22604.17 per EMI ──
        var l1 = Guid.Parse("11000001-0001-0001-0001-000000000001");
        decimal l1Emi = 22604.17m;
        decimal l1Principal = 20833.33m;
        decimal l1Interest = 1770.83m;
        var l1Base = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        for (int i = 1; i <= 12; i++)
        {
            var due = l1Base.AddMonths(i); // Mar 2025 – Feb 2026
            bool paid = i <= 11; // 11 of 12 paid, EMI 12 (Feb 2026) is overdue
            schedules.Add(
                new RepaymentSchedule
                {
                    Scheduled_Id = MakeId(globalSeq++),
                    LoanId = l1,
                    EMI_Num = i,
                    DueDate = due,
                    EmiAmount = l1Emi,
                    PrincipalAmount = l1Principal,
                    InterestAmount = l1Interest,
                    IsPaid = paid,
                    PaidAt = paid ? due.AddDays(-2) : null,
                }
            );
        }

        // ── L2: Vikram – Vehicle – 542500/24 = 22604.17 per EMI ──
        var l2 = Guid.Parse("11000001-0001-0001-0001-000000000002");
        decimal l2Emi = 22604.17m;
        decimal l2Principal = 20833.33m;
        decimal l2Interest = 1770.83m;
        var l2Base = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (int i = 1; i <= 24; i++)
        {
            var due = l2Base.AddMonths(i); // Feb 2026 – Jan 2028
            bool paid = i <= 1;
            schedules.Add(
                new RepaymentSchedule
                {
                    Scheduled_Id = MakeId(globalSeq++),
                    LoanId = l2,
                    EMI_Num = i,
                    DueDate = due,
                    EmiAmount = l2Emi,
                    PrincipalAmount = l2Principal,
                    InterestAmount = l2Interest,
                    IsPaid = paid,
                    PaidAt = paid ? due.AddDays(-3) : null,
                }
            );
        }

        // ── L3: Deepa – Consumer (Closed) – 53750/6 = 8958.33 per EMI ──
        var l3 = Guid.Parse("11000001-0001-0001-0001-000000000003");
        decimal l3Emi = 8958.33m;
        decimal l3Principal = 8333.33m;
        decimal l3Interest = 625.00m;
        var l3Base = new DateTime(2025, 7, 1, 0, 0, 0, DateTimeKind.Utc);
        for (int i = 1; i <= 6; i++)
        {
            // Loan started July 2025, EMIs Aug 2025 – Jan 2026
            var due = l3Base.AddMonths(i);
            schedules.Add(
                new RepaymentSchedule
                {
                    Scheduled_Id = MakeId(globalSeq++),
                    LoanId = l3,
                    EMI_Num = i,
                    DueDate = due,
                    EmiAmount = l3Emi,
                    PrincipalAmount = l3Principal,
                    InterestAmount = l3Interest,
                    IsPaid = true,
                    PaidAt = due.AddDays(-1),
                }
            );
        }

        // ── L4: Suresh – Personal – 224000/12 = 18666.67 per EMI ──
        var l4 = Guid.Parse("11000001-0001-0001-0001-000000000004");
        decimal l4Emi = 18666.67m;
        decimal l4Principal = 16666.67m;
        decimal l4Interest = 2000.00m;
        var l4Base = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (int i = 1; i <= 12; i++)
        {
            var due = l4Base.AddMonths(i); // Feb 2026 – Jan 2027
            bool paid = i <= 2;
            schedules.Add(
                new RepaymentSchedule
                {
                    Scheduled_Id = MakeId(globalSeq++),
                    LoanId = l4,
                    EMI_Num = i,
                    DueDate = due,
                    EmiAmount = l4Emi,
                    PrincipalAmount = l4Principal,
                    InterestAmount = l4Interest,
                    IsPaid = paid,
                    PaidAt = paid ? due.AddDays(-2) : null,
                }
            );
        }

        // ── L5: Meera – Education – 412500/18 = 22916.67 per EMI ──
        var l5 = Guid.Parse("11000001-0001-0001-0001-000000000005");
        decimal l5Emi = 22916.67m;
        decimal l5Principal = 20833.33m;
        decimal l5Interest = 2083.33m;
        var l5Base = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (int i = 1; i <= 18; i++)
        {
            var due = l5Base.AddMonths(i); // Feb 2026 – Jul 2027
            bool paid = i <= 1;
            schedules.Add(
                new RepaymentSchedule
                {
                    Scheduled_Id = MakeId(globalSeq++),
                    LoanId = l5,
                    EMI_Num = i,
                    DueDate = due,
                    EmiAmount = l5Emi,
                    PrincipalAmount = l5Principal,
                    InterestAmount = l5Interest,
                    IsPaid = paid,
                    PaidAt = paid ? due.AddDays(-1) : null,
                }
            );
        }

        // ── L7: Lakshmi – Consumer – 161250/12 = 13437.50 per EMI ──
        // EMI 1 paid on time, EMI 2 paid late (10 days overdue → generates LoanOverdue)
        var l7 = Guid.Parse("11000001-0001-0001-0001-000000000007");
        decimal l7Emi = 13437.50m;
        decimal l7Principal = 12500.00m;
        decimal l7Interest = 937.50m;
        var l7Base = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (int i = 1; i <= 12; i++)
        {
            var due = l7Base.AddMonths(i); // Feb 2026 – Jan 2027
            bool paid = i <= 2;
            DateTime? paidAt = null;
            if (i == 1)
                paidAt = due.AddDays(-1);
            if (i == 2)
                paidAt = due.AddDays(10); // 10 days late
            schedules.Add(
                new RepaymentSchedule
                {
                    Scheduled_Id = MakeId(globalSeq++),
                    LoanId = l7,
                    EMI_Num = i,
                    DueDate = due,
                    EmiAmount = l7Emi,
                    PrincipalAmount = l7Principal,
                    InterestAmount = l7Interest,
                    IsPaid = paid,
                    PaidAt = paidAt,
                }
            );
        }

        return schedules;
    }

    /// <summary>Sequential GUID builder: bb{seq:D6}-0001-0001-0001-000000000001</summary>
    private static Guid MakeId(int seq)
    {
        return Guid.Parse($"bb{seq:D6}-0001-0001-0001-000000000001");
    }
}
