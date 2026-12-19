using SavingsPortal.Api.Domain;
using Xunit;

namespace SavingsPortal.Tests;

public class InterestCalculatorTests
{
    [Fact]
    public void MaturityAmount_50000_at_6_90_for_12_months()
    {
        var amount = InterestCalculator.MaturityAmount(50_000m, 6.90m, 12);

        Assert.Equal(53_540.30m, amount);
    }

    [Fact]
    public void MaturityDate_uses_calendar_months_and_month_end()
    {
        var maturity = InterestCalculator.MaturityDate(new DateOnly(2026, 11, 30), 3);

        Assert.Equal(new DateOnly(2027, 2, 28), maturity);
    }

    [Fact]
    public void PrematureClosure_after_200_days_uses_lower_rate_minus_penalty()
    {
        var start = new DateOnly(2026, 1, 1);

        var result = InterestCalculator.PrematureClosure(
            50_000m, bookedRate: 6.90m, cardRateForPeriodHeld: 6.25m, penaltyPercent: 1.00m,
            start, start.AddDays(200), minDaysForInterest: 7);

        Assert.Equal(5.25m, result.ApplicableRate);
        Assert.Equal(51_449.62m, result.PayoutAmount);
        Assert.Equal(460.24m, result.PenaltyAmount);
    }

    [Fact]
    public void PrematureClosure_within_7_days_returns_principal_only()
    {
        var start = new DateOnly(2026, 1, 1);

        var result = InterestCalculator.PrematureClosure(
            50_000m, 6.90m, 6.25m, 1.00m, start, start.AddDays(5), 7);

        Assert.Equal(0m, result.InterestPaid);
        Assert.Equal(50_000m, result.PayoutAmount);
    }

    [Fact]
    public void SavingsInterest_100000_at_3_50_for_30_days()
    {
        Assert.Equal(287.6712m, InterestCalculator.SavingsInterest(100_000m, 3.50m, 30));
    }

    [Fact]
    public void SavingsInterest_zero_days_is_zero()
    {
        Assert.Equal(0m, InterestCalculator.SavingsInterest(100_000m, 3.50m, 0));
    }
}
