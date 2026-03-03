using LoanManagementSystem.Api.Data.Seed;
using LoanManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanManagementSystem.Api.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasData(AdminSeed.Get());
        builder.HasData(ManagerSeed.Get());
        builder.HasData(CustomerSeed.Get());
    }
}
