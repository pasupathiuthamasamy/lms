using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Customer;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.DTOs.Applications;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using LoanManagementSystem.Core.DTOs.Payment;
using QuestPDF.Helpers;


namespace LoanManagementSystem.Api.Services.Implementations;

public class CustomerApplicationsService : ICustomerApplicationsService
{
    private readonly ICustomerApplicationsRepository _repo;

    public CustomerApplicationsService(ICustomerApplicationsRepository repo)
    {
        _repo = repo;
    }

    // To get kpi card summary and list of loan applications 
    public async Task<ErrorOr<CustomerApplicationsSummaryDto>> GetApplicationsSummaryAsync(Guid userId)
    {
        var rows = await _repo.GetLoansByUserAsync(userId);

        if (rows is null)
            return Error.Failure("CustomerApplications.FetchFailed", "Failed to load applications.");

        if (rows.Count == 0)
        {
            return new CustomerApplicationsSummaryDto
            {
                TotalCount = 0,
                PendingCount = 0,
                ApprovedCount = 0,
                RejectedCount = 0,
                Active = new List<CustomerApplicationCardDto>()
            };
        }

        var summary = new CustomerApplicationsSummaryDto
        {
            TotalCount = rows.Count,
            ApprovedCount = rows.Count(x => x.LoanStatus == LoanStatus.Approved),
            RejectedCount = rows.Count(x => x.LoanStatus == LoanStatus.Rejected),
            PendingCount = rows.Count(x => x.LoanStatus is LoanStatus.Applied or LoanStatus.UnderReview),

            Active = rows
                .Where(x => x.LoanStatus == LoanStatus.Applied || x.LoanStatus  == LoanStatus.UnderReview || x.LoanStatus == LoanStatus.Approved)
                .OrderByDescending(x => x.CreatedAt)
                .Take(6)
                .Select(x => new CustomerApplicationCardDto
                {
                    AppId = x.LoanId,
                    LoanType = x.LoanType.LoanName,  
                    Amount = x.LoanAmount,
                    TenureMonths = x.TenureMonths,
                    InterestRate = x.InterestRate,
                    Status =
                        x.LoanStatus == LoanStatus.Applied ? "Applied" :
                        x.LoanStatus == LoanStatus.UnderReview ? "In Progress" :
                        x.LoanStatus == LoanStatus.Approved ? "Approved" :
                        x.LoanStatus == LoanStatus.Rejected ? "Rejected" :
                        x.LoanStatus == LoanStatus.Active ? "Active" :
                        x.LoanStatus == LoanStatus.Closed ? "Closed" :
                        "Unknown",
                    AppliedAt = x.CreatedAt,
                    ApprovedAt = x.ApprovedAt,
                    Remarks = x.ManagerRemarks,
                    IsAgreementSigned = x.IsAgreementSigned
                })
                .ToList()
        };


        return summary;
    }


    // To implement searching and sorting 
    public async Task<ErrorOr<List<CustomerApplicationCardDto>>> GetApplicationsAsync(Guid userId, string? status, string? search, string sort)
    {
        var rows = await _repo.GetLoansByUserAsync(userId); 

        if (rows is null)
            return Error.Failure("CustomerApplications.FetchFailed", "Failed to load applications.");

        // ✅ Map Loan -> DTO
        var list = rows.Select(x => new CustomerApplicationCardDto
        {
            AppId = x.LoanId,
            LoanType = x.LoanType.LoanName,
            Amount = x.LoanAmount,  
            TenureMonths = x.TenureMonths,
            InterestRate = x.InterestRate,
            Status =
                x.LoanStatus == LoanStatus.Applied ? "Applied" :
                x.LoanStatus == LoanStatus.UnderReview ? "In Progress" :
                x.LoanStatus == LoanStatus.Approved ? "Approved" :
                x.LoanStatus == LoanStatus.Rejected ? "Rejected" :
                x.LoanStatus == LoanStatus.Active ? "Active" :
                x.LoanStatus == LoanStatus.Closed ? "Closed" :
                "Unknown",
            AppliedAt = x.CreatedAt,
            ApprovedAt = x.ApprovedAt,
            Remarks = x.ManagerRemarks,
            IsAgreementSigned = false 
        });

        //search feature
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            list = list.Where(a =>
                a.LoanType.ToLowerInvariant().Contains(s) ||
                a.AppId.ToString().ToLowerInvariant().Contains(s));
        }

        // filter feature
        if (!string.IsNullOrWhiteSpace(status) &&
        !string.Equals(status, "all", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim();

            list = list.Where(a => string.Equals(a.Status, st, StringComparison.OrdinalIgnoreCase));

        }

        // sort feature
        list = sort switch
        {
            "oldest" => list.OrderBy(a => a.AppliedAt),
            "amount_high" => list.OrderByDescending(a => a.Amount),
            "amount_low" => list.OrderBy(a => a.Amount),
            _ => list.OrderByDescending(a => a.AppliedAt)
        };

        return list.ToList();
    }

