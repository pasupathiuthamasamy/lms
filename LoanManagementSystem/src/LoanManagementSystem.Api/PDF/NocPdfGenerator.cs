using LoanManagementSystem.Core.DTOs.Manager;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public static class NocPdfGenerator
{
    public static byte[] Generate(LoanManagerViewDto model)
    {
        using var stream = new MemoryStream();

        var nocReference = $"NOC-{model.Loan.LoanId.ToString().Substring(0, 8).ToUpper()}";
        var issueDate = DateTime.UtcNow.ToString("dd MMM yyyy");

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Background().AlignCenter().AlignMiddle().Text("NovaLoan")
                    .FontSize(80)
                    .FontColor(Colors.Grey.Lighten3)
                    .Bold();

                page.Header().Column(header =>
                {
                    header.Item().Background(Colors.Blue.Darken2).Padding(15).Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("NovaLoan")
                                .FontSize(24)
                                .Bold()
                                .FontColor(Colors.White);

                            col.Item().Text("Financial Services & Loan Division")
                                .FontSize(10)
                                .FontColor(Colors.White);
                        });

                        row.RelativeItem().AlignRight().Column(col =>
                        {
                            col.Item().Text("NO OBJECTION CERTIFICATE")
                                .FontSize(16)
                                .Bold()
                                .FontColor(Colors.White);

                            col.Item().Text($"Ref: {nocReference}")
                                .FontSize(10)
                                .FontColor(Colors.White);
                        });
                    });
                });

                page.Content().PaddingVertical(20).Column(col =>
                {
                    col.Item().AlignRight().Text($"Issue Date: {issueDate}")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Darken2);

                    col.Item().PaddingVertical(15);

                    col.Item().Text("CUSTOMER INFORMATION")
                        .Bold()
                        .FontSize(14)
                        .FontColor(Colors.Blue.Darken2);

                    col.Item().LineHorizontal(1);

                    col.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(150);
                            columns.RelativeColumn();
                        });

                        void Row(string label, string value)
                        {
                            table.Cell().Padding(5).Text(label).Bold();
                            table.Cell().Padding(5).Text(value);
                        }

                        Row("Full Name", model.User.FullName);
                        Row("Email Address", model.User.Email);
                        Row("Phone Number", model.User.PhoneNumber ?? "-");
                        Row("Date of Birth", model.User.DateOfBirth.ToString("dd MMM yyyy"));
                    });

                    col.Item().PaddingVertical(20);

                    col.Item().Text("LOAN INFORMATION")
                        .Bold()
                        .FontSize(14)
                        .FontColor(Colors.Blue.Darken2);

                    col.Item().LineHorizontal(1);

                    col.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(170);
                            columns.RelativeColumn();
                        });

                        void Row(string label, string value)
                        {
                            table.Cell().Padding(5).Text(label).Bold();
                            table.Cell().Padding(5).Text(value);
                        }

                        Row("Loan ID", model.Loan.LoanId.ToString());
                        Row("Loan Type", model.LoanType.LoanName);
                        Row("Loan Amount Sanctioned", $"₹ {model.Loan.LoanAmount:N2}");
                        Row("Principal Repaid", $"₹ {model.Loan.PrincipalAmount:N2}");
                        Row("Total Interest Paid", $"₹ {model.Loan.InterestAmount:N2}");
                        Row("Interest Rate", $"{model.Loan.InterestRate}% per annum");
                        Row("Tenure", $"{model.Loan.TenureMonths} months");
                        Row("Loan Start Date", model.Loan.CreatedAt.ToString("dd MMM yyyy"));
                        Row("Current Status", model.Loan.LoanStatus.ToString());
                    });

                    col.Item().PaddingVertical(25);

                    col.Item().Background(Colors.Grey.Lighten4).Padding(15).Text(text =>
                    {
                        text.Span("DECLARATION\n\n").Bold().FontSize(13);
                        text.Span("This is to formally certify that ")
                            .FontSize(11);
                        text.Span(model.User.FullName).Bold();
                        text.Span(" has successfully repaid and settled the above-mentioned loan account in full. ");
                        text.Span("As per our records, there are no outstanding dues, penalties, or liabilities pending under this loan account. ");
                        text.Span("NovaLoan hereby issues this No Objection Certificate as confirmation of full and final settlement.");
                    });

                    col.Item().PaddingVertical(40);

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("________________________")
                                .FontSize(12);

                            col.Item().Text("Authorized Signatory")
                                .Bold();

                            col.Item().Text("NovaLoan Financial Services")
                                .FontSize(10);
                        });

                        row.RelativeItem().AlignRight().Column(col =>
                        {
                            col.Item().Border(1)
                                .BorderColor(Colors.Blue.Medium)
                                .Padding(10)
                                .AlignCenter()
                                .Text("DIGITALLY VERIFIED")
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);
                        });
                    });
                });

                page.Footer().Column(footer =>
                {
                    footer.Item().LineHorizontal(1);

                    footer.Item().PaddingTop(5).AlignCenter().Text(text =>
                    {
                        text.Span("This is a system-generated document and does not require a physical signature. ")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken1);

                        text.Span("For verification, contact support@novaloan.com")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken1);
                    });
                });
            });
        })
        .GeneratePdf(stream);

        return stream.ToArray();
    }
}
