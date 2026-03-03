using System.Reflection;
using LoanManagementSystem.Api.Data.Configurations;
using LoanManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LoanManagementSystem.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<KycDetails> KycDetails { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<CreditScore> CreditScores { get; set; }
        public DbSet<LoanType> LoanTypes { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<NomineeDetails> NomineeDetails { get; set; }
        public DbSet<RepaymentSchedule> RepaymentSchedules { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<LoanOverdue> LoanOverdues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType.IsEnum)
                    {
                        var converterType = typeof(EnumToStringConverter<>).MakeGenericType(
                            property.ClrType
                        );

                        var converter = (ValueConverter)Activator.CreateInstance(converterType)!;

                        property.SetValueConverter(converter);
                    }
                }
            }

            modelBuilder.ApplyConfiguration(new LoanTypeConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new KycConfiguration());
            modelBuilder.ApplyConfiguration(new CreditScoreConfiguration());
            modelBuilder.ApplyConfiguration(new NomineeDetailsConfiguration());
            modelBuilder.ApplyConfiguration(new LoanConfiguration());
            modelBuilder.ApplyConfiguration(new DocumentConfiguration());
            modelBuilder.ApplyConfiguration(new RepaymentScheduleConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            modelBuilder.ApplyConfiguration(new LoanOverdueConfiguration());

            modelBuilder
                .Entity<KycDetails>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(k => k.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<Document>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<CreditScore>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<NomineeDetails>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<Document>()
                .HasOne<Loan>()
                .WithMany()
                .HasForeignKey(d => d.LoanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<RepaymentSchedule>()
                .HasOne<Loan>()
                .WithMany()
                .HasForeignKey(r => r.LoanId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder
                .Entity<Payment>()
                .HasOne<Loan>()
                .WithMany()
                .HasForeignKey(p => p.LoanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<Payment>()
                .HasOne<RepaymentSchedule>()
                .WithMany()
                .HasForeignKey(p => p.Scheduled_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Loan>().Property(x => x.IsAgreementSigned).HasDefaultValue(false);
        }
    }
}
