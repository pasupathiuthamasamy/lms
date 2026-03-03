using LoanManagementSystem.Api.Models;

namespace LoanManagementSystem.Api.Data.Seed;

public static class LoanTypeSeed
{
    public static IEnumerable<LoanType> Get()
    {
        return new[]
        {
            new LoanType
            {
                LoanTypeId = Guid.Parse("9f568180-bff7-4491-b269-634d6562d189"),
                LoanName = "Education Loan",
                Description =
                    "Loan for educational purposes, such as tuition fees and study materials",
                Interest = 10.0m,
                Eligibility =
                    "Age: 18+, Course Type: Recognized Institution, Co-Applicant Required: Yes",
                DocumentsRequired =
                    "Co-Applicant Income Certificate, Nominee Relationship Proof, Fee Structure Document, Bonafide Certificate",
            },
            new LoanType
            {
                LoanTypeId = Guid.Parse("e7eb6f58-2e5c-4239-80aa-6aa5dac22096"),
                LoanName = "Vehicle Loan",
                Description = "Loan for purchasing vehicles like cars or motorcycles",
                Interest = 8.5m,
                Eligibility = "Age: 21+, Annual Income: 300000, Valid Driving License Required",
                DocumentsRequired = "Driving License, Vehicle Seller Agreement",
            },
            new LoanType
            {
                LoanTypeId = Guid.Parse("8a3eda22-ae9f-431c-bc42-a75e0453a73d"),
                LoanName = "Consumer Loan",
                Description =
                    "Loan for personal consumption needs, such as electronics or household items",
                Interest = 7.5m,
                Eligibility = "Age: 18+, Annual Income: 250000, Employment: Salaried",
                DocumentsRequired = "Income Proof Certificate, Bank Statement (Last 6 Months)",
            },
            new LoanType
            {
                LoanTypeId = Guid.Parse("396333b3-b177-4215-b672-9e19f0d4e2a5"),
                LoanName = "Personal Loan",
                Description =
                    "Loan for specific personal expenses, such as medical bills or home renovations",
                Interest = 12.0m,
                Eligibility = "Age: 21+, Annual Income: 500000, Credit Score: 650+",
                DocumentsRequired = "Income Proof Certificate, Bank Statement (Last 5 Months)",
            },
        };
    }
}
