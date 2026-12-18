using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(BankDbContext db)
    {
        if (await db.Customers.AnyAsync())
            return;

        var customer = new Customer
        {
            FullName = "Asha Verma",
            Email = "asha@example.com",
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow,
            Account = new SavingsAccount
            {
                AccountNumber = "SB0000000001",
                Balance = 0,
                OpenedOn = DateOnly.FromDateTime(DateTime.UtcNow)
            }
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync();
    }
}