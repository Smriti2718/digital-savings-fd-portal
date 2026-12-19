using SavingsPortal.Api.Domain;

namespace SavingsPortal.Tests;

public class FixedDepositServiceTests
{
    [Fact]
    public async Task Opening_an_fd_debits_savings_and_uses_the_slab_rate()
    {
        var bank = new TestBank(balance: 100_000m);

        var fd = await bank.OpenFdAsync(50_000m, 12);

        Assert.Equal(6.90m, fd.AnnualInterestRate);
        Assert.Equal(53_540.30m, fd.MaturityAmount);
        Assert.Equal(new DateOnly(2027, 1, 10), fd.MaturityDate);

        var account = await bank.AccountAsync();
        Assert.Equal(50_000m, account.Balance);
        Assert.Equal(TransactionType.FdOpen, Assert.Single(account.Transactions).Type);
    }

    [Theory]
    [InlineData(50_000, 2)]       // shorter than the first slab
    [InlineData(50_000, 61)]      // longer than the last slab
    [InlineData(999, 12)]         // below the minimum amount
    [InlineData(10_000_001, 12)]  // above the maximum amount
    [InlineData(100_001, 12)]     // more than the savings balance
    public async Task Invalid_fd_requests_are_rejected_and_take_no_money(int amount, int months)
    {
        var bank = new TestBank(balance: 100_000m);

        await Assert.ThrowsAsync<DomainException>(() => bank.OpenFdAsync(amount, months));

        Assert.Equal(100_000m, (await bank.AccountAsync()).Balance);
    }

    [Fact]
    public async Task Closing_within_7_days_returns_only_the_principal()
    {
        var bank = new TestBank(balance: 100_000m);
        var fd = await bank.OpenFdAsync(50_000m, 12);
        bank.AdvanceDays(6);

        var closed = await bank.CloseFdAsync(fd.Id);

        Assert.Equal("ClosedPremature", closed.Status);
        Assert.Equal(50_000m, closed.PayoutAmount);
        Assert.Equal(100_000m, (await bank.AccountAsync()).Balance);
    }

    [Fact]
    public async Task Closing_the_same_fd_twice_is_rejected_and_pays_once()
    {
        var bank = new TestBank(balance: 100_000m);
        var fd = await bank.OpenFdAsync(50_000m, 12);
        await bank.CloseFdAsync(fd.Id);

        await Assert.ThrowsAsync<DomainException>(() => bank.CloseFdAsync(fd.Id));

        Assert.Equal(100_000m, (await bank.AccountAsync()).Balance);
    }

    [Fact]
    public async Task A_customer_cannot_close_someone_elses_fd()
    {
        var bank = new TestBank();
        var fd = await bank.OpenFdAsync(50_000m, 12);

        await Assert.ThrowsAsync<DomainException>(() => bank.CloseFdAsync(fd.Id, customerId: 999));

        Assert.Equal(FdStatus.Active, (await bank.FdAsync(fd.Id)).Status);
    }
}