    //Loan Agreement Signing
    public async Task<ErrorOr<string>> SignAgreementAsync(Guid loanId)
    {
        var loan = await _repo.GetLoanByIdAsync(loanId);

        if (loan == null)
            return Error.NotFound("Loan.NotFound", "Loan not found.");

        if (loan.IsAgreementSigned)
            return "Agreement already signed.";

        loan.IsAgreementSigned = true;
        loan.AgreementSignedAt = DateTime.UtcNow;
        loan.LoanStatus = LoanStatus.Active;

        await _repo.SaveAsync();
        
        return "Agreement signed successfully.";
    }
 

    public async Task<byte[]?> DownloadAgreementPdfAsync(Guid loanId)
    {
        var loan = await _repo.GetLoanAgreementInfoAsync(loanId);
        if (loan is null) return null;

        var emis = await _repo.GetEmiScheduleByLoanIdAsync(loanId) ?? new List<PaymentResponseDto>();

        QuestPDF.Settings.License = LicenseType.Community;

        var bytes = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Calibri"));

                // ---------- HEADER ----------
                page.Header().Element(header =>
                {
                    header
                        .Background("#1F2A44")
                        .PaddingVertical(14)
                        .PaddingHorizontal(16)
                        .Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Nova Loan")
                                    .FontSize(18).SemiBold().FontColor("#FFFFFF");
                            });

                            row.ConstantItem(160).AlignRight().Column(col =>
                            {
                                col.Item().Text("Loan ID")
                                    .FontSize(9).FontColor("#D7DCE6");

                                col.Item().Text($"{loan.LoanId}")
                                    .FontSize(9).FontColor("#FFFFFF");
                            });
                        });
                });

                // ---------- CONTENT ----------
                page.Content().PaddingTop(14).Column(col =>
                {
                    col.Spacing(14);

                    // Summary section
                    col.Item().Element(card =>
                    {
                        card
                            .Background("#F6F7FB")
                            .Border(1).BorderColor("#E2E6F0")
                            .Padding(14)
                            .Column(c =>
                            {
                                c.Spacing(8);

                                c.Item().Text("Borrower & Loan Summary")
                                    .FontSize(13).SemiBold().FontColor("#1F2A44");

                                c.Item().LineHorizontal(1).LineColor("#E2E6F0");

                                c.Item().Text($"Customer Name: {loan.CustomerName ?? "—"}").SemiBold();
                                c.Item().Text($"Loan Amount: ₹{loan.LoanAmount:N0}");
                                c.Item().Text($"Interest Rate: {loan.InterestRate}%");
                                c.Item().Text($"Tenure: {loan.TenureMonths} months");
                                c.Item().Text($"Loan Applied Date : {loan.CreatedAt:dd MMM yyyy}");
                            });
                    });

                    // Terms section
                    col.Item().Element(terms =>
                    {
                        terms
                            .Border(1).BorderColor("#E2E6F0")
                            .Background("#FFFFFF")
                            .Padding(14)
                            .Column(c =>
                            {
                                c.Spacing(8);

                                c.Item().Text("Terms & Conditions")
                                    .FontSize(13).SemiBold().FontColor("#1F2A44");

                                c.Item().LineHorizontal(1).LineColor("#E2E6F0");

                                c.Item().Text("1. This agreement is generated digitally and is valid without a physical signature.");
                                c.Item().Text("2. The borrower agrees to repay the loan as per the EMI schedule shown below.");
                                c.Item().Text("3. Late payments may attract penalties and/or penal interest as per policy.");
                            });
                    });

                    // EMI schedule section
                    col.Item().Element(schedule =>
                    {
                        schedule
                            .Border(1).BorderColor("#E2E6F0")
                            .Background("#FFFFFF")
                            .Padding(14)
                            .Column(c =>
                            {
                                c.Spacing(10);

                                c.Item().Row(r =>
                                {
                                    r.RelativeItem().Text("EMI Schedule")
                                        .FontSize(13).SemiBold().FontColor("#1F2A44");

                                    r.ConstantItem(140).AlignRight()
                                        .Text($"Total EMIs: {emis.Count}")
                                        .FontSize(10).FontColor("#5B6475");
                                });

                                c.Item().LineHorizontal(1).LineColor("#E2E6F0");

                                if (emis.Count == 0)
                                {
                                    c.Item().Text("No EMI schedule found for this loan.")
                                        .FontColor(Colors.Grey.Darken2);
                                }
                                else
                                {
                                    c.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(cols =>
                                        {
                                            cols.ConstantColumn(36);        // #
                                            cols.ConstantColumn(86);        // Due Date
                                            cols.RelativeColumn(1.1f);      // EMI
                                            cols.RelativeColumn(1.0f);      // Principal
                                            cols.RelativeColumn(1.0f);   //Interest
                                        });

                                        table.Header(h =>
                                        {
                                            h.Cell().Element(Th).Text("#");
                                            h.Cell().Element(Th).Text("Due Date");
                                            h.Cell().Element(Th).AlignRight().Text("EMI");
                                            h.Cell().Element(Th).AlignRight().Text("Principal");
                                            h.Cell().Element(Th).AlignRight().Text("Interest");
                                        });

                                        for (int i = 0; i < emis.Count; i++)
                                        {
                                            var row = emis[i];
                                            bool zebra = i % 2 == 1;

                                            table.Cell().Element(td => Td(td, zebra)).Text(row.EmiNumber.ToString());
                                            table.Cell().Element(td => Td(td, zebra)).Text(row.DueDate.ToString("dd MMM yyyy"));
                                            table.Cell().Element(td => Td(td, zebra)).AlignRight().Text($"₹{row.EmiAmount:N0}");
                                            table.Cell().Element(td => Td(td, zebra)).AlignRight().Text($"₹{row.PrincipalAmount:N0}");
                                            table.Cell().Element(td => Td(td, zebra)).AlignRight().Text($"₹{row.InterestAmount:N0}");

                                            
                                        }

                                        static IContainer Th(IContainer c) =>
                                            c.Background("#EEF1F8")
                                                .BorderBottom(1).BorderColor("#E2E6F0")
                                                .PaddingVertical(7).PaddingHorizontal(6)
                                                .DefaultTextStyle(x => x.SemiBold().FontSize(10).FontColor("#1F2A44"));

                                        static IContainer Td(IContainer c, bool zebra) =>
                                            c.Background(zebra ? "#FAFBFF" : "#FFFFFF")
                                                .BorderBottom(1).BorderColor("#F0F2F7")
                                                .PaddingVertical(7).PaddingHorizontal(6)
                                                .DefaultTextStyle(x => x.FontSize(10).FontColor("#273045"));
                                    });
                                }
                            });
                    });

                    // Overdue & Penalty Policy Section
                    col.Item().Element(policy =>
                    {
                        policy
                            .Border(1).BorderColor("#F4C430")
                            .Background("#FFF7D6")
                            .Padding(14)
                            .Column(c =>
                            {
                                c.Spacing(8);

                                c.Item().Text("Overdue & Penalty Policy")
                                    .FontSize(13).SemiBold().FontColor("#7A4E00");

                                c.Item().LineHorizontal(1).LineColor("#F4C430");

                                c.Item().Text("• If an EMI is not paid on or before the due date, an overdue charge is applied.")
                                    .FontSize(10).FontColor("#7A4E00");

                                c.Item().Text(t =>
                                {
                                    t.DefaultTextStyle(x => x.FontSize(10).FontColor("#7A4E00"));

                                    t.Span("• Penalty fee: ").SemiBold();
                                    t.Span("20% of the EMI amount (one-time).");
                                });

                                c.Item().Text(t =>
                                {
                                    t.DefaultTextStyle(x => x.FontSize(10).FontColor("#7A4E00"));

                                    t.Span("• Penal interest: ").SemiBold();
                                    t.Span("36% per annum, calculated daily based on overdue days.");
                                });

                                c.Item().Text(t =>
                                {
                                    t.DefaultTextStyle(x => x.FontSize(10).FontColor("#7A4E00"));

                                    t.Span("• Total charge: ").SemiBold();
                                    t.Span("Penalty fee + penal interest.");
                                });


                                c.Item().PaddingTop(4).Text(
                                        "Note: Charges are computed using overdue days from due date to current date and may be updated by the system."
                                    )
                                    .FontSize(9)
                                    .FontColor("#9A6A00");
                            });
                    });

                    // Signature section (LAST)
                    col.Item().Element(sig =>
                    {
                        var name = (loan.CustomerName ?? "Customer").Trim();

                        sig.PaddingTop(8).Column(c =>
                        {
                            c.Spacing(6);

                            c.Item().Text("Digital Signature")
                                .FontSize(12).SemiBold().FontColor("#1F2A44");

                            c.Item().Text("Signed electronically by the borrower:")
                                .FontSize(10).FontColor("#5B6475");

                            c.Item().PaddingTop(8).Row(r =>
                            {
                                r.RelativeItem().Column(left =>
                                {
                                    left.Item().Text(name)
                                        .FontSize(22).Italic().SemiBold().FontColor("#111827");

                                    left.Item().Text($"Signed On (UTC): {DateTime.UtcNow:dd MMM yyyy, HH:mm}")
                                        .FontSize(9).FontColor("#5B6475");
                                });

                                r.ConstantItem(180).AlignRight().Text("Borrower")
                                    .FontSize(10).FontColor("#5B6475");
                            });

                            c.Item().PaddingTop(4).LineHorizontal(1).LineColor("#E2E6F0");
                        });
                    });
                });

                // ---------- FOOTER (FIXED: no chaining on void) ----------
                page.Footer().PaddingTop(10).AlignCenter().Text(t =>
                {
                    t.DefaultTextStyle(x => x.FontSize(9).FontColor("#6B7280"));

                    t.Span("Page ");
                    t.CurrentPageNumber();
                    t.Span(" of ");
                    t.TotalPages();
                });
            });
        }).GeneratePdf();

        return bytes;
    }

}
