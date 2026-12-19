using SavingsPortal.Api.Services;

namespace SavingsPortal.Tests;

public class AccountServiceTests
{
    [Fact]
    public async Task Balance_history_has_one_end_of_day_point_per_india_date()
    {
        var bank = new TestBank(balance: 0m);       // 10 Jan, noon in India
        await bank.DepositAsync(100m);
        await bank.DepositAsync(50m);               // same day: only the final balance counts
        bank.Clock.Advance(TimeSpan.FromHours(13)); // 01:00 on 11 Jan in India, still 10 Jan in UTC
        await bank.DepositAsync(25m);

        var history = await bank.BalanceHistoryAsync();

        Assert.Equal(
            [new BalancePointDto(new DateOnly(2026, 1, 10), 150m), new BalancePointDto(new DateOnly(2026, 1, 11), 175m)],
            history);
    }
}
