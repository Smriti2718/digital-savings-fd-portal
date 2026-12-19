using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Data;

public class BankDbContext(DbContextOptions<BankDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();
    public DbSet<AccountTransaction> Transactions => Set<AccountTransaction>();
    public DbSet<FixedDeposit> FixedDeposits => Set<FixedDeposit>();
    public DbSet<InterestRunLog> InterestRunLogs => Set<InterestRunLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(200);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);

            e.HasOne(x => x.Account)
             .WithOne(a => a.Customer)
             .HasForeignKey<SavingsAccount>(a => a.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SavingsAccount>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("CK_SavingsAccounts_Balance", "[Balance] >= 0"));
            e.Property(x => x.AccountNumber).HasMaxLength(20);
            e.HasIndex(x => x.AccountNumber).IsUnique();
            e.Property(x => x.Balance).HasPrecision(18, 2);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.Property(x => x.AnnualInterestRate).HasPrecision(5, 2);
            e.Property(x => x.AccruedInterest).HasPrecision(18, 4);
        });

        modelBuilder.Entity<AccountTransaction>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("CK_Transactions_Amount", "[Amount] > 0"));
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.BalanceAfter).HasPrecision(18, 2);
            e.Property(x => x.Description).HasMaxLength(200);
            e.HasIndex(x => new { x.SavingsAccountId, x.CreatedAt });

            e.HasOne(x => x.Account)
             .WithMany(a => a.Transactions)
             .HasForeignKey(x => x.SavingsAccountId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FixedDeposit>(e =>
        {
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_FixedDeposits_Principal", "[Principal] > 0");
                t.HasCheckConstraint("CK_FixedDeposits_Tenure", "[TenureMonths] > 0");
                t.HasCheckConstraint("CK_FixedDeposits_Dates", "[MaturityDate] > [StartDate]");
            });
            e.Property(x => x.FdNumber).HasMaxLength(20);
            e.HasIndex(x => x.FdNumber).IsUnique();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Principal).HasPrecision(18, 2);
            e.Property(x => x.AnnualInterestRate).HasPrecision(5, 2);
            e.Property(x => x.MaturityAmount).HasPrecision(18, 2);
            e.Property(x => x.PayoutAmount).HasPrecision(18, 2);
            e.Property(x => x.PenaltyAmount).HasPrecision(18, 2);
            e.HasIndex(x => new { x.Status, x.MaturityDate });

            e.HasOne(x => x.Customer)
             .WithMany(c => c.FixedDeposits)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Account)
             .WithMany()
             .HasForeignKey(x => x.SavingsAccountId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InterestRunLog>(e =>
        {
            e.Property(x => x.TriggeredBy).HasMaxLength(100);
            e.Property(x => x.InterestAccrued).HasPrecision(18, 4);
            e.Property(x => x.InterestCredited).HasPrecision(18, 2);
            e.Property(x => x.FdPayout).HasPrecision(18, 2);
        });
    }
}
