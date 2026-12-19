using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using SavingsPortal.Api.Data;
using SavingsPortal.Api.Domain;
using SavingsPortal.Api.Services;

namespace SavingsPortal.Tests;

// A small bank for one test: its own in-memory database, one customer and a clock the test controls.
// Every call uses a new DbContext, like separate web requests, so tests check what was really saved.
public class TestBank
{
    public const int CustomerId = 1;

    private readonly DbContextOptions<BankDbContext> _options =
        new DbContextOptionsBuilder<BankDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

    // 10 Jan 2026, noon in India.
    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 1, 10, 6, 30, 0, TimeSpan.Zero));

    public TestBank(decimal balance = 100_000m)
    {
        var today = BankCalendar.Today(Clock);
        using var db = NewDb();
        db.Customers.Add(new Customer
        {
            Id = CustomerId,
            FullName = "Test Customer",
            Email = "test@example.com",
            Account = new SavingsAccount
            {
                AccountNumber = "SB-TEST",
                Balance = balance,
                OpenedOn = today,
                AnnualInterestRate = 3.50m,
                LastAccrualDate = today,
                LastInterestCreditDate = today
            }
        });
        db.SaveChanges();
    }

    public void AdvanceDays(int days) => Clock.Advance(TimeSpan.FromDays(days));

    public async Task DepositAsync(decimal amount)
    {
        await using var db = NewDb();
        await new AccountService(db, Clock).DepositAsync(CustomerId, amount);
    }

    public async Task<List<BalancePointDto>> BalanceHistoryAsync()
    {
        await using var db = NewDb();
        return await new AccountService(db, Clock).BalanceHistoryAsync(CustomerId);
    }

    public async Task<FixedDepositDto> OpenFdAsync(decimal amount, int months)
    {
        await using var db = NewDb();
        return await Fds(db).OpenAsync(CustomerId, amount, months);
    }

    public async Task<FixedDepositDto> CloseFdAsync(int fdId, int customerId = CustomerId)
    {
        await using var db = NewDb();
        return await Fds(db).CloseEarlyAsync(customerId, fdId);
    }

    public async Task<InterestRunDto> RunInterestAsync()
    {
        await using var db = NewDb();
        return await new InterestService(db, Clock).RunAsync("test");
    }

    public async Task<SavingsAccount> AccountAsync()
    {
        await using var db = NewDb();
        return await db.SavingsAccounts.Include(a => a.Transactions).SingleAsync();
    }

    public async Task<FixedDeposit> FdAsync(int id)
    {
        await using var db = NewDb();
        return await db.FixedDeposits.SingleAsync(f => f.Id == id);
    }

    private BankDbContext NewDb() => new(_options);

    private FixedDepositService Fds(BankDbContext db) => new(db, Options.Create(FdSettings), Clock);

    // Same product rules as appsettings.json.
    private static readonly FdOptions FdSettings = new()
    {
        MinAmount = 1_000m,
        MaxAmount = 10_000_000m,
        PrematurePenaltyPercent = 1.0m,
        MinDaysForInterest = 7,
        RateSlabs =
        [
            new() { MinMonths = 3, MaxMonths = 5, Rate = 5.50m },
            new() { MinMonths = 6, MaxMonths = 11, Rate = 6.25m },
            new() { MinMonths = 12, MaxMonths = 23, Rate = 6.90m },
            new() { MinMonths = 24, MaxMonths = 35, Rate = 7.10m },
            new() { MinMonths = 36, MaxMonths = 60, Rate = 7.25m }
        ]
    };
}
