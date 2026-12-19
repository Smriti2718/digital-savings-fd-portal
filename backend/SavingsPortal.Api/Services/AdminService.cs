using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Data;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Services;

public record CustomerRowDto(int Id, string FullName, string Email, string AccountNumber, decimal Balance,
    decimal AnnualInterestRate, decimal AccruedInterest, int ActiveFdCount, decimal ActiveFdPrincipal,
    decimal TotalDeposits);

public record ActiveFdRowDto(int Id, string FdNumber, string CustomerName, string AccountNumber, decimal Principal,
    decimal AnnualInterestRate, int TenureMonths, DateOnly StartDate, DateOnly MaturityDate,
    decimal MaturityAmount, int DaysToMaturity);

public record DepositReportDto(DateOnly AsOfDate, int CustomerCount, decimal TotalSavingsBalance,
    decimal TotalAccruedInterest, int ActiveFdCount, decimal TotalActiveFdPrincipal,
    decimal TotalActiveFdMaturityValue, decimal TotalDeposits);

// Read-only views for bank staff. Counts and sums run in SQL, not in memory.
public class AdminService(BankDbContext db, TimeProvider clock)
{
    public async Task<List<CustomerRowDto>> CustomersAsync()
    {
        var rows = await db.Customers
            .Where(c => c.Role == UserRole.Customer)
            .OrderBy(c => c.FullName)
            .Select(c => new
            {
                c.Id,
                c.FullName,
                c.Email,
                AccountNumber = c.Account != null ? c.Account.AccountNumber : "",
                Balance = c.Account != null ? c.Account.Balance : 0m,
                Rate = c.Account != null ? c.Account.AnnualInterestRate : 0m,
                Accrued = c.Account != null ? c.Account.AccruedInterest : 0m,
                FdCount = c.FixedDeposits.Count(f => f.Status == FdStatus.Active),
                FdPrincipal = c.FixedDeposits.Where(f => f.Status == FdStatus.Active).Sum(f => f.Principal)
            })
            .ToListAsync();

        return rows.Select(r => new CustomerRowDto(r.Id, r.FullName, r.Email, r.AccountNumber, r.Balance,
            r.Rate, r.Accrued, r.FdCount, r.FdPrincipal, r.Balance + r.FdPrincipal)).ToList();
    }

    public async Task<List<ActiveFdRowDto>> ActiveFdsAsync()
    {
        var today = BankCalendar.Today(clock);
        var rows = await db.FixedDeposits
            .Where(f => f.Status == FdStatus.Active)
            .OrderBy(f => f.MaturityDate)
            .ThenBy(f => f.Id)
            .Select(f => new
            {
                f.Id,
                f.FdNumber,
                CustomerName = f.Customer.FullName,
                f.Account.AccountNumber,
                f.Principal,
                f.AnnualInterestRate,
                f.TenureMonths,
                f.StartDate,
                f.MaturityDate,
                f.MaturityAmount
            })
            .ToListAsync();

        return rows.Select(f => new ActiveFdRowDto(f.Id, f.FdNumber, f.CustomerName, f.AccountNumber, f.Principal,
            f.AnnualInterestRate, f.TenureMonths, f.StartDate, f.MaturityDate, f.MaturityAmount,
            f.MaturityDate.DayNumber - today.DayNumber)).ToList();
    }

    public async Task<DepositReportDto> DepositReportAsync()
    {
        var activeFds = db.FixedDeposits.Where(f => f.Status == FdStatus.Active);

        var customerCount = await db.Customers.CountAsync(c => c.Role == UserRole.Customer);
        var savings = await db.SavingsAccounts.SumAsync(a => a.Balance);
        var accrued = await db.SavingsAccounts.SumAsync(a => a.AccruedInterest);
        var fdCount = await activeFds.CountAsync();
        var fdPrincipal = await activeFds.SumAsync(f => f.Principal);
        var fdMaturityValue = await activeFds.SumAsync(f => f.MaturityAmount);

        return new DepositReportDto(BankCalendar.Today(clock), customerCount, savings, accrued,
            fdCount, fdPrincipal, fdMaturityValue, savings + fdPrincipal);
    }
}
