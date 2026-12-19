using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(BankDbContext db, IPasswordHasher<Customer> hasher)
    {
        if (await db.Customers.AnyAsync())
            return;

        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);

        var asha = new Customer
        {
            FullName = "Asha Verma",
            Email = "asha@example.com",
            Role = UserRole.Customer,
            CreatedAt = now,
            Account = new SavingsAccount
            {
                AccountNumber = "SB0000000001",
                Balance = 0,
                OpenedOn = today,
                AnnualInterestRate = 3.50m,
                LastAccrualDate = today,
                LastInterestCreditDate = today
            }
        };
        asha.PasswordHash = hasher.HashPassword(asha, "Customer@123");

        var admin = new Customer
        {
            FullName = "Bank Admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            CreatedAt = now
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

        db.Customers.AddRange(asha, admin);
        await db.SaveChangesAsync();
    }
}
