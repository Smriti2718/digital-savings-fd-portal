using SavingsPortal.Api.Domain;

namespace SavingsPortal.Tests;

public class LedgerTests
{
    private static readonly DateTime Now = new(2026, 1, 10, 6, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Deposit_raises_balance_and_records_a_transaction()
    {
        var account = new SavingsAccount { Balance = 1_000m };

        var transaction = Ledger.Post(account, TransactionType.Deposit, 250.50m, "Deposit", Now);

        Assert.Equal(1_250.50m, account.Balance);
        Assert.Equal(1_250.50m, transaction.BalanceAfter);
        Assert.Same(transaction, Assert.Single(account.Transactions));
    }

    [Fact]
    public void Withdrawing_more_than_the_balance_is_rejected_and_changes_nothing()
    {
        var account = new SavingsAccount { Balance = 1_000m };

        Assert.Throws<DomainException>(() =>
            Ledger.Post(account, TransactionType.Withdrawal, 1_000.01m, "Withdrawal", Now));

        Assert.Equal(1_000m, account.Balance);
        Assert.Empty(account.Transactions);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("10.005")]
    public void Invalid_amounts_are_rejected(string amount)
    {
        var account = new SavingsAccount { Balance = 1_000m };
        var value = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Throws<DomainException>(() =>
            Ledger.Post(account, TransactionType.Deposit, value, "Deposit", Now));

        Assert.Equal(1_000m, account.Balance);
    }

    [Theory]
    [InlineData(TransactionType.Deposit, true)]
    [InlineData(TransactionType.InterestCredit, true)]
    [InlineData(TransactionType.FdMaturity, true)]
    [InlineData(TransactionType.FdPrematureClosure, true)]
    [InlineData(TransactionType.Withdrawal, false)]
    [InlineData(TransactionType.FdOpen, false)]
    public void IsCredit_matches_the_direction_of_money(TransactionType type, bool expected)
    {
        Assert.Equal(expected, Ledger.IsCredit(type));
    }
}
