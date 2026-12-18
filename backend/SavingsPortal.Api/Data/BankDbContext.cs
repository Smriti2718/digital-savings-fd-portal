using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Data;

public class BankDbContext(DbContextOptions<BankDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();
    public DbSet<AccountTransaction> Transactions => Set<AccountTransaction>();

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
    }
}