using LoanManagementSystem.Api.Data.Seed;
using LoanManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanManagementSystem.Api.Data.Configurations;

public class LoanOverdueConfiguration : IEntityTypeConfiguration<LoanOverdue>
{
    public void Configure(EntityTypeBuilder<LoanOverdue> builder)
    {
        builder.HasData(LoanOverdueSeed.Get());
    }
}
