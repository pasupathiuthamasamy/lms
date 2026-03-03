using LoanManagementSystem.Api.Data.Seed;
using LoanManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanManagementSystem.Api.Data.Configurations;

public class KycConfiguration : IEntityTypeConfiguration<KycDetails>
{
    public void Configure(EntityTypeBuilder<KycDetails> builder)
    {
        builder.HasData(KycDetailsSeed.Get());
    }
}
