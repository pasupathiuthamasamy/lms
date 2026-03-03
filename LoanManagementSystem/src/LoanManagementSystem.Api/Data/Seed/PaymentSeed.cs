using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Api.Data.Seed;

/// <summary>
/// Payments for all paid EMIs.
/// Some payments intentionally marked as Failure to simulate real-world retries.
/// </summary>
public static class PaymentSeed
{
    public static IEnumerable<Payment> Get()
    {
        int paySeq = 1;
        var payments = new List<Payment>();

        // ── L1: Sreyas – first 11 EMIs ──
        var l1 = Guid.Parse("11000001-0001-0001-0001-000000000001");
        var l1Base = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc);

        for (int i = 1; i <= 11; i++)
        {
            var due = l1Base.AddMonths(i);

            payments.Add(
                new Payment
                {
                    PaymentId = PayId(paySeq++),
                    LoanId = l1,
                    Scheduled_Id = SchedId(i),
                    Amount = 22604.17m,

                    // 👉 EMI 5 intentionally failed (retry scenario)
                    PaymentStatus = i == 5 ? PaymentStatus.Failed : PaymentStatus.Success,

                    PaymentDate = due.AddDays(-2),
                    DelayDays = 0,
                }
            );
        }

        // ── L2: Vikram – EMI 1 paid ──
        var l2 = Guid.Parse("11000001-0001-0001-0001-000000000002");
        payments.Add(
            new Payment
            {
                PaymentId = PayId(paySeq++),
                LoanId = l2,
                Scheduled_Id = SchedId(13),
                Amount = 22604.17m,
                PaymentStatus = PaymentStatus.Success,
                PaymentDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(-3),
                DelayDays = 0,
            }
        );

        // ── L3: Deepa – Closed loan (All Success) ──
        var l3 = Guid.Parse("11000001-0001-0001-0001-000000000003");
        var l3Base = new DateTime(2025, 7, 1, 0, 0, 0, DateTimeKind.Utc);

        for (int i = 1; i <= 6; i++)
        {
            var due = l3Base.AddMonths(i);

            payments.Add(
                new Payment
                {
                    PaymentId = PayId(paySeq++),
                    LoanId = l3,
                    Scheduled_Id = SchedId(36 + i),
                    Amount = 8958.33m,
                    PaymentStatus = i == 4 ? PaymentStatus.Failed : PaymentStatus.Success,
                    PaymentDate = due.AddDays(-1),
                    DelayDays = 0,
                }
            );
        }

        // ── L4: Suresh – EMI 1 success, EMI 2 failed ──
        var l4 = Guid.Parse("11000001-0001-0001-0001-000000000004");
        var l4Base = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        for (int i = 1; i <= 2; i++)
        {
            var due = l4Base.AddMonths(i);

            payments.Add(
                new Payment
                {
                    PaymentId = PayId(paySeq++),
                    LoanId = l4,
                    Scheduled_Id = SchedId(42 + i),
                    Amount = 18666.67m,

                    // 👉 EMI 2 failure example
                    PaymentStatus = i == 2 ? PaymentStatus.Failed: PaymentStatus.Success,

                    PaymentDate = due.AddDays(-2),
                    DelayDays = 0,
                }
            );
        }

        // ── L5: Meera – EMI 1 paid ──
        var l5 = Guid.Parse("11000001-0001-0001-0001-000000000005");
        payments.Add(
            new Payment
            {
                PaymentId = PayId(paySeq++),
                LoanId = l5,
                Scheduled_Id = SchedId(55),
                Amount = 22916.67m,
                PaymentStatus = PaymentStatus.Success,
                PaymentDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(-1),
                DelayDays = 0,
            }
        );

        // ── L7: Lakshmi – EMI 1 success, EMI 2 late but success ──
        var l7 = Guid.Parse("11000001-0001-0001-0001-000000000007");

        payments.Add(
            new Payment
            {
                PaymentId = PayId(paySeq++),
                LoanId = l7,
                Scheduled_Id = SchedId(73),
                Amount = 13437.50m,
                PaymentStatus = PaymentStatus.Success,
                PaymentDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(-1),
                DelayDays = 0,
            }
        );

        payments.Add(
            new Payment
            {
                PaymentId = PayId(paySeq++),
                LoanId = l7,
                Scheduled_Id = SchedId(74),
                Amount = 13437.50m,

                // Late but successful payment
                PaymentStatus = PaymentStatus.Success,

                PaymentDate = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc),
                DelayDays = 10,
            }
        );

        return payments;
    }

    private static Guid PayId(int seq) => Guid.Parse($"99{seq:D6}-0001-0001-0001-000000000001");

    private static Guid SchedId(int seq) => Guid.Parse($"bb{seq:D6}-0001-0001-0001-000000000001");
}