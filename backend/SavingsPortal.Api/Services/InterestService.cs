using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Data;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Services;

public record InterestRunDto(int Id, DateTime RunAt, DateOnly AsOfDate, string TriggeredBy,
    int AccountsAccrued, decimal InterestAccrued, int AccountsCredited, decimal InterestCredited,
    int FdsMatured, decimal FdPayout);

// End-of-day processing. The scheduler and the admin "run now" button both call RunAsync,
// so there is exactly one code path. Safe to run any number of times (idempotent).
public class InterestService(BankDbContext db, TimeProvider clock)
{
    public async Task<InterestRunDto> RunAsync(string triggeredBy, bool alwaysLog = true)
    {
        var today = BankCalendar.Today(clock);
        var now = clock.GetUtcNow().UtcDateTime;
        var log = new InterestRunLog { RunAt = now, AsOfDate = today, TriggeredBy = triggeredBy };

        // 1 + 2. Savings accounts: accrue interest for the days since the last run, credit it once a month.
        var accounts = await db.SavingsAccounts.ToListAsync();
        foreach (var account in accounts)
        {
            var days = today.DayNumber - account.LastAccrualDate.DayNumber;
            if (days > 0)
            {
                var interest = InterestCalculator.SavingsInterest(account.Balance, account.AnnualInterestRate, days);
                account.AccruedInterest += interest;
                account.LastAccrualDate = today;   // run again today: days = 0, nothing added
                if (interest > 0)
                {
                    log.AccountsAccrued++;
                    log.InterestAccrued += interest;
                }
            }

            var isNewMonth = today.Year != account.LastInterestCreditDate.Year
                          || today.Month != account.LastInterestCreditDate.Month;
            if (isNewMonth && today > account.LastInterestCreditDate)
            {
                // Credit whole paise only; the tiny remainder stays accrued for next month.
                var payable = Math.Floor(account.AccruedInterest * 100m) / 100m;
                if (payable > 0)
                {
                    Ledger.Post(account, TransactionType.InterestCredit, payable,
                        $"Savings interest up to {today:dd MMM yyyy}", now);
                    account.AccruedInterest -= payable;
                    log.AccountsCredited++;
                    log.InterestCredited += payable;
                }
                account.LastInterestCreditDate = today;   // only one credit per month
            }
        }

        // 3. Fixed deposits that reached maturity: pay the maturity amount into savings.
        var matured = await db.FixedDeposits
            .Include(f => f.Account)
            .Where(f => f.Status == FdStatus.Active && f.MaturityDate <= today)
            .ToListAsync();
        foreach (var fd in matured)
        {
            Ledger.Post(fd.Account, TransactionType.FdMaturity, fd.MaturityAmount,
                $"FD {fd.FdNumber} matured", now);
            fd.Status = FdStatus.Matured;   // no longer Active, so never paid twice
            fd.ClosedOn = today;
            fd.PayoutAmount = fd.MaturityAmount;
            log.FdsMatured++;
            log.FdPayout += fd.MaturityAmount;
        }

        var changedSomething = log.AccountsAccrued + log.AccountsCredited + log.FdsMatured > 0;
        if (alwaysLog || changedSomething)
            db.InterestRunLogs.Add(log);

        // Everything above is saved in ONE transaction: all of it, or none of it.
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new DomainException("An account changed while interest was running. Please run it again.");
        }

        return ToDto(log);
    }

    public async Task<List<InterestRunDto>> RecentRunsAsync()
    {
        var runs = await db.InterestRunLogs.OrderByDescending(r => r.Id).Take(20).ToListAsync();
        return runs.Select(ToDto).ToList();
    }

    private static InterestRunDto ToDto(InterestRunLog l) =>
        new(l.Id, DateTime.SpecifyKind(l.RunAt, DateTimeKind.Utc), l.AsOfDate, l.TriggeredBy,
            l.AccountsAccrued, l.InterestAccrued, l.AccountsCredited, l.InterestCredited, l.FdsMatured, l.FdPayout);
}
