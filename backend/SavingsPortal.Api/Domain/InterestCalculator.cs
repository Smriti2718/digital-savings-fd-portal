namespace SavingsPortal.Api.Domain;

public record PrematureClosureResult(
    int DaysHeld,
    decimal ApplicableRate,
    decimal InterestPaid,
    decimal PenaltyAmount,
    decimal PayoutAmount);

public static class InterestCalculator
{
    public static decimal RoundMoney(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);

    public static DateOnly MaturityDate(DateOnly startDate, int tenureMonths) =>
        startDate.AddMonths(tenureMonths);

    // A = P * (1 + r/400)^(quarters), quarters = years * 4
    public static decimal CompoundedAmount(decimal principal, decimal annualRatePercent, double years)
    {
        var quarterlyRate = (double)annualRatePercent / 400d;
        var factor = Math.Pow(1d + quarterlyRate, 4 * years);
        return RoundMoney(principal * (decimal)factor);
    }

    public static decimal MaturityAmount(decimal principal, decimal annualRatePercent, int tenureMonths) =>
        CompoundedAmount(principal, annualRatePercent, tenureMonths / 12d);

    public static PrematureClosureResult PrematureClosure(
        decimal principal,
        decimal bookedRate,
        decimal cardRateForPeriodHeld,
        decimal penaltyPercent,
        DateOnly startDate,
        DateOnly closureDate,
        int minDaysForInterest)
    {
        var daysHeld = closureDate.DayNumber - startDate.DayNumber;
        var years = daysHeld / 365d;
        var interestAtBookedRate = CompoundedAmount(principal, bookedRate, years) - principal;

        if (daysHeld < minDaysForInterest)
            return new PrematureClosureResult(daysHeld, 0m, 0m, interestAtBookedRate, principal);

        var applicableRate = Math.Max(0m, Math.Min(bookedRate, cardRateForPeriodHeld) - penaltyPercent);
        var payout = CompoundedAmount(principal, applicableRate, years);
        var interestPaid = payout - principal;
        var penalty = Math.Max(0m, interestAtBookedRate - interestPaid);

        return new PrematureClosureResult(daysHeld, applicableRate, interestPaid, penalty, payout);
    }

    // Simple interest on a balance for a number of days: balance * rate * days / 365, kept to 4 decimals.
    public static decimal SavingsInterest(decimal balance, decimal annualRatePercent, int days)
    {
        if (days <= 0 || balance <= 0)
            return 0m;

        return Math.Round(balance * annualRatePercent / 100m * days / 365m, 4, MidpointRounding.AwayFromZero);
    }
}