using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SavingsPortal.Api.Data;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Services;

public record FdProductDto(decimal MinAmount, decimal MaxAmount, decimal PrematurePenaltyPercent, List<RateSlab> RateSlabs);

public record FdQuoteDto(decimal Principal, int TenureMonths, decimal AnnualInterestRate,
    DateOnly StartDate, DateOnly MaturityDate, decimal MaturityAmount, decimal InterestEarned);

public record FixedDepositDto(int Id, string FdNumber, decimal Principal, decimal AnnualInterestRate,
    int TenureMonths, DateOnly StartDate, DateOnly MaturityDate, decimal MaturityAmount, string Status,
    DateOnly? ClosedOn, decimal? PayoutAmount, decimal? PenaltyAmount);

public class FixedDepositService(BankDbContext db, IOptions<FdOptions> options, TimeProvider clock)
{
    private FdOptions Fd => options.Value;

    public FdProductDto GetProduct() =>
        new(Fd.MinAmount, Fd.MaxAmount, Fd.PrematurePenaltyPercent, Fd.RateSlabs);

    public FdQuoteDto Quote(decimal amount, int tenureMonths)
    {
        if (amount < Fd.MinAmount || amount > Fd.MaxAmount)
            throw new DomainException($"FD amount must be between {Fd.MinAmount:0} and {Fd.MaxAmount:0}.");

        var rate = Fd.RateFor(tenureMonths)
            ?? throw new DomainException($"No FD product for a tenure of {tenureMonths} months.");

        var start = BankCalendar.Today(clock);
        var maturityAmount = InterestCalculator.MaturityAmount(amount, rate, tenureMonths);

        return new FdQuoteDto(amount, tenureMonths, rate, start,
            InterestCalculator.MaturityDate(start, tenureMonths), maturityAmount, maturityAmount - amount);
    }

    public async Task<FixedDepositDto> OpenAsync(int customerId, decimal amount, int tenureMonths)
    {
        var quote = Quote(amount, tenureMonths);

        var account = await db.SavingsAccounts.SingleOrDefaultAsync(a => a.CustomerId == customerId)
            ?? throw new DomainException("No savings account found.");

        var fdNumber = "FD" + Random.Shared.NextInt64(1_000_000_000, 9_999_999_999);
        var now = clock.GetUtcNow().UtcDateTime;

        // Money leaves savings through the Ledger: same overdraft and amount checks as a withdrawal.
        Ledger.Post(account, TransactionType.FdOpen, amount, $"Opened FD {fdNumber}", now);

        var fd = new FixedDeposit
        {
            FdNumber = fdNumber,
            CustomerId = customerId,
            Account = account,
            Principal = amount,
            AnnualInterestRate = quote.AnnualInterestRate,
            TenureMonths = tenureMonths,
            StartDate = quote.StartDate,
            MaturityDate = quote.MaturityDate,
            MaturityAmount = quote.MaturityAmount,
            CreatedAt = now
        };
        db.FixedDeposits.Add(fd);

        await SaveAsync();
        return ToDto(fd);
    }

    public async Task<List<FixedDepositDto>> ListAsync(int customerId)
    {
        var fds = await db.FixedDeposits
            .Where(f => f.CustomerId == customerId)
            .OrderByDescending(f => f.Id)
            .ToListAsync();
        return fds.Select(ToDto).ToList();
    }

    public async Task<PrematureClosureResult> PreviewClosureAsync(int customerId, int fdId)
    {
        var fd = await FindActiveFdAsync(customerId, fdId);
        return CalculateClosure(fd, BankCalendar.Today(clock));
    }

    public async Task<FixedDepositDto> CloseEarlyAsync(int customerId, int fdId)
    {
        var fd = await FindActiveFdAsync(customerId, fdId);
        var today = BankCalendar.Today(clock);
        var result = CalculateClosure(fd, today);

        Ledger.Post(fd.Account, TransactionType.FdPrematureClosure, result.PayoutAmount,
            $"Premature closure of FD {fd.FdNumber}", clock.GetUtcNow().UtcDateTime);

        fd.Status = FdStatus.ClosedPremature;
        fd.ClosedOn = today;
        fd.PayoutAmount = result.PayoutAmount;
        fd.PenaltyAmount = result.PenaltyAmount;

        await SaveAsync();
        return ToDto(fd);
    }

    private PrematureClosureResult CalculateClosure(FixedDeposit fd, DateOnly today)
    {
        if (today >= fd.MaturityDate)
            throw new DomainException("This FD has matured. The payout is credited automatically.");

        var monthsHeld = (today.Year - fd.StartDate.Year) * 12 + today.Month - fd.StartDate.Month;
        if (today.Day < fd.StartDate.Day)
            monthsHeld--;

        return InterestCalculator.PrematureClosure(
            fd.Principal, fd.AnnualInterestRate, Fd.RateForPeriodHeld(monthsHeld),
            Fd.PrematurePenaltyPercent, fd.StartDate, today, Fd.MinDaysForInterest);
    }

    private async Task<FixedDeposit> FindActiveFdAsync(int customerId, int fdId)
    {
        // CustomerId in the filter: a customer can never touch someone else's FD.
        var fd = await db.FixedDeposits
            .Include(f => f.Account)
            .SingleOrDefaultAsync(f => f.Id == fdId && f.CustomerId == customerId)
            ?? throw new DomainException("FD not found.");

        if (fd.Status != FdStatus.Active)
            throw new DomainException("Only active FDs can be closed.");

        return fd;
    }

    private async Task SaveAsync()
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new DomainException("Your account was updated by another request. Please try again.");
        }
    }

    private static FixedDepositDto ToDto(FixedDeposit f) =>
        new(f.Id, f.FdNumber, f.Principal, f.AnnualInterestRate, f.TenureMonths, f.StartDate,
            f.MaturityDate, f.MaturityAmount, f.Status.ToString(), f.ClosedOn, f.PayoutAmount, f.PenaltyAmount);
}