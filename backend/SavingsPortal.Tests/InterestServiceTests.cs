using SavingsPortal.Api.Domain;

namespace SavingsPortal.Tests;

public class InterestServiceTests
{
    [Fact]
    public async Task Running_twice_on_the_same_day_adds_nothing_the_second_time()
    {
        var bank = new TestBank(balance: 100_000m);
        bank.AdvanceDays(10);   // still January: interest accrues but is not credited yet

        var first = await bank.RunInterestAsync();
        var second = await bank.RunInterestAsync();

        Assert.Equal(95.8904m, first.InterestAccrued);
        Assert.Equal(0m, second.InterestAccrued);

        var account = await bank.AccountAsync();
        Assert.Equal(95.8904m, account.AccruedInterest);
        Assert.Equal(100_000m, account.Balance);
        Assert.Empty(account.Transactions);
    }

    [Fact]
    public async Task A_new_month_credits_interest_once_in_whole_paise()
    {
        var bank = new TestBank(balance: 100_000m);
        bank.AdvanceDays(30);   // 9 Feb

        await bank.RunInterestAsync();
        await bank.RunInterestAsync();

        var account = await bank.AccountAsync();
        var credit = Assert.Single(account.Transactions);
        Assert.Equal(TransactionType.InterestCredit, credit.Type);
        Assert.Equal(287.67m, credit.Amount);
        Assert.Equal(100_287.67m, account.Balance);
        Assert.Equal(0.0012m, account.AccruedInterest);   // 287.6712 earned, the remainder is carried forward
    }

    [Fact]
    public async Task An_fd_is_not_paid_before_its_maturity_date()
    {
        var bank = new TestBank(balance: 20_000m);
        var fd = await bank.OpenFdAsync(20_000m, 3);   // matures 10 Apr
        bank.AdvanceDays(89);                          // 9 Apr

        var run = await bank.RunInterestAsync();

        Assert.Equal(0, run.FdsMatured);
        Assert.Equal(FdStatus.Active, (await bank.FdAsync(fd.Id)).Status);
    }

    [Fact]
    public async Task A_matured_fd_is_paid_exactly_once()
    {
        var bank = new TestBank(balance: 20_000m);
        var fd = await bank.OpenFdAsync(20_000m, 3);
        bank.AdvanceDays(90);   // 10 Apr, the maturity date

        var first = await bank.RunInterestAsync();
        var second = await bank.RunInterestAsync();

        Assert.Equal(1, first.FdsMatured);
        Assert.Equal(0, second.FdsMatured);
        Assert.Equal(FdStatus.Matured, (await bank.FdAsync(fd.Id)).Status);

        // The savings balance was 0 while the FD ran, so the payout is the only money in.
        var account = await bank.AccountAsync();
        Assert.Equal(20_275m, account.Balance);
        Assert.Single(account.Transactions, t => t.Type == TransactionType.FdMaturity);
    }
}
