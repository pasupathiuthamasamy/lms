using LoanManagementSystem.Core.DTOs.Admin.LoanFlow;
using LoanManagementSystem.Core.Dtos.Admin.LoanTypes;
using LoanManagementSystem.Core.Dtos.Admin.Payments;
using LoanManagementSystem.Core.Dtos.Admin.Kyc;
using LoanManagementSystem.Core.Dtos.Admin.Amounts;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Api.Repositories;
using LoanManagementSystem.Api.Services.Interfaces;

public class AdminReportsService : IAdminReportsService
{
    private readonly IAdminReportsRepository _repo;

    public AdminReportsService(IAdminReportsRepository repo)
    {
        _repo = repo;
    }

    public async Task<LoanFlowReportDto> GetLoanFlowAsync(int months = 6) //Loan Flows
    {
        months = Math.Clamp(months, 3, 24);

        var loans = await _repo.GetAllLoansAsync();

        var totalApplications = loans.Count; 
        var pendingTotal      = loans.Count(x => x.LoanStatus == LoanStatus.Applied);
        var approvedTotal     = loans.Count(x => x.LoanStatus == LoanStatus.Approved);
        var rejectedTotal     = loans.Count(x => x.LoanStatus == LoanStatus.Rejected);
        var npaTotal          = loans.Count(x => x.NPA == true);

        //Monthly Trend for chart
        var now = DateTime.UtcNow;
        var startMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-(months - 1));

        var trend = new List<LoanFlowTrendPointDto>(months);

        for (int i = 0; i < months; i++)
        {
            var ms = startMonth.AddMonths(i);
            var me = ms.AddMonths(1);

            //Applications created this month
            var applied = loans.Count(x => x.CreatedAt >= ms && x.CreatedAt < me);

            //Applications Approved this month
            var approved = loans.Count(x =>
                x.LoanStatus == LoanStatus.Approved &&
                x.ApprovedAt != null &&
                x.ApprovedAt.Value >= ms && x.ApprovedAt.Value < me);

            //Applications rejected this month
            var rejected = loans.Count(x =>
                x.LoanStatus == LoanStatus.Rejected &&
                x.CreatedAt >= ms && x.CreatedAt < me);

            trend.Add(new LoanFlowTrendPointDto
            {
                MonthStart = ms,
                Label = ms.ToString("MMM yyyy"),
                Applied = applied,
                Approved = approved,
                Rejected = rejected
            });
        }

        return new LoanFlowReportDto
        {
            Applied = totalApplications,     // total applications
            Pending = pendingTotal,          // status applied = pending
            Approved = approvedTotal,
            Rejected = rejectedTotal,
            Trend = trend
        };

    }

    public async Task<ReportLoanTypesDto> GetLoanTypesAsync(int months = 6) //Loan Types
    {
        months = Math.Clamp(months, 3, 24);

        var allTypes = await _repo.GetAllLoanTypesAsync();
        var loans = await _repo.GetAllLoansAsync();

        var now = DateTime.UtcNow;
        var start = new DateTime(now.Year, now.Month, 1).AddMonths(-(months - 1));

        var filteredLoans = loans
            .Where(x => x.CreatedAt >= start && x.CreatedAt <= now)
            .Where(x => x.LoanStatus == LoanStatus.Applied
                    || x.LoanStatus == LoanStatus.Approved
                    || x.LoanStatus == LoanStatus.Rejected)
            .ToList();

        var counts = filteredLoans
            .GroupBy(x => x.LoanTypeId)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    Applied = g.Count(x => x.LoanStatus == LoanStatus.Applied),
                    Approved = g.Count(x => x.LoanStatus == LoanStatus.Approved),
                    Rejected = g.Count(x => x.LoanStatus == LoanStatus.Rejected)
                }
            );

        var series = allTypes
            .Select(t =>
            {
                counts.TryGetValue(t.LoanTypeId, out var c);

                var applied = c?.Applied ?? 0;
                var approved = c?.Approved ?? 0;
                var rejected = c?.Rejected ?? 0;

                return new LoanTypeSeriesDto
                {
                    LoanTypeId = t.LoanTypeId,
                    LoanTypeName = t.LoanName,
                    Applied = applied,
                    Approved = approved,
                    Rejected = rejected,
                    Total = applied + approved + rejected
                };
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        return new ReportLoanTypesDto
        {
            Types = series.Count,
            Applied = series.Sum(x => x.Applied),
            Approved = series.Sum(x => x.Approved),
            Rejected = series.Sum(x => x.Rejected),
            Series = series
        };
    }

    public async Task<ReportPaymentsDto> GetPaymentsAsync(int months = 6) //Payments
    {
        months = Math.Clamp(months, 3, 24);

        var payments = await _repo.GetAllPaymentsAsync();

        var successTotal = payments.Count(p => p.PaymentStatus == PaymentStatus.Success);
        var failedTotal  = payments.Count(p => p.PaymentStatus == PaymentStatus.Failed);

        // ✅ Monthly trend for chart
        var now = DateTime.UtcNow;
        var startMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-(months - 1));

        var trend = new List<PaymentsTrendPointDto>(months);

        for (int i = 0; i < months; i++)
        {
            var ms = startMonth.AddMonths(i);
            var me = ms.AddMonths(1);

            var success = payments.Count(p =>
                p.PaymentStatus == PaymentStatus.Success &&
                p.PaymentDate >= ms && p.PaymentDate < me);

            var failed = payments.Count(p =>
                p.PaymentStatus == PaymentStatus.Failed &&
                p.PaymentDate >= ms && p.PaymentDate < me);

            trend.Add(new PaymentsTrendPointDto
            {
                MonthStart = ms,
                Label = ms.ToString("MMM yyyy"),
                Success = success,
                Failed = failed
            });
        }

        return new ReportPaymentsDto
        {
            Success = successTotal,
            Failed = failedTotal,
            Trend = trend
        };
    }
    
    public async Task<ReportKycDto> GetKycReportAsync() //kyc
    {
        var customers = await _repo.GetAllCustomersAsync();
        var kycList = await _repo.GetAllKycDetailsAsync();

        var totalCustomers = customers.Count;


        var approved = kycList.Count(x => x.KycStatus == KycStatus.Approved);
        var rejected = kycList.Count(x => x.KycStatus == KycStatus.Rejected);
        var pending =  kycList.Count(x => x.KycStatus == KycStatus.Pending);

        var notApplied = totalCustomers - (approved+rejected+pending);

        return new ReportKycDto
        {
            TotalCustomers = totalCustomers,
            Approved = approved,
            Pending = pending,
            Rejected = rejected,
            NotApplied = notApplied
        };
    }

    public async Task<List<ReportAmountsDto>> GetAmountsAsync(int months = 6)//Amount
    {
        months = Math.Clamp(months, 3, 24);

        var loans = await _repo.GetAllLoansAsync();

        var now = DateTime.UtcNow;
        var startMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-(months - 1));

        var result = new List<ReportAmountsDto>(months);

        for (int i = 0; i < months; i++)
        {
            var ms = startMonth.AddMonths(i);
            var me = ms.AddMonths(1);

            var disbursed = loans
                .Where(x => x.LoanStatus == LoanStatus.Active
                        && x.CreatedAt >= ms && x.CreatedAt < me)
                .Sum(x => x.Principal_Amount);

            result.Add(new ReportAmountsDto
            {
                MonthStart = ms,
                Label = ms.ToString("MMM yyyy"),
                Disbursed = disbursed
            });
        }

        return result;
    }

}
