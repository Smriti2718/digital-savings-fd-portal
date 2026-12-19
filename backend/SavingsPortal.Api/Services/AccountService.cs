using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Data;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Services;

public record TransactionDto(long Id, string Type, bool IsCredit, decimal Amount, decimal BalanceAfter, string Description, DateTime CreatedAt);

public record AccountSummaryDto(string AccountNumber, decimal Balance, decimal AnnualInterestRate,
    decimal AccruedInterest, List<TransactionDto> RecentTransactions);

public record BalancePointDto(DateOnly Date, decimal Balance);

public class AccountService(BankDbContext db, TimeProvider clock)
{
    public async Task<AccountSummaryDto> GetSummaryAsync(int customerId)
    {
        var account = await FindAccountAsync(customerId);

        var recent = await db.Transactions
            .Where(t => t.SavingsAccountId == account.Id)
            .OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id)
            .Take(10)
            .Select(t => ToDto(t))
            .ToListAsync();

        return new AccountSummaryDto(account.AccountNumber, account.Balance, account.AnnualInterestRate,
            account.AccruedInterest, recent);
    }

    // End-of-day balance for each day that had a transaction: the latest 180 such days, oldest first.
    public async Task<List<BalancePointDto>> BalanceHistoryAsync(int customerId)
    {
        var account = await FindAccountAsync(customerId);

        var rows = await db.Transactions
            .Where(t => t.SavingsAccountId == account.Id)
            .OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
            .Select(t => new { t.CreatedAt, t.BalanceAfter })
            .ToListAsync();

        return rows
            .GroupBy(t => BankCalendar.DateOf(t.CreatedAt))
            .Select(day => new BalancePointDto(day.Key, day.Last().BalanceAfter))
            .TakeLast(180)
            .ToList();
    }

    public Task<TransactionDto> DepositAsync(int customerId, decimal amount) =>
        PostAsync(customerId, TransactionType.Deposit, amount, "Deposit");

    public Task<TransactionDto> WithdrawAsync(int customerId, decimal amount) =>
        PostAsync(customerId, TransactionType.Withdrawal, amount, "Withdrawal");

    private async Task<TransactionDto> PostAsync(int customerId, TransactionType type, decimal amount, string description)
    {
        var account = await FindAccountAsync(customerId);
        var transaction = Ledger.Post(account, type, amount, description, clock.GetUtcNow().UtcDateTime);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new DomainException("Your account was updated by another request. Please try again.");
        }

        return ToDto(transaction);
    }

    private async Task<SavingsAccount> FindAccountAsync(int customerId) =>
        await db.SavingsAccounts.SingleOrDefaultAsync(a => a.CustomerId == customerId)
        ?? throw new DomainException("No savings account found.");

    private static TransactionDto ToDto(AccountTransaction t) =>
        new(t.Id, t.Type.ToString(), Ledger.IsCredit(t.Type), t.Amount, t.BalanceAfter, t.Description,
            DateTime.SpecifyKind(t.CreatedAt, DateTimeKind.Utc));
}
