using LoanManagementSystem.Api.Data.Seed;
using LoanManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanManagementSystem.Api.Data.Configurations;

public class NomineeDetailsConfiguration : IEntityTypeConfiguration<NomineeDetails>
{
    public void Configure(EntityTypeBuilder<NomineeDetails> builder)
    {
        builder.HasData(NomineeDetailsSeed.Get());
    }
}
