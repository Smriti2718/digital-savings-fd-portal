namespace SavingsPortal.Api.Services;

public class RateSlab
{
    public int MinMonths { get; set; }
    public int MaxMonths { get; set; }
    public decimal Rate { get; set; }
}

public class FdOptions
{
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public decimal PrematurePenaltyPercent { get; set; }
    public int MinDaysForInterest { get; set; }
    public List<RateSlab> RateSlabs { get; set; } = [];

    public decimal? RateFor(int tenureMonths) =>
        RateSlabs.FirstOrDefault(s => tenureMonths >= s.MinMonths && tenureMonths <= s.MaxMonths)?.Rate;

    public decimal RateForPeriodHeld(int monthsHeld)
    {
        var ordered = RateSlabs.OrderBy(s => s.MinMonths).ToList();
        return RateFor(monthsHeld)
            ?? (monthsHeld < ordered[0].MinMonths ? ordered[0].Rate : ordered[^1].Rate);
    }
}